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
	public partial class Frm_Config : Form
	{
		Frm_ConfigModel modelDlg = null;
		Frm_ConfigSetting settingDlg = null;

		public Frm_Config()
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
		private void Frm_Config_Load(object sender, EventArgs e)
		{
			CreateDlgs();
			settingDlg.Show();
			modelDlg.Hide();
			BTN_MODEL.SetCheck(false);
			BTN_SETTING.SetCheck(true);
		}

		private void BTN_SETTING_Click(object sender, EventArgs e)
		{
			BTN_MODEL.SetCheck(false);
			BTN_SETTING.SetCheck(true);

			if (settingDlg != null) settingDlg.Show();
			if (modelDlg != null) modelDlg.Hide();
		}

		private void BTN_MODEL_Click(object sender, EventArgs e)
		{
			BTN_MODEL.SetCheck(true);
			BTN_SETTING.SetCheck(false);

			if (settingDlg != null) settingDlg.Hide();
			if (modelDlg != null) modelDlg.Show();
		}
		private void CreateDlgs()
		{
			int nWidth = 40;
			settingDlg = new Frm_ConfigSetting();
			settingDlg.TopLevel = false;
			this.Controls.Add(settingDlg);
			settingDlg.StartPosition = FormStartPosition.Manual;
			settingDlg.Location = new Point(10, 50);
			settingDlg.Width = Constants.SubViewWidth - nWidth;
			settingDlg.Height = Constants.SubViewHeight - 65;

			modelDlg = new Frm_ConfigModel();
			modelDlg.TopLevel = false;
			this.Controls.Add(modelDlg);
			modelDlg.StartPosition = FormStartPosition.Manual;
			modelDlg.Location = new Point(10, 50);
			modelDlg.Width = Constants.SubViewWidth - nWidth;
			modelDlg.Height = Constants.SubViewHeight - 65;

		}

		private void Frm_Config_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (settingDlg != null)
			{
				settingDlg.Close();
				settingDlg.Dispose();
				settingDlg = null;
			}

			if (modelDlg != null)
			{
				modelDlg.Close();
				modelDlg.Dispose();
				modelDlg = null;

			}
		}
	}
}
