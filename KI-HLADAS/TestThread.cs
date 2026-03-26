using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using KI_HLADAS.HLT;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;

namespace KI_HLADAS
{
    enum HLTTestStep
    {
        HighLeft,
        LowLeft,
        HighRight,
        LowRight
    }

    public class TestThread
    {
        private Thread testThread = null;
        GlobalClass _GV;

        private bool _bRun = false;
        private bool _bExitStep = false;
        private int _nState = 0;
        private readonly object _lock = new object();
        private bool _HLT_Test = false;
        private bool _ADAS_Test = false;

        private bool _bStartCycle = false;
        private int _currentIndex = 0;
        private List<HLTTestStep> _hltSequence;

        // HLT 연동
        private HLTController _hltController;
        private volatile AlignmentResult _lastAlignResult;
        private volatile JudgmentResult _lastJudgment;
        private volatile bool _alignmentDone = false;
        private volatile bool _measurementPassHeld = false;
        private volatile bool _forceJudge = false;
        private DateTime _passHoldStart;
        private const double PASS_HOLD_SECONDS = 5.0;

        // 에이밍 전/후 데이터
        private JudgmentResult _preAimingData;
        private JudgmentResult _postAimingData;

        // 카메라 인덱스 (설정에서 로드 가능)
        private int _alignCameraIndex = 0;
        private int _measureCameraIndex = 0;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        public TestThread(GlobalClass gc)
        {
            _GV = gc;
            _hltController = gc.HLTController;

            BuildSequence();

            // HLTController 이벤트 구독
            if (_hltController != null)
            {
                _hltController.OnAlignmentComplete += OnAlignmentResult;
                _hltController.OnAnalysisComplete += OnMeasurementResult;
            }
        }

        /// <summary>
        /// 외부에서 강제 판정 버튼 클릭 시 호출
        /// </summary>
        public void ForceJudge()
        {
            _forceJudge = true;
        }

        private bool IsShiftEnterPressed()
        {
            return (GetAsyncKeyState(0x10) & 0x8000) != 0 &&
                   (GetAsyncKeyState(0x74) & 0x8000) != 0;
        }

        private bool CheckLoopExit()
        {
            return _GV.m_bNextStep || IsShiftEnterPressed();
        }

        public void StopThread()
        {
            try
            {
                lock (_lock)
                {
                    _bRun = false;
                }
                if (testThread != null && testThread.IsAlive)
                {
                    if (!testThread.Join(3000))
                    {
                        testThread.Abort();
                    }
                }
            }
            catch (Exception ex)
            {
                _GV.WriteLog("StopThread Exception: " + ex.Message);
            }
        }

        public void CycleStart(string pModel, bool pHLT, bool pADAS)
        {
            _HLT_Test = pHLT;
            _ADAS_Test = pADAS;

            // 설정에 따라 시퀀스 재빌드 (설정 변경 즉시 반영)
            BuildSequence();

            // 모델 파라미터 로드
            if (_hltController != null && !string.IsNullOrEmpty(pModel))
            {
                _hltController.LoadModel(pModel);
            }

            SetState(Constants.STEP_START_CYCLE);
        }

        private void SetState(int state)
        {
            try
            {
                _nState = state;
                Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_WAIT");
                if (_nState == Constants.STEP_WAIT)
                {
                    _currentIndex = 0;
                    Thread.Sleep(1);
                }
                else if (_nState == Constants.STEP_START_CYCLE)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_START_CYCLE");
                }
                else if (_nState == Constants.STEP_CENTERING_RUN)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_CENTERING_RUN");
                }
                else if (_nState == Constants.STEP_CENTERING_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_CENTERING_CHECK");
                }
                else if (_nState == Constants.STEP_OBD_CONNECT)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_OBD_CONNECT");
                }
                else if (_nState == Constants.STEP_OBD_CONNECT_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_OBD_CONNECT_CHECK");
                }
                else if (_nState == Constants.STEP_HLT_MOVE)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_MOVE");
                }
                else if (_nState == Constants.STEP_HLT_MOVE_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_MOVE_CHECK");
                }
                else if (_nState == Constants.STEP_HLT_MOVE_ALIGN)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_MOVE_ALIGN");
                }
                else if (_nState == Constants.STEP_HLT_MOVE_ALIGN_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_MOVE_ALIGN_CHECK");
                }
                else if (_nState == Constants.STEP_HLT_MEASURE)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_MEASURE");
                }
                else if (_nState == Constants.STEP_HLT_MEASURE_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_MEASURE_CHECK");
                }
                else if (_nState == Constants.STEP_HLT_CHECK_NEXT_TEST)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_CHECK_NEXT_TEST");
                }
                else if (_nState == Constants.STEP_HLT_FINISH)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_FINISH");
                }
                else if (_nState == Constants.STEP_HLT_SAVE_DATA)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_SAVE_DATA");
                }
                else if (_nState == Constants.STEP_HLT_HOME_MOVE)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_HOME_MOVE");
                }
                else if (_nState == Constants.STEP_HLT_HOME_MOVE_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_HOME_MOVE_CHECK");
                }
                else if (_nState == Constants.STEP_ADAS_START_CYCLE)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_ADAS_START_CYCLE");
                }
                else if (_nState == Constants.STEP_ADAS_THREAD_RUN)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_ADAS_THREAD_RUN");
                }
                else if (_nState == Constants.STEP_ADAS_WAIT_END_EOL)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_ADAS_WAIT_END_EOL");
                }
                else if (_nState == Constants.STEP_END_CYCLE)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_END_CYCLE");
                }
                else if (_nState == Constants.STEP_OBD_DISCONNECT)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_OBD_DISCONNECT");
                }
                else if (_nState == Constants.STEP_OBD_DISCONNECT_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_OBD_DISCONNECT_CHECK");
                }
                else if (_nState == Constants.STEP_CENTERING_BACK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_CENTERING_BACK");
                }
                else if (_nState == Constants.STEP_CENTERING_BACK_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_CENTERING_BACK_CHECK");
                }
                else if (_nState == Constants.STEP_EXIT_CAR_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_EXIT_CAR_CHECK");
                }
            }
            catch (Exception ex)
            {
                _GV.WriteLog("TEST THREAD Exception : " + ex.Message);
            }
        }

        #region HLTController 이벤트 핸들러

        private void OnAlignmentResult(AlignmentResult result)
        {
            _lastAlignResult = result;
            if (result != null && result.IsValid)
                _alignmentDone = true;
        }

        private void OnMeasurementResult(AnalysisResult analysis, JudgmentResult judgment)
        {
            _lastJudgment = judgment;
        }

        #endregion

        #region HLTTestStep → HLTController 파라미터 설정

        /// <summary>
        /// 현재 검사 항목에 따라 HLTController의 BeamType, Side 설정
        /// </summary>
        private void ApplyCurrentTestStep()
        {
            if (_hltController == null) return;

            var step = GetCurrentStep();
            switch (step)
            {
                case HLTTestStep.HighLeft:
                    _hltController.CurrentBeamType = BeamType.HighBeam;
                    _hltController.CurrentLampPosition = LampPosition.Left;
                    _hltController.CurrentSide = HeadlampSide.Left;
                    break;
                case HLTTestStep.LowLeft:
                    _hltController.CurrentBeamType = BeamType.LowBeam;
                    _hltController.CurrentLampPosition = LampPosition.Left;
                    _hltController.CurrentSide = HeadlampSide.Left;
                    break;
                case HLTTestStep.HighRight:
                    _hltController.CurrentBeamType = BeamType.HighBeam;
                    _hltController.CurrentLampPosition = LampPosition.Right;
                    _hltController.CurrentSide = HeadlampSide.Right;
                    break;
                case HLTTestStep.LowRight:
                    _hltController.CurrentBeamType = BeamType.LowBeam;
                    _hltController.CurrentLampPosition = LampPosition.Right;
                    _hltController.CurrentSide = HeadlampSide.Right;
                    break;
            }

            _GV.WriteLog(string.Format("HLT Step: {0} (Beam={1}, Side={2})",
                step, _hltController.CurrentBeamType, _hltController.CurrentSide));
        }

        #endregion

        void InitTest()
        {
            _preAimingData = null;
            _postAimingData = null;
            _forceJudge = false;
            _measurementPassHeld = false;
        }

        private void Do_Start_Cycle()
        {
            try
            {
                InitTest();
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 2;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    // TODO: PLC 에서 OBD 접점 연결되면 다음 스텝으로 넘김
                }
                SetState(Constants.STEP_CENTERING_RUN);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_Start_Cycle Error: " + ex.Message);
            }
        }

        private void Do_Centering_Run()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 2;
                // TODO: PLC 센터링 출력 신호 전송
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                }
                SetState(Constants.STEP_CENTERING_CHECK);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_Centering_Run Error: " + ex.Message);
            }
        }

        private void Do_Centering_Check()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 2;
                // TODO: PLC 센터링 완료 신호 확인
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                }
                SetState(Constants.STEP_OBD_CONNECT);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_Centering_Check Error: " + ex.Message);
            }
        }

        private void Do_OBD_Connect()
        {
            // ADAS 여부와 관계없이 OBD 체크로 진행
            SetState(Constants.STEP_OBD_CONNECT_CHECK);
        }

        private void Do_OBD_Connect_Check()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 3;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    // TODO: PLC 에서 OBD 접점 연결 확인
                    Thread.Sleep(10);
                }
                SetState(Constants.STEP_HLT_HOME_MOVE);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_OBD_Connect_Check Error: " + ex.Message);
            }
        }

        /// <summary>
        /// HLTConfig의 Priority/BeamPriority에 따라 검사 시퀀스 빌드
        /// </summary>
        private void BuildSequence()
        {
            _hltSequence = new List<HLTTestStep>();

            bool leftFirst = true;
            bool highFirst = true;

            // Config.ini에서 설정 읽기
            try
            {
                string iniPath = System.IO.Path.Combine(
                    System.Windows.Forms.Application.StartupPath, "Config.ini");
                var config = new HLTConfig(iniPath);
                config.Load();
                leftFirst = config.Priority != "1";
                highFirst = config.BeamPriority != "1";
            }
            catch { }

            if (leftFirst && highFirst)
            {
                _hltSequence.Add(HLTTestStep.HighLeft);
                _hltSequence.Add(HLTTestStep.LowLeft);
                _hltSequence.Add(HLTTestStep.HighRight);
                _hltSequence.Add(HLTTestStep.LowRight);
            }
            else if (leftFirst && !highFirst)
            {
                _hltSequence.Add(HLTTestStep.LowLeft);
                _hltSequence.Add(HLTTestStep.HighLeft);
                _hltSequence.Add(HLTTestStep.LowRight);
                _hltSequence.Add(HLTTestStep.HighRight);
            }
            else if (!leftFirst && highFirst)
            {
                _hltSequence.Add(HLTTestStep.HighRight);
                _hltSequence.Add(HLTTestStep.LowRight);
                _hltSequence.Add(HLTTestStep.HighLeft);
                _hltSequence.Add(HLTTestStep.LowLeft);
            }
            else
            {
                _hltSequence.Add(HLTTestStep.LowRight);
                _hltSequence.Add(HLTTestStep.HighRight);
                _hltSequence.Add(HLTTestStep.LowLeft);
                _hltSequence.Add(HLTTestStep.HighLeft);
            }

            _GV.WriteLog(string.Format("검사 시퀀스: {0}→{1}→{2}→{3}",
                _hltSequence[0], _hltSequence[1], _hltSequence[2], _hltSequence[3]));
        }

        private HLTTestStep GetCurrentStep()
        {
            return _hltSequence[_currentIndex];
        }

        /// <summary>
        /// 현재 검사 항목에 따라 BeamType/Side 설정 + PLC 이동 명령
        /// </summary>
        private void Do_HLT_Move()
        {
            var step = GetCurrentStep();
            ApplyCurrentTestStep();

            // TODO: PLC 이동 좌표 전송
            switch (step)
            {
                case HLTTestStep.HighLeft:
                    // TODO: PLC.MOVE(상향좌 좌표)
                    break;
                case HLTTestStep.LowLeft:
                    // TODO: PLC.MOVE(하향좌 좌표)
                    break;
                case HLTTestStep.HighRight:
                    // TODO: PLC.MOVE(상향우 좌표)
                    break;
                case HLTTestStep.LowRight:
                    // TODO: PLC.MOVE(하향우 좌표)
                    break;
            }

            SetState(Constants.STEP_HLT_MOVE_CHECK);
        }

        /// <summary>
        /// PLC 이동 완료 확인
        /// </summary>
        private void Do_HLT_Move_Check()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 10;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    // TODO: PLC 이동 완료 신호 확인
                    // bool bMoveComplete = PLCRead...;
                    // if (bMoveComplete) break;
                    Thread.Sleep(10);
                }
                SetState(Constants.STEP_HLT_MOVE_ALIGN);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_HLT_Move_Check Error: " + ex.Message);
            }
        }

        /// <summary>
        /// 정대 카메라 시작 → 정대 분석 시작
        /// Frm_Worker의 오버레이에 SDK 렌더링 (Broker 메시지로 연동)
        /// </summary>
        private void Do_HLT_Move_Align()
        {
            try
            {
                _alignmentDone = false;
                _lastAlignResult = null;

                // 정대 카메라 연결 + 시작
                if (_hltController != null)
                {
                    if (!_hltController.IsAlignmentCameraConnected)
                        _hltController.ConnectAlignmentCamera(_alignCameraIndex);

                    _hltController.StartAlignment();
                    _GV.WriteLog("정대 카메라 시작");
                }

                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 30;
                // TODO: PLC 미세조정 좌표 전송 (정대값 기반)
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    Thread.Sleep(50);
                }
                SetState(Constants.STEP_HLT_MOVE_ALIGN_CHECK);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_HLT_Move_Align Error: " + ex.Message);
            }
        }

        /// <summary>
        /// 정대 합격 확인 루프
        /// 합격 범위 안에 들어올 때까지 PLC 미세조정 반복
        /// </summary>
        private void Do_HLT_Move_Align_Check()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 60;

                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS)
                    {
                        _GV.WriteLog("정대 타임아웃");
                        break;
                    }

                    // 정대 결과 확인
                    var alignResult = _lastAlignResult;
                    if (alignResult != null && alignResult.IsValid)
                    {
                        // TODO: 합격 범위 판정 (BoundaryCenter가 기준점 근처인지)
                        // 현재는 IsValid이면 합격 처리
                        _GV.WriteLog(string.Format("정대 합격: Center=({0:F1},{1:F1}), Lamps={2}",
                            alignResult.BoundaryCenter.X, alignResult.BoundaryCenter.Y,
                            alignResult.LampCount));
                        break;
                    }

                    Thread.Sleep(50);
                }

                // 정대 종료
                if (_hltController != null)
                {
                    _hltController.StopAlignment();
                    _GV.WriteLog("정대 카메라 종료");
                }

                SetState(Constants.STEP_HLT_MEASURE);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_HLT_Move_Align_Check Error: " + ex.Message);
            }
        }

        /// <summary>
        /// 측정 카메라 시작 + 에이밍 전 데이터 저장
        /// 정대 오버레이 숨김 → CrossControl 전환 (Broker 메시지로 자동)
        /// </summary>
        private void Do_HLT_Measure()
        {
            try
            {
                _lastJudgment = null;
                _forceJudge = false;
                _measurementPassHeld = false;

                // 측정 카메라 연결 + 시작
                if (_hltController != null)
                {
                    // 정대 카메라 해제 → 측정 카메라 연결
                    _hltController.DisconnectAlignmentCamera();

                    if (!_hltController.IsMeasurementCameraConnected)
                        _hltController.ConnectMeasurementCamera(_measureCameraIndex);

                    _hltController.StartMeasurement();
                    _GV.WriteLog("측정 카메라 시작");
                }

                // 측정 시작 후 첫 결과 대기 (에이밍 전 데이터)
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 5;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;

                    if (_lastJudgment != null)
                    {
                        _preAimingData = _lastJudgment;
                        _GV.WriteLog(string.Format("에이밍 전 데이터: CD={0}, H={1:F2}, V={2:F2}, Status={3}",
                            _preAimingData.Candela, _preAimingData.HorizontalDeviation,
                            _preAimingData.VerticalDeviation, _preAimingData.Status));
                        break;
                    }
                    Thread.Sleep(50);
                }

                SetState(Constants.STEP_HLT_MEASURE_CHECK);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_HLT_Measure Error: " + ex.Message);
            }
        }

        /// <summary>
        /// 측정 합격 확인: 합격 범위 5초 유지 or 작업자 강제 판정
        /// </summary>
        private void Do_HLT_Measure_Check()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 120;
                bool passHolding = false;
                DateTime passStartTime = DateTime.Now;

                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS)
                    {
                        _GV.WriteLog("측정 타임아웃");
                        break;
                    }

                    // 강제 판정 버튼
                    if (_forceJudge)
                    {
                        _GV.WriteLog("작업자 강제 판정");
                        break;
                    }

                    // 합격 범위 5초 유지 확인
                    var judgment = _lastJudgment;
                    if (judgment != null && judgment.Status == JudgmentStatus.Pass)
                    {
                        if (!passHolding)
                        {
                            passHolding = true;
                            passStartTime = DateTime.Now;
                        }
                        else if ((DateTime.Now - passStartTime).TotalSeconds >= PASS_HOLD_SECONDS)
                        {
                            _GV.WriteLog("합격 범위 5초 유지 → 자동 합격");
                            break;
                        }
                    }
                    else
                    {
                        passHolding = false;
                    }

                    Thread.Sleep(50);
                }

                // 에이밍 후 데이터 저장
                if (_lastJudgment != null)
                {
                    _postAimingData = _lastJudgment;
                    _GV.WriteLog(string.Format("에이밍 후 데이터: CD={0}, H={1:F2}, V={2:F2}, Status={3}",
                        _postAimingData.Candela, _postAimingData.HorizontalDeviation,
                        _postAimingData.VerticalDeviation, _postAimingData.Status));
                }

                // 측정 카메라 정지
                if (_hltController != null)
                {
                    _hltController.StopMeasurement();
                    _GV.WriteLog("측정 카메라 종료");
                }

                SetState(Constants.STEP_HLT_CHECK_NEXT_TEST);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_HLT_Measure_Check Error: " + ex.Message);
            }
        }

        /// <summary>
        /// 다음 검사 항목 확인 (4개 모두 완료 시 FINISH)
        /// </summary>
        private void Do_HLT_Check_Next_Test()
        {
            try
            {
                int nNextStep;
                _currentIndex++;

                if (_currentIndex >= _hltSequence.Count)
                {
                    nNextStep = Constants.STEP_HLT_FINISH;
                    _GV.WriteLog("모든 검사 항목 완료");
                }
                else
                {
                    nNextStep = Constants.STEP_HLT_HOME_MOVE;
                    _GV.WriteLog(string.Format("다음 검사: {0} ({1}/{2})",
                        _hltSequence[_currentIndex], _currentIndex + 1, _hltSequence.Count));

                    // 다음 정대를 위해 정대 카메라 미리 연결+시작
                    // ConnectAlignmentCamera 내부에서 측정 카메라 자동 해제됨
                    if (_hltController != null)
                    {
                        if (!_hltController.IsAlignmentCameraConnected)
                            _hltController.ConnectAlignmentCamera(_alignCameraIndex);

                        _hltController.StartAlignment();
                        _GV.WriteLog("다음 항목 정대 카메라 미리 시작");
                    }
                }

                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 3;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    Thread.Sleep(10);
                }
                SetState(nNextStep);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_HLT_Check_Next_Test Error: " + ex.Message);
            }
        }

        /// <summary>
        /// HLT 검사 완료 → 최종 데이터 정리
        /// </summary>
        private void Do_HLT_Finish()
        {
            try
            {
                _GV.WriteLog("HLT 검사 완료 처리");

                // 측정 카메라 완전 해제
                if (_hltController != null)
                {
                    _hltController.DisconnectMeasurementCamera();
                }

                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 3;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    Thread.Sleep(10);
                }
                SetState(Constants.STEP_HLT_SAVE_DATA);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_HLT_Finish Error: " + ex.Message);
            }
        }

        /// <summary>
        /// DB Write → 홈 이동
        /// </summary>
        private void Do_HLT_Save_Data()
        {
            try
            {
                _GV.WriteLog("DB Write 시작");
                // TODO: HLTDatabase를 통한 결과 저장
                // _GV.HLTController 경유로 DB 접근 가능

                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 3;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    Thread.Sleep(10);
                }
                SetState(Constants.STEP_HLT_HOME_MOVE);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_HLT_Save_Data Error: " + ex.Message);
            }
        }

        /// <summary>
        /// PLC 홈 위치 이동 명령
        /// </summary>
        private void Do_HLT_Home_Move()
        {
            try
            {
                // TODO: PLC 홈 위치 이동 전송
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 3;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    Thread.Sleep(10);
                }
                SetState(Constants.STEP_HLT_HOME_MOVE_CHECK);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_HLT_Home_Move Error: " + ex.Message);
            }
        }

        /// <summary>
        /// 홈 위치 이동 완료 확인 → 다음 검사 항목 이동
        /// </summary>
        private void Do_HLT_Home_Move_Check()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 10;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    // TODO: PLC 홈포지션 IO 확인
                    Thread.Sleep(10);
                }
                SetState(Constants.STEP_HLT_MOVE);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_HLT_Home_Move_Check Error: " + ex.Message);
            }
        }

        private void Do_ADAS_Start_Cycle()
        {
            SetState(Constants.STEP_ADAS_THREAD_RUN);
        }

        private void Do_ADAS_Thread_Run()
        {
            // TODO: ADAS 스레드 실행
            SetState(Constants.STEP_END_CYCLE);
        }

        private void Do_ADAS_Wait_End_EOL()
        {
        }

        /// <summary>
        /// 사이클 종료 → HLT만이면 센터링 복귀, ADAS면 OBD 해제 먼저
        /// </summary>
        private void Do_End_Cycle()
        {
            _GV.WriteLog("End Cycle");
            if (!_ADAS_Test)
                SetState(Constants.STEP_CENTERING_BACK);
            else
                SetState(Constants.STEP_OBD_DISCONNECT);
        }

        private void Do_OBD_Disconnect()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 3;
                // TODO: OBD 해제 신호 전송
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    Thread.Sleep(10);
                }
                SetState(Constants.STEP_OBD_DISCONNECT_CHECK);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_OBD_Disconnect Error: " + ex.Message);
            }
        }

        private void Do_OBD_Disconnect_Check()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 3;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    // TODO: OBD IO 접점 확인
                    Thread.Sleep(10);
                }
                SetState(Constants.STEP_CENTERING_BACK);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_OBD_Disconnect_Check Error: " + ex.Message);
            }
        }

        private void Do_Centering_Back()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 3;
                // TODO: PLC 센터링 원위치 신호 전송
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    Thread.Sleep(10);
                }
                SetState(Constants.STEP_CENTERING_BACK_CHECK);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_Centering_Back Error: " + ex.Message);
            }
        }

        private void Do_Centering_Back_Check()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 3;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    // TODO: 센터링 원위치 접점 IO 확인
                    Thread.Sleep(10);
                }
                SetState(Constants.STEP_EXIT_CAR_CHECK);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_Centering_Back_Check Error: " + ex.Message);
            }
        }

        void FinishTest()
        {
            _GV.WriteLog("테스트 완료 → 대기 상태");
            // 카메라 리소스 정리
            if (_hltController != null)
            {
                _hltController.DisconnectAlignmentCamera();
                _hltController.DisconnectMeasurementCamera();
            }
        }

        private void Do_Exit_Car_Check()
        {
            try
            {
                DateTime startTime = DateTime.Now;
                const double TIMEOUT_SECONDS = 30;
                while (true)
                {
                    if (CheckLoopExit()) break;
                    if ((DateTime.Now - startTime).TotalSeconds >= TIMEOUT_SECONDS) break;
                    // TODO: 진입 광전 스위치 해제 확인
                    Thread.Sleep(10);
                }
                FinishTest();
                SetState(Constants.STEP_WAIT);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("Do_Exit_Car_Check Error: " + ex.Message);
            }
        }

        private void TestLoop(Object obj)
        {
            try
            {
                while (true)
                {
                    Thread.Sleep(10);
                    if (_nState == Constants.STEP_WAIT)
                    {
                        Thread.Sleep(1);
                    }
                    else if (_nState == Constants.STEP_START_CYCLE)
                    {
                        Do_Start_Cycle();
                    }
                    else if (_nState == Constants.STEP_CENTERING_RUN)
                    {
                        Do_Centering_Run();
                    }
                    else if (_nState == Constants.STEP_CENTERING_CHECK)
                    {
                        Do_Centering_Check();
                    }
                    else if (_nState == Constants.STEP_OBD_CONNECT)
                    {
                        Do_OBD_Connect();
                    }
                    else if (_nState == Constants.STEP_OBD_CONNECT_CHECK)
                    {
                        Do_OBD_Connect_Check();
                    }
                    else if (_nState == Constants.STEP_HLT_MOVE)
                    {
                        Do_HLT_Move();
                    }
                    else if (_nState == Constants.STEP_HLT_MOVE_CHECK)
                    {
                        Do_HLT_Move_Check();
                    }
                    else if (_nState == Constants.STEP_HLT_MOVE_ALIGN)
                    {
                        Do_HLT_Move_Align();
                    }
                    else if (_nState == Constants.STEP_HLT_MOVE_ALIGN_CHECK)
                    {
                        Do_HLT_Move_Align_Check();
                    }
                    else if (_nState == Constants.STEP_HLT_MEASURE)
                    {
                        Do_HLT_Measure();
                    }
                    else if (_nState == Constants.STEP_HLT_MEASURE_CHECK)
                    {
                        Do_HLT_Measure_Check();
                    }
                    else if (_nState == Constants.STEP_HLT_CHECK_NEXT_TEST)
                    {
                        Do_HLT_Check_Next_Test();
                    }
                    else if (_nState == Constants.STEP_HLT_FINISH)
                    {
                        Do_HLT_Finish();
                    }
                    else if (_nState == Constants.STEP_HLT_SAVE_DATA)
                    {
                        Do_HLT_Save_Data();
                    }
                    else if (_nState == Constants.STEP_HLT_HOME_MOVE)
                    {
                        Do_HLT_Home_Move();
                    }
                    else if (_nState == Constants.STEP_HLT_HOME_MOVE_CHECK)
                    {
                        Do_HLT_Home_Move_Check();
                    }
                    else if (_nState == Constants.STEP_ADAS_START_CYCLE)
                    {
                        Do_ADAS_Start_Cycle();
                    }
                    else if (_nState == Constants.STEP_ADAS_THREAD_RUN)
                    {
                        Do_ADAS_Thread_Run();
                    }
                    else if (_nState == Constants.STEP_ADAS_WAIT_END_EOL)
                    {
                        Do_ADAS_Wait_End_EOL();
                    }
                    else if (_nState == Constants.STEP_END_CYCLE)
                    {
                        Do_End_Cycle();
                    }
                    else if (_nState == Constants.STEP_OBD_DISCONNECT)
                    {
                        Do_OBD_Disconnect();
                    }
                    else if (_nState == Constants.STEP_OBD_DISCONNECT_CHECK)
                    {
                        Do_OBD_Disconnect_Check();
                    }
                    else if (_nState == Constants.STEP_CENTERING_BACK)
                    {
                        Do_Centering_Back();
                    }
                    else if (_nState == Constants.STEP_CENTERING_BACK_CHECK)
                    {
                        Do_Centering_Back_Check();
                    }
                    else if (_nState == Constants.STEP_EXIT_CAR_CHECK)
                    {
                        Do_Exit_Car_Check();
                    }
                }
            }
            catch (Exception ex)
            {
                _GV.WriteLog("TEST THREAD Exception : " + ex.Message);
            }
        }

        public int StartThread()
        {
            try
            {
                if (testThread != null)
                {
                    StopThread();
                    Thread.Sleep(1000);
                }
                _bRun = true;
                _bExitStep = false;
                testThread = new Thread(TestLoop);
                testThread.IsBackground = true;

                SetState(Constants.STEP_WAIT);
                testThread.Start(this);

                return 1;
            }
            catch (Exception ex)
            {
                _GV.WriteLog("StartThread Exception: " + ex.Message);
                return 0;
            }
        }
    }
}
