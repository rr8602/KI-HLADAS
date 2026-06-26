using System;
using System.Drawing;
using System.Windows.Forms;
using KI_HLADAS.HLT;

namespace KI_HLADAS
{
	public partial class Frm_DevSettings : Form
	{
		private const string DEV_PASSWORD = "1234";

		private HLTController _hltController;
		private HLTConfig _config;

		public Frm_DevSettings()
		{
			_hltController = GlobalClass.Instance.HLTController;

			string dataDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
			if (!System.IO.Directory.Exists(dataDir)) System.IO.Directory.CreateDirectory(dataDir);
			string iniPath = System.IO.Path.Combine(dataDir, "dev.ini");
			_config = new HLTConfig(iniPath);
			_config.Load();

			InitializeComponent();
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);

			if (!ShowPasswordDialog())
			{
				this.DialogResult = DialogResult.Cancel;
				this.Close();
				return;
			}

			LoadValuesFromConfig();
			UpdateConnectionStatus();

			if (_hltController != null)
			{
				_hltController.CameraConnectionChanged += OnCameraConnectionChanged;
				_hltController.ExposureChanged += OnExposureChanged;

				double lastExp = _hltController.LastMeasureExposure;
				if (lastExp > 0)
				{
					trkMeasureExposure.Value = Clamp((int)(lastExp * 10), 0, 500);
					txtMeasureExposure.Text = lastExp.ToString("F1");
				}
			}
		}

		private void OnCameraConnectionChanged()
		{
			if (this.InvokeRequired)
			{
				this.BeginInvoke(new Action(OnCameraConnectionChanged));
				return;
			}
			UpdateConnectionStatus();
		}

		private bool _updatingExposure;

		private void OnExposureChanged(double exposureMs)
		{
			if (this.IsDisposed) return;
			if (this.InvokeRequired)
			{
				this.BeginInvoke(new Action<double>(OnExposureChanged), exposureMs);
				return;
			}
			_updatingExposure = true;
			trkMeasureExposure.Value = Clamp((int)(exposureMs * 10), 0, 500);
			txtMeasureExposure.Text = exposureMs.ToString("F1");
			_updatingExposure = false;
		}

		private bool ShowPasswordDialog()
		{
			using (Form pwdForm = new Form())
			{
				pwdForm.Text = "Developer Authentication";
				pwdForm.Size = new Size(320, 180);
				pwdForm.StartPosition = FormStartPosition.CenterScreen;
				pwdForm.FormBorderStyle = FormBorderStyle.FixedDialog;
				pwdForm.MaximizeBox = false;
				pwdForm.MinimizeBox = false;
				pwdForm.TopMost = true;
				pwdForm.BackColor = Color.FromArgb(45, 45, 48);

				Label lbl = new Label();
				lbl.Text = "Password:";
				lbl.ForeColor = Color.White;
				lbl.Location = new Point(20, 25);
				lbl.AutoSize = true;
				pwdForm.Controls.Add(lbl);

				TextBox txtPwd = new TextBox();
				txtPwd.Location = new Point(100, 22);
				txtPwd.Size = new Size(180, 22);
				txtPwd.PasswordChar = '*';
				txtPwd.BackColor = Color.FromArgb(30, 30, 30);
				txtPwd.ForeColor = Color.White;
				pwdForm.Controls.Add(txtPwd);

				// 에러 메시지 라벨 (비밀번호 틀리면 여기에 표시)
				Label lblError = new Label();
				lblError.Text = "";
				lblError.ForeColor = Color.Red;
				lblError.Location = new Point(20, 55);
				lblError.Size = new Size(260, 20);
				lblError.Visible = false;
				pwdForm.Controls.Add(lblError);

				Button btnOK = new Button();
				btnOK.Text = "OK";
				btnOK.Location = new Point(100, 85);
				btnOK.Size = new Size(80, 30);
				btnOK.FlatStyle = FlatStyle.Flat;
				btnOK.BackColor = Color.FromArgb(60, 60, 65);
				btnOK.ForeColor = Color.White;
				pwdForm.Controls.Add(btnOK);

				Button btnCancel = new Button();
				btnCancel.Text = "Cancel";
				btnCancel.DialogResult = DialogResult.Cancel;
				btnCancel.Location = new Point(200, 85);
				btnCancel.Size = new Size(80, 30);
				btnCancel.FlatStyle = FlatStyle.Flat;
				btnCancel.BackColor = Color.FromArgb(60, 60, 65);
				btnCancel.ForeColor = Color.White;
				pwdForm.Controls.Add(btnCancel);

				// OK 클릭 시: 비밀번호 맞으면 닫기, 틀리면 에러 표시 + 재시도
				btnOK.Click += (s, ev) =>
				{
					if (txtPwd.Text == DEV_PASSWORD)
					{
						pwdForm.DialogResult = DialogResult.OK;
					}
					else
					{
						lblError.Text = "비밀번호가 틀렸습니다.";
						lblError.Visible = true;
						txtPwd.SelectAll();
						txtPwd.Focus();
					}
				};

				pwdForm.AcceptButton = btnOK;
				pwdForm.CancelButton = btnCancel;

				return pwdForm.ShowDialog(this) == DialogResult.OK;
			}
		}

		#region 정대 카메라 이벤트

		private void trkAlignGain_Scroll(object sender, EventArgs e)
		{
			if (_hltController == null) return;
			_hltController.SetAlignmentGain(trkAlignGain.Value);
			txtAlignGain.Text = trkAlignGain.Value.ToString();
		}

		private void txtAlignGain_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			if (_hltController == null) return;
			if (int.TryParse(txtAlignGain.Text.Trim(), out int val) && val >= 0 && val <= 100)
			{
				_hltController.SetAlignmentGain(val);
				trkAlignGain.Value = val;
			}
			txtAlignGain.Text = _hltController.GetAlignmentGain().ToString();
		}

		private void trkAlignBlackLevel_Scroll(object sender, EventArgs e)
		{
			if (_hltController == null) return;
			_hltController.SetAlignmentBlackLevel(trkAlignBlackLevel.Value);
			txtAlignBlackLevel.Text = trkAlignBlackLevel.Value.ToString();
		}

		private void txtAlignBlackLevel_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			if (_hltController == null) return;
			if (int.TryParse(txtAlignBlackLevel.Text.Trim(), out int val) && val >= 0 && val <= 255)
			{
				_hltController.SetAlignmentBlackLevel(val);
				trkAlignBlackLevel.Value = val;
			}
			txtAlignBlackLevel.Text = _hltController.GetAlignmentBlackLevel().ToString();
		}

		private void trkAlignExposure_Scroll(object sender, EventArgs e)
		{
			if (_hltController == null) return;
			double ms = trkAlignExposure.Value / 10.0;
			_hltController.SetAlignmentExposure(ms);
			txtAlignExposure.Text = ms.ToString("F1");
		}

		private void txtAlignExposure_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			if (_hltController == null) return;
			if (double.TryParse(txtAlignExposure.Text.Trim(), out double val) && val >= 0 && val <= 50.0)
			{
				_hltController.SetAlignmentExposure(val);
				trkAlignExposure.Value = Math.Min(trkAlignExposure.Maximum, Math.Max(trkAlignExposure.Minimum, (int)(val * 10)));
				txtAlignExposure.Text = val.ToString("F1");
			}
		}

		private void trkAlignGamma_Scroll(object sender, EventArgs e)
		{
			if (_hltController == null) return;
			_hltController.SetAlignmentGamma(trkAlignGamma.Value);
			txtAlignGamma.Text = trkAlignGamma.Value.ToString();
		}

		private void txtAlignGamma_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			if (_hltController == null) return;
			if (int.TryParse(txtAlignGamma.Text.Trim(), out int val) && val >= 1 && val <= 1000)
			{
				_hltController.SetAlignmentGamma(val);
				trkAlignGamma.Value = val;
			}
		}

		#endregion

		#region 측정 카메라 이벤트

		private void trkMeasureGain_Scroll(object sender, EventArgs e)
		{
			if (_hltController == null) return;
			_hltController.SetMeasurementGain(trkMeasureGain.Value);
			txtMeasureGain.Text = trkMeasureGain.Value.ToString();
		}

		private void txtMeasureGain_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			if (_hltController == null) return;
			if (int.TryParse(txtMeasureGain.Text.Trim(), out int val) && val >= 0 && val <= 100)
			{
				_hltController.SetMeasurementGain(val);
				trkMeasureGain.Value = val;
			}
			txtMeasureGain.Text = _hltController.GetMeasurementGain().ToString();
		}

		private void trkMeasureBlackLevel_Scroll(object sender, EventArgs e)
		{
			if (_hltController == null) return;
			_hltController.SetMeasurementBlackLevel(trkMeasureBlackLevel.Value);
			txtMeasureBlackLevel.Text = trkMeasureBlackLevel.Value.ToString();
		}

		private void txtMeasureBlackLevel_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			if (_hltController == null) return;
			if (int.TryParse(txtMeasureBlackLevel.Text.Trim(), out int val) && val >= 0 && val <= 255)
			{
				_hltController.SetMeasurementBlackLevel(val);
				trkMeasureBlackLevel.Value = val;
			}
			txtMeasureBlackLevel.Text = _hltController.GetMeasurementBlackLevel().ToString();
		}

		private void trkMeasureExposure_Scroll(object sender, EventArgs e)
		{
			if (_hltController == null || _updatingExposure) return;
			double ms = trkMeasureExposure.Value / 10.0;
			_hltController.SetMeasurementExposure(ms);
			txtMeasureExposure.Text = ms.ToString("F1");
		}

		private void txtMeasureExposure_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			if (_hltController == null) return;
			if (double.TryParse(txtMeasureExposure.Text.Trim(), out double val) && val >= 0 && val <= 50.0)
			{
				_updatingExposure = true;
				_hltController.SetMeasurementExposure(val);
				trkMeasureExposure.Value = Math.Min(trkMeasureExposure.Maximum, Math.Max(trkMeasureExposure.Minimum, (int)(val * 10)));
				txtMeasureExposure.Text = val.ToString("F1");
				_updatingExposure = false;
			}
		}

		private void trkMeasureGamma_Scroll(object sender, EventArgs e)
		{
			if (_hltController == null) return;
			_hltController.SetMeasurementGamma(trkMeasureGamma.Value);
			txtMeasureGamma.Text = trkMeasureGamma.Value.ToString();
		}

		private void txtMeasureGamma_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter) return;
			e.SuppressKeyPress = true;
			if (_hltController == null) return;
			if (int.TryParse(txtMeasureGamma.Text.Trim(), out int val) && val >= 1 && val <= 1000)
			{
				_hltController.SetMeasurementGamma(val);
				trkMeasureGamma.Value = val;
			}
		}

		#endregion

		#region 버튼 이벤트

		private void btnApply_Click(object sender, EventArgs e)
		{
			ApplyAlignmentValues();
			ApplyMeasurementValues();
			MessageBox.Show("Parameters applied to cameras.", "Apply",
				MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (_config == null)
			{
				MessageBox.Show("Config not available.", "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			SaveValuesToConfig();
			_config.Save();
			MessageBox.Show("Parameters saved to dev.ini.", "Save",
				MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		#endregion

		#region 값 로드/저장/적용

		private void LoadValuesFromConfig()
		{
			if (_config == null) return;

			trkAlignGain.Value = Clamp(_config.DevAlignGain, 0, 100);
			txtAlignGain.Text = _config.DevAlignGain.ToString();
			trkAlignBlackLevel.Value = Clamp(_config.DevAlignBlackLevel, 0, 255);
			txtAlignBlackLevel.Text = _config.DevAlignBlackLevel.ToString();
			trkAlignExposure.Value = Clamp((int)(_config.DevAlignExposure * 10), 0, 500);
			txtAlignExposure.Text = _config.DevAlignExposure.ToString("F1");
			trkAlignGamma.Value = Clamp(_config.DevAlignGamma, 1, 1000);
			txtAlignGamma.Text = _config.DevAlignGamma.ToString();

			trkMeasureGain.Value = Clamp(_config.DevMeasureGain, 0, 100);
			txtMeasureGain.Text = _config.DevMeasureGain.ToString();
			trkMeasureBlackLevel.Value = Clamp(_config.DevMeasureBlackLevel, 0, 255);
			txtMeasureBlackLevel.Text = _config.DevMeasureBlackLevel.ToString();
			trkMeasureExposure.Value = Clamp((int)(_config.DevMeasureExposure * 10), 0, 500);
			txtMeasureExposure.Text = _config.DevMeasureExposure.ToString("F1");
			trkMeasureGamma.Value = Clamp(_config.DevMeasureGamma, 1, 1000);
			txtMeasureGamma.Text = _config.DevMeasureGamma.ToString();
		}

		private void ApplyAlignmentValues()
		{
			if (_hltController == null || !_hltController.IsAlignmentCameraConnected) return;
			_hltController.SetAlignmentGain(trkAlignGain.Value);
			_hltController.SetAlignmentBlackLevel(trkAlignBlackLevel.Value);
			_hltController.SetAlignmentExposure(trkAlignExposure.Value / 10.0);
			_hltController.SetAlignmentGamma(trkAlignGamma.Value);
		}

		private void ApplyMeasurementValues()
		{
			if (_hltController == null || !_hltController.IsMeasurementCameraConnected) return;
			_hltController.SetMeasurementGain(trkMeasureGain.Value);
			_hltController.SetMeasurementBlackLevel(trkMeasureBlackLevel.Value);
			_hltController.SetMeasurementExposure(trkMeasureExposure.Value / 10.0);
			_hltController.SetMeasurementGamma(trkMeasureGamma.Value);
		}

        private void SaveValuesToConfig()
        {
            if (_config == null) return;
            int.TryParse(txtAlignGain.Text.Trim(), out int alignGain);
            int.TryParse(txtAlignBlackLevel.Text.Trim(), out int alignBL);
            double.TryParse(txtAlignExposure.Text.Trim(), out double alignExp);
            int.TryParse(txtAlignGamma.Text.Trim(), out int alignGamma);
            int.TryParse(txtMeasureGain.Text.Trim(), out int measureGain);
            int.TryParse(txtMeasureBlackLevel.Text.Trim(), out int measureBL);
            double.TryParse(txtMeasureExposure.Text.Trim(), out double measureExp);
            int.TryParse(txtMeasureGamma.Text.Trim(), out int measureGamma);

            _config.DevAlignGain = alignGain;
            _config.DevAlignBlackLevel = alignBL;
            _config.DevAlignExposure = alignExp;
            _config.DevAlignGamma = alignGamma;
            _config.DevMeasureGain = measureGain;
            _config.DevMeasureBlackLevel = measureBL;
            _config.DevMeasureExposure = measureExp;
            _config.DevMeasureGamma = measureGamma;

            trkAlignGain.Value = Math.Min(trkAlignGain.Maximum, Math.Max(trkAlignGain.Minimum, alignGain));
            trkAlignBlackLevel.Value = Math.Min(trkAlignBlackLevel.Maximum, Math.Max(trkAlignBlackLevel.Minimum, alignBL));
            trkAlignExposure.Value = Math.Min(trkAlignExposure.Maximum, Math.Max(trkAlignExposure.Minimum, (int)(alignExp * 10)));
            trkAlignGamma.Value = Math.Min(trkAlignGamma.Maximum, Math.Max(trkAlignGamma.Minimum, alignGamma));
            trkMeasureGain.Value = Math.Min(trkMeasureGain.Maximum, Math.Max(trkMeasureGain.Minimum, measureGain));
            trkMeasureBlackLevel.Value = Math.Min(trkMeasureBlackLevel.Maximum, Math.Max(trkMeasureBlackLevel.Minimum, measureBL));
            trkMeasureExposure.Value = Math.Min(trkMeasureExposure.Maximum, Math.Max(trkMeasureExposure.Minimum, (int)(measureExp * 10)));
            trkMeasureGamma.Value = Math.Min(trkMeasureGamma.Maximum, Math.Max(trkMeasureGamma.Minimum, measureGamma));
        }

        private void UpdateConnectionStatus()
		{
			if (_hltController == null)
			{
				lblAlignStatus.Text = "No Controller";
				lblAlignStatus.ForeColor = Color.Gray;
				lblMeasureStatus.Text = "No Controller";
				lblMeasureStatus.ForeColor = Color.Gray;
				return;
			}

			if (_hltController.IsAlignmentCameraConnected)
			{
				lblAlignStatus.Text = "Connected";
				lblAlignStatus.ForeColor = Color.LimeGreen;
			}
			else
			{
				lblAlignStatus.Text = "Disconnected";
				lblAlignStatus.ForeColor = Color.Red;
			}

			if (_hltController.IsMeasurementCameraConnected)
			{
				lblMeasureStatus.Text = "Connected";
				lblMeasureStatus.ForeColor = Color.LimeGreen;
			}
			else
			{
				lblMeasureStatus.Text = "Disconnected";
				lblMeasureStatus.ForeColor = Color.Red;
			}
		}

		#endregion

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			if (_hltController != null)
			{
				_hltController.CameraConnectionChanged -= OnCameraConnectionChanged;
				_hltController.ExposureChanged -= OnExposureChanged;
			}
			base.OnFormClosing(e);
		}

		private void Frm_DevSettings_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
				this.Close();
		}

		private static int Clamp(int value, int min, int max)
		{
			if (value < min) return min;
			if (value > max) return max;
			return value;
		}
	}
}
