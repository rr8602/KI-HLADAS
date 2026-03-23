using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KI_HLADAS
{
	public partial class Frm_Calibration : Form
	{
		Frm_CalibrationHLT hltDlg = null;
		Frm_CalibrationADAS adasDlg = null;

		// P/Invoke: 타이틀바 없는 폼 드래그 이동용
		private const int WM_NCLBUTTONDOWN = 0xA1;
		private const int HTCAPTION = 0x0002;

		[DllImport("user32.dll")]
		private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

		[DllImport("user32.dll")]
		private static extern bool ReleaseCapture();

		public Frm_Calibration()
		{
			InitializeComponent();
			this.DoubleBuffered = true;
		}

		/// <summary>
		/// panelTop을 마우스로 드래그하면 창 이동
		/// </summary>
		private void panelTop_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				ReleaseCapture();
				SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
			}
		}

		/// <summary>
		/// 닫기 버튼
		/// </summary>
		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void Frm_Calibration_Load(object sender, EventArgs e)
		{
			CreateDlgs();

			// 자식 폼 추가 후 panelTop을 Z-order 최상위로 (닫기 버튼 가림 방지)
			panelTop.BringToFront();

			hltDlg.Show();
			// Load 이벤트가 안 뜰 수 있으므로 명시적 초기화 호출
			hltDlg.InitializeIfNeeded();

			BTN_HLT.SetCheck(true);
			BTN_ADAS.SetCheck(false);
		}

		private void CreateDlgs()
		{
			// panelTop 아래 남은 영역 계산
			int topOffset = panelTop.Bottom;
			int childW = this.ClientSize.Width;
			int childH = this.ClientSize.Height - topOffset;

			// HLT 캘리브레이션 — 명시적 위치/크기 + Anchor(4방향)
			hltDlg = new Frm_CalibrationHLT();
			hltDlg.TopLevel = false;
			hltDlg.FormBorderStyle = FormBorderStyle.None;
			hltDlg.StartPosition = FormStartPosition.Manual;
			hltDlg.Location = new Point(0, topOffset);
			hltDlg.Size = new Size(childW, childH);
			hltDlg.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
			this.Controls.Add(hltDlg);

			// ADAS 캘리브레이션 — 동일
			adasDlg = new Frm_CalibrationADAS();
			adasDlg.TopLevel = false;
			adasDlg.FormBorderStyle = FormBorderStyle.None;
			adasDlg.StartPosition = FormStartPosition.Manual;
			adasDlg.Location = new Point(0, topOffset);
			adasDlg.Size = new Size(childW, childH);
			adasDlg.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
			this.Controls.Add(adasDlg);
		}

		private void Frm_Calibration_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (hltDlg != null)
			{
				hltDlg.Close();
				hltDlg.Dispose();
				hltDlg = null;
			}
			if (adasDlg != null)
			{
				adasDlg.Close();
				adasDlg.Dispose();
				adasDlg = null;
			}
		}

		private void BTN_HLT_Click(object sender, EventArgs e)
		{
			BTN_HLT.SetCheck(true);
			BTN_ADAS.SetCheck(false);

			if (hltDlg != null) hltDlg.Show();
			if (adasDlg != null) adasDlg.Hide();
		}

		private void BTN_ADAS_Click(object sender, EventArgs e)
		{
			BTN_HLT.SetCheck(false);
			BTN_ADAS.SetCheck(true);

			if (hltDlg != null) hltDlg.Hide();
			if (adasDlg != null) adasDlg.Show();
		}
	}
}
