using KI_HLADAS.Config;
using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.Messaging;
using KI_HLADAS.Models;
using KI_HLADAS.PLC;
using KI_HLADAS.Services;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KI_HLADAS
{
    public partial class Frm_MainFrame : Form
    {
        const int WM_CLOSE = 0x0010;
        const int WM_LBUTTONDOWN = 0x0201;
        const int WM_LBUTTONUP = 0x0202;

        const int BM_CLICK = 0x00F5;
        const int WM_COMMAND = 0x0111;

        private readonly HLTController _hlt;
        private readonly PLCRead _plcRead;
        private readonly PLCWrite _plcWrite;
        private readonly PLCSafety _plcSafety;
        private readonly ClientSocket _clientSocket;
        private readonly CameraConfig _cameraConfig;
        private readonly FileLog _log;

        Frm_TestMain _testMainDlg = null;
        Frm_Config _configDlg = null;
        Frm_Calibration _calibrationDlg = null;
        Frm_PLC _PLCIODlg = null;
        Frm_Notice _NoticeDlg = null;
        Frm_Worker workerDlg = null;
        Frm_Notice noticeDlg = null;
        Frm_HLTViewAlign _hltAlignDlg = null;
        Frm_HLTViewMeasure _hltMeasureDlg = null;
        Frm_CameraViewer _cameraViewerDlg = null;

        Frm_WorkerAdas adasDlg = null;

        Frm_Result _resultDlg = null;
        Frm_HLTResult _hltResultDlg = null;

        Navigator _navigator;

        private bool _adasOnMonitor3 = true;
    private bool _lastHLTWasAlign = true;
    private Timer _connectionStatusTimer;
        int _nLaterTime = 0;
        private Timer StartTimer;
        private Timer _loadingTimeout;

        public Frm_MainFrame()
            : this(Program.Services.GetService<HLTController>(),
                   Program.Services.GetService<PLCRead>(),
                   Program.Services.GetService<PLCWrite>(),
                   Program.Services.GetService<PLCSafety>(),
                   Program.Services.GetService<ClientSocket>(),
                   Program.Services.GetService<CameraConfig>(),
                   Program.Services.GetService<FileLog>()) { }

        public Frm_MainFrame(HLTController hlt, PLCRead plcRead, PLCWrite plcWrite,
            PLCSafety plcSafety, ClientSocket clientSocket, CameraConfig cameraConfig, FileLog log)
        {
            InitializeComponent();
            _hlt = hlt;
            _plcRead = plcRead;
            _plcWrite = plcWrite;
            _plcSafety = plcSafety;
            _clientSocket = clientSocket;
            _cameraConfig = cameraConfig;
            _log = log;
        }

        private void Frm_MainFrame_Load(object sender, EventArgs e)
        {
            ThemeManager.Apply(this);

            StartTimer = new Timer();
            StartTimer.Interval = 500;
            StartTimer.Tick += StartTimer_Tick;
            StartTimer.Start();
        }

        private void ConnectCamerasAsync()
        {
            _navigator.Lock();
            _hlt.CameraConnectionChanged += OnLoadingCameraChanged;

            _loadingTimeout = new Timer();
            _loadingTimeout.Interval = 10000;
            _loadingTimeout.Tick += LoadingTimeout_Tick;
            _loadingTimeout.Start();

            Task.Run(() =>
            {
                int alignIdx = IDSCamera.FindCameraIndexBySerialNumber(_cameraConfig.AlignCameraSN);
                int measureIdx = IDSCamera.FindCameraIndexBySerialNumber(_cameraConfig.MeasureCameraSN);

                if (!_hlt.IsMeasurementCameraConnected && measureIdx >= 0)
                {
                    _hlt.ConnectMeasurementCamera(measureIdx);
                    if (_hlt.IsMeasurementCameraConnected)
                        WriteLog("측정 카메라 연결");
                }

                if (!_hlt.IsAlignmentCameraConnected && alignIdx >= 0)
                {
                    _hlt.ConnectAlignmentCamera(alignIdx);
                    if (_hlt.IsAlignmentCameraConnected)
                        WriteLog("정대 카메라 연결");
                }

                if (!_hlt.IsAlignmentRunning)
                    _hlt.StartAlignment();
                if (!_hlt.IsMeasurementRunning)
                    _hlt.StartMeasurement();

                string devIniPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Data", "dev.ini");
                if (System.IO.File.Exists(devIniPath))
                {
                    var devConfig = new KI_HLADAS.Config.DevConfig(devIniPath);
                    _hlt.ApplyDevConfig(devConfig);
                }
            });
        }

        private void OnLoadingCameraChanged()
        {
            if (_hlt.IsAlignmentCameraConnected
                && _hlt.IsMeasurementCameraConnected)
            {
                if (this.InvokeRequired)
                {
                    this.BeginInvoke(new Action(OnLoadingCameraChanged));
                    return;
                }
                _navigator.Unlock();
                StopLoadingTimeout();
                Broker.testBroker.Publish(Topics.LoadingTimeout, null);
            }
        }

        private void StopLoadingTimeout()
        {
            if (_loadingTimeout != null)
            {
                _loadingTimeout.Stop();
                _loadingTimeout.Dispose();
                _loadingTimeout = null;
            }
            _hlt.CameraConnectionChanged -= OnLoadingCameraChanged;
        }

        private void LoadingTimeout_Tick(object sender, EventArgs e)
        {
            _navigator.Unlock();
            StopLoadingTimeout();

            var failed = new List<string>();
            if (!_hlt.IsAlignmentCameraConnected)
                failed.Add("정대 카메라");
            if (!_hlt.IsMeasurementCameraConnected)
                failed.Add("측정 카메라");

            // 타임아웃 시 모든 폼의 로딩 표시 강제 해제
            Broker.testBroker.Publish(Topics.LoadingTimeout, null);

            if (failed.Count > 0)
                MessageBox.Show(this, string.Join(", ", failed) + " 연결에 실패했습니다.",
                    "로딩 타임아웃", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void StartTimer_Tick(object sender, EventArgs e)
        {
            _nLaterTime++;

            if (_nLaterTime == 1)
            {
                // 서비스 초기화는 Program.cs에서 완료
            }

            if (_nLaterTime == 2)
            {
                picBK.Hide();
                stcLable.Hide();
            }
            if (_nLaterTime == 3)
            {
                GWA.MW(this.Handle, 0, 0, 1920, 1040);
                CreateDlgs();
                _plcSafety.Start();

                BTN_MAIN.SetCheck(true);
                BTN_MAIN.Refresh();

                if (_testMainDlg != null) _testMainDlg.Show();

                Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnBenchMsgForViewSwitch);
                Broker.testBroker.Subscribe(Topics.ADAS.TogglePosition, OnAdasTogglePosition);
                Broker.HLTBroker.Subscribe(Topics.HLT.Result, OnHLTResult);

                _connectionStatusTimer = new Timer();
                _connectionStatusTimer.Interval = 1000;
                _connectionStatusTimer.Tick += OnConnectionStatusTick;
                _connectionStatusTimer.Start();

                ConnectCamerasAsync();
            }
            if (_nLaterTime > 5)
            {
                StartTimer.Stop();
            }
        }

        private void WriteLog(string msg)
        {
            _log.WriteLog(msg);
            GWA.STM(msg);
        }

        private void Frm_MainFrame_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopLoadingTimeout();
            if (_connectionStatusTimer != null)
            {
                _connectionStatusTimer.Stop();
                _connectionStatusTimer.Dispose();
                _connectionStatusTimer = null;
            }
            Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnBenchMsgForViewSwitch);
            Broker.testBroker.Unsubscribe(Topics.ADAS.TogglePosition, OnAdasTogglePosition);
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Result, OnHLTResult);

            _plcWrite.SetAutoHLTStart(false);
            _plcWrite.SetAutoADAStart(false);

            // 서비스 종료는 Program.Shutdown()에서 처리

            if (_testMainDlg != null) { _testMainDlg.Close(); _testMainDlg.Dispose(); _testMainDlg = null; }
            if (_configDlg != null) { _configDlg.Close(); _configDlg.Dispose(); _configDlg = null; }
            if (_calibrationDlg != null) { _calibrationDlg.Close(); _calibrationDlg.Dispose(); _calibrationDlg = null; }
            if (_PLCIODlg != null) { _PLCIODlg.Close(); _PLCIODlg.Dispose(); _PLCIODlg = null; }
            if (_NoticeDlg != null) { _NoticeDlg.Close(); _NoticeDlg.Dispose(); _NoticeDlg = null; }
            if (workerDlg != null) { workerDlg.Close(); workerDlg.Dispose(); workerDlg = null; }
            if (adasDlg != null) { adasDlg.Close(); adasDlg.Dispose(); adasDlg = null; }
            if (noticeDlg != null) { noticeDlg.Close(); noticeDlg.Dispose(); noticeDlg = null; }
            if (_hltAlignDlg != null) { _hltAlignDlg.Close(); _hltAlignDlg.Dispose(); _hltAlignDlg = null; }
            if (_hltMeasureDlg != null) { _hltMeasureDlg.Close(); _hltMeasureDlg.Dispose(); _hltMeasureDlg = null; }
            if (_cameraViewerDlg != null) { _cameraViewerDlg.Close(); _cameraViewerDlg.Dispose(); _cameraViewerDlg = null; }
            if (_resultDlg != null) { _resultDlg.Close(); _resultDlg.Dispose(); _resultDlg = null; }
            if (_hltResultDlg != null) { _hltResultDlg.Close(); _hltResultDlg.Dispose(); _hltResultDlg = null; }
        }

        private void CreateDlgs()
        {
            _testMainDlg = new Frm_TestMain();
            _testMainDlg.TopLevel = false;
            this.Controls.Add(_testMainDlg);
            _testMainDlg.StartPosition = FormStartPosition.Manual;
            _testMainDlg.Location = new Point(130, 20);
            _testMainDlg.Width = Constants.SubViewWidth;
            _testMainDlg.Height = Constants.SubViewHeight;

            _configDlg = new Frm_Config();
            _configDlg.TopLevel = false;
            this.Controls.Add(_configDlg);
            _configDlg.StartPosition = FormStartPosition.Manual;
            _configDlg.Location = new Point(130, 20);
            _configDlg.Width = Constants.SubViewWidth;
            _configDlg.Height = Constants.SubViewHeight;

            _PLCIODlg = new Frm_PLC();
            _PLCIODlg.TopLevel = false;
            this.Controls.Add(_PLCIODlg);
            _PLCIODlg.StartPosition = FormStartPosition.Manual;
            _PLCIODlg.Location = new Point(130, 20);
            _PLCIODlg.Width = Constants.SubViewWidth;
            _PLCIODlg.Height = Constants.SubViewHeight;

            _calibrationDlg = new Frm_Calibration();
            _calibrationDlg.TopLevel = false;
            this.Controls.Add(_calibrationDlg);
            _calibrationDlg.StartPosition = FormStartPosition.Manual;
            _calibrationDlg.Location = new Point(130, 20);
            _calibrationDlg.Width = Constants.SubViewWidth;
            _calibrationDlg.Height = Constants.SubViewHeight;

            workerDlg = new Frm_Worker();
            workerDlg.StartPosition = FormStartPosition.Manual;
            workerDlg.Location = new Point(1920, 0);
            workerDlg.Width = Constants.WorkerViewWidth;
            workerDlg.Height = Constants.WorkerViewHeight;
            workerDlg.Show();

            adasDlg = new Frm_WorkerAdas();
            adasDlg.StartPosition = FormStartPosition.Manual;
            adasDlg.Location = new Point(1920 * 2, 0);
            adasDlg.Width = Constants.WorkerViewWidth;
            adasDlg.Height = Constants.WorkerViewHeight;

            noticeDlg = new Frm_Notice();
            noticeDlg.StartPosition = FormStartPosition.Manual;
            noticeDlg.Location = new Point(1920 * 2, 0);
            noticeDlg.Width = Constants.WorkerViewWidth;
            noticeDlg.Height = Constants.WorkerViewHeight;
            noticeDlg.Show();

            _hltAlignDlg = new Frm_HLTViewAlign();
            _hltAlignDlg.TopLevel = false;
            this.Controls.Add(_hltAlignDlg);
            _hltAlignDlg.StartPosition = FormStartPosition.Manual;
            _hltAlignDlg.Location = new Point(130, 20);
            _hltAlignDlg.Width = Constants.SubViewWidth;
            _hltAlignDlg.Height = Constants.SubViewHeight;

            _hltMeasureDlg = new Frm_HLTViewMeasure();
            _hltMeasureDlg.TopLevel = false;
            this.Controls.Add(_hltMeasureDlg);
            _hltMeasureDlg.StartPosition = FormStartPosition.Manual;
            _hltMeasureDlg.Location = new Point(130, 20);
            _hltMeasureDlg.Width = Constants.SubViewWidth;
            _hltMeasureDlg.Height = Constants.SubViewHeight;
            //_hltMeasureDlg.Show();
            //_hltMeasureDlg.Hide();

            _cameraViewerDlg = new Frm_CameraViewer();
            _cameraViewerDlg.TopLevel = false;
            this.Controls.Add(_cameraViewerDlg);
            _cameraViewerDlg.StartPosition = FormStartPosition.Manual;
            _cameraViewerDlg.Location = new Point(130, 20);
            _cameraViewerDlg.Width = Constants.SubViewWidth;
            _cameraViewerDlg.Height = Constants.SubViewHeight;

            _resultDlg = new Frm_Result();
            _resultDlg.TopLevel = false;
            this.Controls.Add(_resultDlg);
            _resultDlg.StartPosition = FormStartPosition.Manual;
            _resultDlg.Location = new Point(130, 20);
            _resultDlg.Width = Constants.SubViewWidth;
            _resultDlg.Height = Constants.SubViewHeight;

            _hltResultDlg = new Frm_HLTResult();
            _hltResultDlg.TopLevel = false;
            _hltResultDlg.FormBorderStyle = FormBorderStyle.None;
            this.Controls.Add(_hltResultDlg);
            _hltResultDlg.StartPosition = FormStartPosition.Manual;
            _hltResultDlg.Location = new Point(130, 20);
            _hltResultDlg.Width = Constants.SubViewWidth;
            _hltResultDlg.Height = Constants.SubViewHeight;

            _navigator = new Navigator(HideAllSubViews);
            _navigator.AddRoute(BTN_MAIN, _testMainDlg, false);           // MAIN은 항상 접근 가능
            _navigator.AddRoute(BTN_CONFIG, _configDlg, true);             // 검사 중 잠금
            _navigator.AddRoute(BTN_IO, _PLCIODlg, true);                  // 검사 중 잠금
            _navigator.AddRoute(BTN_CALIBRATION, _calibrationDlg, true);   // 검사 중 잠금
            _navigator.AddRoute(BTN_HLT, _cameraViewerDlg, true);          // 검사 중 잠금
            _navigator.AddRoute(BTN_RESULT, _resultDlg, true);              // 검사 중 잠금
        }

        #region Broker: 검사 시작/완료 → 화면 전환

        private void OnStartHLT(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnStartHLT), data);
                return;
            }

            _navigator.ClearAll();
            HideAllSubViews();
            if (_hltAlignDlg != null) _hltAlignDlg.Show();
        }

        private void OnBenchMsgForViewSwitch(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnBenchMsgForViewSwitch), data);
                return;
            }

            string step = data as string;
            if (step == null) return;

            switch (step)
            {
                // 측정: Frm_HLTViewMeasure (CrossControl 포함)
                case "STEP_HLT_MEASURE":
                case "STEP_HLT_MEASURE_CHECK":
                    _lastHLTWasAlign = false;
                    if (_hltMeasureDlg != null && !_hltMeasureDlg.Visible)
                    {
                        _hltMeasureDlg.Show();
                        _hltMeasureDlg.BringToFront();
                        if (_hltAlignDlg != null) _hltAlignDlg.Hide();
                    }
                    break;

                // ADAS: TestMain
                case "STEP_ADAS_START_CYCLE":
                case "STEP_ADAS_MOVE_CHECK":
                case "STEP_ADAS_THREAD_RUN":
                case "STEP_ADAS_WAIT_END_EOL":
                case "STEP_ADAS_HOME_MOVE":
                case "STEP_ADAS_HOME_MOVE_CHECK":
                    HideAllSubViews();
                    if (adasDlg != null)
                    {
                        adasDlg.Show();
                        adasDlg.BringToFront();
                    }
                    if (_testMainDlg != null)
                    {
                        _testMainDlg.Show();
                        _testMainDlg.BringToFront();
                    }
                    break;

                // 종료: 결과 화면 유지 (HLT.Result에서 이미 표시됨)
                case "STEP_END_CYCLE":
                    _navigator.Unlock();
                    break;

                // 대기: TestMain 복귀
                case "STEP_WAIT":
                case "STEP_EMERGENCY_STOP":
                case "STEP_RESTART_WAIT":
                    _navigator.Unlock();
                    HideAllSubViews();
                    if (noticeDlg != null) noticeDlg.BringToFront();
                    if (_testMainDlg != null)
                    {
                        _testMainDlg.Show();
                        _testMainDlg.BringToFront();
                    }
                    break;

                // HLT 검사 시작 + 정대/이동/기타 모든 스텝: Frm_HLTViewAlign
                default:
                    ShowAlignView();
                    break;
            }
        }

        private void ShowAlignView()
        {
            if (_hltAlignDlg == null) return;
            HideAllSubViews();
            _hltAlignDlg.Show();
            _hltAlignDlg.BringToFront();
        }

        private void OnHLTResult(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnHLTResult), data);
                return;
            }

            if (!(data is HltResultMessage)) return;
            HltResultMessage msg = (HltResultMessage)data;

            if (msg.Show && _hltResultDlg != null)
            {
                _hltResultDlg.ShowReport(msg.Result);
                HideAllSubViews();
                _hltResultDlg.Show();
                _hltResultDlg.BringToFront();
            }
        }

        #endregion

        private void OnConnectionStatusTick(object sender, EventArgs e)
        {
            bool plcOK = _plcRead != null && _plcRead.IsConnected;
            UpdateConnectionLabel(BTN_PLC, plcOK);

            bool ecuOK = _clientSocket != null && _clientSocket.IsConnected();
            UpdateConnectionLabel(BTN_ECU, ecuOK);

            bool alignCamOK = _hlt != null && _hlt.IsAlignmentCameraConnected;
            UpdateConnectionLabel(BTN_CAM_ALIGN, alignCamOK);

            bool measureCamOK = _hlt != null && _hlt.IsMeasurementCameraConnected;
            UpdateConnectionLabel(BTN_CAM_MEASURE, measureCamOK);
        }

        private void UpdateConnectionLabel(RoundLabel label, bool connected)
        {
            Color color = connected ? ThemeManager.StatusOK : ThemeManager.StatusNG;
            if (label.BackColor == color) return;
            label.BackColor = color;
            label.BackgroundColor = color;
        }

        private void OnAdasTogglePosition(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnAdasTogglePosition), data);
                return;
            }
            if (adasDlg == null) return;

            _adasOnMonitor3 = !_adasOnMonitor3;
            adasDlg.Location = _adasOnMonitor3
                ? new Point(1920 * 2, 0)
                : new Point(1920, 0);
        }

        private void HideAllSubViews()
        {
            if (_testMainDlg != null) _testMainDlg.Hide();
            if (_configDlg != null) _configDlg.Hide();
            if (_PLCIODlg != null) _PLCIODlg.Hide();
            if (_calibrationDlg != null) _calibrationDlg.Hide();
            if (_hltAlignDlg != null) _hltAlignDlg.Hide();
            if (_hltMeasureDlg != null) _hltMeasureDlg.Hide();
            if (_cameraViewerDlg != null) _cameraViewerDlg.Hide();
            if (_resultDlg != null) _resultDlg.Hide();
            if (_hltResultDlg != null) _hltResultDlg.Hide();
        }

        private void BTN_MAIN_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_MAIN);
            _hlt.ViewerActive = false;
        }

        private void BTN_CONFIG_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_CONFIG);
            _hlt.ViewerActive = false;
        }

        private void BTN_IO_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_IO);
            _hlt.ViewerActive = false;
        }

        private void BTN_CALIBRATION_Click(object sender, EventArgs e)
        {
            if (_hlt != null)
            {
                _hlt.LoadModel("CALIBRATOR");
            }

            _navigator.Navigate(BTN_CALIBRATION);
            _hlt.ViewerActive = false;
        }

        private void BTN_HLT_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_HLT);
        }

        private void BTN_RESULT_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_RESULT);
            _hlt.ViewerActive = false;
        }

        private void BTN_ECU_Click(object sender, EventArgs e)
        {
        }


        private void BTN_NOTICE_SHOW_Click(object sender, EventArgs e)
        {
            var result = new HltResult
            {
                TestNo = "T0001", Vin = "VIN-0001", Model = "KINT",
                HeightL = "453", HeightR = "111",
                TestDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                LowLCd = "47800", LowLCdPan = "OK",
                LowLUd = "하19.4", LowLUdPan = "OK",
                LowLLr = "좌30.7", LowLLrPan = "OK",
                LowRCd = "48200", LowRCdPan = "OK",
                LowRUd = "하19.4", LowRUdPan = "OK",
                LowRLr = "좌30.7", LowRLrPan = "OK",
                LowTotalPan = "OK", TotalPan = "OK"
            };

            _clientSocket.SendResult(result, "LOW");
            GWA.STM("[테스트] 더미 결과 전송 완료");
            Console.WriteLine("[테스트] 더미 결과 전송 완료");
        }

        private void BTN_NOTICE_HIDE_Click(object sender, EventArgs e)
        {
            Broker.NoticeHide("", "", "", false);
        }

        private bool _noticeOnMonitor2 = false;
        private void BTN_NOTICE_TOGGLE_Click(object sender, EventArgs e)
        {
            if (noticeDlg == null) return;
            _noticeOnMonitor2 = !_noticeOnMonitor2;
            noticeDlg.Location = _noticeOnMonitor2
                ? new Point(1920, 0)
                : new Point(1920 * 2, 0);
            BTN_NOTICE_TOGGLE.Text = _noticeOnMonitor2 ? "Notice M3" : "Notice M2";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F7)
            {
                OpenDevSettings();
                return true;
            }
            if (keyData == Keys.F9)
            {
                OpenAdminModel();
                return true;
            }
            if (keyData == Keys.F10)
            {
                OpenRunTarget();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private Frm_DevSettings _devSettingsDlg;
        private AdminModel    _adminModelDlg;
        private Frm_RunTarget _runTargetDlg;

        private void OpenDevSettings()
        {
            if (_devSettingsDlg != null && !_devSettingsDlg.IsDisposed)
            {
                _devSettingsDlg.BringToFront();
                return;
            }

            if (!Frm_DevSettings.ShowPasswordDialog()) return;

            _devSettingsDlg = new Frm_DevSettings();
            _devSettingsDlg.FormClosed += (s, e) => { _devSettingsDlg = null; };
            _devSettingsDlg.Show();
        }

        private void OpenAdminModel()
        {
            if (_adminModelDlg != null && !_adminModelDlg.IsDisposed)
            {
                _adminModelDlg.BringToFront();
                return;
            }

            string modelName = _hlt?.CurrentModel.Meta.ModelName ?? "";
            _adminModelDlg = new AdminModel();
            _adminModelDlg.ModelName = modelName;
            _adminModelDlg.FormClosed += (s, e) => { _adminModelDlg = null; };
            _adminModelDlg.Show();
        }

        private void OpenRunTarget()
        {
            string modelName = _hlt?.CurrentModel.Meta.ModelName ?? "";
            if (string.IsNullOrWhiteSpace(modelName))
            {
                MessageBox.Show(this, "로드된 모델이 없습니다.", "알림",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_runTargetDlg != null && !_runTargetDlg.IsDisposed)
            {
                _runTargetDlg.BringToFront();
                return;
            }

            _runTargetDlg = new Frm_RunTarget();
            _runTargetDlg.FormClosed += (s, e) => { _runTargetDlg = null; };
            _runTargetDlg.Show();
        }
    }
}
