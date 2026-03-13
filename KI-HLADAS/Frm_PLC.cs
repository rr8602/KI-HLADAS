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
	public partial class Frm_PLC : Form
	{

		Frm_PLCIn ioInDlg = null;
		Frm_PLCOut ioOutDlg = null;

		public Frm_PLC()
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
		private void Frm_PLC_Load(object sender, EventArgs e)
		{
			CreateDlgs();

			ioInDlg.Show();
			BTN_PLC_IN.SetCheck(true);
			BTN_PLC_OUT.SetCheck(false);

		}
		private void CreateDlgs()
		{
			int nWidth = 40;
			ioInDlg = new Frm_PLCIn();
			ioInDlg.TopLevel = false;
			this.Controls.Add(ioInDlg);
			ioInDlg.StartPosition = FormStartPosition.Manual;
			ioInDlg.Location = new Point(10, 50);
			ioInDlg.Width = Constants.SubViewWidth - nWidth;
			ioInDlg.Height = Constants.SubViewHeight - 60;

			ioOutDlg = new Frm_PLCOut();
			ioOutDlg.TopLevel = false;
			this.Controls.Add(ioOutDlg);
			ioOutDlg.StartPosition = FormStartPosition.Manual;
			ioOutDlg.Location = new Point(10, 50);
			ioOutDlg.Width = Constants.SubViewWidth - nWidth;
			ioOutDlg.Height = Constants.SubViewHeight - 60;
		}

		private void Frm_PLC_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (ioInDlg != null)
			{
				ioInDlg.Close();
				ioInDlg.Dispose();
				ioInDlg = null;
			}
			if (ioOutDlg != null)
			{
				ioOutDlg.Show();
				ioOutDlg.Dispose();
				ioOutDlg = null;
			}

		}

		private void BTN_PLC_IN_Click(object sender, EventArgs e)
		{
			BTN_PLC_IN.SetCheck(true);
			BTN_PLC_OUT.SetCheck(false);

			if (ioInDlg != null) ioInDlg.Show();
			if (ioOutDlg != null) ioOutDlg.Hide();

		}

		private void BTN_PLC_OUT_Click(object sender, EventArgs e)
		{
			BTN_PLC_IN.SetCheck(false);
			BTN_PLC_OUT.SetCheck(true);

			if (ioInDlg != null) ioInDlg.Hide();
			if (ioOutDlg != null) ioOutDlg.Show();
		}
	}
}
