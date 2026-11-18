using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.Config;
using KI_HLADAS.HLT;
using KI_HLADAS.HLT.ImageProcessing;

namespace KI_HLADAS
{
	public partial class Frm_DevSettings : Form
	{
		private const string DEV_PASSWORD = "1234";

		private HLTController _hltController;
		private DevConfig _config;

		private bool _updatingExposure;

		public Frm_DevSettings()
			: this(Program.Services.GetService<HLTController>()) { }

		public Frm_DevSettings(HLTController hltController)
		{
			_hltController = hltController;

			string dataDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
			if (!System.IO.Directory.Exists(dataDir)) System.IO.Directory.CreateDirectory(dataDir);
			string iniPath = System.IO.Path.Combine(dataDir, "dev.ini");
			_config = new DevConfig(iniPath);
			_config.Load();

			InitializeComponent();
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);

			LoadValuesFromConfig();
			UpdateConnectionStatus();

			if (_hltController != null)
			{
				_hltController.CameraConnectionChanged += OnCameraConnectionChanged;
				_hltController.ExposureChanged += OnExposureChanged;
			}

			BindParams();
		}

		// trk ↔ txt 양방향 연동 + 카메라 즉시 적용
		// scale=1: 정수형(Gain/BlackLevel/Gamma), scale=10: 소수형(Exposure, trk는 값*10)
		private void BindParam(TrackBar trk, TextBox txt, int scale, Action<double> apply)
		{
			string fmt = scale == 1 ? "F0" : "F1";
			trk.Scroll += (s, e) => {
				if (_updatingExposure) return;
				double val = trk.Value / (double)scale;
				_updatingExposure = true;
				txt.Text = val.ToString(fmt);
				_updatingExposure = false;
				apply?.Invoke(val);
			};
			txt.TextChanged += (s, e) => {
				if (_updatingExposure) return;
				double v;
				if (scale == 1)
				{
					if (!int.TryParse(txt.Text.Trim(), out int iv)) return;
					v = iv;
				}
				else
				{
					if (!double.TryParse(txt.Text.Trim(), out v)) return;
				}
				int trkVal = (int)(v * scale);
				if (trkVal >= trk.Minimum && trkVal <= trk.Maximum)
				{
					_updatingExposure = true;
					trk.Value = trkVal;
					_updatingExposure = false;
					apply?.Invoke(v);
				}
			};
		}

		private void BindParams()
		{
			BindParam(trkAlignHighGain,         txtAlignHighGain,         1,  v => _hltController?.SetAlignmentGain((int)v));
			BindParam(trkAlignHighBlackLevel,   txtAlignHighBlackLevel,   1,  v => _hltController?.SetAlignmentBlackLevel((int)v));
			BindParam(trkAlignHighExposure,     txtAlignHighExposure,     10, v => _hltController?.SetAlignmentExposure(v));
			BindParam(trkAlignHighGamma,        txtAlignHighGamma,        1,  v => _hltController?.SetAlignmentGamma((int)v));
			BindParam(trkAlignLowGain,          txtAlignLowGain,          1,  v => _hltController?.SetAlignmentGain((int)v));
			BindParam(trkAlignLowBlackLevel,    txtAlignLowBlackLevel,    1,  v => _hltController?.SetAlignmentBlackLevel((int)v));
			BindParam(trkAlignLowExposure,      txtAlignLowExposure,      10, v => _hltController?.SetAlignmentExposure(v));
			BindParam(trkAlignLowGamma,         txtAlignLowGamma,         1,  v => _hltController?.SetAlignmentGamma((int)v));
			BindParam(trkMeasureHighGain,       txtMeasureHighGain,       1,  v => _hltController?.SetMeasurementGain((int)v));
			BindParam(trkMeasureHighBlackLevel, txtMeasureHighBlackLevel, 1,  v => _hltController?.SetMeasurementBlackLevel((int)v));
			BindParam(trkMeasureHighExposure,   txtMeasureHighExposure,   10, v => _hltController?.SetMeasurementExposure(v));
			BindParam(trkMeasureHighGamma,      txtMeasureHighGamma,      1,  v => _hltController?.SetMeasurementGamma((int)v));
			BindParam(trkMeasureLowGain,        txtMeasureLowGain,        1,  v => _hltController?.SetMeasurementGain((int)v));
			BindParam(trkMeasureLowBlackLevel,  txtMeasureLowBlackLevel,  1,  v => _hltController?.SetMeasurementBlackLevel((int)v));
			BindParam(trkMeasureLowExposure,    txtMeasureLowExposure,    10, v => _hltController?.SetMeasurementExposure(v));
			BindParam(trkMeasureLowGamma,       txtMeasureLowGamma,       1,  v => _hltController?.SetMeasurementGamma((int)v));
			BindParam(trkLockHighThreshold,     txtLockHighThreshold,     1,  v => { if (_hltController?.Analyzer != null && _hltController.CurrentBeamType == BeamType.HighBeam) _hltController.Analyzer.LockThreshold = (float)v; });
			BindParam(trkLockHighConfirmFrames, txtLockHighConfirmFrames, 1,  v => { if (_hltController?.Analyzer != null && _hltController.CurrentBeamType == BeamType.HighBeam) _hltController.Analyzer.LockConfirmFrames = (int)v; });
			BindParam(trkLockLowThreshold,      txtLockLowThreshold,      1,  v => { if (_hltController?.Analyzer != null && _hltController.CurrentBeamType == BeamType.LowBeam)  _hltController.Analyzer.LockThreshold = (float)v; });
			BindParam(trkLockLowConfirmFrames,  txtLockLowConfirmFrames,  1,  v => { if (_hltController?.Analyzer != null && _hltController.CurrentBeamType == BeamType.LowBeam)  _hltController.Analyzer.LockConfirmFrames = (int)v; });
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

		// 카메라 피드백값으로 txt만 업데이트 (trk는 사용자 설정값 유지)
		private void OnExposureChanged(double exposureMs)
		{
			if (this.IsDisposed) return;
			if (this.InvokeRequired)
			{
				this.BeginInvoke(new Action<double>(OnExposureChanged), exposureMs);
				return;
			}
			bool anyFocused = txtMeasureLowExposure.Focused || txtMeasureHighExposure.Focused
			               || txtAlignHighExposure.Focused  || txtAlignLowExposure.Focused;
			if (anyFocused) return;
			_updatingExposure = true;
			txtMeasureLowExposure.Text = exposureMs.ToString("F1");
			_updatingExposure = false;
		}

		public static bool ShowPasswordDialog()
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

				return pwdForm.ShowDialog() == DialogResult.OK;
			}
		}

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

			trkAlignHighGain.Value       = Clamp(_config.DevAlignHighGain, 0, 100);
			txtAlignHighGain.Text        = _config.DevAlignHighGain.ToString();
			trkAlignHighBlackLevel.Value = Clamp(_config.DevAlignHighBlackLevel, 0, 255);
			txtAlignHighBlackLevel.Text  = _config.DevAlignHighBlackLevel.ToString();
			trkAlignHighExposure.Value   = Clamp((int)(_config.DevAlignHighExposure * 10), 0, 500);
			txtAlignHighExposure.Text    = _config.DevAlignHighExposure.ToString("F1");
			trkAlignHighGamma.Value      = Clamp(_config.DevAlignHighGamma, 1, 1000);
			txtAlignHighGamma.Text       = _config.DevAlignHighGamma.ToString();

			trkAlignLowGain.Value        = Clamp(_config.DevAlignLowGain, 0, 100);
			txtAlignLowGain.Text         = _config.DevAlignLowGain.ToString();
			trkAlignLowBlackLevel.Value  = Clamp(_config.DevAlignLowBlackLevel, 0, 255);
			txtAlignLowBlackLevel.Text   = _config.DevAlignLowBlackLevel.ToString();
			trkAlignLowExposure.Value    = Clamp((int)(_config.DevAlignLowExposure * 10), 0, 500);
			txtAlignLowExposure.Text     = _config.DevAlignLowExposure.ToString("F1");
			trkAlignLowGamma.Value       = Clamp(_config.DevAlignLowGamma, 1, 1000);
			txtAlignLowGamma.Text        = _config.DevAlignLowGamma.ToString();

			trkMeasureHighGain.Value       = Clamp(_config.DevMeasureHighGain, 0, 100);
			txtMeasureHighGain.Text        = _config.DevMeasureHighGain.ToString();
			trkMeasureHighBlackLevel.Value = Clamp(_config.DevMeasureHighBlackLevel, 0, 255);
			txtMeasureHighBlackLevel.Text  = _config.DevMeasureHighBlackLevel.ToString();
			trkMeasureHighExposure.Value   = Clamp((int)(_config.DevMeasureHighExposure * 10), 0, 500);
			txtMeasureHighExposure.Text    = _config.DevMeasureHighExposure.ToString("F1");
			trkMeasureHighGamma.Value      = Clamp(_config.DevMeasureHighGamma, 1, 1000);
			txtMeasureHighGamma.Text       = _config.DevMeasureHighGamma.ToString();

			trkMeasureLowGain.Value        = Clamp(_config.DevMeasureLowGain, 0, 100);
			txtMeasureLowGain.Text         = _config.DevMeasureLowGain.ToString();
			trkMeasureLowBlackLevel.Value  = Clamp(_config.DevMeasureLowBlackLevel, 0, 255);
			txtMeasureLowBlackLevel.Text   = _config.DevMeasureLowBlackLevel.ToString();
			trkMeasureLowExposure.Value    = Clamp((int)(_config.DevMeasureLowExposure * 10), 0, 500);
			txtMeasureLowExposure.Text     = _config.DevMeasureLowExposure.ToString("F1");
			trkMeasureLowGamma.Value       = Clamp(_config.DevMeasureLowGamma, 1, 1000);
			txtMeasureLowGamma.Text        = _config.DevMeasureLowGamma.ToString();

			trkLockHighThreshold.Value     = Clamp((int)_config.DevLockHighThreshold, 1, 200);
			txtLockHighThreshold.Text      = ((int)_config.DevLockHighThreshold).ToString();
			trkLockHighConfirmFrames.Value = Clamp(_config.DevLockHighConfirmFrames, 1, 20);
			txtLockHighConfirmFrames.Text  = _config.DevLockHighConfirmFrames.ToString();
			trkLockLowThreshold.Value      = Clamp((int)_config.DevLockLowThreshold, 1, 200);
			txtLockLowThreshold.Text       = ((int)_config.DevLockLowThreshold).ToString();
			trkLockLowConfirmFrames.Value  = Clamp(_config.DevLockLowConfirmFrames, 1, 20);
			txtLockLowConfirmFrames.Text   = _config.DevLockLowConfirmFrames.ToString();
		}

		private void ApplyAlignmentValues()
		{
			if (_hltController == null || !_hltController.IsAlignmentCameraConnected) return;
			bool isHigh = _hltController.CurrentBeamType == BeamType.HighBeam;
			if (isHigh)
			{
				_hltController.SetAlignmentGain(trkAlignHighGain.Value);
				_hltController.SetAlignmentBlackLevel(trkAlignHighBlackLevel.Value);
				_hltController.SetAlignmentExposure(trkAlignHighExposure.Value / 10.0);
				_hltController.SetAlignmentGamma(trkAlignHighGamma.Value);
			}
			else
			{
				_hltController.SetAlignmentGain(trkAlignLowGain.Value);
				_hltController.SetAlignmentBlackLevel(trkAlignLowBlackLevel.Value);
				_hltController.SetAlignmentExposure(trkAlignLowExposure.Value / 10.0);
				_hltController.SetAlignmentGamma(trkAlignLowGamma.Value);
			}
		}

		private void ApplyMeasurementValues()
		{
			if (_hltController == null || !_hltController.IsMeasurementCameraConnected) return;
			bool isHigh = _hltController.CurrentBeamType == BeamType.HighBeam;
			if (isHigh)
			{
				_hltController.SetMeasurementGain(trkMeasureHighGain.Value);
				_hltController.SetMeasurementBlackLevel(trkMeasureHighBlackLevel.Value);
				_hltController.SetMeasurementExposure(trkMeasureHighExposure.Value / 10.0);
				_hltController.SetMeasurementGamma(trkMeasureHighGamma.Value);
			}
			else
			{
				_hltController.SetMeasurementGain(trkMeasureLowGain.Value);
				_hltController.SetMeasurementBlackLevel(trkMeasureLowBlackLevel.Value);
				_hltController.SetMeasurementExposure(trkMeasureLowExposure.Value / 10.0);
				_hltController.SetMeasurementGamma(trkMeasureLowGamma.Value);
			}
		}

		private void SaveValuesToConfig()
		{
			if (_config == null) return;
			_config.DevAlignHighGain         = trkAlignHighGain.Value;
			_config.DevAlignHighBlackLevel   = trkAlignHighBlackLevel.Value;
			_config.DevAlignHighExposure     = trkAlignHighExposure.Value / 10.0;
			_config.DevAlignHighGamma        = trkAlignHighGamma.Value;
			_config.DevAlignLowGain          = trkAlignLowGain.Value;
			_config.DevAlignLowBlackLevel    = trkAlignLowBlackLevel.Value;
			_config.DevAlignLowExposure      = trkAlignLowExposure.Value / 10.0;
			_config.DevAlignLowGamma         = trkAlignLowGamma.Value;
			_config.DevMeasureHighGain       = trkMeasureHighGain.Value;
			_config.DevMeasureHighBlackLevel = trkMeasureHighBlackLevel.Value;
			_config.DevMeasureHighExposure   = trkMeasureHighExposure.Value / 10.0;
			_config.DevMeasureHighGamma      = trkMeasureHighGamma.Value;
			_config.DevMeasureLowGain        = trkMeasureLowGain.Value;
			_config.DevMeasureLowBlackLevel  = trkMeasureLowBlackLevel.Value;
			_config.DevMeasureLowExposure    = trkMeasureLowExposure.Value / 10.0;
			_config.DevMeasureLowGamma       = trkMeasureLowGamma.Value;
			_config.DevLockHighThreshold     = trkLockHighThreshold.Value;
			_config.DevLockHighConfirmFrames = trkLockHighConfirmFrames.Value;
			_config.DevLockLowThreshold      = trkLockLowThreshold.Value;
			_config.DevLockLowConfirmFrames  = trkLockLowConfirmFrames.Value;
		}

		private void UpdateConnectionStatus()
		{
			if (_hltController == null)
			{
				SetStatus(lblAlignHighStatus,   "No Controller", Color.Gray);
				SetStatus(lblAlignLowStatus,    "No Controller", Color.Gray);
				SetStatus(lblMeasureHighStatus, "No Controller", Color.Gray);
				SetStatus(lblMeasureLowStatus,  "No Controller", Color.Gray);
				return;
			}

			string alignStatus  = _hltController.IsAlignmentCameraConnected   ? "Connected" : "Disconnected";
			Color  alignColor   = _hltController.IsAlignmentCameraConnected   ? Color.LimeGreen : Color.Red;
			string measStatus   = _hltController.IsMeasurementCameraConnected ? "Connected" : "Disconnected";
			Color  measColor    = _hltController.IsMeasurementCameraConnected ? Color.LimeGreen : Color.Red;

			SetStatus(lblAlignHighStatus,   alignStatus, alignColor);
			SetStatus(lblAlignLowStatus,    alignStatus, alignColor);
			SetStatus(lblMeasureHighStatus, measStatus,  measColor);
			SetStatus(lblMeasureLowStatus,  measStatus,  measColor);
		}

		private static void SetStatus(System.Windows.Forms.Label lbl, string text, Color color)
		{
			lbl.Text = text;
			lbl.ForeColor = color;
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
