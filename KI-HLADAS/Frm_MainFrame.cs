using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;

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

        GlobalClass _GV = GlobalClass.Instance;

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

        Navigator _navigator;

        int _nLaterTime = 0;
        private Timer StartTimer;

        public Frm_MainFrame()
        {
            InitializeComponent();
        }

        private void Frm_MainFrame_Load(object sender, EventArgs e)
        {
            int alignIdx = IDSCamera.FindCameraIndexBySerialNumber(_GV.ALIGN_CAMERA_SN);
            int measureIdx = IDSCamera.FindCameraIndexBySerialNumber(_GV.MEASURE_CAMERA_SN);
            //alignIdx = 2;
            //measureIdx = 1;

            Hwnd.mainHwnd = this.Handle;

            ThemeManager.Apply(this);

            // DB는 _GV.DBController에서 통합 관리

            StartTimer = new Timer();
            StartTimer.Interval = 500;
            StartTimer.Tick += StartTimer_Tick;
            StartTimer.Start();

            if (!_GV.HLTController.IsMeasurementCameraConnected && measureIdx >= 0)
            {
                _GV.HLTController.ConnectMeasurementCamera(measureIdx);

                if (_GV.HLTController.IsMeasurementCameraConnected)
                    _GV.WriteLog("측정 카메라 연결");
            }

            if (!_GV.HLTController.IsAlignmentCameraConnected && alignIdx >= 0)
            {
                _GV.HLTController.ConnectAlignmentCamera(alignIdx);

                if (_GV.HLTController.IsAlignmentCameraConnected)
                    _GV.WriteLog("정대 카메라 연결");
            }

            // 두 카메라 모두 시작 (프로그램 종료까지 유지)
            if (!_GV.HLTController.IsAlignmentRunning)
                _GV.HLTController.StartAlignment();
            if (!_GV.HLTController.IsMeasurementRunning)
                _GV.HLTController.StartMeasurement();
        }

        private void StartTimer_Tick(object sender, EventArgs e)
        {
            _nLaterTime++;

            if (_nLaterTime == 1)
            {
                _GV.Create();
                _GV.WriteLog("=====================================");
                _GV.WriteLog("START PROGRAM");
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

                BTN_MAIN.SetCheck(true);
                BTN_MAIN.Refresh();

                if (_testMainDlg != null) _testMainDlg.Show();

                Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnBenchMsgForViewSwitch);
            }
            if (_nLaterTime > 5)
            {
                StartTimer.Stop();
            }
        }

        private void Frm_MainFrame_FormClosing(object sender, FormClosingEventArgs e)
        {
            Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnBenchMsgForViewSwitch);

            _GV.PLCRead.SetAutoHLTStart(false);
            _GV.PLCRead.SetAutoADAStart(false);

            _GV.ReleaseAll();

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

            Hwnd.workerHwnd = workerDlg.Handle;

            adasDlg = new Frm_WorkerAdas();
            adasDlg.StartPosition = FormStartPosition.Manual;
            adasDlg.Location = new Point(1920 * 2 - 100, 0);
            adasDlg.Width = Constants.WorkerViewWidth;
            adasDlg.Height = Constants.WorkerViewHeight;
            adasDlg.Show();

            noticeDlg = new Frm_Notice();
            noticeDlg.StartPosition = FormStartPosition.Manual;
            noticeDlg.Location = new Point(1920, 0);
            noticeDlg.Width = Constants.WorkerViewWidth;
            noticeDlg.Height = Constants.WorkerViewHeight;
            //noticeDlg.Show();
            noticeDlg.Hide();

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
                case "STEP_HLT_HOME_MOVE":
                case "STEP_HLT_HOME_MOVE_CHECK":
                case "STEP_HLT_MOVE":
                case "STEP_HLT_MOVE_CHECK":
                case "STEP_HLT_MOVE_ALIGN":
                case "STEP_HLT_MOVE_ALIGN_CHECK":
                    if (_hltAlignDlg != null && !_hltAlignDlg.Visible)
                    {
                        _hltAlignDlg.Show();
                        _hltAlignDlg.BringToFront();
                        if (_hltMeasureDlg != null) _hltMeasureDlg.Hide();
                    }
                    break;

                case "STEP_HLT_MEASURE":
                case "STEP_HLT_MEASURE_CHECK":
                    if (_hltMeasureDlg != null && !_hltMeasureDlg.Visible)
                    {
                        _hltMeasureDlg.Show();
                        _hltMeasureDlg.BringToFront();
                        if (_hltAlignDlg != null) _hltAlignDlg.Hide();
                    }
                    break;

                case "STEP_ADAS_START_CYCLE":
                case "STEP_ADAS_MOVE_CHECK":
                case "STEP_ADAS_THREAD_RUN":
                case "STEP_ADAS_WAIT_END_EOL":
                case "STEP_ADAS_HOME_MOVE":
                case "STEP_ADAS_HOME_MOVE_CHECK":
                    HideAllSubViews();
                    if (_testMainDlg != null)
                    {
                        _testMainDlg.Show();
                        _testMainDlg.BringToFront();
                    }
                    break;

                case "STEP_SAVE_DATA":
                    HideAllSubViews();
                    if (_hltMeasureDlg != null)
                    {
                        _hltMeasureDlg.Show();
                        _hltMeasureDlg.BringToFront();
                    }
                    break;

                case "STEP_END_CYCLE":
                case "STEP_WAIT":
                case "STEP_EMERGENCY_STOP":
                    _navigator.Unlock();
                    HideAllSubViews();
                    if (_testMainDlg != null)
                    {
                        _testMainDlg.Show();
                        _testMainDlg.BringToFront();
                    }
                    break;
            }
        }

        #endregion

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
        }

        private void BTN_MAIN_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_MAIN);
            _GV._vStart = false;
        }

        private void BTN_CONFIG_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_CONFIG);
            _GV._vStart = false;
        }

        private void BTN_IO_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_IO);
            _GV._vStart = false;
        }

        private void BTN_CALIBRATION_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_CALIBRATION);
            _GV._vStart = false;
        }

        private void BTN_HLT_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_HLT);
        }

        private void BTN_RESULT_Click(object sender, EventArgs e)
        {
            _navigator.Navigate(BTN_RESULT);
            _GV._vStart = false;
        }

        private void BTN_ECU_Click(object sender, EventArgs e)
        {
        }

        private void BTN_READY_Click(object sender, EventArgs e)
        {
            Frm_Virtual virtualDlg = new Frm_Virtual();
            virtualDlg.Show();
        }

        private void BTN_NOTICE_SHOW_Click(object sender, EventArgs e)
        {
            DB_RESULT result = new DB_RESULT();
            result.TEST_NO = "T0001";
            result.VIN = "VIN-0001";
            result.MODEL = "KINT";
            result.BEAM_TYPE = "LOW";
            result.TYPE = "하향";
            result.TOTALPAN = "OK";
            result.HEIGHT_L = "453";
            result.HEIGHT_R = "111";
            result.TEST_DATE = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            result.L_CD = "47800";
            result.L_CD_PAN = "OK";
            result.L_UD = "하19.4";
            result.L_UD_PAN = "OK";
            result.L_LR = "좌30.7";
            result.L_LR_PAN = "OK";
            result.R_CD = "48200";
            result.R_CD_PAN = "OK";
            result.R_UD = "하19.4";
            result.R_UD_PAN = "OK";
            result.R_LR = "좌30.7";
            result.R_LR_PAN = "OK";

            _GV._clientSocket.SendResult(result);
            GWA.STM("[테스트] 더미 결과 전송 완료");
            Console.WriteLine("[테스트] 더미 결과 전송 완료");
        }

        private void BTN_NOTICE_HIDE_Click(object sender, EventArgs e)
        {
            Broker.NoticeHide("", "", "", false);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Shift | Keys.D))
            {
                OpenDevSettings();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private Frm_DevSettings _devSettingsDlg;

        private void OpenDevSettings()
        {
            if (_devSettingsDlg != null && !_devSettingsDlg.IsDisposed)
            {
                _devSettingsDlg.BringToFront();
                return;
            }

            _devSettingsDlg = new Frm_DevSettings();
            _devSettingsDlg.FormClosed += (s, e) => { _devSettingsDlg = null; };
            _devSettingsDlg.Show();
        }
    }
}
