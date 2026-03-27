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
        Frm_HLTView _hltViewDlg = null;

        Frm_WorkerAdas adasDlg = null;

        Frm_Result _resultDlg = null;

        int _nLaterTime = 0;
        private Timer StartTimer;

        public Frm_MainFrame()
        {
            InitializeComponent();
        }

        private void Frm_MainFrame_Load(object sender, EventArgs e)
        {
            Hwnd.mainHwnd = this.Handle;

            StartTimer = new Timer();
            StartTimer.Interval = 500; // 1초 (ms)
            StartTimer.Tick += StartTimer_Tick;
            StartTimer.Start(); // 실행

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
            }
            if (_nLaterTime > 5)
            {
                StartTimer.Stop(); // 실행
            }
        }
        private void Frm_MainFrame_FormClosing(object sender, FormClosingEventArgs e)
        {
            _GV.ReleaseAll();


            if (_testMainDlg != null)
            {
                _testMainDlg.Close();
                _testMainDlg.Dispose();
                _testMainDlg = null;
            }
            if (_configDlg != null)
            {
                _configDlg.Close();
                _configDlg.Dispose();
                _configDlg = null;
            }
            if (_calibrationDlg != null)
            {
                _calibrationDlg.Close();
                _calibrationDlg.Dispose();
                _calibrationDlg = null;
            }
            if (_PLCIODlg != null)
            {
                _PLCIODlg.Close();
                _PLCIODlg.Dispose();
                _PLCIODlg = null;
            }
            if (_NoticeDlg != null)
            {
                _NoticeDlg.Close();
                _NoticeDlg.Dispose();
                _NoticeDlg = null;
            }
            if (workerDlg != null)
            {
                workerDlg.Close();
                workerDlg.Dispose();
                workerDlg = null;
            }
            if (adasDlg != null)
            {
                adasDlg.Close();
                adasDlg.Dispose();
                adasDlg = null;
            }
            if (noticeDlg != null)
            {
                noticeDlg.Close();
                noticeDlg.Dispose();
                noticeDlg = null;
            }
            if (_hltViewDlg != null)
            {
                _hltViewDlg.Close();
                _hltViewDlg.Dispose();
                _hltViewDlg = null;
            }
            if (_resultDlg != null)
            {
                _resultDlg.Close();
                _resultDlg.Dispose();
                _resultDlg = null;
            }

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
            adasDlg.Location = new Point(1920 * 2, 0);
            adasDlg.Width = Constants.WorkerViewWidth;
            adasDlg.Height = Constants.WorkerViewHeight;

            adasDlg.Show();



            noticeDlg = new Frm_Notice();
            noticeDlg.StartPosition = FormStartPosition.Manual;
            noticeDlg.Location = new Point(1920, 0);

            noticeDlg.Width = Constants.WorkerViewWidth;
            noticeDlg.Height = Constants.WorkerViewHeight;
            noticeDlg.Hide();

            _hltViewDlg = new Frm_HLTView();
            _hltViewDlg.TopLevel = false;
            this.Controls.Add(_hltViewDlg);
            _hltViewDlg.StartPosition = FormStartPosition.Manual;
            _hltViewDlg.Location = new Point(130, 20);
            _hltViewDlg.Width = Constants.SubViewWidth;
            _hltViewDlg.Height = Constants.SubViewHeight;

            _resultDlg = new Frm_Result();
            _resultDlg.TopLevel = false;
            this.Controls.Add(_resultDlg);
            _resultDlg.StartPosition = FormStartPosition.Manual;
            _resultDlg.Location = new Point(130, 20);
            _resultDlg.Width = Constants.SubViewWidth;
            _resultDlg.Height = Constants.SubViewHeight;


        }

        private void BTN_MAIN_Click(object sender, EventArgs e)
        {
            BTN_MAIN.SetCheck(true);
            BTN_CONFIG.SetCheck(false);
            BTN_IO.SetCheck(false);
            BTN_CALIBRATION.SetCheck(false);
            BTN_HLT.SetCheck(false);
            BTN_RESULT.SetCheck(false);

            if (_testMainDlg != null) _testMainDlg.Show();
            if (_configDlg != null) _configDlg.Hide();
            if (_PLCIODlg != null) _PLCIODlg.Hide();
            if (_calibrationDlg != null) _calibrationDlg.Hide();
            if (_hltViewDlg != null) _hltViewDlg.Hide();

        }

        private void BTN_CONFIG_Click(object sender, EventArgs e)
        {
            BTN_MAIN.SetCheck(false);
            BTN_CONFIG.SetCheck(true);
            BTN_IO.SetCheck(false);
            BTN_CALIBRATION.SetCheck(false);
            BTN_HLT.SetCheck(false);
            BTN_RESULT.SetCheck(false);

            if (_testMainDlg != null) _testMainDlg.Hide();
            if (_configDlg != null) _configDlg.Show();
            if (_PLCIODlg != null) _PLCIODlg.Hide();
            if (_calibrationDlg != null) _calibrationDlg.Hide();
            if (_hltViewDlg != null) _hltViewDlg.Hide();

        }

        private void BTN_IO_Click(object sender, EventArgs e)
        {
            BTN_MAIN.SetCheck(false);
            BTN_CONFIG.SetCheck(false);
            BTN_IO.SetCheck(true);
            BTN_CALIBRATION.SetCheck(false);
            BTN_HLT.SetCheck(false);
            BTN_RESULT.SetCheck(false);

            if (_testMainDlg != null) _testMainDlg.Hide();
            if (_configDlg != null) _configDlg.Hide();
            if (_PLCIODlg != null) _PLCIODlg.Show();
            if (_calibrationDlg != null) _calibrationDlg.Hide();
            if (_hltViewDlg != null) _hltViewDlg.Hide();
            if (_resultDlg != null) _resultDlg.Hide();

        }

        private void BTN_CALIBRATION_Click(object sender, EventArgs e)
        {
            BTN_MAIN.SetCheck(false);
            BTN_CONFIG.SetCheck(false);
            BTN_IO.SetCheck(false);
            BTN_CALIBRATION.SetCheck(true);
            BTN_HLT.SetCheck(false);
            BTN_RESULT.SetCheck(false);

            if (_testMainDlg != null) _testMainDlg.Hide();
            if (_configDlg != null) _configDlg.Hide();
            if (_PLCIODlg != null) _PLCIODlg.Hide();
            if (_calibrationDlg != null) _calibrationDlg.Show();
            if (_hltViewDlg != null) _hltViewDlg.Hide();
            if (_resultDlg != null) _resultDlg.Hide();
        }

        private void BTN_HLT_Click(object sender, EventArgs e)
        {
            BTN_MAIN.SetCheck(false);
            BTN_CONFIG.SetCheck(false);
            BTN_IO.SetCheck(false);
            BTN_CALIBRATION.SetCheck(false);
            BTN_HLT.SetCheck(true);
            BTN_RESULT.SetCheck(false);

            if (_testMainDlg != null) _testMainDlg.Hide();
            if (_configDlg != null) _configDlg.Hide();
            if (_PLCIODlg != null) _PLCIODlg.Hide();
            if (_calibrationDlg != null) _calibrationDlg.Hide();
            if (_hltViewDlg != null) _hltViewDlg.Show();
            if (_resultDlg != null) _resultDlg.Hide();
        }
        private void BTN_RESULT_Click(object sender, EventArgs e)
        {
            BTN_MAIN.SetCheck(false);
            BTN_CONFIG.SetCheck(false);
            BTN_IO.SetCheck(false);
            BTN_CALIBRATION.SetCheck(false);
            BTN_HLT.SetCheck(false);
            BTN_RESULT.SetCheck(true);



            if (_testMainDlg != null) _testMainDlg.Hide();
            if (_configDlg != null) _configDlg.Hide();
            if (_PLCIODlg != null) _PLCIODlg.Hide();
            if (_calibrationDlg != null) _calibrationDlg.Hide();
            if (_hltViewDlg != null) _hltViewDlg.Hide();
            if (_resultDlg != null) _resultDlg.Show();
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
            Broker.NoticeShow("NOTICE TOP", "NOTICE BODY", "NOTICE Bottom", false);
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
            // 이미 열려있으면 앞으로 가져오기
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