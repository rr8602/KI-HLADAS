using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.Messaging;
using KI_HLADAS.PLC;

namespace KI_HLADAS
{
    public partial class Frm_Notice : Form
    {
        private readonly PLCRead _plcRead;
        private Timer _plcStatusTimer;
        private Label _lblModelName;
        private Label _lblLoading;
        private string _currentModel = "";
        private bool _isTesting;

        public Frm_Notice()
            : this(Program.Services.GetService<PLCRead>()) { }

        public Frm_Notice(PLCRead plcRead)
        {
            InitializeComponent();
            _plcRead = plcRead;
            CreateLoadingLabel();
            Broker.noticeBroker.Subscribe(Topics.Notice, UpdateNotice);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_CAPTION = 0x00C00000;
                CreateParams cp = base.CreateParams;
                cp.Style &= ~WS_CAPTION;
                return cp;
            }
        }

        private void Frm_Notice_Load(object sender, EventArgs e)
        {
            Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnBenchMsg);
            Broker.testBroker.Subscribe(Topics.Test.ModelMsg, OnModelMsg);
            Broker.testBroker.Subscribe(Topics.LoadingTimeout, OnLoadingTimeout);

            _lblModelName = new Label();
            _lblModelName.Font = new Font("맑은 고딕", 60F, FontStyle.Bold);
            _lblModelName.ForeColor = Color.White;
            _lblModelName.BackColor = Color.FromArgb(25, 135, 84);
            _lblModelName.TextAlign = ContentAlignment.MiddleCenter;
            _lblModelName.Dock = DockStyle.Fill;
            _lblModelName.Visible = false;
            tableLayout.Controls.Add(_lblModelName, 0, 2);

            _plcStatusTimer = new Timer();
            _plcStatusTimer.Interval = 500;
            _plcStatusTimer.Tick += OnPLCStatusTick;
            _plcStatusTimer.Start();
        }

        private void OnPLCStatusTick(object sender, EventArgs e)
        {
            if (_plcRead == null) return;

            UpdateButtonColor(btnHLTHome, IsHLTHomePosition());
            UpdateButtonColor(btnADASHome, IsADASHomePosition());
            UpdateButtonColor(btnAuto, _plcRead.IsAutoMode());
            UpdateButtonColor(btnEmergency, !_plcRead.IsEmergencyStop());
        }

        private bool IsHLTHomePosition()
        {
            var plc = _plcRead;
            return plc.Is1XZeroPosition() && plc.Is2ZZeroPosition() && plc.Is3YZeroPosition();
        }

        private bool IsADASHomePosition()
        {
            var plc = _plcRead;
            return plc.Is4XZeroPosition() && plc.Is5ZZeroPosition() && plc.Is6YZeroPosition();
        }

        private void UpdateButtonColor(CButton btn, bool isOK)
        {
            Color color = isOK ? ThemeManager.StatusOK : ThemeManager.StatusNG;
            if (btn.BackColor == color) return;
            btn.BackColor = color;
            btn.DisabledBackColor = color;
        }

        private void UpdateNotice(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(UpdateNotice), data);
                return;
            }

            var msg = (NoticeMessage)data;

            // btnTestNo: 접수번호 (없으면 "-")
            btnTestNo.Text = string.IsNullOrEmpty(msg.Top) ? "-" : msg.Top;
            Color topColor = msg.IsRed ? ThemeManager.StatusNG : ThemeManager.StatusOK;
            btnTestNo.BackColor = topColor;
            btnTestNo.DisabledBackColor = topColor;
            btnTestNo.ForeColor = Color.White;
            btnTestNo.DisabledForeColor = Color.White;

            // btnBody: 프로세스 메시지 + 복구 안내
            if (!string.IsNullOrEmpty(msg.Body))
            {
                string body = msg.Body;
                if (!string.IsNullOrEmpty(msg.Bottom))
                    body += "\n" + msg.Bottom;
                btnBody.Text = WrapIfTooWide(body, btnBody.Font, btnBody.Width);
            }
            else
            {
                btnBody.Text = "대기";
            }

            // 에러 발생 시 최상단으로 (검사 중이 아닐 때만 모델명 숨김)
            if (msg.IsRed)
            {
                if (!_isTesting)
                    HideModelLabel();
                this.BringToFront();
            }
        }

        private string WrapIfTooWide(string text, Font font, int maxWidth)
        {
            if (string.IsNullOrEmpty(text) || text.Contains("\n")) return text;
            int textWidth = TextRenderer.MeasureText(text, font).Width;
            if (textWidth <= maxWidth) return text;

            // 중간 지점 공백에서 줄바꿈
            int mid = text.Length / 2;
            int bestPos = -1;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == ' ' && Math.Abs(i - mid) < Math.Abs(bestPos - mid))
                    bestPos = i;
            }
            if (bestPos > 0)
                return text.Substring(0, bestPos) + "\n" + text.Substring(bestPos + 1);
            return text;
        }

        private void OnModelMsg(object data)
        {
            string model = data as string;
            if (model != null) _currentModel = model;
        }

        private void OnBenchMsg(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnBenchMsg), data);
                return;
            }

            string step = data as string;
            if (step == null) return;

            switch (step)
            {
                case "STEP_START_CYCLE":
                    ShowModelLabel();
                    break;
                case "STEP_WAIT":
                case "STEP_END_CYCLE":
                case "STEP_EMERGENCY_STOP":
                    HideModelLabel();
                    break;
            }
        }

        private void ShowModelLabel()
        {
            _isTesting = true;
            _lblModelName.Text = _currentModel;
            panelBottom.Visible = false;
            _lblModelName.Visible = true;
        }

        private void HideModelLabel()
        {
            _isTesting = false;
            _lblModelName.Visible = false;
            panelBottom.Visible = true;
        }

        private void CreateLoadingLabel()
        {
            _lblLoading = new Label();
            _lblLoading.Text = "시스템 로딩중...";
            _lblLoading.Font = new Font("맑은 고딕", 48f, FontStyle.Bold);
            _lblLoading.ForeColor = Color.White;
            _lblLoading.BackColor = Color.FromArgb(20, 20, 20);
            _lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            _lblLoading.Dock = DockStyle.Fill;
            this.Controls.Add(_lblLoading);
            _lblLoading.BringToFront();
        }

        private void HideLoadingLabel()
        {
            if (_lblLoading == null) return;
            if (this.InvokeRequired) { this.BeginInvoke(new Action(HideLoadingLabel)); return; }
            _lblLoading.Visible = false;
        }

        private void OnLoadingTimeout(object data)
        {
            HideLoadingLabel();
        }

        private void Frm_Notice_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_plcStatusTimer != null)
            {
                _plcStatusTimer.Stop();
                _plcStatusTimer.Dispose();
                _plcStatusTimer = null;
            }
            Broker.noticeBroker.Unsubscribe(Topics.Notice, UpdateNotice);
            Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnBenchMsg);
            Broker.testBroker.Unsubscribe(Topics.Test.ModelMsg, OnModelMsg);
            Broker.testBroker.Unsubscribe(Topics.LoadingTimeout, OnLoadingTimeout);
        }
    }
}
