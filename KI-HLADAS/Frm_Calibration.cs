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
	public partial class Frm_Calibration : Form
	{
		Frm_CalibrationHLT hltDlg = null;
		Frm_CalibrationADAS adasDlg = null;

		public Frm_Calibration()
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
		private void Frm_Calibration_Load(object sender, EventArgs e)
		{
			CreateDlgs();

			hltDlg.Show();
			BTN_HLT.SetCheck(true);
			BTN_ADAS.SetCheck(false);
		}

		private void CreateDlgs()
		{
			int nWidth = 40;
			hltDlg = new Frm_CalibrationHLT();
			hltDlg.TopLevel = false;
			this.Controls.Add(hltDlg);
			hltDlg.StartPosition = FormStartPosition.Manual;
			hltDlg.Location = new Point(10, 50);
			hltDlg.Width = Constants.SubViewWidth - nWidth;
			hltDlg.Height = Constants.SubViewHeight - 60;

			adasDlg = new Frm_CalibrationADAS();
			adasDlg.TopLevel = false;
			this.Controls.Add(adasDlg);
			adasDlg.StartPosition = FormStartPosition.Manual;
			adasDlg.Location = new Point(10, 50);
			adasDlg.Width = Constants.SubViewWidth - nWidth;
			adasDlg.Height = Constants.SubViewHeight - 60;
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
				adasDlg.Show();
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
