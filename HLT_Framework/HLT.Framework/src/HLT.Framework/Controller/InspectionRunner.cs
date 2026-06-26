using System;
using System.Drawing;
using System.Threading;
using HLT.Framework.Core;
using HLT.Framework.Models;
using HLT.Framework.Sequence;

namespace HLT.Framework.Controller
{
    /// <summary>시퀀스 기반 검사 실행기 — 비동기/동기 실행 지원</summary>
    public class InspectionRunner
    {
        private readonly HLTController _controller;
        private Thread _thread;
        private volatile bool _running;
        private volatile bool _cancelRequested;
        private readonly object _lock = new object();

        public bool IsRunning { get { return _running; } }
        public StepContext Context { get; private set; }

        public event Action<string> OnLog;
        public event Action<ExecutionItem, int, int> OnStepStarted;
        public event Action<ExecutionItem, bool> OnStepCompleted;
        public event Action<StepContext> OnSequenceCompleted;
        public event Action<Exception> OnError;
        public event Func<BeamType, LampPosition, Bitmap> OnCaptureRequested;

        public InspectionRunner(HLTController controller)
        {
            _controller = controller ?? throw new ArgumentNullException("controller");
        }

        /// <summary>시퀀스 비동기 실행 — 백그라운드 스레드에서 검사 진행</summary>
        public void RunAsync(InspectionSequence sequence, string jsno, string vin, string modelName)
        {
            if (_running)
            {
                Log("이미 실행 중");
                return;
            }

            Context = CreateContext(jsno, vin, modelName);
            _cancelRequested = false;

            _thread = new Thread(() => RunInternal(sequence));
            _thread.IsBackground = true;
            _thread.Name = "InspectionRunner";
            _thread.Start();
        }

        /// <summary>시퀀스 동기 실행 — 호출 스레드에서 블로킹 실행</summary>
        public void RunSync(InspectionSequence sequence, string jsno, string vin, string modelName)
        {
            if (_running)
            {
                Log("이미 실행 중");
                return;
            }

            Context = CreateContext(jsno, vin, modelName);
            _cancelRequested = false;
            RunInternal(sequence);
        }

        /// <summary>실행 중인 검사 취소 요청</summary>
        public void Cancel()
        {
            _cancelRequested = true;
            Log("검사 취소 요청");
        }

        private StepContext CreateContext(string jsno, string vin, string modelName)
        {
            return new StepContext
            {
                JSNO = jsno,
                VIN = vin,
                ModelName = modelName,
                ModelParameter = _controller.CurrentModelParameter,
                Standard = _controller.CurrentStandard,
                Calibration = _controller.CurrentCalibration,
                ResultHigh = new HLTInspectionResult { JSNO = jsno, C_NO = vin, KIND = modelName },
                ResultLow = new HLTInspectionResult { JSNO = jsno, C_NO = vin, KIND = modelName }
            };
        }

        private void RunInternal(InspectionSequence sequence)
        {
            lock (_lock)
            {
                _running = true;
            }

            try
            {
                Log("시퀀스 시작: {0} (총 {1}단계)", sequence.Name, sequence.ExecutionPlan.Count);

                var plan = sequence.ExecutionPlan;
                for (int i = 0; i < plan.Count; i++)
                {
                    if (_cancelRequested)
                    {
                        Log("검사 취소됨");
                        return;
                    }

                    var item = plan[i];
                    Context.CurrentStepIndex = i;
                    Context.CurrentLamp = item.Lamp;
                    Context.CurrentSideIndex = item.SideIndex;

                    if (item.Step.Beam.HasValue)
                        Context.CurrentBeam = item.Step.Beam.Value;

                    if (item.Step.Condition != null && !item.Step.Condition(Context))
                    {
                        Log("조건 미충족, 건너뜀: {0}", item.DisplayName);
                        continue;
                    }

                    if (OnStepStarted != null)
                        OnStepStarted(item, i, plan.Count);

                    Log("[{0}/{1}] {2}", i + 1, plan.Count, item.DisplayName);

                    bool success = ExecuteStep(item);

                    if (OnStepCompleted != null)
                        OnStepCompleted(item, success);

                    if (!success && item.Step.PassCondition != null && !item.Step.PassCondition(Context))
                    {
                        Log("단계 실패, 시퀀스 중단: {0}", item.DisplayName);
                        return;
                    }
                }

                FinalizeResults();

                if (OnSequenceCompleted != null)
                    OnSequenceCompleted(Context);

                Log("시퀀스 완료: {0}", sequence.Name);
            }
            catch (Exception ex)
            {
                Log("시퀀스 오류: {0}", ex.Message);
                if (OnError != null) OnError(ex);
            }
            finally
            {
                lock (_lock)
                {
                    _running = false;
                }
            }
        }

        private bool ExecuteStep(ExecutionItem item)
        {
            switch (item.Step.Type)
            {
                case StepType.Align:
                    return ExecuteAlign(item);

                case StepType.Measure:
                    return ExecuteMeasure(item);

                case StepType.Wait:
                    return ExecuteWait(item);

                case StepType.Move:
                    return ExecuteMove(item);

                case StepType.Custom:
                    return ExecuteCustom(item);

                default:
                    Log("알 수 없는 단계: {0}", item.Step.Type);
                    return false;
            }
        }

        private bool ExecuteAlign(ExecutionItem item)
        {
            try
            {
                Bitmap image = RequestCapture(Context.CurrentBeam, item.Lamp);
                if (image == null) return false;

                var result = _controller.Align(image);
                Context.LastAlignment = result;

                Log("정렬 완료 - 램프 수: {0}, 유효: {1}", result.LampCount, result.IsValid);
                return result.IsValid;
            }
            catch (Exception ex)
            {
                Log("정렬 오류: {0}", ex.Message);
                return false;
            }
        }

        private bool ExecuteMeasure(ExecutionItem item)
        {
            try
            {
                BeamType beam = item.Step.Beam ?? Context.CurrentBeam;
                Bitmap image = RequestCapture(beam, item.Lamp);
                if (image == null) return false;

                var analysis = _controller.Measure(image, beam, item.Lamp);
                Context.LastAnalysis = analysis;

                if (!analysis.IsValid)
                {
                    Log("측정 실패: {0}", analysis.Message);
                    return false;
                }

                var judgment = _controller.Judge(analysis, beam, item.Lamp);
                Context.LastJudgment = judgment;

                ApplyJudgmentToResult(judgment, beam, item.Lamp);

                Log("측정 완료 - {0} {1}: {2}",
                    beam, item.Lamp, judgment.Status);
                return true;
            }
            catch (Exception ex)
            {
                Log("측정 오류: {0}", ex.Message);
                return false;
            }
        }

        private bool ExecuteWait(ExecutionItem item)
        {
            int ms = item.Step.TimeoutSeconds * 1000;
            Log("대기: {0}초", item.Step.TimeoutSeconds);
            Thread.Sleep(ms);
            return true;
        }

        private bool ExecuteMove(ExecutionItem item)
        {
            if (item.Step.CustomAction != null)
            {
                try
                {
                    item.Step.CustomAction(Context);
                    return true;
                }
                catch (Exception ex)
                {
                    Log("이동 오류: {0}", ex.Message);
                    return false;
                }
            }
            return true;
        }

        private bool ExecuteCustom(ExecutionItem item)
        {
            if (item.Step.CustomAction == null)
            {
                Log("Custom 액션 없음: {0}", item.DisplayName);
                return false;
            }

            try
            {
                item.Step.CustomAction(Context);
                return true;
            }
            catch (Exception ex)
            {
                Log("Custom 오류: {0}", ex.Message);
                return false;
            }
        }

        private void ApplyJudgmentToResult(JudgmentResult judgment, BeamType beam, LampPosition lamp)
        {
            var result = (beam == BeamType.HighBeam) ? Context.ResultHigh : Context.ResultLow;
            string status = (judgment.Status == JudgmentStatus.Pass) ? "OK" : "NG";

            if (lamp == LampPosition.Left)
            {
                result.L_CD = judgment.Candela.ToString();
                result.L_UD = judgment.VerticalDeviation.ToString("F1");
                result.L_LR = judgment.HorizontalDeviation.ToString("F1");
                result.L_CD_PAN = (judgment.CandelaStatus == JudgmentStatus.Pass) ? "OK" : "NG";
                result.L_UD_PAN = (judgment.VerticalStatus == JudgmentStatus.Pass) ? "OK" : "NG";
                result.L_LR_PAN = (judgment.HorizontalStatus == JudgmentStatus.Pass) ? "OK" : "NG";
            }
            else
            {
                result.R_CD = judgment.Candela.ToString();
                result.R_UD = judgment.VerticalDeviation.ToString("F1");
                result.R_LR = judgment.HorizontalDeviation.ToString("F1");
                result.R_CD_PAN = (judgment.CandelaStatus == JudgmentStatus.Pass) ? "OK" : "NG";
                result.R_UD_PAN = (judgment.VerticalStatus == JudgmentStatus.Pass) ? "OK" : "NG";
                result.R_LR_PAN = (judgment.HorizontalStatus == JudgmentStatus.Pass) ? "OK" : "NG";
            }
        }

        private void FinalizeResults()
        {
            Context.ResultHigh.CalcTotalPan();
            Context.ResultLow.CalcTotalPan();

            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Context.ResultHigh.TEST_DATE = now;
            Context.ResultLow.TEST_DATE = now;

            _controller.SaveResult(Context.ResultHigh, BeamType.HighBeam);
            _controller.SaveResult(Context.ResultLow, BeamType.LowBeam);

            _controller.PublishResult(Context.ResultHigh, BeamType.HighBeam);
            _controller.PublishResult(Context.ResultLow, BeamType.LowBeam);

            Log("결과 저장 완료 - HIGH: {0}, LOW: {1}",
                Context.ResultHigh.TOTALPAN, Context.ResultLow.TOTALPAN);
        }

        private Bitmap RequestCapture(BeamType beam, LampPosition lamp)
        {
            if (OnCaptureRequested == null)
            {
                Log("카메라 캡처 콜백 미설정");
                return null;
            }
            return OnCaptureRequested(beam, lamp);
        }

        private void Log(string format, params object[] args)
        {
            string msg = string.Format(format, args);
            System.Diagnostics.Debug.WriteLine("[InspectionRunner] " + msg);
            if (OnLog != null) OnLog(msg);
        }
    }
}
