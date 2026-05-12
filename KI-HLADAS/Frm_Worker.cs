using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.Helpers;
using KI_HLADAS.HLT.ImageProcessing;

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
        GlobalClass _GV = GlobalClass.Instance;

        Frm_WorkerHLT hltDlg = null;

		// 정대 카메라 오버레이 (Frm_WorkerHLT 영역 위에 덮어씌움)
		private PictureBox _alignOverlay = null;
		private HLTController _hltController;
		private volatile bool _overlayVisible;
		private volatile bool _suppressAlignOverlay;
        private CancellationTokenSource _DevicePositioncts;

        // 측정 모드용 CrossControl
        private CrossControl _crossControl;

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
			_hltController = GlobalClass.Instance.HLTController;
			CreateDlgs();
			CreateCrossControl();

            if (_hltController != null)
			{
				_hltController.AlignCameraStopped += OnAlignmentStopped;
				_hltController.AlignAnalysisCompleted += OnAlignmentComplete;
			}

			//Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnTestStepChanged);
			Broker.testBroker.Subscribe(Topics.Test.ProcessMsg, OnProcessMessage);
			Broker.testBroker.Subscribe(Topics.Test.ModelMsg, OnModelMessage);
			Broker.testBroker.Subscribe(Topics.Test.DirMsg, OnDirMessage);
            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);
            Broker.HLTBroker.Subscribe(Topics.HLT.CandelaValue, OnCandelaReset);
            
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
        }

        private void PLC_Status_Tick(object sender, EventArgs e)
		{
			if (_GV.PLCRead == null) return;
            short plcX = _GV.PLCRead.Get1XPos();
            short plcY = _GV.PLCRead.Get3YPos();
            short plcZ = _GV.PLCRead.Get2ZPos();

            stcDeviceXPosition.Text = plcX.ToString();
            stcDeviceYPosition.Text = plcY.ToString();
            stcDeviceZPosition.Text = plcZ.ToString();
        }

        private void AlignCopy_Tick(object sender, EventArgs e)
        {
            if (_GV._bAlignStart)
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
            if (_GV._vStart)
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

			HLT_MSG msg = (HLT_MSG)data;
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
				if (_candelaReset) return;

				double.TryParse(msg.HAngle, out _lastCmX);
				double.TryParse(msg.VAngle, out _lastCmY);
				int.TryParse(msg.Candela, out _lastCD);
				UpdateUnitDisplay();
				CandelaValue(_lastCD);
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
			}
		}

		private void ShowCrossControl()
		{
			if (_crossControl == null) return;
			if (hltDlg != null) hltDlg.Visible = false;
			_crossControl.SetCanvas(_crossControl.Width, _crossControl.Height);
			_crossControl.Visible = true;
			_crossControl.BringToFront();
		}

		private void HideCrossControl()
		{
			if (_crossControl != null)
				_crossControl.Visible = false;
			if (hltDlg != null) hltDlg.Visible = true;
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
            if (msg != null)
            {
                cButton2.Text = msg;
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

        /*private void OnTestStepChanged(object data)
		{
			if (this.InvokeRequired)
			{
				this.BeginInvoke(new Action<object>(OnTestStepChanged), data);
				return;
			}

			string step = data as string;
			if (step == null) return;

			switch (step)
			{
				case "STEP_HLT_MEASURE":
				case "STEP_HLT_MEASURE_CHECK":
					ShowCrossControl();
					HideAlignOverlay();
					break;

				case "STEP_END_CYCLE":
					HideAlignOverlay();
					HideCrossControl();
					CandelaValue(-1);
					break;

				case "STEP_WAIT":
					if (_hltController != null && !_hltController.IsAlignmentRunning)
						HideAlignOverlay();
					HideCrossControl();
					CandelaValue(-1);
					break;

				case "STEP_HLT_HOME_MOVE":
				case "STEP_HLT_HOME_MOVE_CHECK":
				case "STEP_HLT_MOVE":
				case "STEP_HLT_MOVE_CHECK":
				case "STEP_HLT_MOVE_ALIGN":
				case "STEP_HLT_MOVE_ALIGN_CHECK":
					_suppressAlignOverlay = false;
					if (hltDlg != null) hltDlg.Visible = false;
					break;
			}
		}*/

        private void ShowDevicePosition()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ShowDevicePosition)); // UI 스레드에서 다시 실행
                return;
            }

            int nDeviceX = 0;
            int nDeviceY = 0;

            nDeviceX = _GV.PLCRead.GetHLTXPosition();
            nDeviceY = _GV.PLCRead.GetHLTYPosition();

            stcDeviceXPosition.Text = nDeviceX.ToString();
            stcDeviceZPosition.Text = nDeviceY.ToString();
        }

        private bool _candelaReset = false;

        private void OnCandelaReset(object data)
        {
            if (data is int cd)
            {
                if (cd < 0) _candelaReset = true;
                else _candelaReset = false;
                CandelaValue(cd);
            }
        }

        private void CandelaValue(int cd)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => CandelaValue(cd)));
                return;
            }
            if (cd < 0)
            {
                stcCameraCandela.Text = "-";
                stcCameraXPosition.Text = "-";
                stcCameraYPosition.Text = "-";
                stcCameraXPosition.HeadDisplay = 0;
                stcCameraYPosition.HeadDisplay = 0;
            }
            else
            {
                stcCameraCandela.Text = cd.ToString();
            }
        }

        private void Frm_Worker_FormClosing(object sender, FormClosingEventArgs e)
		{
			//Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnTestStepChanged);
			Broker.testBroker.Unsubscribe(Topics.Test.ProcessMsg, OnProcessMessage);
			Broker.testBroker.Unsubscribe(Topics.Test.ModelMsg, OnModelMessage);
			Broker.testBroker.Unsubscribe(Topics.Test.DirMsg, OnDirMessage);
			Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTPositionMessage);
			Broker.HLTBroker.Unsubscribe(Topics.HLT.CandelaValue, OnCandelaReset);

			_overlayVisible = false;

			if (_hltController != null)
			{
				_hltController.AlignCameraStopped -= OnAlignmentStopped;
				_hltController.AlignAnalysisCompleted -= OnAlignmentComplete;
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
		}
	}
}
