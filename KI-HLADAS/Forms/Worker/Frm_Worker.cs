using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.Helpers;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.Messaging;
using KI_HLADAS.Models;
using KI_HLADAS.PLC;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using Timer = System.Windows.Forms.Timer;

namespace KI_HLADAS
{
	public partial class Frm_Worker : Form
	{
		private Point mousePoint;
        private readonly PLCRead _plcRead;
        private readonly TestThread _testThread;
        private readonly HLTController _hlt;

        Frm_WorkerHLT hltDlg = null;

		// 정대 카메라 오버레이 (Frm_WorkerHLT 영역 위에 덮어씌움)
		private PictureBox _alignOverlay = null;
		private HLTController _hltController;
		private volatile bool _overlayVisible;
		private volatile bool _suppressAlignOverlay;
        private CancellationTokenSource _DevicePositioncts;

        // 측정 모드용 CrossControl
        private CrossControl _crossControl;

        // HLT 검사 결과 화면
        private Frm_HLTResult _hltResultDlg;

        // 정대 탭 카메라 미러 (CrossControl 위에 표시)
        private PictureBox _cameraMirror;
        private volatile bool _alignTabActive = true;

        // 단위 토글 (cm ↔ 각도)
        private bool _showDegree = false;
        private double _lastCmX, _lastCmY;
        private const double CM_PER_DEGREE = 17.45;
        private volatile bool _mirrorSuppressed;
        private Timer _timer_aligncopy;
        private Timer _timer_viewcopy;
        private Timer _timer_PLC_STATUS;

		private int _lastCD;
        private Label _lblLoading;
        private Label _lblAlarmOverlay;

        public Frm_Worker()
            : this(Program.Services.GetService<PLCRead>(),
                   Program.Services.GetService<TestThread>(),
                   Program.Services.GetService<HLTController>()) { }

        public Frm_Worker(PLCRead plcRead, TestThread testThread, HLTController hlt)
		{
			InitializeComponent();
            _plcRead = plcRead;
            _testThread = testThread;
            _hlt = hlt;
            CreateLoadingLabel();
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

		private void Frm_Worker_MouseDown(object sender, MouseEventArgs e)
		{
			mousePoint = new Point(e.X, e.Y);
		}

		private void Frm_Worker_MouseMove(object sender, MouseEventArgs e)
		{
			if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
			{
				Location = new Point(Left - (mousePoint.X - e.X), Top - (mousePoint.Y - e.Y));
			}
		}

		private void Frm_Worker_Load(object sender, EventArgs e)
		{
			_hltController = _hlt;
			CreateDlgs();
			CreateCrossControl();
			HideCrossControl();

            if (_hltController != null)
			{
				_hltController.AlignCameraStopped += OnAlignmentStopped;
				_hltController.AlignAnalysisCompleted += OnAlignmentComplete;
                _hltController.CameraConnectionChanged += OnCameraConnectionChanged;
			}
            CheckLoadingComplete();

            Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnBenchMsgForReset);
			Broker.testBroker.Subscribe(Topics.Test.ProcessMsg, OnProcessMessage);
			Broker.testBroker.Subscribe(Topics.Test.ModelMsg, OnModelMessage);
			Broker.testBroker.Subscribe(Topics.Test.DirMsg, OnDirMessage);
            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);
            Broker.HLTBroker.Subscribe(Topics.HLT.CandelaValue, OnCandelaReset);
            Broker.HLTBroker.Subscribe(Topics.HLT.Result, OnHLTResult);
            Broker.HLTBroker.Subscribe(Topics.HLT.CalibrationActive, OnCalibrationActive);
            Broker.HLTBroker.Subscribe(Topics.HLT.CalibrationFrame, OnCalibrationFrame);
            Broker.testBroker.Subscribe(Topics.LoadingTimeout, OnLoadingTimeout);
            Broker.noticeBroker.Subscribe(Topics.Notice, OnNoticeForAlarm);

            CreateAlarmOverlay();

            _timer_aligncopy = new Timer();
            _timer_aligncopy.Interval = 500;
            _timer_aligncopy.Tick += AlignCopy_Tick;
            _timer_aligncopy.Start();

            _timer_viewcopy = new Timer();
            _timer_viewcopy.Interval = 500;
            _timer_viewcopy.Tick += ViewCopy_Tick;
            _timer_viewcopy.Start();

            _timer_PLC_STATUS = new Timer();
            _timer_PLC_STATUS.Interval = 500;
            _timer_PLC_STATUS.Tick += PLC_Status_Tick;
            _timer_PLC_STATUS.Start();

            // 초기 상태: CrossControl 표시 (로딩 라벨 아래)
            if (hltDlg != null) { hltDlg.Show(); hltDlg.BringToFront(); }
            if (_lblLoading != null) _lblLoading.BringToFront();
        }

        private void PLC_Status_Tick(object sender, EventArgs e)
		{
			if (_plcRead == null) return;
            short plcX = _plcRead.Get1XPos();
            short plcY = _plcRead.Get3YPos();
            short plcZ = _plcRead.Get2ZPos();

            stcDeviceXPosition.Text = plcX.ToString();
            stcDeviceYPosition.Text = plcY.ToString();
            stcDeviceZPosition.Text = (plcZ + 546).ToString();
        }

        private void AlignCopy_Tick(object sender, EventArgs e)
        {
            if (_testThread.AlignActive)
			{
                Rectangle area = new Rectangle(138, 100, 1320, 704);
                GWA.CaptureScreenAreaToPictureBox(pic_copy, area);
				pic_copy.Visible = true;
            }
			else
			{
				pic_copy.Visible = false;
			}
        }

        private void ViewCopy_Tick(object sender, EventArgs e)
        {
            if (_isCalibrating) return; // 교정 중에는 CalibrationFrame 토픽으로 처리

            if (_hlt.ViewerActive)
            {
                Rectangle area = new Rectangle(135, 100, 1320, 704);
                GWA.CaptureScreenAreaToPictureBox(pic_view_copy, area);
                pic_view_copy.Visible = true;
            }
            else
            {
                pic_view_copy.Visible = false;
            }
        }

        private void OnCalibrationActive(object data)
        {
            if (!(data is bool active)) return;
            _isCalibrating = active;
            if (this.InvokeRequired) { this.BeginInvoke(new Action(() => OnCalibrationActive(data))); return; }

            if (active)
            {
                _savedPicLocation = pic_view_copy.Location;
                _savedPicSize     = pic_view_copy.Size;
                _savedPicSizeMode = pic_view_copy.SizeMode;

                pic_view_copy.Location = new Point(15, 110);
                pic_view_copy.Size     = new Size(1500, Constants.WorkerViewHeight - 120);
                pic_view_copy.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                pic_view_copy.Visible  = false;
                pic_view_copy.Location = _savedPicLocation;
                pic_view_copy.Size     = _savedPicSize;
                pic_view_copy.SizeMode = _savedPicSizeMode;
            }
        }

        private void OnCalibrationFrame(object data)
        {
            if (!(data is System.Drawing.Bitmap bmp)) return;
            if (this.IsDisposed) { bmp.Dispose(); return; }
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => OnCalibrationFrame(bmp)));
                return;
            }
            pic_view_copy.Visible = true;
            CameraDisplayHelper.SwapImage(pic_view_copy, bmp);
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
			hltDlg.Height = Constants.WorkerViewHeight - 120;
			hltDlg.Show();

            _hltResultDlg = new Frm_HLTResult();
            _hltResultDlg.TopLevel = false;
            _hltResultDlg.FormBorderStyle = FormBorderStyle.None;
            this.Controls.Add(_hltResultDlg);
            _hltResultDlg.StartPosition = FormStartPosition.Manual;
            _hltResultDlg.Location = new Point(15, 110);
            _hltResultDlg.Width = nHltWidth;
            _hltResultDlg.Height = Constants.WorkerViewHeight - 120;
		}

        private void CreateLoadingLabel()
        {
            _lblLoading = new Label();
            _lblLoading.Text = "시스템 로딩중...";
            _lblLoading.Font = new Font("맑은 고딕", 48f, FontStyle.Bold);
            _lblLoading.ForeColor = Color.White;
            _lblLoading.BackColor = Color.FromArgb(20, 20, 20);
            _lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            _lblLoading.Dock = DockStyle.Fill;
            this.Controls.Add(_lblLoading);
            _lblLoading.BringToFront();
        }

        private void CheckLoadingComplete()
        {
            if (_hltController == null) return;
            if (_hltController.IsAlignmentCameraConnected && _hltController.IsMeasurementCameraConnected)
                HideLoadingLabel();
        }

        private void HideLoadingLabel()
        {
            if (_lblLoading == null) return;
            if (this.InvokeRequired) { this.BeginInvoke(new Action(HideLoadingLabel)); return; }
            _lblLoading.Visible = false;
        }

        private void OnCameraConnectionChanged()
        {
            CheckLoadingComplete();
        }

        private void OnLoadingTimeout(object data)
        {
            HideLoadingLabel();
        }

		private void CreateCrossControl()
		{
			_crossControl = new CrossControl();
			_crossControl.Location = new Point(15, 110);
			_crossControl.Size = new Size(1500, Constants.WorkerViewHeight - 120);
			_crossControl.Visible = false;
			this.Controls.Add(_crossControl);
		}

        /// <summary>
        /// HLT.Msg 수신: MeasureMode/AlignMode 전환 + Position 좌표 업데이트 (CrossControl + cm 환산)
        /// </summary>
        private void OnHLTPositionMessage(object data)
		{
			if (this.InvokeRequired)
			{
				this.BeginInvoke(new Action<object>(OnHLTPositionMessage), data);
				return;
			}

			HltStatusMessage msg = (HltStatusMessage)data;
			if (msg.Command == "MeasureMode")
			{
				HideAlignOverlay();
				ShowCrossControl();
			}
			else if (msg.Command == "AlignMode")
			{
				HideCrossControl();
			}
			else if (msg.Command == "Position")
			{
				if (_candelaReset && !_isCalibrating) return;

				if (!msg.IsValid)
				{
					_lastCmX = 0; _lastCmY = 0; _lastCD = 0;
					if (_crossControl != null) _crossControl.IsActive = false;
					UpdateUnitDisplay();
					CandelaValue(-1);
					return;
				}

				double.TryParse(msg.HAngle, out _lastCmX);
				double.TryParse(msg.VAngle, out _lastCmY);
				int.TryParse(msg.Candela, out _lastCD);
				if (_crossControl != null)
				{
					_crossControl.IsHighBeam = (msg.BeamType == "High");
					_crossControl.IsActive = true;
				}
				UpdateUnitDisplay();
				CandelaValue(_lastCD, msg.BeamType == "High");
            }
		}

		/// <summary>
		/// 단위 토글: cm ↔ DMS (stcCamera 동기화)
		/// </summary>
		private void BtnUnitToggle_Click(object sender, EventArgs e)
		{
			_showDegree = !_showDegree;
			btnUnitToggleX.Text = _showDegree ? "각도" : "cm";
			btnUnitToggleY.Text = _showDegree ? "각도" : "cm";
			if (_crossControl != null) _crossControl.ShowDegree = _showDegree;
			
			if (!_candelaReset)
				UpdateUnitDisplay();
		}

		/// <summary>
		/// 소수점 각도 → DMS 문자열 변환 (예: 1.53° → "1° 31'")
		/// </summary>
		private string ToDMS(double decimalDegrees)
		{
			bool neg = decimalDegrees < 0;
			double abs = Math.Abs(decimalDegrees);
			int deg = (int)abs;
			double remainder = (abs - deg) * 60.0;
			int min = (int)remainder;
			if (min == 60) { deg++; min = 0; }
			return string.Format("{0}{1}°{2}'", neg ? "-" : "", deg, min);
		}

		private void UpdateUnitDisplay()
		{
			if (_showDegree)
			{
				double degX = _lastCmX / CM_PER_DEGREE;
				double degY = _lastCmY / CM_PER_DEGREE;
				stcCameraXPosition.HeadDisplay = degX < 0 ? 3 : degX > 0 ? 4 : 0;
				stcCameraXPosition.Text = ToDMS(degX);
				stcCameraYPosition.HeadDisplay = degY < 0 ? 2 : degY > 0 ? 1 : 0;
				stcCameraYPosition.Text = ToDMS(degY);
			}
			else
			{
				stcCameraXPosition.HeadDisplay = _lastCmX < 0 ? 3 : _lastCmX > 0 ? 4 : 0;
				stcCameraXPosition.Text = string.Format("{0:F1}", _lastCmX);
				stcCameraYPosition.HeadDisplay = _lastCmY < 0 ? 2 : _lastCmY > 0 ? 1 : 0;
				stcCameraYPosition.Text = string.Format("{0:F1}", _lastCmY);
			}

			// CrossControl에 항상 cm 값 전달 (축 라벨은 ShowDegree로 내부 변환)
			if (_crossControl != null && _crossControl.Visible)
			{
                _crossControl.SetCrossPosition((float)_lastCmX, (float)_lastCmY);
                Color posColor = _crossControl.IsInsidePassRange ? Color.Lime : Color.Red;
                stcCameraXPosition.ForeColor = posColor;
                stcCameraYPosition.ForeColor = posColor;
            }
		}

		private void ShowCrossControl()
		{
			if (_crossControl == null) return;
			_crossControl.SetCanvas(_crossControl.Width, _crossControl.Height);
			_crossControl.Visible = true;
			_crossControl.BringToFront();
		}

		private void HideCrossControl()
		{
			if (_crossControl != null)
			{
				_crossControl.IsActive = false;
				_crossControl.SetCrossPosition(0, 0);
				_crossControl.Visible = false;
			}
		}

		private void OnAlignmentComplete(AlignmentResult result)
		{
			// 정대 모드: PLC 서보 위치를 stcCamera에 표시
			if (this.InvokeRequired)
			{
				this.BeginInvoke(new Action<AlignmentResult>(OnAlignmentComplete), result);
				return;
			}
		}

		/// <summary>
		/// 정대 카메라 중지 이벤트 수신 → 오버레이 숨김
		/// </summary>
		private void OnAlignmentStopped()
		{
			HideAlignOverlay();
		}


		public void HideAlignOverlay()
		{
			if (this.InvokeRequired)
			{
				this.BeginInvoke(new Action(HideAlignOverlay));
				return;
			}

			if (_alignOverlay == null) return;
			_overlayVisible = false;
			_alignOverlay.Visible = false;

			// 오버레이 이미지 해제
			Bitmap old = _alignOverlay.Image as Bitmap;
			_alignOverlay.Image = null;
			if (old != null) old.Dispose();
		}

        private void OnModelMessage(object model)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnModelMessage), model);
                return;
            }

            string msg = model as string;
            if (msg != null)
            {
                cButton1.Text = msg;
            }
        }

        private void OnProcessMessage(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnProcessMessage), data);
                return;
            }

            string msg = data as string;
            if (!string.IsNullOrEmpty(msg))
            {
                bool isError = msg.StartsWith("⚠");
                string display = isError ? msg.Split('\n')[0] : msg;
                cButton2.Text = display;
                cButton2.ForeColor = isError ? Color.Red : Color.White;
            }
        }

        private void OnDirMessage(object dir)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnDirMessage), dir);
                return;
            }

            string msg = dir as string;
            if (msg != null)
            {
                cButton3.Text = msg;
            }
        }

        private void OnBenchMsgForReset(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnBenchMsgForReset), data);
                return;
            }
            string step = data as string;
            if (step == null) return;

            switch (step)
            {
                case "STEP_END_CYCLE":
                    _candelaReset = true;
                    CandelaValue(-1);
                    HideCrossControl();
                    if (hltDlg != null) { hltDlg.Show(); hltDlg.BringToFront(); }
                    cButton1.Text = "-";
                    cButton2.Text = "완료";
                    cButton2.ForeColor = Color.LimeGreen;
                    cButton3.Text = "-";
                    break;

                case "STEP_WAIT":
                    _candelaReset = true;
                    CandelaValue(-1);
                    HideCrossControl();
                    if (hltDlg != null) { hltDlg.Show(); hltDlg.BringToFront(); }
                    if (_hltResultDlg != null) _hltResultDlg.Hide();
                    cButton1.Text = "-";
                    cButton2.Text = "대기";
                    cButton2.ForeColor = Color.White;
                    cButton3.Text = "-";
                    break;

                case "STEP_EMERGENCY_STOP":
                    _candelaReset = true;
                    CandelaValue(-1);
                    HideCrossControl();
                    if (hltDlg != null) { hltDlg.Show(); hltDlg.BringToFront(); }
                    if (_hltResultDlg != null) _hltResultDlg.Hide();
                    cButton1.Text = "-";
                    cButton3.Text = "-";
                    break;

                case "STEP_HLT_MEASURE":
                case "STEP_HLT_MEASURE_CHECK":
                    _candelaReset = false;
                    if (_hltResultDlg != null) _hltResultDlg.Hide();
                    if (hltDlg != null) { hltDlg.Show(); hltDlg.BringToFront(); }
                    break;

                case "STEP_HLT_HOME_MOVE":
                case "STEP_HLT_HOME_MOVE_CHECK":
                    HideCrossControl();
                    if (_hltResultDlg != null) _hltResultDlg.Hide();
                    pic_copy.BringToFront();
                    break;

                default:
                    if (_hltResultDlg != null) _hltResultDlg.Hide();
                    pic_copy.BringToFront();
                    break;
            }
        }

        private void OnHLTResult(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnHLTResult), data);
                return;
            }

            if (!(data is HltResultMessage)) return;
            HltResultMessage msg = (HltResultMessage)data;

            if (msg.Show && _hltResultDlg != null)
            {
                _hltResultDlg.ShowReport(msg.Result);
                _hltResultDlg.Show();
                _hltResultDlg.BringToFront();
            }
        }

        private void ShowDevicePosition()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ShowDevicePosition)); // UI 스레드에서 다시 실행
                return;
            }

            int nDeviceX = 0;
            int nDeviceY = 0;

            nDeviceX = _plcRead.GetHLTXPosition();
            nDeviceY = _plcRead.GetHLTYPosition();

            stcDeviceXPosition.Text = nDeviceX.ToString();
            stcDeviceZPosition.Text = nDeviceY.ToString();
        }

        private bool _candelaReset = true;
        private volatile bool _isCalibrating = false;

        private Point _savedPicLocation;
        private Size _savedPicSize;
        private PictureBoxSizeMode _savedPicSizeMode;

        private void OnCandelaReset(object data)
        {
            if (data is int cd)
            {
                if (cd < 0) _candelaReset = true;
                else _candelaReset = false;
                CandelaValue(cd);
            }
        }

        private void CandelaValue(int cd, bool isHigh = false)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => CandelaValue(cd, isHigh)));
                return;
            }
            if (cd < 0)
            {
                stcCameraCandela.Text = "-";
                stcCameraCandela.ForeColor = Color.White;
                stcCameraXPosition.Text = "-";
                stcCameraYPosition.Text = "-";
                stcCameraXPosition.HeadDisplay = 0;
                stcCameraYPosition.HeadDisplay = 0;
            }
            else
            {
                stcCameraCandela.Text = (cd / 100 * 100).ToString();
                stcCameraCandela.ForeColor = GetCandelaColor(cd, isHigh);
            }
            stcCameraXPosition.ForeColor = Color.White;
            stcCameraYPosition.ForeColor = Color.White;
        }

        private Color GetCandelaColor(int cd, bool isHigh)
        {
            if (_hltController == null) return Color.White;
            var model = _hltController.CurrentModel;
            var spec = model.GetJudgment(isHigh, true);
            int cdLow = spec.CdLow;
            int cdHigh = spec.CdHigh;
            if (cdLow == 0 && cdHigh == 0) return Color.White;
            return (cd >= cdLow && cd <= cdHigh) ? Color.Lime : Color.Red;
        }

        private void CreateAlarmOverlay()
        {
            _lblAlarmOverlay = new Label();
            _lblAlarmOverlay.Font = new Font("맑은 고딕", 36F, FontStyle.Bold);
            _lblAlarmOverlay.ForeColor = Color.White;
            _lblAlarmOverlay.BackColor = Color.FromArgb(220, 53, 69);
            _lblAlarmOverlay.TextAlign = ContentAlignment.MiddleCenter;
            _lblAlarmOverlay.Visible = false;
            _lblAlarmOverlay.Bounds = pic_view_copy.Bounds;
            this.Controls.Add(_lblAlarmOverlay);
            _lblAlarmOverlay.BringToFront();
        }

        private void OnNoticeForAlarm(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnNoticeForAlarm), data);
                return;
            }

            var msg = (NoticeMessage)data;
            if (msg.IsRed)
            {
                string text = msg.Body;
                if (!string.IsNullOrEmpty(msg.Bottom))
                    text += "\n" + msg.Bottom;
                _lblAlarmOverlay.Text = text;
                _lblAlarmOverlay.Visible = true;
                _lblAlarmOverlay.BringToFront();
            }
            else
            {
                _lblAlarmOverlay.Visible = false;
            }
        }

        private void Frm_Worker_FormClosing(object sender, FormClosingEventArgs e)
		{
            Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnBenchMsgForReset);
			Broker.testBroker.Unsubscribe(Topics.Test.ProcessMsg, OnProcessMessage);
			Broker.testBroker.Unsubscribe(Topics.Test.ModelMsg, OnModelMessage);
			Broker.testBroker.Unsubscribe(Topics.Test.DirMsg, OnDirMessage);
			Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTPositionMessage);
			Broker.HLTBroker.Unsubscribe(Topics.HLT.CandelaValue, OnCandelaReset);
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Result, OnHLTResult);
            Broker.HLTBroker.Unsubscribe(Topics.HLT.CalibrationActive, OnCalibrationActive);
            Broker.HLTBroker.Unsubscribe(Topics.HLT.CalibrationFrame, OnCalibrationFrame);
            Broker.testBroker.Unsubscribe(Topics.LoadingTimeout, OnLoadingTimeout);
            Broker.noticeBroker.Unsubscribe(Topics.Notice, OnNoticeForAlarm);

			_overlayVisible = false;

			if (_hltController != null)
			{
				_hltController.AlignCameraStopped -= OnAlignmentStopped;
				_hltController.AlignAnalysisCompleted -= OnAlignmentComplete;
                _hltController.CameraConnectionChanged -= OnCameraConnectionChanged;
			}

			if (_alignOverlay != null)
			{
				Bitmap old = _alignOverlay.Image as Bitmap;
				_alignOverlay.Image = null;
				if (old != null) old.Dispose();
				_alignOverlay.Dispose();
				_alignOverlay = null;
			}


			if (_cameraMirror != null)
			{
				Bitmap old2 = _cameraMirror.Image as Bitmap;
				_cameraMirror.Image = null;
				if (old2 != null) old2.Dispose();
				_cameraMirror.Dispose();
				_cameraMirror = null;
			}

			if (_crossControl != null)
			{
				_crossControl.Dispose();
				_crossControl = null;
			}

			if (hltDlg != null)
			{
				hltDlg.Close();
				hltDlg.Dispose();
				hltDlg = null;
			}

            if (_hltResultDlg != null)
            {
                _hltResultDlg.Close();
                _hltResultDlg.Dispose();
                _hltResultDlg = null;
            }
		}
	}
}
