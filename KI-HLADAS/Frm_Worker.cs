using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.ImageProcessing;

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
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
		private volatile bool _suppressAlignOverlay;
        private CancellationTokenSource _DevicePositioncts;

        // 측정 모드용 CrossControl
        private CrossControl _crossControl;
        private AlignmentResult _lastAlignment;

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
				_hltController.OnRawCameraFrame += OnMeasurementRawFrame;
				_hltController.OnAlignmentComplete += OnAlignmentComplete;
			}

			Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnTestStepChanged);
			Broker.testBroker.Subscribe(Topics.Test.ProcessMsg, OnProcessMessage);
			Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);
            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, UpdateMessage);
			Broker.HLTBroker.Subscribe(Topics.HLT.ClearOverlay, OnClearOverlay);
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

		private void OnAlignmentComplete(AlignmentResult result)
		{
			_lastAlignment = result;
		}

		private void OnClearOverlay(object data)
		{
			bool suppress = true;
			if (data is bool b) suppress = b;

			_suppressAlignOverlay = suppress;

			if (_alignOverlay == null || _alignOverlay.IsDisposed) return;
			try
			{
				_alignOverlay.BeginInvoke(new Action(() =>
				{
					if (_alignOverlay == null || _alignOverlay.IsDisposed) return;
					_overlayVisible = false;
					_alignOverlay.Visible = false;
					Bitmap old = _alignOverlay.Image as Bitmap;
					_alignOverlay.Image = null;
					if (old != null) old.Dispose();
				}));
			}
			catch { }
		}

		private void OnAlignmentRawFrame(byte[] data, int w, int h, bool isMono)
		{
			if (_suppressAlignOverlay) return;
			if (_alignOverlay == null || _alignOverlay.IsDisposed) return;

			try
			{
				Bitmap raw = IDSCamera.CreateBitmapFromRaw(data, w, h, isMono);
				Bitmap bmp = ConvertTo32bpp(raw);
				DrawCrosshairOnBitmap(bmp);

				_alignOverlay.BeginInvoke(new Action(() =>
				{
					if (_alignOverlay == null || _alignOverlay.IsDisposed)
					{
						bmp.Dispose();
						return;
					}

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
			}
		}

		/// <summary>
		/// 정대 카메라 중지 이벤트 수신 → 오버레이 숨김
		/// </summary>
		private void OnAlignmentStopped()
		{
			HideAlignOverlay();
		}

		private void OnMeasurementRawFrame(byte[] data, int w, int h, bool isMono)
		{
			if (_suppressAlignOverlay) return;
			if (_alignOverlay == null || _alignOverlay.IsDisposed) return;
			if (_crossControl != null && _crossControl.Visible) return;
			if (_hltController != null && _hltController.IsAlignmentRunning) return;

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
			catch { }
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

				// 정대 모드 진입 → CrossControl 숨김 + 오버레이 억제 해제
				case "STEP_HLT_MOVE_ALIGN":
				case "STEP_HLT_MOVE_ALIGN_CHECK":
					_suppressAlignOverlay = false;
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

		private Bitmap ConvertTo32bpp(Bitmap src)
		{
			if ((src.PixelFormat & PixelFormat.Indexed) == 0)
				return src;

			Bitmap dst = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
			using (Graphics g = Graphics.FromImage(dst))
				g.DrawImage(src, 0, 0, src.Width, src.Height);
			src.Dispose();
			return dst;
		}

		private void DrawCrosshairOnBitmap(Bitmap bmp)
		{
			var alignment = _lastAlignment;
			int bw = bmp.Width;
			int bh = bmp.Height;
			float centerX = bw / 2f;
			float centerY = bh / 2f;

			float crossX = centerX;
			float crossY = centerY;
			bool hasResult = false;

			if (alignment != null && alignment.IsValid && alignment.LampCount >= 1)
			{
				crossX = alignment.BoundaryCenter.X;
				crossY = alignment.BoundaryCenter.Y;
				hasResult = true;
			}

			float crossWorldX = crossX - centerX;
			float crossWorldY = centerY - crossY;
			bool inside = Math.Abs(crossWorldX) <= 100 && Math.Abs(crossWorldY) <= 100;

			using (Graphics g = Graphics.FromImage(bmp))
			{
				g.SmoothingMode = SmoothingMode.AntiAlias;

				float halfSq = 100f;
				using (Brush sqBrush = new SolidBrush(
					inside ? Color.FromArgb(50, Color.Ivory) : Color.FromArgb(40, Color.DimGray)))
					g.FillRectangle(sqBrush, centerX - halfSq, centerY - halfSq, halfSq * 2, halfSq * 2);
				using (Pen sqPen = new Pen(Color.FromArgb(80, Color.Gray), 1f))
					g.DrawRectangle(sqPen, centerX - halfSq, centerY - halfSq, halfSq * 2, halfSq * 2);

				using (Pen axisPen = new Pen(Color.FromArgb(150, Color.DarkGray), 1.5f))
				{
					g.DrawLine(axisPen, 0, centerY, bw, centerY);
					g.DrawLine(axisPen, centerX, 0, centerX, bh);
				}

				float tickStep = 100f;
				using (Pen tickPen = new Pen(Color.Gray, 1))
				using (Font font = new Font("Segoe UI", 8))
				using (Brush labelBrush = new SolidBrush(Color.Red))
				{
					for (float t = tickStep; t < bw / 2f; t += tickStep)
					{
						g.DrawLine(tickPen, centerX + t, centerY - 5, centerX + t, centerY + 5);
						g.DrawString(t.ToString("0"), font, labelBrush, centerX + t - 10, centerY + 8);
						g.DrawLine(tickPen, centerX - t, centerY - 5, centerX - t, centerY + 5);
						g.DrawString((-t).ToString("0"), font, labelBrush, centerX - t - 15, centerY + 8);
					}
					for (float t = tickStep; t < bh / 2f; t += tickStep)
					{
						g.DrawLine(tickPen, centerX - 5, centerY - t, centerX + 5, centerY - t);
						g.DrawString(t.ToString("0"), font, labelBrush, centerX + 6, centerY - t - 6);
						g.DrawLine(tickPen, centerX - 5, centerY + t, centerX + 5, centerY + t);
						g.DrawString((-t).ToString("0"), font, labelBrush, centerX + 6, centerY + t - 6);
					}
				}

				Color crossColor = inside ? Color.LimeGreen : Color.Red;
				float armLen = 80f;
				float slope = 0.3f;

				using (Pen pen = new Pen(crossColor, 2f))
				{
					g.DrawLine(pen, crossX, crossY - armLen, crossX, crossY + armLen);
					g.DrawLine(pen, crossX - armLen, crossY, crossX, crossY);
					g.DrawLine(pen, crossX, crossY, crossX + armLen, crossY - armLen * slope);
				}

				float arrowThreshold = 5f;
				float arrowSize = 50f;
				using (Pen arrowPen = new Pen(Color.Red, 3f))
				{
					if (Math.Abs(crossWorldX) >= arrowThreshold)
					{
						float ay = bh - 40f;
						if (crossWorldX > 0)
						{
							g.DrawLine(arrowPen, centerX + arrowSize, ay, centerX - arrowSize, ay);
							g.DrawLine(arrowPen, centerX - arrowSize, ay, centerX - arrowSize + 10, ay - 10);
							g.DrawLine(arrowPen, centerX - arrowSize, ay, centerX - arrowSize + 10, ay + 10);
						}
						else
						{
							g.DrawLine(arrowPen, centerX - arrowSize, ay, centerX + arrowSize, ay);
							g.DrawLine(arrowPen, centerX + arrowSize, ay, centerX + arrowSize - 10, ay - 10);
							g.DrawLine(arrowPen, centerX + arrowSize, ay, centerX + arrowSize - 10, ay + 10);
						}
					}

					if (Math.Abs(crossWorldY) >= arrowThreshold)
					{
						float ax = bw - bw / 20f;
						float ayCtr = bh - 60f;
						float arrowV = 40f;
						if (crossWorldY > 0)
						{
							g.DrawLine(arrowPen, ax, ayCtr - arrowV, ax, ayCtr + arrowV);
							g.DrawLine(arrowPen, ax, ayCtr + arrowV, ax - 10, ayCtr + arrowV - 10);
							g.DrawLine(arrowPen, ax, ayCtr + arrowV, ax + 10, ayCtr + arrowV - 10);
						}
						else
						{
							g.DrawLine(arrowPen, ax, ayCtr - arrowV, ax, ayCtr + arrowV);
							g.DrawLine(arrowPen, ax, ayCtr - arrowV, ax - 10, ayCtr - arrowV + 10);
							g.DrawLine(arrowPen, ax, ayCtr - arrowV, ax + 10, ayCtr - arrowV + 10);
						}
					}
				}

				if (hasResult)
				{
					bool hasLeft = (alignment.LeftLampCenter.X != 0 || alignment.LeftLampCenter.Y != 0);
					bool hasRight = (alignment.RightLampCenter.X != 0 || alignment.RightLampCenter.Y != 0);

					using (Pen lampPen = new Pen(Color.Cyan, 2f))
					{
						if (hasLeft)
						{
							float lx = alignment.LeftLampCenter.X;
							float ly = alignment.LeftLampCenter.Y;
							g.DrawLine(lampPen, lx - 20, ly, lx + 20, ly);
							g.DrawLine(lampPen, lx, ly - 20, lx, ly + 20);
						}
						if (alignment.LampCount >= 2 && hasRight)
						{
							float rx = alignment.RightLampCenter.X;
							float ry = alignment.RightLampCenter.Y;
							g.DrawLine(lampPen, rx - 20, ry, rx + 20, ry);
							g.DrawLine(lampPen, rx, ry - 20, rx, ry + 20);
						}
					}
				}

				using (Font hudFont = new Font("Segoe UI", 9f))
				{
					g.DrawString($"Cross: {crossWorldX:F1}, {crossWorldY:F1}",
						hudFont, Brushes.White, bw - 200, 10);
				}
			}
		}

        private void Frm_Worker_FormClosing(object sender, FormClosingEventArgs e)
		{
			Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnTestStepChanged);
			Broker.testBroker.Unsubscribe(Topics.Test.ProcessMsg, OnProcessMessage);
			Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTPositionMessage);
			Broker.HLTBroker.Unsubscribe(Topics.HLT.ClearOverlay, OnClearOverlay);

			_overlayVisible = false;

			if (_hltController != null)
			{
				_hltController.OnAlignmentRawFrame -= OnAlignmentRawFrame;
				_hltController.OnAlignmentStopped -= OnAlignmentStopped;
				_hltController.OnRawCameraFrame -= OnMeasurementRawFrame;
				_hltController.OnAlignmentComplete -= OnAlignmentComplete;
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
