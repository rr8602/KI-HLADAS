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
		Frm_ConfigHLT hltConfigDlg = null;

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
			hltConfigDlg.Hide();
			BTN_MODEL.SetCheck(false);
			BTN_SETTING.SetCheck(true);
			BTN_HLT.SetCheck(false);
		}

		private void BTN_SETTING_Click(object sender, EventArgs e)
		{
			BTN_SETTING.SetCheck(true);
			BTN_MODEL.SetCheck(false);
			BTN_HLT.SetCheck(false);
			if (settingDlg != null) settingDlg.Show();
			if (modelDlg != null) modelDlg.Hide();
			if (hltConfigDlg != null) hltConfigDlg.Hide();
		}

		private void BTN_MODEL_Click(object sender, EventArgs e)
		{
			BTN_SETTING.SetCheck(false);
			BTN_MODEL.SetCheck(true);
			BTN_HLT.SetCheck(false);
			if (settingDlg != null) settingDlg.Hide();
			if (modelDlg != null) modelDlg.Show();
			if (hltConfigDlg != null) hltConfigDlg.Hide();
		}

		private void BTN_HLT_Click(object sender, EventArgs e)
		{
			BTN_SETTING.SetCheck(false);
			BTN_MODEL.SetCheck(false);
			BTN_HLT.SetCheck(true);
			if (settingDlg != null) settingDlg.Hide();
			if (modelDlg != null) modelDlg.Hide();
			if (hltConfigDlg != null) hltConfigDlg.Show();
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

			hltConfigDlg = new Frm_ConfigHLT();
			hltConfigDlg.TopLevel = false;
			this.Controls.Add(hltConfigDlg);
			hltConfigDlg.StartPosition = FormStartPosition.Manual;
			hltConfigDlg.Location = new Point(10, 50);
			hltConfigDlg.Width = Constants.SubViewWidth - nWidth;
			hltConfigDlg.Height = Constants.SubViewHeight - 65;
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
			if (hltConfigDlg != null)
			{
				hltConfigDlg.Close();
				hltConfigDlg.Dispose();
				hltConfigDlg = null;
			}
		}
	}
}
