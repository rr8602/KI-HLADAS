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
	public partial class Frm_Notice : Form
	{
		private Point mousePoint; // 현재 마우스 포인터의 좌표저장 변수 선언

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
				cp.Style &= ~WS_CAPTION; // WS_CAPTION 비트 제거 → 타이틀바 제거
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
            btnTop.Text = msg.Top;
            btnBody.Text = msg.Body;
            btnBottom.Text = msg.Bottom;
            Color txtColor = Color.White;
            if (msg.bRed)
            {
                txtColor = Color.Red;
            }
            btnTop.DisabledForeColor = txtColor;
            btnBody.DisabledForeColor = txtColor;
            btnBottom.DisabledForeColor = txtColor;

			if(msg.bShow) this.Show();
			else this.Hide();
        }

        private void Frm_Notice_MouseDown(object sender, MouseEventArgs e)
		{
			mousePoint = new Point(e.X, e.Y); //현재 마우스 좌표 저장
		}

		private void Frm_Notice_MouseMove(object sender, MouseEventArgs e)
		{
			if ((e.Button & MouseButtons.Left) == MouseButtons.Left) //마우스 왼쪽 클릭 시에만 실행
			{
				//폼의 위치를 드래그중인 마우스의 좌표로 이동 
				Location = new Point(Left - (mousePoint.X - e.X), Top - (mousePoint.Y - e.Y));
			}
		}

        private void Frm_Notice_FormClosing(object sender, FormClosingEventArgs e)
        {
            Broker.noticeBroker.Unsubscribe(Topics.Notice, UpdateNotice);
        }
    }
}
