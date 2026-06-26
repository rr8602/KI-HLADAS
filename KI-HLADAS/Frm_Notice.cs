using System;
using System.Drawing;
using System.Windows.Forms;

namespace KI_HLADAS
{
    public partial class Frm_Notice : Form
    {
        GlobalClass _GV = GlobalClass.Instance;

        public Frm_Notice()
        {
            InitializeComponent();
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
        }

        private void UpdateNotice(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(UpdateNotice), data);
                return;
            }

            NOTICE_MSG msg = (NOTICE_MSG)data;

            // btnTop: 비상정지 상태
            btnTop.Text = msg.Top;
            if (msg.bRed)
            {
                btnTop.BackColor = ThemeManager.StatusNG;
                btnTop.DisabledBackColor = ThemeManager.StatusNG;
            }
            else
            {
                btnTop.BackColor = ThemeManager.StatusOK;
                btnTop.DisabledBackColor = ThemeManager.StatusOK;
            }
            btnTop.ForeColor = Color.White;
            btnTop.DisabledForeColor = Color.White;

            // btnBody: 프로세스 메시지 + 복구 안내
            if (!string.IsNullOrEmpty(msg.Body))
            {
                if (!string.IsNullOrEmpty(msg.Bottom))
                    btnBody.Text = msg.Body + "\n" + msg.Bottom;
                else
                    btnBody.Text = msg.Body;
            }

            // 홈포지션 버튼 색상
            Color homeOn = ThemeManager.StatusOK;
            Color homeOff = ThemeManager.StatusIdle;

            btnHLTHome.BackColor = msg.bHLTHome ? homeOn : homeOff;
            btnHLTHome.DisabledBackColor = msg.bHLTHome ? homeOn : homeOff;
            btnADASHome.BackColor = msg.bADASHome ? homeOn : homeOff;
            btnADASHome.DisabledBackColor = msg.bADASHome ? homeOn : homeOff;
        }

        private void Frm_Notice_FormClosing(object sender, FormClosingEventArgs e)
        {
            Broker.noticeBroker.Unsubscribe(Topics.Notice, UpdateNotice);
        }
    }
}
