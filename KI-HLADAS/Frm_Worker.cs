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
	public partial class Frm_Worker : Form
	{
		private Point mousePoint; // 현재 마우스 포인터의 좌표저장 변수 선언

		Frm_WorkerAdas adasDlg = null;
		Frm_WorkerHLT hltDlg = null;

		public Frm_Worker()
		{
			InitializeComponent();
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
		private void Frm_Worker_MouseDown(object sender, MouseEventArgs e)
		{
			mousePoint = new Point(e.X, e.Y); //현재 마우스 좌표 저장
		}

		private void Frm_Worker_MouseMove(object sender, MouseEventArgs e)
		{
			if ((e.Button & MouseButtons.Left) == MouseButtons.Left) //마우스 왼쪽 클릭 시에만 실행
			{
				//폼의 위치를 드래그중인 마우스의 좌표로 이동 
				Location = new Point(Left - (mousePoint.X - e.X), Top - (mousePoint.Y - e.Y));
			}
		}
		private void Frm_Worker_Load(object sender, EventArgs e)
		{
			CreateDlgs();

		}

		private void CreateDlgs()
		{
			int nHltWidth = 1400;

			hltDlg = new Frm_WorkerHLT();
			hltDlg.TopLevel = false;
			this.Controls.Add(hltDlg);
			hltDlg.StartPosition = FormStartPosition.Manual;
			hltDlg.Location = new Point(15, 110);
			hltDlg.Width = nHltWidth;
			hltDlg.Height = Constants.WorkerViewHeight - 120;	//1040-120
			hltDlg.Show();



			adasDlg = new Frm_WorkerAdas();
			adasDlg.TopLevel = false;
			this.Controls.Add(adasDlg);
			adasDlg.StartPosition = FormStartPosition.Manual;
			adasDlg.Location = new Point(15 + nHltWidth + 10, 110);
			adasDlg.Width = Constants.WorkerViewWidth - nHltWidth - 50 ;
			adasDlg.Height = Constants.SubViewHeight - 300;

			adasDlg.Show();


		}


		private void Frm_Worker_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (adasDlg != null)
			{
				adasDlg.Close();
				adasDlg.Dispose();
				adasDlg = null;
			}
			if (hltDlg != null)
			{
				hltDlg.Show();
				hltDlg.Dispose();
				hltDlg = null;
			}
		}
	}
}
