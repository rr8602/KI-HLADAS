using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;

using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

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
        private CancellationTokenSource _DevicePositioncts;

        // 측정 모드용 CrossControl
        private CrossControl _crossControl;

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
			CreateAlignOverlay();
			CreateCrossControl();

			if (_hltController != null)
			{
				_hltController.OnAlignmentRawFrame += OnAlignmentRawFrame;
				_hltController.OnAlignmentStopped += OnAlignmentStopped;
			}

			Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnTestStepChanged);
			Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);
            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, UpdateMessage);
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
			_crossControl.Size = new Size(1400, Constants.WorkerViewHeight - 120);
			_crossControl.Visible = false;
			this.Controls.Add(_crossControl);
		}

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
			else if (msg.Command == "Position" && _crossControl != null && _crossControl.Visible)
			{
				float xPos, yPos;
				float.TryParse(msg.XPos, out xPos);
				float.TryParse(msg.YPos, out yPos);
				_crossControl.SetCrossPosition(xPos, yPos);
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

		private void CreateAlignOverlay()
		{
			_alignOverlay = new DoubleBufferedPictureBox();
			_alignOverlay.Name = "alignOverlay";
			_alignOverlay.Location = new Point(15, 110);
			_alignOverlay.Size = new Size(1400, Constants.WorkerViewHeight - 120);
			_alignOverlay.BackColor = Color.Black;
			_alignOverlay.SizeMode = PictureBoxSizeMode.StretchImage;
			_alignOverlay.Visible = false;

			this.Controls.Add(_alignOverlay);
			_alignOverlay.BringToFront();
		}

		/// <summary>
		/// 정대 카메라 프레임 수신 → Bitmap 변환 → 오버레이에 표시
		/// 프레임이 들어오면 자동으로 오버레이 표시 (수동 START/TestThread 모두 대응)
		/// </summary>
		private void OnAlignmentRawFrame(byte[] data, int w, int h, bool isMono)
		{
			if (_alignOverlay == null || _alignOverlay.IsDisposed) return;

			try
			{
				Bitmap bmp = IDSCamera.CreateBitmapFromRaw(data, w, h, isMono);

				_alignOverlay.BeginInvoke(new Action(() =>
				{
					if (_alignOverlay == null || _alignOverlay.IsDisposed)
					{
						bmp.Dispose();
						return;
					}

					// 프레임이 들어왔는데 오버레이가 안 보이면 자동 표시
					if (!_overlayVisible)
					{
						_overlayVisible = true;
						_alignOverlay.Visible = true;
						_alignOverlay.BringToFront();
					}

					Bitmap old = _alignOverlay.Image as Bitmap;
					_alignOverlay.Image = bmp;
					if (old != null) old.Dispose();
				}));
			}
			catch
			{
				// 프레임 손실은 무시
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

        private void UpdateMessage(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(UpdateMessage), data);
                return;
            }
            HLT_MSG msg = (HLT_MSG)data;

            if (msg.Command == "Position")
            {
                int xPos;
                int yPos;
                int.TryParse(msg.XPos, out xPos);
                int.TryParse(msg.YPos, out yPos);

                int nCameraXHead = 0;
                if (xPos < 0) nCameraXHead = 3;
                else if (xPos > 0) nCameraXHead = 4;
                else nCameraXHead = 0;

                stcCameraXPosition.HeadDisplay = nCameraXHead;
                stcCameraXPosition.Text = msg.XPos;

                int nCameraYHead = 0;
                if (yPos < 0) nCameraYHead = 2;
                else if (yPos > 0) nCameraYHead = 1;
                else nCameraYHead = 0;

                stcCameraYPosition.HeadDisplay = nCameraYHead;
                stcCameraYPosition.Text = msg.YPos;

            }
        }

        private void OnTestStepChanged(object data)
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
				// 측정 시작 → 정대 오버레이 숨김, CrossControl 표시
				case "STEP_HLT_MEASURE":
				case "STEP_HLT_MEASURE_CHECK":
					HideAlignOverlay();
					ShowCrossControl();
					break;

				case "STEP_END_CYCLE":
					HideAlignOverlay();
					HideCrossControl();
					break;

				// STEP_WAIT: 정대 카메라가 실제로 꺼졌으면 숨김
				case "STEP_WAIT":
					if (_hltController != null && !_hltController.IsAlignmentRunning)
						HideAlignOverlay();
					HideCrossControl();
					break;

				// 정대 모드 진입 → CrossControl 숨김
				case "STEP_HLT_MOVE_ALIGN":
				case "STEP_HLT_ALIGN_CHECK":
					HideCrossControl();
					break;
			}
		}

        private void CancelDevicePositionToken()
        {
            if (_DevicePositioncts != null && !_DevicePositioncts.IsCancellationRequested)
            {
                try { _DevicePositioncts.Cancel(); }
                catch (ObjectDisposedException) { } // 이미 Dispose된 경우 무시
            }
        }
        private void TaskDevicePosition()
        {
            CancelDevicePositionToken();
            _DevicePositioncts = new CancellationTokenSource();
            Task.Run(() => TaskDevicePositionRun(_DevicePositioncts.Token));
        }
        private void TaskDevicePositionRun(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    ShowDevicePosition();
                }
                catch (Exception ex)
                {
                    GWA.STM("ShowDevicePosition Error: " + ex.Message);
                }
                Thread.Sleep(100);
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

            nDeviceX = _GV.PLCRead.GetHLTXPosition();
            nDeviceY = _GV.PLCRead.GetHLTYPosition();

            stcDeviceXPosition.Text = nDeviceX.ToString();
            stcDeviceYPosition.Text = nDeviceY.ToString();


        }

        private void Frm_Worker_FormClosing(object sender, FormClosingEventArgs e)
		{
			Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnTestStepChanged);
			Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTPositionMessage);

			_overlayVisible = false;

			if (_hltController != null)
			{
				_hltController.OnAlignmentRawFrame -= OnAlignmentRawFrame;
				_hltController.OnAlignmentStopped -= OnAlignmentStopped;
			}

			if (_alignOverlay != null)
			{
				Bitmap old = _alignOverlay.Image as Bitmap;
				_alignOverlay.Image = null;
				if (old != null) old.Dispose();
				_alignOverlay.Dispose();
				_alignOverlay = null;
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
