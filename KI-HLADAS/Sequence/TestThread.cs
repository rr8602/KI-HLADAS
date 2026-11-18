using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using HslCommunication.Profinet.Omron.Helper;

using KI_HLADAS.Config;
using KI_HLADAS.HLT;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;
using KI_HLADAS.Messaging;
using KI_HLADAS.Models;
using KI_HLADAS.PLC;
using KI_HLADAS.Services;

namespace KI_HLADAS
{
    public enum HLTTestStep
    {
        HighLeft,
        LowLeft,
        HighRight,
        LowRight
    }

    public class TestThread
    {
        private Thread testThread;
        private readonly HLTController _hlt;
        private readonly PLCService _plc;
        private readonly PLCSafety _plcSafety;
        private readonly ResultService _resultService;
        private readonly MeasurementJudge _measurementJudge;
        private readonly AppConfig _appConfig;
        private readonly FileLog _log;
        private CancellationTokenSource _cts;

        private int _nState = 0;
        public bool IsMeasuring
        {
            get
            {
                return _nState == Constants.STEP_HLT_MEASURE
                    || _nState == Constants.STEP_HLT_MEASURE_CHECK;
            }
        }
        private bool _HLT_Test = false;
        private bool _ADAS_Test = false;
        private string _cycleStartTime;

        private int _currentIndex = 0;
        private List<HLTTestStep> _hltSequence;
        private Dictionary<int, Action> _stepHandlers;

        private string _lastPublishMsg = "";
        private int _cycleCount = 0;

        private static readonly Dictionary<int, string> _stepMessages = new Dictionary<int, string>
        {
            { Constants.STEP_WAIT, "STEP_WAIT" },
            { Constants.STEP_START_CYCLE, "STEP_START_CYCLE" },
            { Constants.STEP_ENTER_CAR_CHECK, "STEP_ENTER_CAR_CHECK" },
            { Constants.STEP_CENTERING_RUN, "STEP_CENTERING_RUN" },
            { Constants.STEP_CENTERING_CHECK, "STEP_CENTERING_CHECK" },
            { Constants.STEP_OBD_CONNECT, "STEP_OBD_CONNECT" },
            { Constants.STEP_OBD_CONNECT_CHECK, "STEP_OBD_CONNECT_CHECK" },
            { Constants.STEP_HLT_MOVE, "STEP_HLT_MOVE" },
            { Constants.STEP_HLT_MOVE_CHECK, "STEP_HLT_MOVE_CHECK" },
            { Constants.STEP_HLT_MOVE_ALIGN, "STEP_HLT_MOVE_ALIGN" },
            { Constants.STEP_HLT_MOVE_ALIGN_MOVE, "STEP_HLT_MOVE_ALIGN_MOVE" },
            { Constants.STEP_HLT_MOVE_ALIGN_MOVE_CHECK, "STEP_HLT_MOVE_ALIGN_MOVE_CHECK" },
            { Constants.STEP_HLT_MOVE_ALIGN_CHECK, "STEP_HLT_MOVE_ALIGN_CHECK" },
            { Constants.STEP_HLT_MEASURE, "STEP_HLT_MEASURE" },
            { Constants.STEP_HLT_MEASURE_CHECK, "STEP_HLT_MEASURE_CHECK" },
            { Constants.STEP_HLT_CHECK_NEXT_TEST, "STEP_HLT_CHECK_NEXT_TEST" },
            { Constants.STEP_HLT_BEAM_SWITCH_WAIT, "STEP_HLT_BEAM_SWITCH_WAIT" },
            { Constants.STEP_HLT_FINISH, "STEP_HLT_FINISH" },
            { Constants.STEP_SAVE_DATA, "STEP_SAVE_DATA" },
            { Constants.STEP_HLT_HOME_MOVE, "STEP_HLT_HOME_MOVE" },
            { Constants.STEP_HLT_HOME_MOVE_CHECK, "STEP_HLT_HOME_MOVE_CHECK" },
            { Constants.STEP_ADAS_START_CYCLE, "STEP_ADAS_START_CYCLE" },
            { Constants.STEP_ADAS_THREAD_RUN, "STEP_ADAS_THREAD_RUN" },
            { Constants.STEP_ADAS_WAIT_END_EOL, "STEP_ADAS_WAIT_END_EOL" },
            { Constants.STEP_ADAS_MOVE_CHECK, "STEP_ADAS_MOVE_CHECK" },
            { Constants.STEP_ADAS_HOME_MOVE, "STEP_ADAS_HOME_MOVE" },
            { Constants.STEP_ADAS_HOME_MOVE_CHECK, "STEP_ADAS_HOME_MOVE_CHECK" },
            { Constants.STEP_END_CYCLE, "STEP_END_CYCLE" },
            { Constants.STEP_OBD_DISCONNECT, "STEP_OBD_DISCONNECT" },
            { Constants.STEP_OBD_DISCONNECT_CHECK, "STEP_OBD_DISCONNECT_CHECK" },
            { Constants.STEP_CENTERING_BACK, "STEP_CENTERING_BACK" },
            { Constants.STEP_CENTERING_BACK_CHECK, "STEP_CENTERING_BACK_CHECK" },
            { Constants.STEP_EXIT_CAR_CHECK, "STEP_EXIT_CAR_CHECK" },
            { Constants.STEP_STOPPING, "STEP_STOPPING" },
            { Constants.STEP_STOPPING_CHECK, "STEP_STOPPING_CHECK" },
        };

        // HLT 연동
        private volatile bool _forceJudge = false;
        private volatile bool _backToAlign = false;
        private volatile bool _forceAlignPass = false;

        // 검사 결과 누적
        private HltResult _result;
        private bool _highMeasured = false;
        private bool _lowMeasured = false;
        private string _currentVIN = "";
        private string _currentModel = "";

        // ADAS 연동
        private UDSClient _udsClient;
        private bool _cameraEOLPass = false;
        private bool _radarEOLPass = false;
        private byte[] _cameraCalibResult;
        private byte[] _radarAlignData;

        private short _nMoveX;
        private short _nMoveZ;

        private double _lastCmX;
        private double _lastCmY;
        private int _lastCandela;

        // 합격 확정 시점 스냅샷
        private double _snapCmX;
        private double _snapCmY;
        private int _snapCandela;
        Point _ptAlign = new Point();

        // 타이머
        private DateTime _enterCarStartTime = DateTime.MinValue;
        private DateTime _exitCarStartTime = DateTime.MinValue;
        private DateTime _resultShowTime = DateTime.MinValue;
        private DateTime _ptAlignLastUpdate = DateTime.MinValue;
        private DateTime _checkStartTime = DateTime.MinValue;
        private const int SERVO_MOVE_TIMEOUT_SEC = 30;
        private const int CENTERING_TIMEOUT_SEC = 15;
        private bool _centeringRetried;

        // 공유 상태 (UI ↔ TestThread)
        public bool AlignActive { get; set; }
        public bool MeasureActive { get; set; }
        public double LastMeasureUD { get; set; }
        public double LastMeasureLR { get; set; }

        public TestThread(
            HLTController hltController,
            PLCService plcService,
            PLCSafety plcSafety,
            ResultService resultService,
            MeasurementJudge measurementJudge,
            AppConfig appConfig,
            FileLog log)
        {
            _hlt = hltController;
            _plc = plcService;
            _plcSafety = plcSafety;
            _resultService = resultService;
            _measurementJudge = measurementJudge;
            _appConfig = appConfig;
            _log = log;

            InitStepHandlers();

            if (_hlt != null)
            {
                _hlt.AlignAnalysisCompleted += OnAlignmentResult;
                Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);
            }
        }

        private void OnHLTPositionMessage(object data)
        {
            HltStatusMessage msg = (HltStatusMessage)data;
            if (msg.Command != "Position") return;
            if (!IsMeasuring) return;

            double dCMX = 0, dCMY = 0;
            int cd = 0;
            double.TryParse(msg.HAngle, out dCMX);
            double.TryParse(msg.VAngle, out dCMY);
            int.TryParse(msg.Candela, out cd);
            _lastCmX = dCMX;
            _lastCmY = dCMY;
            _lastCandela = cd;
            LastMeasureLR = dCMX;
            LastMeasureUD = dCMY;
            System.Diagnostics.Debug.WriteLine($"[MEASURE] X={dCMX:F2} Y={dCMY:F2} CD={cd}");
        }

        /// <summary>
        /// 외부에서 강제 측정 합격 버튼 클릭 시 호출 (측정 NEXT)
        /// </summary>
        public void ForceMeasurePass()
        {
            _forceJudge = true;
        }

        /// <summary>
        /// 외부에서 강제 정대 합격 버튼 클릭 시 호출 (정대 NEXT)
        /// </summary>
        public void ForceAlignPass()
        {
            _forceAlignPass = true;
        }

        /// <summary>
        /// 측정 중 정대로 되돌아가기 — 측정 while 루프 탈출 후 정대 스텝으로 전환
        /// </summary>
        public void BackToAlign()
        {
            _backToAlign = true;
            _forceJudge = true;
        }

        private void InitStepHandlers()
        {
            _stepHandlers = new Dictionary<int, Action>
            {
                { Constants.STEP_START_CYCLE, Do_Start_Cycle },
                { Constants.STEP_ENTER_CAR_CHECK, Do_Enter_Car_Check },
                { Constants.STEP_CENTERING_RUN, Do_Centering_Run },
                { Constants.STEP_CENTERING_CHECK, Do_Centering_Check },
                { Constants.STEP_OBD_CONNECT, Do_OBD_Connect },
                { Constants.STEP_OBD_CONNECT_CHECK, Do_OBD_Connect_Check },
                { Constants.STEP_HLT_MOVE, Do_HLT_Move },
                { Constants.STEP_HLT_MOVE_CHECK, Do_HLT_Move_Check },
                { Constants.STEP_HLT_MOVE_ALIGN, Do_HLT_Move_Align },
                { Constants.STEP_HLT_MOVE_ALIGN_CHECK, Do_HLT_Move_Align_Check },
                { Constants.STEP_HLT_MOVE_ALIGN_MOVE, Do_HLT_Move_Align_Move },
                { Constants.STEP_HLT_MOVE_ALIGN_MOVE_CHECK, Do_HLT_Move_Align_Move_Check },
                { Constants.STEP_HLT_MEASURE, Do_HLT_Measure },
                { Constants.STEP_HLT_MEASURE_CHECK, Do_HLT_Measure_Check },
                { Constants.STEP_HLT_CHECK_NEXT_TEST, Do_HLT_Check_Next_Test },
                { Constants.STEP_HLT_FINISH, Do_HLT_Finish },
                { Constants.STEP_SAVE_DATA, Do_Save_Data },
                { Constants.STEP_HLT_HOME_MOVE, Do_HLT_Home_Move },
                { Constants.STEP_HLT_HOME_MOVE_CHECK, Do_HLT_Home_Move_Check },
                { Constants.STEP_ADAS_START_CYCLE, Do_ADAS_Start_Cycle },
                { Constants.STEP_ADAS_MOVE_CHECK, Do_ADAS_Move_Check },
                { Constants.STEP_ADAS_THREAD_RUN, Do_ADAS_Thread_Run },
                { Constants.STEP_ADAS_WAIT_END_EOL, Do_ADAS_Wait_End_EOL },
                { Constants.STEP_ADAS_HOME_MOVE, Do_ADAS_Home_Move },
                { Constants.STEP_ADAS_HOME_MOVE_CHECK, Do_ADAS_Home_Move_Check },
                { Constants.STEP_END_CYCLE, Do_End_Cycle },
                { Constants.STEP_OBD_DISCONNECT, Do_OBD_Disconnect },
                { Constants.STEP_OBD_DISCONNECT_CHECK, Do_OBD_Disconnect_Check },
                { Constants.STEP_CENTERING_BACK, Do_Centering_Back },
                { Constants.STEP_CENTERING_BACK_CHECK, Do_Centering_Back_Check },
                { Constants.STEP_EXIT_CAR_CHECK, Do_Exit_Car_Check },
                { Constants.STEP_STOPPING, Do_Stopping },
                { Constants.STEP_STOPPING_CHECK, Do_Stopping_Check },
            };
        }

        private void TestLoop(Object obj)
        {
            try
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    Thread.Sleep(10);

                    if (_nState == Constants.STEP_WAIT)
                    {
                        Thread.Sleep(1);
                        continue;
                    }

                    if (_plc == null) break;
                    if (_stepHandlers.TryGetValue(_nState, out Action handler))
                        ExecuteStep(handler);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                WriteLog("TEST THREAD Exception : " + ex.Message);
            }
        }

        private void ExecuteStep(Action handler)
        {
            try
            {
                handler();
            }
            catch (Exception ex)
            {
                string stepName = _stepMessages.TryGetValue(_nState, out string name) ? name : _nState.ToString();
                WriteLog($"[{stepName}] Exception: {ex.Message}");
                PublishError(stepName + " 오류", "장비 상태를 확인하세요");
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
                _cts = new CancellationTokenSource();
                testThread = new Thread(TestLoop);
                testThread.IsBackground = true;

                ClearProcessMsg();
                SetState(Constants.STEP_WAIT);
                _plc.SetWatchdog(true);

                testThread.Start(this);

                return 1;
            }
            catch (Exception ex)
            {
                WriteLog("StartThread Exception: " + ex.Message);
                return 0;
            }
        }

        public void StopThread()
        {
            try
            {
                if (_cts != null) _cts.Cancel();
                if (testThread != null && testThread.IsAlive)
                {
                    testThread.Join(5000);
                }
                _plc.SetWatchdog(false);

                Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTPositionMessage);

                // PLC 출력 전부 해제
            }
            catch (Exception ex)
            {
                WriteLog("StopThread Exception: " + ex.Message);
            }
            finally
            {
                if (_cts != null) { _cts.Dispose(); _cts = null; }
            }
        }

        public void StopCycle()
        {
            StopCycleInternal();
        }

        private void StopCycleInternal()
        {
            try
            {
                _nState = Constants.STEP_STOPPING;
                _currentIndex = 0;
                _forceAlignPass = false;
                MeasureActive = false;
                AlignActive = false;
                _checkStartTime = DateTime.MinValue;

                ResetAllPLCOutputs();
                ResetServoToHome();
                _plc.FlushHLT();
                _plc.FlushADAS();

                ClearProcessMsg();
                Broker.NoticeShow("", "정지");
                Broker.testBroker.Publish(Topics.Test.ProcessMsg,"정지");
                WriteLog("StopCycle: 검사 중지");
                Broker.testBroker.Publish(Topics.Test.BenchMsg,"STEP_EMERGENCY_STOP");
                Broker.HLTBroker.Publish(Topics.HLT.CandelaValue,-1);
            }
            catch (Exception ex)
            {
                WriteLog("StopCycle Error: " + ex.Message);
            }
        }

        public void EmergencyStop()
        {
            if (_nState == Constants.STEP_STOPPING || _nState == Constants.STEP_STOPPING_CHECK)
                return;

            try
            {
                _nState = Constants.STEP_STOPPING;
                AlignActive = false;
                MeasureActive = false;
                _forceAlignPass = false;
                _currentIndex = 0;

                WriteLog("[비상정지] Emergency Stop 감지 — 모든 동작 중단");

                ResetAllPLCOutputs();
                ResetServoToHome();

                Broker.HLTBroker.Publish(Topics.HLT.CandelaValue,-1);
                PublishError("비상정지", "비상정지 버튼이 감지되었습니다.\n해제 후 홈 포지션을 눌러 주세요.");
                Broker.testBroker.Publish(Topics.Test.BenchMsg,"STEP_EMERGENCY_STOP");
            }
            catch (Exception ex)
            {
                WriteLog("[비상정지] EmergencyStop Error: " + ex.Message);
            }
        }

        /// <summary>
        /// PLCSafety 알람(서보에러, 부하, 간섭 등) 감지 시 호출.
        /// 검사 중지 + 센터링/이퀄라이저 원복. 서보 원점 복귀는 하지 않음.
        /// </summary>
        public void ForceStop()
        {
            if (_nState == Constants.STEP_WAIT
                || _nState == Constants.STEP_STOPPING
                || _nState == Constants.STEP_STOPPING_CHECK)
                return;

            try
            {
                _nState = Constants.STEP_WAIT;
                AlignActive = false;
                MeasureActive = false;
                _forceAlignPass = false;
                _currentIndex = 0;

                WriteLog("[알람] 서보 알람 감지 — 모든 동작 중단");

                ResetAllPLCOutputs();

                Broker.HLTBroker.Publish(Topics.HLT.CandelaValue,-1);
                Broker.testBroker.Publish(Topics.Test.BenchMsg,"STEP_EMERGENCY_STOP");
            }
            catch (Exception ex)
            {
                WriteLog("[알람] ForceStop Error: " + ex.Message);
            }
        }

        private void ResetAllPLCOutputs()
        {
            _plc.ResetAll();
        }

        private void ResetServoToHome()
        {
            _plc.MoveAllToHome();
        }

        private bool IsStopRequested()
        {
            return _nState == Constants.STEP_WAIT
                || _nState == Constants.STEP_STOPPING
                || _nState == Constants.STEP_STOPPING_CHECK;
        }

        private void Do_Stopping()
        {
            ResetServoToHome();
            _plc.FlushHLT();
            _plc.FlushADAS();
            _checkStartTime = DateTime.Now;
            SetState(Constants.STEP_STOPPING_CHECK);
        }

        private void Do_Stopping_Check()
        {
            if (_plc.IsEmergencyStop()) return;
            if (!_plc.IsAllAxesHome()) return;

            Broker.NoticeShow("", "대기");
            Broker.testBroker.Publish(Topics.Test.ProcessMsg,"대기");
            Broker.testBroker.Publish(Topics.Test.BenchMsg,"STEP_WAIT");
            _nState = Constants.STEP_WAIT;
        }

        public bool CheckCycleStart()
        {
            var result = _plcSafety.CheckCycleStart();
            if (result.HasAlarm) PublishError(result.Message, result.Recovery);
            return !result.HasAlarm;
        }

        public bool CycleStart(string pModel, bool pHLT, bool pADAS, string vin = "")
        {
            WriteLog("=====================================");
            WriteLog("START PROGRAM");

            if (!CheckCycleStart())
            {
                return false;
            }

            _plc.ClearOutputs();

            _HLT_Test = pHLT;
            _ADAS_Test = pADAS;
            _currentVIN = vin;
            _currentModel = pModel;
            _highMeasured = false;
            _lowMeasured = false;
            _hlt.LoadModel(_currentModel);
            Broker.testBroker.Publish(Topics.Test.ModelMsg,_currentModel);

            // 설정에 따라 시퀀스 재빌드 (설정 변경 즉시 반영)
            BuildSequence();

            _plc.SetHLTServoSpeed(150, 400, 400);

            _cycleStartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            SetState(Constants.STEP_START_CYCLE);
            return true;
        }

        public void SetState(int state)
        {
            try
            {
                _nState = state;
                _lastPublishMsg = "";
                _checkStartTime = DateTime.Now;

                if (_stepMessages.TryGetValue(state, out string msg))
                    Broker.testBroker.Publish(Topics.Test.BenchMsg,msg);

                if (state == Constants.STEP_WAIT)
                {
                    Broker.HLTBroker.Publish(Topics.HLT.CandelaValue,-1);
                    Broker.testBroker.Publish(Topics.Test.ModelMsg,"-");
                    Broker.testBroker.Publish(Topics.Test.ProcessMsg,"대기");
                    Broker.testBroker.Publish(Topics.Test.DirMsg,"-");
                    _currentIndex = 0;
                    Thread.Sleep(1);
                }
                else if (state == Constants.STEP_START_CYCLE)
                {
                    Broker.HLTBroker.Publish(Topics.HLT.Result, new HltResultMessage { Show = false });
                }
            }
            catch (Exception ex)
            {
                WriteLog("TEST THREAD Exception : " + ex.Message);
            }
        }

        #region HLTController 이벤트 핸들러

        private void OnAlignmentResult(AlignmentResult result)
        {
            if (result == null || !result.IsValid) return;
            if (result.PrimaryCenter.X < 0) return;

            result.GetSize(out int _rawWidth, out int _rawHeight);

            int wx = (int)(result.PrimaryCenter.X - _rawWidth / 2f);
            int wy = (int)(result.PrimaryCenter.Y - _rawHeight / 2f);

            _ptAlign.X = wx;
            _ptAlign.Y = wy;
            _ptAlignLastUpdate = DateTime.Now; // 프레임 받은 상태로 업데이트
        }

        #endregion

        #region HLTTestStep → HLTController 파라미터 설정

        /// <summary>
        /// 현재 검사 항목에 따라 HLTController의 BeamType, Side 설정
        /// </summary>
        private void ApplyCurrentTestStep()
        {
            if (_hlt == null) return;

            var (distX, distY, distZ) = GetTestPosition();

            _plc.MoveHLTServo(distX, distZ, distY);

            WriteLog(string.Format("(Beam={0}, Side={1}) LR={2}, FR={3}, UD={4}",
                _hlt.CurrentBeamType, _hlt.CurrentSide, distX, distY, distZ));
        }

        #endregion

        /// <summary>
        /// 현재 스텝의 측정 결과를 _resultHigh/_resultLow에 기록
        /// </summary>
        private bool StoreCurrentStepResult()
        {
            try
            {
                var step = GetCurrentStep();
                var (cdPass, udPass, lrPass) = JudgeValues(_snapCandela, _snapCmX, _snapCmY);

                string cd = _snapCandela.ToString();
                string ud = string.Format("{0:F2}", _snapCmY);
                string lr = string.Format("{0:F2}", _snapCmX);
                string cdPan = cdPass ? "OK" : "NG";
                string udPan = udPass ? "OK" : "NG";
                string lrPan = lrPass ? "OK" : "NG";

                bool isHigh = _result.SetMeasurement(step, cd, ud, lr, cdPan, udPan, lrPan);
                if (isHigh) _highMeasured = true; else _lowMeasured = true;

                _result.Vin = _currentVIN;
                _result.Model = _currentModel;
                _result.TestDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                WriteLog(string.Format("[에이밍 후] {0} → CD={1}({2}), UD={3}({4}), LR={5}({6})",
                    step, cd, cdPan, ud, udPan, lr, lrPan));
                return true;
            }
            catch (Exception ex)
            {
                WriteLog("[에이밍 후] 저장 실패: " + ex.Message);
                return false;
            }
        }

        private void WriteLog(string msg)
        {
            _log.WriteLog(msg);
            GWA.STM(msg);
        }

        private void PublishProcess(string msg)
        {
            if (msg == _lastPublishMsg) return;
            _lastPublishMsg = msg;
            WriteLog(msg);
            Broker.testBroker.Publish(Topics.Test.ProcessMsg,msg);
            Broker.NoticeShow("", msg);
        }

        /// 화면만 업데이트 (로그 기록 안 함). 반복 호출되는 진행 상태 표시용.
        private void PublishStatus(string msg)
        {
            if (msg == _lastPublishMsg) return;
            _lastPublishMsg = msg;
            Broker.testBroker.Publish(Topics.Test.ProcessMsg,msg);
            Broker.NoticeShow("", msg);
        }

        private void PublishError(string message, string recovery)
        {
            string errorKey = "[ERROR] " + message;
            if (errorKey == _lastPublishMsg) return;
            _lastPublishMsg = errorKey;
            WriteLog(errorKey + " | " + recovery);
            Broker.testBroker.Publish(Topics.Test.ProcessMsg,"⚠ " + message + "\n" + recovery);
            Broker.NoticeShow("오류 발생", message, recovery, true);
        }

        private void ClearProcessMsg()
        {
            _lastPublishMsg = "";
            Broker.testBroker.Publish(Topics.Test.ProcessMsg,"");
            Broker.NoticeHide("", "대기");
        }

        // CalcTotalPan은 HltResult.CalcTotalPan()으로 대체

        #region PLC 알람 체크

        private bool CheckHLTServoAlarm()
        {
            var result = _plcSafety.CheckHLTServoAlarm();
            if (result.HasAlarm) PublishError(result.Message, result.Recovery);
            return result.HasAlarm;
        }

        private bool CheckADASServoAlarm()
        {
            var result = _plcSafety.CheckADASServoAlarm();
            if (result.HasAlarm) PublishError(result.Message, result.Recovery);
            return result.HasAlarm;
        }

        private bool IsCheckTimeout(int timeoutSec, string stepName)
        {
            if (_checkStartTime == DateTime.MinValue) return false;
            if ((DateTime.Now - _checkStartTime).TotalSeconds < timeoutSec) return false;

            PublishError(stepName + " 타임아웃", "검사를 다시 시작하세요");
            StopCycleInternal();
            return true;
        }

        private bool IsHLTServoHome() => _plc.IsHLTServoHome();

        private bool IsADASServoHome() => _plc.IsADASServoHome();

        private bool IsCenteringTimeout(string stepName, Action retryAction)
        {
            if (_checkStartTime == DateTime.MinValue) return false;
            if ((DateTime.Now - _checkStartTime).TotalSeconds < CENTERING_TIMEOUT_SEC) return false;

            if (!_centeringRetried)
            {
                _centeringRetried = true;
                _checkStartTime = DateTime.Now;
                retryAction();
                PublishProcess(stepName + " 재시도 중...");
                return true;
            }

            PublishError(stepName + " 타임아웃", "검사를 다시 시작하세요");
            StopCycleInternal();
            return true;
        }

        #endregion

        private bool StoreBeforeAimingData()
        {
            try
            {
                string cd = _lastCandela.ToString();
                string ud = string.Format("{0:F2}", _lastCmY);
                string lr = string.Format("{0:F2}", _lastCmX);

                var step = GetCurrentStep();
                _result.SetBeforeAiming(step, cd, ud, lr);
                WriteLog(string.Format("[에이밍 전] {0} — CD={1}, UD={2}, LR={3}", step, cd, ud, lr));
                return true;
            }
            catch (Exception ex)
            {
                WriteLog("[에이밍 전] 저장 실패: " + ex.Message);
                return false;
            }
        }

        void InitTest()
        {
            _currentIndex = 0;
            _forceJudge = false;
            _result = new HltResult();
            AlignActive = true;
        }

        private void Do_Start_Cycle()
        {
            if (CheckHLTServoAlarm()) return;

            if (_plc.IsHLTServoNotHome())
            {
                PublishError("서보 원점 미복귀", "서보 원점 복귀 후 재시작하세요");
                return;
            }

            InitTest();
            _cycleCount++;
            PublishProcess("검사 시작");

            SetState(Constants.STEP_ENTER_CAR_CHECK);
        }

        private void Do_Enter_Car_Check()
        {
            if (_enterCarStartTime == DateTime.MinValue)
                _enterCarStartTime = DateTime.Now;

            if (_plc.IsVehicleDetected())
            {
                ClearProcessMsg();
                PublishProcess("차량 진입 확인");
                _enterCarStartTime = DateTime.MinValue;
                //Thread.Sleep(3000);
                SetState(Constants.STEP_CENTERING_RUN);
            }
            else
            {
                double elapsed = (DateTime.Now - _enterCarStartTime).TotalSeconds;

                if (elapsed < 5)
                    PublishStatus("차량 진입 중");
                else
                    PublishError("차량 미감지", "차량 진입을 확인하세요");
            }
        }

        private void Do_Centering_Run()
        {
            PublishStatus("센터링 진행 중");
            _centeringRetried = false;

            _plc.StartCentering();
            SetState(Constants.STEP_CENTERING_CHECK);
        }

        private void Do_Centering_Check()
        {
            Thread.Sleep(3000);

            if (IsCenteringTimeout("센터링", RetryCenteringRun)) return;

            if (_plc.IsCenteringComplete())
            {
                _plc.FinishCentering();
                ClearProcessMsg();
                PublishProcess("센터링 완료");
                SetState(_ADAS_Test ? Constants.STEP_OBD_CONNECT : Constants.STEP_HLT_MOVE);
            }
        }

        private void RetryCenteringRun()
        {
            _plc.RetryCentering();
        }

        private void Do_OBD_Connect()
        {
            PublishProcess("OBD 케이블을 연결하세요");
            Broker.NoticeShow("OBD 연결", "OBD 케이블을 차량에 연결한 후 확인 버튼을 누르세요", "", true);
            SetState(Constants.STEP_OBD_CONNECT_CHECK);
        }

        private void Do_OBD_Connect_Check()
        {
            // OBD는 PLC IO가 없음 — 작업자가 NextStep 버튼으로 확인
            SetState(Constants.STEP_HLT_MOVE);
        }

        private static readonly Dictionary<string, HLTTestStep> SeqCodeToStep = new Dictionary<string, HLTTestStep>
        {
            { "HR", HLTTestStep.HighRight }, { "HL", HLTTestStep.HighLeft },
            { "LR", HLTTestStep.LowRight },  { "LL", HLTTestStep.LowLeft }
        };

        private void BuildSequence()
        {
            _hltSequence = new List<HLTTestStep>();

            string seq = _hlt.CurrentModel.Meta.TestSequence;
            if (!string.IsNullOrWhiteSpace(seq))
            {
                foreach (string code in seq.Split(','))
                {
                    string trimmed = code.Trim();
                    if (SeqCodeToStep.TryGetValue(trimmed, out HLTTestStep step))
                        _hltSequence.Add(step);
                }
            }

            // DB에 시퀀스가 없으면 기본값 사용
            if (_hltSequence.Count == 0)
            {
                _hltSequence.Add(HLTTestStep.HighRight);
                _hltSequence.Add(HLTTestStep.HighLeft);
                _hltSequence.Add(HLTTestStep.LowRight);
                _hltSequence.Add(HLTTestStep.LowLeft);
            }

            WriteLog("검사 시퀀스: " + string.Join("→", _hltSequence));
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
            if (CheckHLTServoAlarm()) return;

            var step = GetCurrentStep();

            _plc.SetHLTServoSpeed(150, 400, 400);
            ApplyCurrentTestStep();

            AlignActive = true;

            _plc.FlushHLT();

            Thread.Sleep(500);

            PublishProcess(string.Format("헤드라이트 이동 중 [{0}] ({1}/{2})", GetStepDisplayName(step), _currentIndex + 1, _hltSequence.Count));

            Broker.testBroker.Publish(Topics.Test.Progress, new int[] { _currentIndex + 1, _hltSequence.Count });

            SetState(Constants.STEP_HLT_MOVE_CHECK);
        }

        private string GetStepDisplayName(HLTTestStep step)
        {
            string cntStep;

            switch (step)
            {
                case HLTTestStep.HighLeft:
                    cntStep = "상향 좌";
                    break;
                case HLTTestStep.LowLeft:
                    cntStep = "하향 좌";
                    break;
                case HLTTestStep.HighRight:
                    cntStep = "상향 우";
                    break;
                case HLTTestStep.LowRight:
                    cntStep = "하향 우";
                    break; 
                default: cntStep = step.ToString();
                    break;
            }

            Broker.testBroker.Publish(Topics.Test.DirMsg,cntStep);
            return cntStep;
        }

        /// <summary>
        /// PLC 이동 완료 확인
        /// </summary>
        private void Do_HLT_Move_Check()
        {
            if (CheckHLTServoAlarm()) return;
            if (IsCheckTimeout(SERVO_MOVE_TIMEOUT_SEC, "서보 이동")) return;

            int std = 3;
            var (movwX, movwY, movwZ) = _plc.GetHLTServoPosition();
            var (distX, distY, distZ) = GetTestPosition();

            short difX = (short)Math.Abs(distX - movwX);
            short difY = (short)Math.Abs(distY - movwY);
            short difZ = (short)Math.Abs(distZ - movwZ);

            if (difX <= std && difY < std && difZ < std)
            {
                ClearProcessMsg();
                PublishProcess("검사 위치 이동 완료");
                SetState(Constants.STEP_HLT_MOVE_ALIGN);
            }
        }

        /// <summary>
        /// 정대 카메라 시작 → 정대 분석 시작
        /// </summary>
        private void Do_HLT_Move_Align()
        {
            var model = _hlt.CurrentModel;

            // 정대 모드 3(안함): 정대 건너뛰고 바로 측정
            if (model.Algorithm.AlignMode == 3)
            {
                ClearProcessMsg();
                PublishProcess("정대 안함 → 측정 준비");
                SetState(Constants.STEP_HLT_MEASURE);
                return;
            }

            _plc.SetAutoHLTStart(false);
            if (_appConfig.LASER_ENABLED)
                _plc.SetLaser(true);
            AlignActive = true;
            _forceAlignPass = false;
            _ptAlignLastUpdate = DateTime.MinValue;

            var step = GetCurrentStep();
            PublishProcess(string.Format("정대 대기 [{0}] ({1}/{2})",
                GetStepDisplayName(step), _currentIndex + 1, _hltSequence.Count));

            _hlt.SetAlignmentExposureForStep(IsHighBeamStep(step));

            if (_hlt.IsAlignmentRunning)
                SetState(Constants.STEP_HLT_MOVE_ALIGN_MOVE);
        }

        private void Do_HLT_Move_Align_Move()
        {
            if (CheckHLTServoAlarm()) return;

            const int MAX_STEP = 20;
            const double dRatio = 0.4;

            var (curX, _, curZ) = _plc.GetHLTServoPosition();

            int stepX = (int)Math.Round(_ptAlign.X * dRatio);
            int stepZ = (int)Math.Round(_ptAlign.Y * dRatio);

            stepX = Math.Max(-MAX_STEP, Math.Min(MAX_STEP, stepX));
            stepZ = Math.Max(-MAX_STEP, Math.Min(MAX_STEP, stepZ));

            _nMoveX = (short)(curX + stepX);
            _nMoveZ = (short)(curZ - stepZ);

            _plc.SetHLTServoSpeed(50, 120, 400);
            _plc.SetHLTServoPosition(AxleType.HLT_LR, _nMoveX);
            _plc.SetHLTServoPosition(AxleType.HLT_UD, _nMoveZ);
            _plc.FlushHLT();

            WriteLog(string.Format("[AlignMove] ptAlign=({0},{1}), step=({2},{3}), target=({4},{5})",
                _ptAlign.X, _ptAlign.Y, stepX, stepZ, _nMoveX, _nMoveZ));

            SetState(Constants.STEP_HLT_MOVE_ALIGN_MOVE_CHECK);
        }

        private void Do_HLT_Move_Align_Move_Check()
        {
            if (CheckHLTServoAlarm()) return;
            if (IsCheckTimeout(SERVO_MOVE_TIMEOUT_SEC, "정대 미세조정")) return;

            var (curX2, _, curZ2) = _plc.GetHLTServoPosition();

            short difX = (short)Math.Abs(curX2 - _nMoveX);
            short difZ = (short)Math.Abs(curZ2 - _nMoveZ);

            if (difX <= 3 && difZ <= 3)
            {
                _plc.SetAutoHLTStart(false);
                SetState(Constants.STEP_HLT_MOVE_ALIGN_CHECK);
            }
        }

        /// <summary>
        /// 정대 합격 확인 루프
        /// 합격 범위 안에 들어올 때까지 PLC 미세조정 반복
        /// </summary>
        private void Do_HLT_Move_Align_Check()
        {
            var step = GetCurrentStep();

            bool noFrameReceived = (_ptAlignLastUpdate == DateTime.MinValue);

            // 작업자 수동 강제통과
            if (_forceAlignPass)
            {
                _forceAlignPass = false;
                WriteLog("작업자 강제 정대 통과");
                ClearProcessMsg();
                PublishProcess("작업자 강제 통과 → 측정 준비");
                Thread.Sleep(1000);
                SetState(Constants.STEP_HLT_MEASURE);
                return;
            }

            // 프레임 미수신 시 판정 불가
            if (noFrameReceived) return;

            if (IsAlignmentInRange())
            {
                ClearProcessMsg();
                PublishProcess("정대 합격 → 측정 준비");
                SetState(Constants.STEP_HLT_MEASURE);
            }
            else
            {
                SetState(Constants.STEP_HLT_MOVE_ALIGN);
            }

            if (IsStopRequested()) return;
        }

        private bool IsAlignmentInRange()
        {
            int range = _appConfig.ALIGN_RANGE;
            int mode = _hlt.CurrentModel.Algorithm.AlignMode;

            bool xOk = Math.Abs(_ptAlign.X) <= range;
            bool yOk = Math.Abs(_ptAlign.Y) <= range;

            switch (mode)
            {
                case 1: return xOk;         // 좌우만
                case 2: return yOk;         // 상하만
                default: return xOk && yOk; // 0=둘다
            }
        }

        /// <summary>
        /// 에이밍 전 데이터 저장
        /// </summary>
        private void Do_HLT_Measure()
        {
            _forceJudge = false;
            AlignActive = false;
            MeasureActive = true;
            _plc.SetLaser(false);
            _plc.SetHLTServoSpeed(150, 400, 400);

            var step = GetCurrentStep();
            bool isHigh = IsHighBeamStep(step);
            _hlt.Analyzer?.ResetLock();
            bool expOk = _hlt.SetMeasurementExposureForStep(isHigh);
            WriteLog(string.Format("[SetExposure] ok={0}", expOk));

            PublishProcess(string.Format("측정 중 [{0}] ({1}/{2}) — 에이밍 전 데이터 대기",
                GetStepDisplayName(step), _currentIndex + 1, _hltSequence.Count));

            // 측정 카메라 안정화 대기 후 에이밍 전 데이터 캡처
            DateTime startTime = DateTime.Now;
            const double STABILIZE_SECONDS = 3;
            while ((DateTime.Now - startTime).TotalSeconds < STABILIZE_SECONDS)
            {
                if (IsStopRequested()) return;
                Thread.Sleep(50);
            }

            if (!StoreBeforeAimingData())
            {
                PublishError("에이밍 전 데이터 저장 실패", "측정 카메라 상태를 확인하세요");
                return;
            }

            if (IsStopRequested()) return;
            SetState(Constants.STEP_HLT_MEASURE_CHECK);
        }

        /// <summary>
        /// CD/UD/LR 개별 판정 (STD LIMIT 기준)
        /// </summary>
        private JudgmentSpec GetCurrentSpec()
        {
            var step = GetCurrentStep();
            bool isHigh = (step == HLTTestStep.HighLeft || step == HLTTestStep.HighRight);
            bool isLeft = (step == HLTTestStep.HighLeft || step == HLTTestStep.LowLeft);
            return _hlt.CurrentModel.GetJudgment(isHigh, isLeft);
        }

        private (bool cd, bool ud, bool lr) JudgeValues(int candela, double cmX, double cmY)
        {
            return _measurementJudge.Judge(candela, cmX, cmY, GetCurrentSpec());
        }

        private bool IsMeasurementPass()
        {
            return _measurementJudge.IsAllPass(_lastCandela, _lastCmX, _lastCmY, GetCurrentSpec());
        }

        private void SnapshotMeasurement()
        {
            _snapCmX = _lastCmX;
            _snapCmY = _lastCmY;
            _snapCandela = _lastCandela;
        }


        /// <summary>
        /// 측정 합격 확인: 합격 범위 n초 유지 or 작업자 강제 판정
        /// </summary>
        private void Do_HLT_Measure_Check()
        {
            var mStep = GetCurrentStep();
            string stepLabel = string.Format("[{0}] ({1}/{2})",
                GetStepDisplayName(mStep), _currentIndex + 1, _hltSequence.Count);
            PublishProcess(string.Format("측정 중 {0} — 합격 대기", stepLabel));

            bool passHolding = false;
            DateTime passStartTime = DateTime.Now;
            int lastDisplayedSec = -1;
            int okTime = _appConfig.OK_TIME;

            while (true)
            {
                if (IsStopRequested()) { _forceJudge = false; return; }

                if (_forceJudge)
                {
                    WriteLog("작업자 강제 판정");
                    SnapshotMeasurement();
                    break;
                }

                if (IsMeasurementPass())
                {
                    if (!passHolding)
                    {
                        passHolding = true;
                        passStartTime = DateTime.Now;
                        lastDisplayedSec = -1;
                        WriteLog("합격 범위 진입 → 카운트 시작");
                    }

                    int elapsed = (int)(DateTime.Now - passStartTime).TotalSeconds;
                    int remaining = okTime - elapsed;

                    if (remaining != lastDisplayedSec)
                    {
                        lastDisplayedSec = remaining;
                        if (remaining > 0)
                            PublishStatus(string.Format("합격 유지 중 {0}... {1}초", stepLabel, remaining));
                    }

                    if (elapsed >= okTime)
                    {
                        WriteLog("합격 범위 유지 완료 → 자동 합격");
                        SnapshotMeasurement();
                        break;
                    }
                }
                else
                {
                    if (passHolding)
                    {
                        WriteLog("합격 범위 이탈 → 카운트 리셋");
                        PublishStatus(string.Format("측정 중 {0} — 합격 대기", stepLabel));
                    }
                    passHolding = false;
                    lastDisplayedSec = -1;
                }

                Thread.Sleep(50);
            }

            if (IsStopRequested()) return;

            ClearProcessMsg();
            PublishProcess("측정 완료");
            Thread.Sleep(3000);

            if (!StoreCurrentStepResult())
            {
                PublishError("에이밍 후 데이터 저장 실패", "측정 데이터를 확인하세요");
                return;
            }

            if (IsStopRequested()) return;

            if (_backToAlign)
            {
                _backToAlign = false;
                PublishProcess("정대로 복귀");
                Thread.Sleep(3000);
                SetState(Constants.STEP_HLT_MOVE_ALIGN);
                return;
            }

            MeasureActive = false;
            SetState(Constants.STEP_HLT_CHECK_NEXT_TEST);
        }

        private bool IsHighBeamStep(HLTTestStep step)
        {
            return step == HLTTestStep.HighLeft || step == HLTTestStep.HighRight;
        }

        /// <summary>
        /// 다음 검사 항목 확인 (4개 모두 완료 시 FINISH)
        /// </summary>
        private void Do_HLT_Check_Next_Test()
        {
            var prevStep = _hltSequence[_currentIndex];
            _currentIndex++;
            _plc.SetAutoHLTStart(false);

            if (_currentIndex >= _hltSequence.Count)
            {
                PublishProcess("모든 검사 항목 완료");
                SetState(Constants.STEP_HLT_HOME_MOVE);
                return;
            }

            var nextStep = _hltSequence[_currentIndex];
            _hlt.Analyzer?.ResetLock();

            if (IsHighBeamStep(prevStep) != IsHighBeamStep(nextStep))
            {
                string beamName = IsHighBeamStep(nextStep) ? "상향등" : "하향등";
                PublishProcess(beamName + "으로 전환하세요");

                DialogResult dr;
                do
                {
                    using (var dlg = new Frm_BeamSwitch(beamName))
                        dr = dlg.ShowDialog();
                } while (dr != DialogResult.OK);
            }

            PublishProcess(string.Format("다음 검사 준비 [{0}] ({1}/{2})",
                GetStepDisplayName(nextStep), _currentIndex + 1, _hltSequence.Count));
            SetState(Constants.STEP_HLT_MOVE);
        }


        /// <summary>
        /// PLC 홈 위치 이동 명령
        /// </summary>
        private void Do_HLT_Home_Move()
        {
            if (CheckHLTServoAlarm()) return;

            AlignActive = true;
            PublishProcess("헤드라이트 홈 위치 복귀 중");

            _plc.SetAutoHLTStart(false);
            _plc.MoveHLTToHome();

            _plc.ReturnCentering();
            _plc.FlushHLT();

            SetState(Constants.STEP_HLT_HOME_MOVE_CHECK);
        }

        private void Do_HLT_Home_Move_Check()
        {
            if (CheckHLTServoAlarm()) return;
            if (IsCheckTimeout(SERVO_MOVE_TIMEOUT_SEC, "홈 복귀")) return;

            if (_plc.IsHLTHomeWithCentering())
            {
                _plc.StopCenteringReturn();
                _plc.SetAutoHLTStart(false);
                ClearProcessMsg();
                PublishProcess("헤드라이트 홈 복귀 완료");
                SetState(Constants.STEP_HLT_FINISH);
            }
        }

        /// <summary>
        /// HLT 검사 완료 → 최종 데이터 정리
        /// </summary>
        private void Do_HLT_Finish()
        {
            PublishProcess("HLT 검사 완료 처리 중");

            if (_ADAS_Test)
                SetState(Constants.STEP_ADAS_START_CYCLE);
            else
                SetState(Constants.STEP_SAVE_DATA);
        }

        private void Do_ADAS_Start_Cycle()
        {
            if (CheckADASServoAlarm()) return;

            if (_plc.IsADASServoNotHome())
            {
                _plc.SetADASServoSpeed((short)_appConfig.ADAS_LR_SPEED,
                    (short)_appConfig.ADAS_UD_SPEED, (short)_appConfig.ADAS_FR_SPEED);
                _plc.ReturnADASToZero();
                _plc.FlushADAS();
                PublishStatus("ADAS 원점 이동 중...");
                return;
            }

            Thread.Sleep(3000);

            _plc.SetADASServoSpeed((short)_appConfig.ADAS_LR_SPEED,
                (short)_appConfig.ADAS_UD_SPEED, (short)_appConfig.ADAS_FR_SPEED);

            var (distX, distY, distZ) = _hlt.GetADASTestPosition(_appConfig.ADAS_STD_HEIGHT);
            _plc.MoveADASServo(distX, distZ, distY);
            _plc.FlushADAS();

            Thread.Sleep(500);

            ClearProcessMsg();
            PublishProcess("ADAS 위치 설정 완료");

            SetState(Constants.STEP_ADAS_MOVE_CHECK);
        }

        private void Do_ADAS_Move_Check()
        {
            if (CheckADASServoAlarm()) return;
            if (IsCheckTimeout(SERVO_MOVE_TIMEOUT_SEC, "ADAS 이동")) return;

            if (_plc.IsADASInPosition())
            {
                _plc.SetAutoADASStart(false);
                ClearProcessMsg();
                PublishProcess("ADAS 이동 완료");

                _cameraEOLPass = false;
                _radarEOLPass = false;

                SetState(Constants.STEP_ADAS_THREAD_RUN);
            }
            else
            {
                PublishStatus("ADAS 이동 중...");
            }
        }

        private void Do_ADAS_Thread_Run()
        {
            SetState(Constants.STEP_ADAS_HOME_MOVE);
        }

        private void Do_ADAS_Wait_End_EOL()
        {
            try
            {
                PublishProcess("ADAS 검사 완료 처리 중");

                WriteLog(string.Format("ADAS 결과: Camera={0}, Radar={1}",
                    _cameraEOLPass ? "PASS" : "FAIL",
                    _radarEOLPass ? "PASS" : "FAIL"));

                if (_cameraEOLPass && _radarEOLPass)
                {
                    PublishProcess("ADAS 검사 모두 합격");
                    SetState(Constants.STEP_ADAS_HOME_MOVE);
                }
                else if (!_cameraEOLPass && !_radarEOLPass)
                    PublishProcess("ADAS 검사 모두 불합격");
                else if (!_cameraEOLPass)
                    PublishProcess("ADAS 카메라 검사 불합격");
                else if (!_radarEOLPass)
                    PublishProcess("ADAS 레이더 검사 불합격");
            }
            catch
            {
                PublishError("ADAS 결과 처리 오류", "ADAS 장비 상태를 확인하세요");
                if (_udsClient != null) { _udsClient.Dispose(); _udsClient = null; }
            }
        }

        private void Do_ADAS_Home_Move()
        {
            if (CheckADASServoAlarm()) return;

            PublishProcess("ADAS 홈 복귀 중");
            _plc.MoveADASToHome();
            _plc.FlushADAS();

            SetState(Constants.STEP_ADAS_HOME_MOVE_CHECK);
        }

        private void Do_ADAS_Home_Move_Check()
        {
            if (CheckADASServoAlarm()) return;
            if (IsCheckTimeout(SERVO_MOVE_TIMEOUT_SEC, "ADAS 홈 복귀")) return;

            if (_plc.IsADASServoHome())
            {
                _plc.SetAutoADASStart(false);
                ClearProcessMsg();
                PublishProcess("ADAS 홈 복귀 완료");
                Thread.Sleep(3000);
                SetState(Constants.STEP_SAVE_DATA);
            }
        }

        private void Do_Save_Data()
        {
            PublishProcess("검사 데이터 저장 중");
            string finishTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            SaveHltData(finishTime);
            SaveAdasData(finishTime);

            PublishProcess("데이터 저장 완료");
            PublishResult();
            SetState(Constants.STEP_END_CYCLE);
        }

        private void SaveHltData(string finishTime)
        {
            if (!_highMeasured && !_lowMeasured)
            {
                WriteLog("DB 저장 스킵: HLT 측정 데이터 없음");
                return;
            }
            _result.StartDateTime = _cycleStartTime;
            _result.FinishDateTime = finishTime;
            _result.CalcTotalPan();
            var (_, sendOk) = _resultService.SaveAndSendHlt(_result, _highMeasured, _lowMeasured);
            WriteLog("[완료] DB 저장 - TOTAL: " + _result.TotalPan);
            if (!sendOk) PublishError("서버 전송 실패", "DB 저장은 완료되었습니다");
        }

        private void SaveAdasData(string finishTime)
        {
            if (!_ADAS_Test) return;
            var adasResult = new AdasResult
            {
                Vin = _currentVIN, Model = _currentModel,
                StartDateTime = _cycleStartTime, FinishDateTime = finishTime
            };
            adasResult.ParseCameraCalibResult(_cameraCalibResult);
            adasResult.ParseRadarAlignData(_radarAlignData, _radarEOLPass);
            _resultService.SaveAdasResult(adasResult);
            WriteLog(string.Format("ADAS DB 저장 - Camera: FoeX={0} FoeY={1}, Radar: {2}",
                adasResult.CamFoeX, adasResult.CamFoeY, adasResult.RadEolResult));
        }

        private void PublishResult()
        {
            AlignActive = false;
            Broker.HLTBroker.Publish(Topics.HLT.Result,new HltResultMessage
            {
                Show = true,
                Result = _result
            });
            _resultShowTime = DateTime.Now;
        }

        /// <summary>
        /// 사이클 종료 → HLT만이면 센터링 복귀, ADAS면 OBD 해제 먼저
        /// </summary>
        private void Do_End_Cycle()
        {
            PublishProcess("검사 사이클 종료");
            Broker.HLTBroker.Publish(Topics.HLT.CandelaValue,-1);
            if (!_ADAS_Test)
                SetState(Constants.STEP_EXIT_CAR_CHECK);
            else
                SetState(Constants.STEP_OBD_DISCONNECT);
        }

        private void Do_OBD_Disconnect()
        {
            PublishProcess("OBD 해제 중");
            // TODO: OBD 해제 신호 전송
            SetState(Constants.STEP_OBD_DISCONNECT_CHECK);
        }

        private void Do_OBD_Disconnect_Check()
        {
            // TODO: OBD IO 접점 확인
            SetState(Constants.STEP_CENTERING_BACK);
        }

        private void Do_Centering_Back()
        {
            PublishProcess("센터링 원위치 이동 중");
            _centeringRetried = false;

            _plc.ReturnCentering();
            SetState(Constants.STEP_CENTERING_BACK_CHECK);
        }

        private void Do_Centering_Back_Check()
        {
            Thread.Sleep(3000);
            if (IsCenteringTimeout("센터링 복귀", RetryCenteringBack)) return;

            if (_plc.IsCenteringBackComplete())
            {
                _plc.StopCenteringReturn();
                ClearProcessMsg();
                PublishProcess("센터링 원위치 완료");
                SetState(Constants.STEP_EXIT_CAR_CHECK);
            }
        }

        private void RetryCenteringBack()
        {
            _plc.RetryCenteringBack();
        }

        private void Do_Exit_Car_Check()
        {
            if (_exitCarStartTime == DateTime.MinValue)
                _exitCarStartTime = DateTime.Now;

            // 결과 화면 5초간 유지
            if (_resultShowTime != DateTime.MinValue)
            {
                if ((DateTime.Now - _resultShowTime).TotalSeconds < 5)
                    return;
                Broker.HLTBroker.Publish(Topics.HLT.Result,new HltResultMessage { Show = false });
                _resultShowTime = DateTime.MinValue;
            }

            // 센터링/이퀄라이저 미원복 상태에서 차량 퇴장 방지
            if (!_plcSafety.IsCenteringAndEqualizerHome())
            {
                PublishError("센터링/이퀄라이저 미원복", "센터링 바, 이퀄라이저가 원위치되지 않았습니다. 차량을 이동하지 마세요.");
                return;
            }

            // HLT/ADAS 원점 확인
            if (!IsHLTServoHome() || !IsADASServoHome())
            {
                PublishStatus("홈 포지션 확인");
                return;
            }

            PublishProcess("차량 출차");
            _exitCarStartTime = DateTime.MinValue;
            Thread.Sleep(20000);
            ClearProcessMsg();
            SetState(Constants.STEP_WAIT);
        }

        private (short x, short y, short z) GetTestPosition()
        {
            return _hlt.GetTestPosition(
                GetCurrentStep(), _appConfig.HLT_CENTER, _appConfig.HLT_STD_HEIGHT);
        }
    }
}
