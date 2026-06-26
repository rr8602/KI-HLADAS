using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using HslCommunication.Profinet.Omron.Helper;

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
        private Thread testThread;
        GlobalClass _GV;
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

        // HLT 연동
        private volatile bool _forceJudge = false;
        private volatile bool _backToAlign = false;

        // 검사 결과 누적
        private DB_RESULT _resultHigh;
        private DB_RESULT _resultLow;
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
        Point _ptAlign = new Point();

        // 타이머
        private DateTime _enterCarStartTime = DateTime.MinValue;
        private DateTime _exitCarStartTime = DateTime.MinValue;
        private DateTime _ptAlignLastUpdate = DateTime.MinValue;
        private DateTime _alignStepStartTime;

        public TestThread(GlobalClass gc)
        {
            _GV = gc;
            _GV.HLTController = gc.HLTController;

            InitStepHandlers();

            if (_GV.HLTController != null)
            {
                _GV.HLTController.AlignAnalysisCompleted += OnAlignmentResult;
                Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);
            }
        }

        private void OnHLTPositionMessage(object data)
        {
            HLT_MSG msg = (HLT_MSG)data;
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
            System.Diagnostics.Debug.WriteLine($"[MEASURE] X={dCMX:F2} Y={dCMY:F2} CD={cd}");
        }

        /// <summary>
        /// 외부에서 강제 판정 버튼 클릭 시 호출 (측정 NEXT)
        /// </summary>
        public void ForceJudge()
        {
            _forceJudge = true;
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

                    // 비상정지 체크 (검사 진행 중일 때만)
                    if (_GV.PLCRead != null && _GV.PLCRead.IsEmergencyStop())
                    {
                        EmergencyStop();
                        continue;
                    }

                    if (_GV.PLCRead == null) break;
                    if (_stepHandlers.TryGetValue(_nState, out Action handler))
                        handler();
                }
            }
            catch (OperationCanceledException) { }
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
                _cts = new CancellationTokenSource();
                testThread = new Thread(TestLoop);
                testThread.IsBackground = true;

                SetState(Constants.STEP_WAIT);
                _GV.PLCRead.SetWatchDoc(true);

                testThread.Start(this);

                return 1;
            }
            catch (Exception ex)
            {
                _GV.WriteLog("StartThread Exception: " + ex.Message);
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
                _GV.PLCRead.SetWatchDoc(false);

                Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTPositionMessage);

                // PLC 출력 전부 해제
            }
            catch (Exception ex)
            {
                _GV.WriteLog("StopThread Exception: " + ex.Message);
            }
            finally
            {
                if (_cts != null) { _cts.Dispose(); _cts = null; }
            }
        }

        public void StopCycle()
        {
            try
            {
                _nState = Constants.STEP_WAIT;
                _forceJudge = true;
                _GV._bMeasureStart = false;
                _GV._bAlignStart = false;

                _GV.WriteLog("StopCycle: 검사 중지");
                Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_WAIT");
                Broker.HLTBroker.Publish(Topics.HLT.CandelaValue, -1);
                _currentIndex = 0;
            }
            catch (Exception ex)
            {
                _GV.WriteLog("StopCycle Error: " + ex.Message);
            }
        }

        public void EmergencyStop()
        {
            try
            {
                _nState = Constants.STEP_WAIT;
                _forceJudge = true;
                _GV._bAlignStart = false;

                _GV.WriteLog("[비상정지] Emergency Stop 감지 — 모든 동작 중단");
                _GV.PLCRead.SetAutoHLTStart(false);
                Broker.HLTBroker.Publish(Topics.HLT.CandelaValue, -1);
                _currentIndex = 0;

                PublishError("비상정지", "비상정지 버튼이 감지되었습니다. 해제 후 재시작하세요.");
                Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_EMERGENCY_STOP");
            }
            catch (Exception ex)
            {
                _GV.WriteLog("[비상정지] EmergencyStop Error: " + ex.Message);
            }
        }

        private bool IsStopRequested()
        {
            return _nState == Constants.STEP_WAIT;
        }

        public bool CheckCycleStart()
        {
            if (_GV.PLCRead.IsEmergencyStopLP())
            { PublishError("비상정지 상태", "비상정지를 해제하세요");
                MessageBox.Show("비상정지 상태입니다.\n비상정지를 해제한 후 다시 시작하세요.", "검사 시작 불가", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            if (!_GV.PLCRead.IsAutoModeLP())
            { PublishError("자동모드 아님", "자동모드로 전환하세요");
                MessageBox.Show("자동모드가 아닙니다.\n조작반에서 자동모드로 전환하세요.", "검사 시작 불가", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            if (!_GV.PLCRead.IsOperateReadyLP())
            { PublishError("운전준비 안됨", "운전준비 버튼을 누르세요");
                MessageBox.Show("운전준비가 안 되어있습니다.\n조작반에서 운전준비 버튼을 누르세요.", "검사 시작 불가", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            if (_GV.PLCRead.IsLowAirPressureLP())
            { PublishError("공기압 부족", "공기압을 확인하세요");
                MessageBox.Show("공기압이 부족합니다.\n공기압을 확인하세요.", "검사 시작 불가", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            if (_GV.PLCRead.IsObstacleAlarmIn())
            { PublishError("진입 장애물 감지", "장애물을 제거하세요");
                MessageBox.Show("진입 장애물이 감지되었습니다.\n장애물을 제거하세요.", "검사 시작 불가", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            return true;
        }

        public bool CycleStart(string pModel, bool pHLT, bool pADAS, string vin = "")
        {
            _GV.WriteLog("=====================================");
            _GV.WriteLog("START PROGRAM");

            if (!CheckCycleStart())
            {
                return false;
            }

            _GV.PLCRead.SetZero();
            _GV.PLCRead.SetAutoHLTStart(false);
            Broker.HLTBroker.Publish(Topics.HLT.CandelaValue, 0);
            _GV.PLCRead.SetAutoADAStart(false);

            _HLT_Test = pHLT;
            _ADAS_Test = pADAS;
            _currentVIN = vin;
            //_currentModel = pModel;
            _currentModel = "KINT";
            _highMeasured = false;
            _lowMeasured = false;
            var loadedModel = _GV.DBController.GetModel(_currentModel);
            if (loadedModel.ADM_CUTOFF_TYPE == 0)
                loadedModel.ADM_CUTOFF_TYPE = 1; // Edge (DB 미설정 시 기본값 - 테스트 끝나면 삭제)
            _GV.HLTController.CurrentModel = loadedModel;
            Broker.testBroker.Publish(Topics.Test.ModelMsg, _currentModel);

            // 설정에 따라 시퀀스 재빌드 (설정 변경 즉시 반영)
            BuildSequence();

            _GV.PLCRead.SetSpeed(AxleType.HLT_LR, 150);
            _GV.PLCRead.SetSpeed(AxleType.HLT_UD, 400);
            _GV.PLCRead.SetSpeed(AxleType.HLT_FR, 400);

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

                if (_nState == Constants.STEP_WAIT)
                {
                    Broker.HLTBroker.Publish(Topics.HLT.CandelaValue, -1);
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_WAIT");
                    Broker.testBroker.Publish(Topics.Test.ModelMsg, "-");
                    Broker.testBroker.Publish(Topics.Test.ProcessMsg, "대기");
                    Broker.testBroker.Publish(Topics.Test.DirMsg, "-");
                    _currentIndex = 0;
                    Thread.Sleep(1);
                }
                else if (_nState == Constants.STEP_START_CYCLE)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_START_CYCLE");
                    Broker.HLTBroker.Publish(Topics.HLT.Result, new HLT_RESULT_MSG { Show = false });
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
                else if ( _nState == Constants.STEP_HLT_MOVE_ALIGN_MOVE)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_MOVE_ALIGN_MOVE");
                }
                else if ( _nState == Constants.STEP_HLT_MOVE_ALIGN_MOVE_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_HLT_MOVE_ALIGN_MOVE_CHECK");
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
                else if (_nState == Constants.STEP_SAVE_DATA)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_SAVE_DATA");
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
                else if (_nState == Constants.STEP_ADAS_MOVE_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_ADAS_MOVE_CHECK");
                }
                else if (_nState == Constants.STEP_ADAS_THREAD_RUN)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_ADAS_THREAD_RUN");
                }
                else if (_nState == Constants.STEP_ADAS_WAIT_END_EOL)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_ADAS_WAIT_END_EOL");
                }
                else if (_nState == Constants.STEP_ADAS_HOME_MOVE)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_ADAS_HOME_MOVE");
                }
                else if (_nState == Constants.STEP_ADAS_HOME_MOVE_CHECK)
                {
                    Broker.testBroker.Publish(Topics.Test.BenchMsg, "STEP_ADAS_HOME_MOVE_CHECK");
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
            
            if (result == null || !result.IsValid) return;

            result.GetSize(out int _rawWidth, out int _rawHeight);

            int wx = (int)(result.BoundaryCenter.X - _rawWidth / 2f);
            int wy = (int)(result.BoundaryCenter.Y - _rawHeight / 2f);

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
            if (_GV.HLTController == null) return;

            var (distX, distY, distZ) = IsCheckDistance();

            _GV.PLCRead.SetPosition(AxleType.HLT_LR, distX);
            _GV.PLCRead.SetPosition(AxleType.HLT_FR, distY);
            _GV.PLCRead.SetPosition(AxleType.HLT_UD, distZ);

            _GV.WriteLog(string.Format("(Beam={0}, Side={1}) LR={2}, FR={3}, UD={4}",
                _GV.HLTController.CurrentBeamType, _GV.HLTController.CurrentSide, distX, distY, distZ));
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

                bool cdPass, udPass, lrPass;
                JudgeMeasurement(out cdPass, out udPass, out lrPass);

                string cd = _lastCandela.ToString();
                string ud = string.Format("{0:F2}", _lastCmY);
                string lr = string.Format("{0:F2}", _lastCmX);
                string cdPan = cdPass ? "OK" : "NG";
                string udPan = udPass ? "OK" : "NG";
                string lrPan = lrPass ? "OK" : "NG";

                switch (step)
                {
                    case HLTTestStep.HighLeft:
                        _resultHigh.L_CD = cd;
                        _resultHigh.L_UD = ud;
                        _resultHigh.L_LR = lr;
                        _resultHigh.L_CD_PAN = cdPan;
                        _resultHigh.L_UD_PAN = udPan;
                        _resultHigh.L_LR_PAN = lrPan;
                        _highMeasured = true;
                        break;
                    case HLTTestStep.HighRight:
                        _resultHigh.R_CD = cd;
                        _resultHigh.R_UD = ud;
                        _resultHigh.R_LR = lr;
                        _resultHigh.R_CD_PAN = cdPan;
                        _resultHigh.R_UD_PAN = udPan;
                        _resultHigh.R_LR_PAN = lrPan;
                        _highMeasured = true;
                        break;
                    case HLTTestStep.LowLeft:
                        _resultLow.L_CD = cd;
                        _resultLow.L_UD = ud;
                        _resultLow.L_LR = lr;
                        _resultLow.L_CD_PAN = cdPan;
                        _resultLow.L_UD_PAN = udPan;
                        _resultLow.L_LR_PAN = lrPan;
                        _lowMeasured = true;
                        break;
                    case HLTTestStep.LowRight:
                        _resultLow.R_CD = cd;
                        _resultLow.R_UD = ud;
                        _resultLow.R_LR = lr;
                        _resultLow.R_CD_PAN = cdPan;
                        _resultLow.R_UD_PAN = udPan;
                        _resultLow.R_LR_PAN = lrPan;
                        _lowMeasured = true;
                        break;
                }

                _resultHigh.VIN = _currentVIN;
                _resultHigh.MODEL = _currentModel;
                _resultHigh.TYPE = "HIGH";
                _resultHigh.TEST_DATE = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                _resultLow.VIN = _currentVIN;
                _resultLow.MODEL = _currentModel;
                _resultLow.TYPE = "LOW";
                _resultLow.TEST_DATE = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                _GV.WriteLog(string.Format("[에이밍 후] {0} → CD={1}({2}), UD={3}({4}), LR={5}({6})",
                    step, cd, cdPan, ud, udPan, lr, lrPan));
                return true;
            }
            catch (Exception ex)
            {
                _GV.WriteLog("[에이밍 후] 저장 실패: " + ex.Message);
                return false;
            }
        }

        private void PublishProcess(string msg)
        {
            if (msg == _lastPublishMsg) return;
            _lastPublishMsg = msg;
            _GV.WriteLog(msg);
            Broker.testBroker.Publish(Topics.Test.ProcessMsg, msg);
            Broker.NoticeShow("", msg, "", false);
        }

        /// 화면만 업데이트 (로그 기록 안 함). 반복 호출되는 진행 상태 표시용.
        private void PublishStatus(string msg)
        {
            if (msg == _lastPublishMsg) return;
            _lastPublishMsg = msg;
            Broker.testBroker.Publish(Topics.Test.ProcessMsg, msg);
            Broker.NoticeShow("", msg, "", false);
        }

        private void PublishError(string message, string recovery)
        {
            string errorKey = "[ERROR] " + message;
            if (errorKey == _lastPublishMsg) return;
            _lastPublishMsg = errorKey;
            _GV.WriteLog(errorKey + " | " + recovery);
            Broker.testBroker.Publish(Topics.Test.ProcessMsg, "⚠ " + message);
            Broker.NoticeShow("오류 발생", message, recovery, true);
        }

        private void CalcTotalPan(ref DB_RESULT result)
        {
            bool allOK = result.L_CD_PAN == "OK" && result.L_UD_PAN == "OK" && result.L_LR_PAN == "OK"
                      && result.R_CD_PAN == "OK" && result.R_UD_PAN == "OK" && result.R_LR_PAN == "OK";
            result.TOTALPAN = allOK ? "OK" : "NG";
        }

        private bool StoreBeforeAimingData()
        {
            try
            {
                string cd = _lastCandela.ToString();
                string ud = string.Format("{0:F2}", _lastCmY);
                string lr = string.Format("{0:F2}", _lastCmX);

                var step = GetCurrentStep();
                switch (step)
                {
                    case HLTTestStep.HighLeft:
                        _resultHigh.L_CD_BEFORE = cd;
                        _resultHigh.L_UD_BEFORE = ud;
                        _resultHigh.L_LR_BEFORE = lr;
                        break;
                    case HLTTestStep.HighRight:
                        _resultHigh.R_CD_BEFORE = cd;
                        _resultHigh.R_UD_BEFORE = ud;
                        _resultHigh.R_LR_BEFORE = lr;
                        break;
                    case HLTTestStep.LowLeft:
                        _resultLow.L_CD_BEFORE = cd;
                        _resultLow.L_UD_BEFORE = ud;
                        _resultLow.L_LR_BEFORE = lr;
                        break;
                    case HLTTestStep.LowRight:
                        _resultLow.R_CD_BEFORE = cd;
                        _resultLow.R_UD_BEFORE = ud;
                        _resultLow.R_LR_BEFORE = lr;
                        break;
                }
                _GV.WriteLog(string.Format("[에이밍 전] {0} — CD={1}, UD={2}, LR={3}", step, cd, ud, lr));
                return true;
            }
            catch (Exception ex)
            {
                _GV.WriteLog("[에이밍 전] 저장 실패: " + ex.Message);
                return false;
            }
        }

        void InitTest()
        {
            _currentIndex = 0;
            _forceJudge = false;
            _resultHigh = new DB_RESULT();
            _resultLow = new DB_RESULT();
        }

        private void Do_Start_Cycle()
        {
            try
            {
                InitTest();
                PublishProcess("검사 시작");

                SetState(Constants.STEP_ENTER_CAR_CHECK);
                //SetState(Constants.STEP_ADAS_START_CYCLE);
                //SetState(Constants.STEP_HLT_MOVE);
            }
            catch (Exception ex)
            {
                PublishError("검사 시작 오류", "프로그램 상태를 확인하세요");
            }
        }

        private void Do_Enter_Car_Check()
        {
            try
            {
                if (_enterCarStartTime == DateTime.MinValue)
                    _enterCarStartTime = DateTime.Now;

                if (_GV.PLCRead.IsObstacleAlarmIn())
                {
                    PublishError("장애물 감지", "장애물을 제거하세요");
                    return;
                }

                if (_GV.PLCRead.IsDetectVehicle())
                {
                    PublishProcess("차량 진입 확인");
                    _enterCarStartTime = DateTime.MinValue;
                    Thread.Sleep(3000);
                    SetState(Constants.STEP_CENTERING_RUN);
                }
                else
                {
                    double elapsed = (DateTime.Now - _enterCarStartTime).TotalSeconds;

                    if (elapsed < 5)
                        PublishStatus("차량 진입 중...");
                    else
                        PublishError("차량 미감지", "차량 진입을 확인하세요");
                }
            }
            catch (Exception ex)
            {
                PublishError("차량 진입 확인 오류", "차량 감지 센서를 확인하세요");
            }
        }

        private void Do_Centering_Run()
        {
            try
            {
                PublishStatus("센터링 준비 중...");

                _GV.PLCRead.SetEQ_Lock(false);
                _GV.PLCRead.SetEQ_Free(true);

                SetState(Constants.STEP_CENTERING_CHECK);
            }
            catch (Exception ex)
            {
                PublishError("센터링 실행 오류", "PLC 상태를 확인하세요");
            }
        }

        private void Do_Centering_Check()
        {
            try
            {
                _GV.PLCRead.SetCenteringAll_RUN(true);

                // 센터링 실린더 확장 SOL 확인
                bool centeringOK = _GV.PLCRead.IsFrontFCenteringExtendSOL()
                                && _GV.PLCRead.IsFrontRCenteringExtendSOL()
                                && _GV.PLCRead.IsRearCenteringExtendSOL();

                // 이퀄라이저 풀림 SOL 확인
                /*bool eqOK = _GV.PLCRead.IsFrontFLEQCylinderFree()
                         && _GV.PLCRead.IsFrontRLEQCylinderFree()
                         && _GV.PLCRead.IsFrontFREQCylinderFree()
                         && _GV.PLCRead.IsFrontRREQCylinderFree()
                         && _GV.PLCRead.IsRearLEQCylinderFree()
                         && _GV.PLCRead.IsRearREQCylinderFree();*/

                // 센터링 확장 + EQ 풀림 확인 → EQ 잠금 명령
                /*if ((centeringOK && eqOK) && !_GV.PLCRead.IsOutEQLock())
                {
                    _GV.PLCRead.SetEQ_Free(false);
                    //_GV.PLCRead.SetEQ_Lock(true);
                    PublishStatus("EQ 잠금 중...");
                    return;
                }*/

                // EQ 잠금 LP 확인
                bool eqFree = _GV.PLCRead.IsFrontFLEQCylinderFree()
                             && _GV.PLCRead.IsFrontRLEQCylinderFree()
                             && _GV.PLCRead.IsFrontFREQCylinderFree()
                             && _GV.PLCRead.IsFrontRREQCylinderFree()
                             && _GV.PLCRead.IsRearLEQCylinderFree()
                             && _GV.PLCRead.IsRearREQCylinderFree();

                if ((eqFree) && _GV.PLCRead.IsOutEQFree())
                {
                    _GV.PLCRead.SetCenteringAll_RUN(false);

                    PublishProcess("센터링 완료");

                    //SetState(Constants.STEP_CENTERING_BACK);
                    SetState(_ADAS_Test ? Constants.STEP_OBD_CONNECT : Constants.STEP_HLT_MOVE);
                }
            }
            catch (Exception ex)
            {
                PublishError("센터링 확인 오류", "센터링 실린더 상태를 확인하세요");
            }
        }

        private void Do_OBD_Connect()
        {
            try
            {
                PublishProcess("OBD 케이블을 연결하세요");
                Broker.NoticeShow("OBD 연결", "OBD 케이블을 차량에 연결한 후 확인 버튼을 누르세요", "", true);
                SetState(Constants.STEP_OBD_CONNECT_CHECK);
            }
            catch (Exception ex)
            {
                PublishError("OBD 연결 오류", "OBD 케이블을 확인하세요");
            }
        }

        private void Do_OBD_Connect_Check()
        {
            try
            {
                // OBD는 PLC IO가 없음 — 작업자가 NextStep 버튼으로 확인
                //if (_GV.m_bNextStep)
                //{
                //    _GV.m_bNextStep = false;
                //    PublishProcess("OBD 연결 확인 완료");
                //    SetState(Constants.STEP_HLT_MOVE);
                //}

                SetState(Constants.STEP_HLT_MOVE);
            }
            catch (Exception ex)
            {
                PublishError("OBD 연결 확인 오류", "OBD 접점을 확인하세요");
            }
        }

        private void BuildSequence()
        {
            _hltSequence = new List<HLTTestStep>();

            bool leftFirst = _GV.iniSetting.MEASURE_DIRECTION == IniSetting.MeasureDirection.LeftFirst;
            bool highFirst = _GV.iniSetting.MEASURE_ORDER == IniSetting.MeasureOrder.HighFirst;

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
            try
            {
                // ── STEP 1: 서보 zeroPoint 확인 ──
                bool hltNotZero = _GV.PLCRead.Is1XNotZeroPoint()
                              && _GV.PLCRead.Is2ZNotZeroPoint()
                              && _GV.PLCRead.Is3YNotZeroPoint();

                if (hltNotZero)
                {
                    _GV.PLCRead.SetSpeed(AxleType.HLT_LR, 150);
                    _GV.PLCRead.SetSpeed(AxleType.HLT_UD, 150);
                    _GV.PLCRead.SetSpeed(AxleType.HLT_FR, 150);
                    _GV.PLCRead.SetManual1XZero(true);
                    _GV.PLCRead.SetManual2ZZero(true);
                    _GV.PLCRead.SetManual3YZero(true);
                    _GV.PLCRead.FlushAndTrigger(502, 2);
                    PublishStatus("HLT 원점 이동 중...");
                    return;
                }

                Thread.Sleep(3000);

                // ── STEP 2: 원점 완료 → 위치 이동 ──
                var step = GetCurrentStep();


                // 이동 속도 + 위치 세팅
                _GV.PLCRead.SetSpeed(AxleType.HLT_LR, 150);
                _GV.PLCRead.SetSpeed(AxleType.HLT_UD, 400);
                _GV.PLCRead.SetSpeed(AxleType.HLT_FR, 400);
                ApplyCurrentTestStep();

                // PLC에 전송 + HLT AutoStart edge
                _GV.PLCRead.FlushAndTrigger(502, 2);

                // PLC가 이동 시작할 때까지 대기
                Thread.Sleep(500);

                PublishProcess(string.Format("헤드라이트 이동 중 [{0}] ({1}/{2})", GetStepDisplayName(step), _currentIndex + 1, _hltSequence.Count));

                Broker.testBroker.Publish(Topics.Test.Progress, new int[] { _currentIndex + 1, _hltSequence.Count });

                SetState(Constants.STEP_HLT_MOVE_CHECK);
            }
            catch (Exception ex)
            {
                PublishError("장비 이동 오류", "PLC 서보 상태를 확인하세요");
            }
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

            Broker.testBroker.Publish(Topics.Test.DirMsg, cntStep);
            return cntStep;
        }

        /// <summary>
        /// PLC 이동 완료 확인
        /// </summary>
        private void Do_HLT_Move_Check()
        {
            try
            {
                // AutoHLTStart edge는 Do_HLT_Move에서 이미 처리됨 — 여기선 위치 도착만 확인
                int std = 3;
                // 실제 카메라 실시간 현재 위치
                short movwX = _GV.PLCRead.Get1XPos();
                short movwY = _GV.PLCRead.Get3YPos();
                short movwZ = _GV.PLCRead.Get2ZPos();

                // PLC에 이동 명령 보낸 목표 위치 값
                var (distX, distY, distZ) = IsCheckDistance();

                // |목표 - 현재| 차이
                short difX = (short)Math.Abs(distX - movwX);
                short difY = (short)Math.Abs(distY - movwY);
                short difZ = (short)Math.Abs(distZ - movwZ);

                // |목표 - 현재| 차이 < std
                if (difX <= std && difY < std && difZ < std)
                {
                    PublishProcess("검사 위치 이동 완료");
                    SetState(Constants.STEP_HLT_MOVE_ALIGN);
                }
            }
            catch (Exception ex)
            {
                PublishError("장비 이동 확인 오류", "PLC 인포지션 상태를 확인하세요");
            }
        }

        /// <summary>
        /// 정대 카메라 시작 → 정대 분석 시작
        /// </summary>
        private void Do_HLT_Move_Align()
        {
            try
            {
                _GV.PLCRead.SetAutoHLTStart(false);
                _GV.PLCRead.SetLaserOn(true);
                _GV._bAlignStart = true;
                _ptAlignLastUpdate = DateTime.MinValue; // 이전 방향의 정대 결과를 무효화
                _alignStepStartTime = DateTime.Now;

                var step = GetCurrentStep();
                PublishProcess(string.Format("정대 대기 [{0}] ({1}/{2})",
                    GetStepDisplayName(step), _currentIndex + 1, _hltSequence.Count));

                bool isLeft = (step == HLTTestStep.HighLeft || step == HLTTestStep.LowLeft);
                var model = _GV.HLTController.CurrentModel; // HLTController의 CurrentModel을 model에 값 복사 했으나 읽기만 하고 있어서 괜찮음.
                {
                    double expVal = isLeft ? model.ADM_ALIGN_EXPOSURE_L : model.ADM_ALIGN_EXPOSURE_R;
                    if (expVal > 0) _GV.HLTController.SetAlignmentExposure(expVal);
                }

                if (_GV.HLTController.IsAlignmentRunning)
                    SetState(Constants.STEP_HLT_MOVE_ALIGN_MOVE);
            }
            catch (Exception ex)
            {
                PublishError("정대 카메라 연결 실패", "카메라 연결선을 점검하고 재시도하세요");
            }
        }

        private void Do_HLT_Move_Align_Move()
        {
            try
            {
                double dRatio = 0.5; // 보정 이동량 비율 (예: 0.5는 절반만 이동)

                short curX = _GV.PLCRead.Get1XPos();
                short curZ = _GV.PLCRead.Get2ZPos();

                _nMoveX = (short)(curX + (short)(_ptAlign.X * dRatio));
                _nMoveZ = (short)(curZ - (short)(_ptAlign.Y * dRatio));

                _GV.PLCRead.SetPosition(AxleType.HLT_LR, _nMoveX);
                _GV.PLCRead.SetPosition(AxleType.HLT_UD, _nMoveZ);

                _GV.PLCRead.FlushAndTrigger(502, 2);

                SetState(Constants.STEP_HLT_MOVE_ALIGN_MOVE_CHECK);
            }
            catch (Exception ex)
            {
                PublishError("정대 미세조정 오류", "PLC 서보 상태를 확인하세요");
            }
        }

        private void Do_HLT_Move_Align_Move_Check()
        {
            try
            {
                short CurX = _GV.PLCRead.Get1XPos();
                short CurZ = _GV.PLCRead.Get2ZPos();

                short difX = (short)Math.Abs(CurX - _nMoveX);
                short difZ = (short)Math.Abs(CurZ - _nMoveZ);

                if (difX <= 3 && difZ <= 3)
                {
                    _GV.PLCRead.SetAutoHLTStart(false);
                        SetState(Constants.STEP_HLT_MOVE_ALIGN_CHECK);
                }
            }
            catch (Exception ex)
            {
                PublishError("정대 미세조정 확인 오류", "PLC 인포지션 상태를 확인하세요");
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
                var step = GetCurrentStep();

                // 정대 시작 후 또는 마지막 프레임 수신 후 10초 초과 → 카메라 이상
                bool noFrameReceived = (_ptAlignLastUpdate == DateTime.MinValue);
                double elapsed = noFrameReceived
                    ? (DateTime.Now - _alignStepStartTime).TotalSeconds
                    : (DateTime.Now - _ptAlignLastUpdate).TotalSeconds;

                if (elapsed > 10)
                {
                    _GV.PLCRead.SetPosition(AxleType.HLT_LR, 0);
                    _GV.PLCRead.SetPosition(AxleType.HLT_FR, 0);
                    _GV.PLCRead.SetPosition(AxleType.HLT_UD, 0);
                    _GV.PLCRead.FlushAndTrigger(502, 2);

                    _GV._bAlignStart = false;

                    PublishError("정대 카메라 응답 없음", "카메라 전원 및 연결 상태를 확인하세요");
                    SetState(Constants.STEP_WAIT);
                    return;
                }

                // 프레임 미수신 시 판정 불가
                if (noFrameReceived) return;

                if (Math.Abs(_ptAlign.X) <= _GV.iniSetting.ALIGN_RANGE && Math.Abs(_ptAlign.Y) <= _GV.iniSetting.ALIGN_RANGE)
                {
                    PublishProcess(string.Format("정대 합격 → 측정 준비 (X={0}, Y={1})", _ptAlign.X, _ptAlign.Y));
                    Thread.Sleep(3000);
                    SetState(Constants.STEP_HLT_MEASURE);
                }
                else
                {
                    SetState(Constants.STEP_HLT_MOVE_ALIGN);
                }

                if (IsStopRequested()) return;
                _GV._bAlignStart = false;
            }
            catch (Exception ex)
            {
                PublishError("정대 판정 오류", "정대 카메라 상태를 확인하세요");
            }
        }

        /// <summary>
        /// 에이밍 전 데이터 저장
        /// </summary>
        private void Do_HLT_Measure()
        {
            _forceJudge = false;
            _GV._bAlignStart = false;
            _GV._bMeasureStart = true;
            _GV.PLCRead.SetLaserOn(false);

            _GV.PLCRead.SetSpeed(AxleType.HLT_LR, 150);
            _GV.PLCRead.SetSpeed(AxleType.HLT_UD, 400);
            _GV.PLCRead.SetSpeed(AxleType.HLT_FR, 400);

            try
            {
                var step = GetCurrentStep();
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
            }
            catch (Exception ex)
            {
                PublishError("측정 카메라 오류", "측정 카메라 상태를 확인하세요");
                return;
            }

            if (IsStopRequested()) return;
            SetState(Constants.STEP_HLT_MEASURE_CHECK);
        }

        /// <summary>
        /// CD/UD/LR 개별 판정 (STD LIMIT 기준)
        /// </summary>
        private void JudgeMeasurement(out bool cdPass, out bool udPass, out bool lrPass)
        {
            var model = _GV.HLTController.CurrentModel;
            var step = GetCurrentStep();
            bool isHigh = (step == HLTTestStep.HighLeft || step == HLTTestStep.HighRight);

            // 광도 판정
            int cdMin = isHigh ? model.STD_HIGH_CD_LOW : model.STD_LOW_CD_LOW;
            int cdMax = isHigh ? model.STD_HIGH_CD_HIGH : model.STD_LOW_CD_HIGH;
            cdPass = (_lastCandela >= cdMin && _lastCandela <= cdMax);

            // 수평/수직 판정 (LIMIT mm → cm 변환)
            double limitLeft, limitRight, limitUp, limitDown;

            switch (step)
            {
                case HLTTestStep.HighLeft:
                    limitLeft = model.STD_HIGH_LEFT_LAMP_LEFT_LIMIT / 10.0;
                    limitRight = model.STD_HIGH_LEFT_LAMP_RIGHT_LIMIT / 10.0;
                    limitUp = model.STD_HIGH_LEFT_LAMP_HIGH_LIMIT / 10.0;
                    limitDown = model.STD_HIGH_LEFT_LAMP_LOW_LIMIT / 10.0;
                    break;
                case HLTTestStep.HighRight:
                    limitLeft = model.STD_HIGH_RIGHT_LAMP_LEFT_LIMIT / 10.0;
                    limitRight = model.STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT / 10.0;
                    limitUp = model.STD_HIGH_RIGHT_LAMP_HIGH_LIMIT / 10.0;
                    limitDown = model.STD_HIGH_RIGHT_LAMP_LOW_LIMIT / 10.0;
                    break;
                case HLTTestStep.LowLeft:
                    limitLeft = model.STD_LOW_LEFT_LAMP_LEFT_LIMIT / 10.0;
                    limitRight = model.STD_LOW_LEFT_LAMP_RIGHT_LIMIT / 10.0;
                    limitUp = model.STD_LOW_LEFT_LAMP_HIGH_LIMIT / 10.0;
                    limitDown = model.STD_LOW_LEFT_LAMP_LOW_LIMIT / 10.0;
                    break;
                case HLTTestStep.LowRight:
                    limitLeft = model.STD_LOW_RIGHT_LAMP_LEFT_LIMIT / 10.0;
                    limitRight = model.STD_LOW_RIGHT_LAMP_RIGHT_LIMIT / 10.0;
                    limitUp = model.STD_LOW_RIGHT_LAMP_HIGH_LIMIT / 10.0;
                    limitDown = model.STD_LOW_RIGHT_LAMP_LOW_LIMIT / 10.0;
                    break;
                default:
                    cdPass = false; udPass = false; lrPass = false;
                    return;
            }

            lrPass = (_lastCmX >= -limitLeft && _lastCmX <= limitRight);
            udPass = (_lastCmY >= -limitUp && _lastCmY <= limitDown);
        }

        private bool IsMeasurementPass()
        {
            bool cdPass, udPass, lrPass;
            JudgeMeasurement(out cdPass, out udPass, out lrPass);
            return cdPass && udPass && lrPass;
        }

        /// <summary>
        /// 측정 합격 확인: 합격 범위 n초 유지 or 작업자 강제 판정
        /// </summary>
        private void Do_HLT_Measure_Check()
        {
            try
            {
                var mStep = GetCurrentStep();
                string stepLabel = string.Format("[{0}] ({1}/{2})",
                    GetStepDisplayName(mStep), _currentIndex + 1, _hltSequence.Count);
                PublishProcess(string.Format("측정 중 {0} — 합격 대기", stepLabel));

                bool passHolding = false;
                DateTime passStartTime = DateTime.Now;
                int lastDisplayedSec = -1;
                int okTime = _GV.iniSetting.OK_TIME;

                while (true)
                {
                    if (IsStopRequested()) { _forceJudge = false; return; }

                    if (_forceJudge)
                    {
                        _GV.WriteLog("작업자 강제 판정");
                        break;
                    }

                    if (IsMeasurementPass())
                    {
                        if (!passHolding)
                        {
                            passHolding = true;
                            passStartTime = DateTime.Now;
                            lastDisplayedSec = -1;
                            _GV.WriteLog("합격 범위 진입 → 카운트 시작");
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
                            _GV.WriteLog("합격 범위 유지 완료 → 자동 합격");
                            break;
                        }
                    }
                    else
                    {
                        if (passHolding)
                        {
                            _GV.WriteLog("합격 범위 이탈 → 카운트 리셋");
                            PublishStatus(string.Format("측정 중 {0} — 합격 대기", stepLabel));
                        }
                        passHolding = false;
                        lastDisplayedSec = -1;
                    }

                    Thread.Sleep(50);
                }

                if (IsStopRequested()) return;

                // 에이밍 후 데이터 저장
                PublishProcess(string.Format("측정 완료 — CD={0}, LR={1:F2}, UD={2:F2}", _lastCandela, _lastCmX, _lastCmY));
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
                    PublishProcess("작업자 요청 → 정대로 복귀");
                    Thread.Sleep(3000);
                    SetState(Constants.STEP_HLT_MOVE_ALIGN);
                    return;
                }

                _GV._bMeasureStart = false;
                SetState(Constants.STEP_HLT_CHECK_NEXT_TEST);
            }
            catch (Exception ex)
            {
                PublishError("측정 확인 오류", "측정 카메라 상태를 확인하세요");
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
                    PublishProcess("모든 검사 항목 완료");
                    nNextStep = Constants.STEP_HLT_HOME_MOVE;
                }
                else
                {
                    var nextStep = _hltSequence[_currentIndex];
                    PublishProcess(string.Format("다음 검사 준비 [{0}] ({1}/{2})",
                        GetStepDisplayName(nextStep), _currentIndex + 1, _hltSequence.Count));
                    _GV.HLTController.Analyzer?.ResetLock();
                    nNextStep = Constants.STEP_HLT_MOVE;
                }

                SetState(nNextStep);
                _GV.PLCRead.SetAutoHLTStart(false);
            }
            catch (Exception ex)
            {
                PublishError("다음 검사 전환 오류", "프로그램 상태를 확인하세요");
            }
        }

        /// <summary>
        /// PLC 홈 위치 이동 명령
        /// </summary>
        private void Do_HLT_Home_Move()
        {
            try
            {
                PublishProcess("헤드라이트 홈 위치 복귀 중");

                _GV.PLCRead.SetAutoHLTStart(false);
                _GV.PLCRead.SetSpeed(AxleType.HLT_LR, 250);
                _GV.PLCRead.SetSpeed(AxleType.HLT_UD, 400);
                _GV.PLCRead.SetSpeed(AxleType.HLT_FR, 400);
                _GV.PLCRead.SetPosition(AxleType.HLT_LR, 0);
                _GV.PLCRead.SetPosition(AxleType.HLT_FR, 0);
                _GV.PLCRead.SetPosition(AxleType.HLT_UD, 0);

                _GV.PLCRead.FlushAndTrigger(502, 2);

                SetState(Constants.STEP_HLT_HOME_MOVE_CHECK);
            }
            catch (Exception ex)
            {
                PublishError("홈 이동 오류", "PLC 서보 상태를 확인하세요");
            }
        }

        private void Do_HLT_Home_Move_Check()
        {
            try
            {
                while (true)
                {
                    bool xHome = _GV.PLCRead.Is1XZeroPosition();
                    bool yHome = _GV.PLCRead.Is2ZZeroPosition();
                    bool zHome = _GV.PLCRead.Is3YZeroPosition();

                    if (xHome && yHome && zHome)
                    {
                        _GV.PLCRead.SetAutoHLTStart(false);
                                PublishProcess("헤드라이트 홈 복귀 완료");
                        SetState(Constants.STEP_HLT_FINISH);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                PublishError("홈 이동 확인 오류", "PLC 홈 센서를 확인하세요");
            }
        }

        /// <summary>
        /// HLT 검사 완료 → 최종 데이터 정리
        /// </summary>
        private void Do_HLT_Finish()
        {
            try
            {
                PublishProcess("HLT 검사 완료 처리 중");

                // ADAS 검사 여부에 따라 분기
                if (_ADAS_Test)
                    SetState(Constants.STEP_ADAS_START_CYCLE);
                else
                    SetState(Constants.STEP_SAVE_DATA);
            }
            catch (Exception ex)
            {
                PublishError("HLT 검사 완료 처리 오류", "프로그램 상태를 확인하세요");
            }
        }

        private void Do_ADAS_Start_Cycle()
        {
            try
            {
                // ── STEP 1: 서보 ZeroPoint 확인 ──
                bool adasNotZero = _GV.PLCRead.Is4XNotZeroPoint()
                              && _GV.PLCRead.Is5ZNotZeroPoint()
                              && _GV.PLCRead.Is6YNotZeroPoint();

                if (adasNotZero)
                {
                    _GV.PLCRead.SetSpeed(AxleType.ADAS_LR, (short)_GV.iniSetting.ADAS_LR_SPEED);
                    _GV.PLCRead.SetSpeed(AxleType.ADAS_UD, (short)_GV.iniSetting.ADAS_UD_SPEED);
                    _GV.PLCRead.SetSpeed(AxleType.ADAS_FR, (short)_GV.iniSetting.ADAS_FR_SPEED);
                    _GV.PLCRead.SetManual4XZero(true);
                    _GV.PLCRead.SetManual5ZZero(true);
                    _GV.PLCRead.SetManual6YZero(true);
                    _GV.PLCRead.FlushAndTrigger(502, 3);
                    PublishStatus("ADAS 원점 이동 중...");
                    return;
                }

                Thread.Sleep(3000);

                // ── STEP 2: 원점 완료 + 이동
                var model = _GV.HLTController.CurrentModel;

                _GV.PLCRead.SetSpeed(AxleType.ADAS_LR, (short)_GV.iniSetting.ADAS_LR_SPEED);
                _GV.PLCRead.SetSpeed(AxleType.ADAS_UD, (short)_GV.iniSetting.ADAS_UD_SPEED);
                _GV.PLCRead.SetSpeed(AxleType.ADAS_FR, (short)_GV.iniSetting.ADAS_FR_SPEED);

                short distX = (short)model.AEBS_HOR_DISTANCE;
                short distZ = (short)(model.AEBS_VER_DISTANCE - _GV.iniSetting.ADAS_STD_HEIGHT);
                short distY = (short)model.AEBS_NEAR_DISTANCE;

                _GV.PLCRead.SetPosition(AxleType.ADAS_LR, distX);
                _GV.PLCRead.SetPosition(AxleType.ADAS_UD, distZ);
                _GV.PLCRead.SetPosition(AxleType.ADAS_FR, distY);

                _GV.PLCRead.FlushAndTrigger(502, 3);

                // PLC가 이동 시작할 때까지 대기 (InPosition이 false가 되어야 함)
                Thread.Sleep(500);

                PublishProcess("ADAS 위치 설정 완료");

                SetState(Constants.STEP_ADAS_MOVE_CHECK);
            }
            catch (Exception ex)
            {
                PublishError("ADAS 초기화 실패", "서보 상태를 확인하세요");
            }
        }

        private void Do_ADAS_Move_Check()
        {
            try
            {
                // ADAS 3축 인포지션 확인
                bool allInPos = _GV.PLCRead.IsADASXInPosition()
                             && _GV.PLCRead.IsADASZInPosition()
                             && _GV.PLCRead.IsADASYInPosition();

                if (allInPos)
                {
                    _GV.PLCRead.SetAutoADAStart(false);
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
            catch (Exception ex)
            {
                PublishError("ADAS 이동 확인 오류", "ADAS 서보 상태를 확인하세요");
            }
        }

        private void Do_ADAS_Thread_Run()
        {
            try
            {
                //_udsClient = new UDSClient();
                //_udsClient.OnStepProgress = (msg) => PublishStatus(msg);

                // Camera Static Calibration EOL
                //_udsClient.CurrentEcuType = EcuType.Camera;
                //byte[] vehicleData = BuildVehicleData();
                //_udsClient.CameraStaticCalibrationEOL(vehicleData);
                //_cameraEOLPass = true;
                //_udsClient.CurrentEcuType = EcuType.Camera;
                //_cameraCalibResult = _udsClient.CameraReadCalibrationResult();
                //PublishProcess("Camera EOL 완료");

                // Radar EOL Test
                //_udsClient.RadarEOLTest();
                //_udsClient.CurrentEcuType = EcuType.Radar;
                //_radarEOLPass = true;
                //_udsClient.CurrentEcuType = EcuType.Radar;
                //_radarAlignData = _udsClient.RadarReadAlignmentData();
                //PublishProcess("Radar EOL 완료");

                SetState(Constants.STEP_ADAS_HOME_MOVE);
            }
            catch (Exception ex)
            {
                PublishError("ADAS 검사 실패", ex.Message);
            }
        }

        private string ParseRadarFloat(byte[] data, int offset)
        {
            if (data == null || offset + 4 > data.Length) return "";
            // Big-Endian → Little-Endian 변환
            byte[] le = new byte[4];
            le[0] = data[offset + 3];
            le[1] = data[offset + 2];
            le[2] = data[offset + 1];
            le[3] = data[offset];
            float val = BitConverter.ToSingle(le, 0);
            return string.Format("{0:F4}", val);
        }

        private byte[] BuildVehicleData()
        {
            byte[] data = new byte[14];

            // 모델별 Vehicle Data를 DB에서 로드
            List<DB_DATA> modelData = _GV.DBController.GetModelData(_currentModel);
            ushort leftWheel = 0, rightWheel = 0, distHead = 0;
            short lateral = 0;
            byte countryCode = 0;

            if (modelData != null && modelData.Count > 0)
            {
                var md = modelData[0];
                ushort.TryParse(md.Get("VD_LEFT_WHEEL") ?? "0", out leftWheel);
                ushort.TryParse(md.Get("VD_RIGHT_WHEEL") ?? "0", out rightWheel);
                ushort.TryParse(md.Get("VD_DIST_HEAD") ?? "0", out distHead);
                short.TryParse(md.Get("VD_LATERAL") ?? "0", out lateral);
                byte.TryParse(md.Get("VD_COUNTRY_CODE") ?? "0", out countryCode);
            }

            // #1-2: Left Wheel (Big-Endian)
            data[0] = (byte)(leftWheel >> 8);
            data[1] = (byte)(leftWheel & 0xFF);
            // #3-4: Right Wheel (Big-Endian)
            data[2] = (byte)(rightWheel >> 8);
            data[3] = (byte)(rightWheel & 0xFF);
            // #5-6: Distance To Head (Big-Endian)
            data[4] = (byte)(distHead >> 8);
            data[5] = (byte)(distHead & 0xFF);
            // #7-8: Lateral to Center Line (Big-Endian, signed)
            data[6] = (byte)((ushort)lateral >> 8);
            data[7] = (byte)((ushort)lateral & 0xFF);
            // #9-12: ChasisNumber (VIN에서 파생 — 숫자 부분 추출)
            uint chassis = 0;
            if (!string.IsNullOrEmpty(_currentVIN) && _currentVIN.Length >= 4)
            {
                uint.TryParse(_currentVIN.Substring(_currentVIN.Length - 6), out chassis);
            }
            data[8] = (byte)(chassis >> 24);
            data[9] = (byte)(chassis >> 16);
            data[10] = (byte)(chassis >> 8);
            data[11] = (byte)(chassis & 0xFF);
            // #13: CountryCode
            data[12] = countryCode;
            // #14: Status = 0xAA (Programmed)
            data[13] = 0xAA;

            _GV.WriteLog(string.Format("VehicleData: LW={0} RW={1} DH={2} LAT={3} CC={4} VIN={5}",
                leftWheel, rightWheel, distHead, lateral, countryCode, _currentVIN));

            return data;
        }

        private void Do_ADAS_Wait_End_EOL()
        {
            try
            {
                PublishProcess("ADAS 검사 완료 처리 중");

                // UDSClient 정리
                //if (_udsClient != null)
                //{
                //    _udsClient.Dispose();
                //    _udsClient = null;
                //}

                _GV.WriteLog(string.Format("ADAS 결과: Camera={0}, Radar={1}",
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
            catch (Exception ex)
            {
                PublishError("ADAS 결과 처리 오류", "ADAS 장비 상태를 확인하세요");
                if (_udsClient != null) { _udsClient.Dispose(); _udsClient = null; }
            }
        }

        private void Do_ADAS_Home_Move()
        {
            try
            {
                PublishProcess("ADAS 홈 복귀 중");
                _GV.PLCRead.SetPosition(AxleType.ADAS_LR, 0);
                _GV.PLCRead.SetPosition(AxleType.ADAS_FR, 0);
                _GV.PLCRead.SetPosition(AxleType.ADAS_UD, 0);

                _GV.PLCRead.FlushAndTrigger(502, 3);

                SetState(Constants.STEP_ADAS_HOME_MOVE_CHECK);
            }
            catch (Exception ex)
            {
                PublishError("ADAS 홈 이동 오류", "ADAS 서보 상태를 확인하세요");
            }
        }

        private void Do_ADAS_Home_Move_Check()
        {
            try
            {
                bool xHome = _GV.PLCRead.Is4XZeroPosition();
                bool zHome = _GV.PLCRead.Is5ZZeroPosition();
                bool yHome = _GV.PLCRead.Is6YZeroPosition();

                if (xHome && zHome && yHome)
                {
                    _GV.PLCRead.SetAutoADAStart(false);
                    PublishProcess("ADAS 홈 복귀 완료");
                    Thread.Sleep(3000);
                    SetState(Constants.STEP_SAVE_DATA);
                }
            }
            catch (Exception ex)
            {
                PublishError("ADAS 홈 확인 오류", "ADAS 서보 홈 센서를 확인하세요");
            }
        }

        private void Do_Save_Data()
        {
            try
            {
                PublishProcess("검사 데이터 저장 중");

                // HLT 결과 저장
                string testNo = _GV.DBController.GetTestNo();
                string finishTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                if (_highMeasured)
                {
                    CalcTotalPan(ref _resultHigh);
                    _GV.DBController.InsertHLTResult(testNo, "HIGH", _resultHigh, _cycleStartTime, finishTime);
                    _GV.WriteLog("[완료] DB 저장 - HIGH: " + _resultHigh.TOTALPAN);
                }
                if (_lowMeasured)
                {
                    CalcTotalPan(ref _resultLow);
                    _GV.DBController.InsertHLTResult(testNo, "LOW", _resultLow, _cycleStartTime, finishTime);
                    _GV.WriteLog("[완료] DB 저장 - LOW: " + _resultLow.TOTALPAN);
                }
                if (!_highMeasured && !_lowMeasured)
                    _GV.WriteLog("DB 저장 스킵: HLT 측정 데이터 없음");

                // ADAS 결과 저장
                if (_ADAS_Test)
                {
                    string camFoeX = "", camFoeY = "", camRoll = "", camHeight = "", camStatus = "";
                    if (_cameraCalibResult != null && _cameraCalibResult.Length >= 11)
                    {
                        // $FD11 응답: [0]=SID, [1-2]=DID, [3-4]=FoeX, [5-6]=FoeY, [7-8]=Roll, [9-10]=Height, [11]=GrabbingShift, [12]=Status
                        short foeX = (short)((_cameraCalibResult[3] << 8) | _cameraCalibResult[4]);
                        short foeY = (short)((_cameraCalibResult[5] << 8) | _cameraCalibResult[6]);
                        short roll = (short)((_cameraCalibResult[7] << 8) | _cameraCalibResult[8]);
                        ushort height = (ushort)((_cameraCalibResult[9] << 8) | _cameraCalibResult[10]);
                        camFoeX = foeX.ToString();
                        camFoeY = foeY.ToString();
                        camRoll = string.Format("{0:F4}", roll / 8192.0);
                        camHeight = height.ToString();
                        camStatus = _cameraCalibResult.Length >= 13 ? string.Format("0x{0:X2}", _cameraCalibResult[12]) : "";
                    }

                    string radEolResult = _radarEOLPass ? "PASS" : "FAIL";
                    string radCurElev = "", radCurAzNear = "", radCurAzFar = "";
                    string radEolElev = "", radEolAzNear = "", radEolAzFar = "";
                    if (_radarAlignData != null && _radarAlignData.Length >= 27)
                    {
                        // $FEA7 응답: [0-2]=SID+DID, [3~]=Float32 x 12 (Big-Endian)
                        int off = 3;
                        radCurElev = ParseRadarFloat(_radarAlignData, off + 0);
                        radCurAzNear = ParseRadarFloat(_radarAlignData, off + 4);
                        radCurAzFar = ParseRadarFloat(_radarAlignData, off + 8);
                        radEolElev = ParseRadarFloat(_radarAlignData, off + 12);
                        radEolAzNear = ParseRadarFloat(_radarAlignData, off + 16);
                        radEolAzFar = ParseRadarFloat(_radarAlignData, off + 20);
                    }

                    _GV.DBController.InsertADASResult(_currentVIN, _currentModel,
                        camFoeX, camFoeY, camRoll, camHeight, camStatus,
                        radEolResult, radCurElev, radCurAzNear, radCurAzFar,
                        radEolElev, radEolAzNear, radEolAzFar);
                    _GV.WriteLog(string.Format("ADAS DB 저장 - Camera: FoeX={0} FoeY={1} Status={2}, Radar: {3}",
                        camFoeX, camFoeY, camStatus, radEolResult));
                }

                PublishProcess("데이터 저장 완료");

                // 서버 전송 (실패해도 검사 흐름에 영향 없음)
                try
                {
                    if (_GV._clientSocket != null && _GV._clientSocket.IsConnected())
                    {
                        if (_highMeasured)
                        {
                            _resultHigh.TEST_DATE = finishTime;
                            _GV._clientSocket.SendResult(_resultHigh);
                            PublishProcess("[서버] 상향등 결과 전송 완료");
                        }
                        if (_lowMeasured)
                        {
                            _resultLow.TEST_DATE = finishTime;
                            _GV._clientSocket.SendResult(_resultLow);
                            PublishProcess("[서버] 하향등 결과 전송 완료");
                        }
                    }
                }
                catch (Exception serverEx)
                {
                    PublishError("서버 전송 실패", serverEx.Message);
                }

                // 결과 화면 발행
                Broker.HLTBroker.Publish(Topics.HLT.Result, new HLT_RESULT_MSG
                {
                    Show = true,
                    HighResult = _resultHigh,
                    LowResult = _resultLow
                });

                int displaySec = _GV.iniSetting.DISPLAY_TIME;
                if (displaySec > 0)
                {
                    Thread.Sleep(displaySec * 1000);
                    Broker.HLTBroker.Publish(Topics.HLT.Result, new HLT_RESULT_MSG { Show = false });
                }

                SetState(Constants.STEP_END_CYCLE);
            }
            catch (Exception ex)
            {
                PublishError("데이터 저장 실패", "DB 파일 및 디스크 공간을 확인하세요");
            }
        }

        /// <summary>
        /// 사이클 종료 → HLT만이면 센터링 복귀, ADAS면 OBD 해제 먼저
        /// </summary>
        private void Do_End_Cycle()
        {
            try
            {
                PublishProcess("검사 사이클 종료");
                Broker.HLTBroker.Publish(Topics.HLT.CandelaValue, -1);
                if (!_ADAS_Test)
                    SetState(Constants.STEP_CENTERING_BACK);
                else
                    SetState(Constants.STEP_OBD_DISCONNECT);
            }
            catch (Exception ex)
            {
                PublishError("사이클 종료 오류", "프로그램 상태를 확인하세요");
            }
        }

        private void Do_OBD_Disconnect()
        {
            try
            {
                PublishProcess("OBD 해제 중");
                // TODO: OBD 해제 신호 전송
                SetState(Constants.STEP_OBD_DISCONNECT_CHECK);
            }
            catch (Exception ex)
            {
                PublishError("OBD 해제 오류", "OBD 케이블 상태를 확인하세요");
            }
        }

        private void Do_OBD_Disconnect_Check()
        {
            try
            {
                // TODO: OBD IO 접점 확인
                SetState(Constants.STEP_CENTERING_BACK);
            }
            catch (Exception ex)
            {
                PublishError("OBD 해제 확인 오류", "OBD 접점 상태를 확인하세요");
            }
        }

        private void Do_Centering_Back()
        {
            try
            {
                PublishProcess("센터링 원위치 이동 중");

                _GV.PLCRead.SetEQ_Free(false);
                _GV.PLCRead.SetEQ_Lock(true);

                SetState(Constants.STEP_CENTERING_BACK_CHECK);
            }
            catch (Exception ex)
            {
                PublishError("센터링 복귀 오류", "센터링 실린더 상태를 확인하세요");
            }
        }

        private void Do_Centering_Back_Check()
        {
            try
            {
                _GV.PLCRead.SetCenteringAll_RETURN(true);

                // 센터링 실린더 원위치 SOL 확인
                bool centeringZeroOK = _GV.PLCRead.IsFrontFCenteringZeroSOL()
                                && _GV.PLCRead.IsFrontRCenteringZeroSOL()
                                && _GV.PLCRead.IsRearCenteringZeroSOL();

                // 이퀄라이저 잠김 SOL 확인
                /*bool eqOK = _GV.PLCRead.IsFrontFLEQCylinderLock()
                         && _GV.PLCRead.IsFrontRLEQCylinderLock()
                         && _GV.PLCRead.IsFrontFREQCylinderLock()
                         && _GV.PLCRead.IsFrontRREQCylinderLock()
                         && _GV.PLCRead.IsRearLEQCylinderLock()
                         && _GV.PLCRead.IsRearREQCylinderLock();*/

                // 센터링 확장 + EQ 풀림 확인 → EQ 잠금 명령
                /*if ((centeringZeroOK && eqOK) && !_GV.PLCRead.IsOutEQLock())
                {
                    //_GV.PLCRead.SetEQ_Free(false);
                    _GV.PLCRead.SetEQ_Lock(true);
                    PublishStatus("EQ 잠금 중...");
                    return;
                }*/

                // EQ 잠금 LP 확인
                bool eqLocked = _GV.PLCRead.IsFrontFLEQCylinderLock()
                             && _GV.PLCRead.IsFrontRLEQCylinderLock()
                             && _GV.PLCRead.IsFrontFREQCylinderLock()
                             && _GV.PLCRead.IsFrontRREQCylinderLock()
                             && _GV.PLCRead.IsRearLEQCylinderLock()
                             && _GV.PLCRead.IsRearREQCylinderLock();

                if ((eqLocked) && _GV.PLCRead.IsOutEQLock())
                {
                    _GV.PLCRead.SetCenteringAll_RETURN(false);

                    PublishProcess("센터링 원위치 완료");

                    SetState(Constants.STEP_EXIT_CAR_CHECK);
                }
            }
            catch (Exception ex)
            {
                PublishError("센터링 복귀 확인 오류", "센터링 원위치 센서를 확인하세요");
            }
        }

        private void Do_Exit_Car_Check()
        {
            try
            {
                if (_exitCarStartTime == DateTime.MinValue)
                    _exitCarStartTime = DateTime.Now;

                if (_GV.PLCRead.IsObstacleAlarmOut())
                {
                    PublishError("장애물 감지", "장애물을 제거하세요");
                    return;
                }

                if (!_GV.PLCRead.IsDetectVehicle())
                {
                    PublishProcess("차량 퇴장 확인");
                    _exitCarStartTime = DateTime.MinValue;
                    Thread.Sleep(3000);
                    SetState(Constants.STEP_WAIT);
                }
                else
                {
                    double elapsed = (DateTime.Now - _exitCarStartTime).TotalSeconds;

                    if (elapsed < 5)
                        PublishStatus("차량 퇴장 중...");
                    else
                        PublishError("차량 감지", "차량 퇴장을 확인하세요");
                }
            }
            catch (Exception ex)
            {
                PublishError("차량 퇴장 확인 오류", "차량 감지 센서를 확인하세요");
            }
        }

        public (short distx, short distY, short distZ) IsCheckDistance()
        {
            short[] dResult = new short[3];
            var step = GetCurrentStep();

            short distX = 0, distZ = 0, distY = 0;

            switch (step)
            {
                case HLTTestStep.HighLeft:
                    _GV.HLTController.CurrentBeamType = BeamType.HighBeam;
                    _GV.HLTController.CurrentLampPosition = LampPosition.Left;
                    _GV.HLTController.CurrentSide = HeadlampSide.Left;

                    distX = (short)(_GV.iniSetting.HLT_CENTER - (_GV.HLTController.CurrentModel.MODEL_HIGH_HOR_DISTANCE / 2));
                    distZ = (short)(_GV.HLTController.CurrentModel.MODEL_HIGH_VER_DISTANCE - _GV.iniSetting.HLT_STD_HEIGHT);
                    distY = (short)(_GV.HLTController.CurrentModel.MODEL_HIGH_DEP_DISTANCE);

                    break;

                case HLTTestStep.LowLeft:
                    _GV.HLTController.CurrentBeamType = BeamType.LowBeam;
                    _GV.HLTController.CurrentLampPosition = LampPosition.Left;
                    _GV.HLTController.CurrentSide = HeadlampSide.Left;

                    distX = (short)(_GV.iniSetting.HLT_CENTER - (_GV.HLTController.CurrentModel.MODEL_LOW_HOR_DISTANCE / 2));
                    distZ = (short)(_GV.HLTController.CurrentModel.MODEL_LOW_VER_DISTANCE - _GV.iniSetting.HLT_STD_HEIGHT);
                    distY = (short)(_GV.HLTController.CurrentModel.MODEL_LOW_DEP_DISTANCE);

                    break;

                case HLTTestStep.HighRight:
                    _GV.HLTController.CurrentBeamType = BeamType.HighBeam;
                    _GV.HLTController.CurrentLampPosition = LampPosition.Right;
                    _GV.HLTController.CurrentSide = HeadlampSide.Right;

                    distX = (short)(_GV.iniSetting.HLT_CENTER + (_GV.HLTController.CurrentModel.MODEL_HIGH_HOR_DISTANCE / 2));
                    distZ = (short)(_GV.HLTController.CurrentModel.MODEL_HIGH_VER_DISTANCE - _GV.iniSetting.HLT_STD_HEIGHT);
                    distY = (short)(_GV.HLTController.CurrentModel.MODEL_HIGH_DEP_DISTANCE);

                    break;

                case HLTTestStep.LowRight:
                    _GV.HLTController.CurrentBeamType = BeamType.LowBeam;
                    _GV.HLTController.CurrentLampPosition = LampPosition.Right;
                    _GV.HLTController.CurrentSide = HeadlampSide.Right;

                    distX = (short)(_GV.iniSetting.HLT_CENTER + (_GV.HLTController.CurrentModel.MODEL_LOW_HOR_DISTANCE / 2));
                    distZ = (short)(_GV.HLTController.CurrentModel.MODEL_LOW_VER_DISTANCE - _GV.iniSetting.HLT_STD_HEIGHT);
                    distY = (short)(_GV.HLTController.CurrentModel.MODEL_LOW_DEP_DISTANCE);

                    break;
            }

            return (distX, distY, distZ);
        }
    }
}
