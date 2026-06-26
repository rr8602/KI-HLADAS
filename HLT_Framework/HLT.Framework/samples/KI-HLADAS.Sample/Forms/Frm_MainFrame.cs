using System;
using System.Drawing;
using System.Windows.Forms;
using HLT.Framework.Controller;
using HLT.Framework.Core;
using HLT.Framework.Data;
using HLT.Framework.Helpers;
using HLT.Framework.ImageProcessing;
using HLT.Framework.UI;

namespace KI_HLADAS.Sample.Forms
{
    public partial class Frm_MainFrame : Form
    {
        private HLTController _controller;
        private HLTDatabase _database;
        private HLTDataManager _dataManager;
        private TestThread _testThread;

        private Frm_TestMain _frmTestMain;
        private Frm_HLTView _frmHLTView;
        private Frm_Config _frmConfig;

        private Form _activeChild;
        private Button _activeButton;

        public Frm_MainFrame()
        {
            InitializeComponent();
            InitFramework();
            CreateChildForms();
            SubscribeBroker();
            ShowChild(_frmTestMain, btnTest);
        }

        private void InitFramework()
        {
            string appPath = Application.StartupPath;
            string dbPath = System.IO.Path.Combine(appPath, "KI-HLT_ADAS.db");
            string dataPath = System.IO.Path.Combine(appPath, "Data");

            _database = new HLTDatabase(dbPath);
            _dataManager = new HLTDataManager(dataPath);

            try { _dataManager.LoadAll(); }
            catch { }

            _controller = new HLTController(
                aligner: new HeadlampAligner(),
                analyzer: new HeadlampAnalyzer(),
                judgmentEngine: new JudgmentEngine(),
                dataStore: _database,
                dataManager: _dataManager);

            _controller.Initialize(dataPath);

            _controller.ErrorOccurred += (msg) =>
            {
                if (InvokeRequired)
                    BeginInvoke(new Action(() => UpdateStatus(msg, Color.Red)));
                else
                    UpdateStatus(msg, Color.Red);
            };

            _controller.InspectionStateChanged += (state) =>
            {
                if (InvokeRequired)
                    BeginInvoke(new Action(() => OnStateChanged(state)));
                else
                    OnStateChanged(state);
            };

            _testThread = new TestThread(_controller);
        }

        private void CreateChildForms()
        {
            _frmTestMain = new Frm_TestMain(_controller, _testThread, _database, _dataManager);
            _frmHLTView = new Frm_HLTView(_controller);
            _frmConfig = new Frm_Config(_database, _dataManager);

            SetupChildForm(_frmTestMain);
            SetupChildForm(_frmHLTView);
            SetupChildForm(_frmConfig);
        }

        private void SetupChildForm(Form form)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContent.Controls.Add(form);
        }

        private void ShowChild(Form child, Button button)
        {
            if (_activeChild == child) return;

            if (_activeChild != null)
                _activeChild.Hide();

            if (_activeButton != null)
                _activeButton.BackColor = Color.FromArgb(60, 60, 70);

            _activeChild = child;
            _activeButton = button;

            button.BackColor = Color.FromArgb(0, 122, 204);
            child.Show();
            child.BringToFront();
        }

        private void SubscribeBroker()
        {
            Broker.testBroker.Subscribe(Topics.Test.ProcessMsg, OnProcessMessage);
        }

        private void OnProcessMessage(object data)
        {
            string msg = data as string;
            if (msg == null) return;

            if (InvokeRequired)
                BeginInvoke(new Action(() => UpdateStatus(msg, Color.LightGray)));
            else
                UpdateStatus(msg, Color.LightGray);
        }

        private void OnStateChanged(InspectionState state)
        {
            switch (state)
            {
                case InspectionState.Idle:
                    UpdateStatus("대기 중", Color.LightGreen);
                    break;
                case InspectionState.Aligning:
                    UpdateStatus("정대 중...", Color.Yellow);
                    break;
                case InspectionState.Measuring:
                    UpdateStatus("측정 중...", Color.Cyan);
                    break;
                case InspectionState.MeasurementComplete:
                    UpdateStatus("측정 완료", Color.LightGreen);
                    break;
            }
        }

        private void UpdateStatus(string text, Color color)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = color;
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            ShowChild(_frmTestMain, btnTest);
        }

        private void btnHLT_Click(object sender, EventArgs e)
        {
            ShowChild(_frmHLTView, btnHLT);
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            ShowChild(_frmConfig, btnConfig);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_testThread != null && _testThread.IsRunning)
                _testThread.Cancel();

            Broker.testBroker.Unsubscribe(Topics.Test.ProcessMsg, OnProcessMessage);

            if (_controller != null)
                _controller.Dispose();

            if (_database != null)
                _database.Dispose();

            base.OnFormClosing(e);
        }
    }
}
