using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.ImageProcessing;

namespace KI_HLADAS
{
    public partial class Frm_CameraViewer : Form
    {
        private HLTController _hltController;
        private bool _isAlignTab = true;
        private AlignmentResult _lastAlignment;

        public Frm_CameraViewer()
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

        private void Frm_CameraViewer_Load(object sender, EventArgs e)
        {
            _hltController = GlobalClass.Instance.HLTController;

            if (_hltController != null)
            {
                _hltController.OnAlignmentRawFrame += OnAlignmentRawFrame;
                _hltController.OnRawCameraFrame += OnRawCameraFrame;
                _hltController.OnAlignmentComplete += OnAlignmentComplete;
                _hltController.OnCameraConnectionChanged += OnCameraConnectionChanged;
            }

            typeof(PictureBox).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, picCameraView, new object[] { true });

            UpdateCameraList();
            UpdateButtonStates();
        }

        private void Frm_CameraViewer_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_hltController != null)
            {
                _hltController.OnAlignmentRawFrame -= OnAlignmentRawFrame;
                _hltController.OnRawCameraFrame -= OnRawCameraFrame;
                _hltController.OnAlignmentComplete -= OnAlignmentComplete;
                _hltController.OnCameraConnectionChanged -= OnCameraConnectionChanged;
            }
        }

        public void ReleaseCamera()
        {
            if (_hltController == null) return;

            if (_hltController.IsAlignmentRunning) _hltController.StopAlignment();
            if (_hltController.IsMeasurementRunning) _hltController.StopMeasurement();
            if (_hltController.IsAlignmentCameraConnected) _hltController.DisconnectAlignmentCamera();
            if (_hltController.IsMeasurementCameraConnected) _hltController.DisconnectMeasurementCamera();

            if (this.InvokeRequired)
                this.BeginInvoke(new Action(UpdateButtonStates));
            else
                UpdateButtonStates();
        }

        #region 카메라 목록

        private void UpdateCameraList()
        {
            cboCamera.Items.Clear();
            List<string> cameras = IDSCamera.GetAvailableCameras();
            if (cameras.Count == 0)
            {
                cboCamera.Items.Add("카메라 없음");
            }
            else
            {
                foreach (string cam in cameras)
                    cboCamera.Items.Add(cam);
            }
            if (cboCamera.Items.Count > 0) cboCamera.SelectedIndex = 0;
        }

        private void btnRefreshCameras_Click(object sender, EventArgs e)
        {
            UpdateCameraList();
        }

        #endregion

        #region 탭 전환

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            _isAlignTab = (tabControl.SelectedIndex == 0);
            _lastAlignment = null;

            Bitmap old = picCameraView.Image as Bitmap;
            picCameraView.Image = null;
            if (old != null) old.Dispose();

            Broker.HLTBroker.Publish(Topics.HLT.ClearOverlay, true);

            UpdateButtonStates();
        }

        #endregion

        #region 연결/해제/시작/정지 버튼

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (_hltController == null || cboCamera.SelectedIndex < 0) return;
            int camIdx = cboCamera.SelectedIndex;

            if (_isAlignTab)
            {
                _hltController.ConnectAlignmentCamera(camIdx);
            }
            else
            {
                _hltController.ConnectMeasurementCamera(camIdx);
            }
            UpdateButtonStates();
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            if (_isAlignTab)
            {
                if (_hltController.IsAlignmentRunning) _hltController.StopAlignment();
                _hltController.DisconnectAlignmentCamera();
            }
            else
            {
                if (_hltController.IsMeasurementRunning) _hltController.StopMeasurement();
                _hltController.DisconnectMeasurementCamera();
            }

            picCameraView.Image = null;
            UpdateButtonStates();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            Broker.HLTBroker.Publish(Topics.HLT.ClearOverlay, false);

            if (_isAlignTab)
                _hltController.StartAlignment();
            else
                _hltController.StartMeasurement();

            UpdateButtonStates();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            if (_isAlignTab)
                _hltController.StopAlignment();
            else
                _hltController.StopMeasurement();

            UpdateButtonStates();
        }

        private void OnCameraConnectionChanged()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(UpdateButtonStates));
                return;
            }
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            if (_hltController == null) return;

            bool connected, running;
            if (_isAlignTab)
            {
                connected = _hltController.IsAlignmentCameraConnected;
                running = _hltController.IsAlignmentRunning;
            }
            else
            {
                connected = _hltController.IsMeasurementCameraConnected;
                running = _hltController.IsMeasurementRunning;
            }

            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            btnStart.Enabled = connected && !running;
            btnStop.Enabled = running;
            cboCamera.Enabled = !connected;

            if (running)
            {
                lblConnectionStatus.Text = "영상 수신 중";
                lblConnectionStatus.ForeColor = Color.FromArgb(0, 200, 83);
            }
            else if (connected)
            {
                lblConnectionStatus.Text = "연결됨 (대기)";
                lblConnectionStatus.ForeColor = Color.FromArgb(0, 122, 204);
            }
            else
            {
                lblConnectionStatus.Text = "연결 안됨";
                lblConnectionStatus.ForeColor = Color.Gray;
            }
        }

        #endregion

        #region 프레임 수신 + 십자선 오버레이

        private void OnAlignmentComplete(AlignmentResult result)
        {
            _lastAlignment = result;
        }

        private void OnAlignmentRawFrame(byte[] data, int w, int h, bool isMono)
        {
            if (!_isAlignTab) return;
            if (picCameraView == null || picCameraView.IsDisposed) return;

            try
            {
                Bitmap raw = IDSCamera.CreateBitmapFromRaw(data, w, h, isMono);
                Bitmap bmp = ConvertTo32bpp(raw);
                DrawCrosshairOnBitmap(bmp);

                picCameraView.BeginInvoke(new Action(() =>
                {
                    if (picCameraView.IsDisposed) { bmp.Dispose(); return; }
                    Bitmap old = picCameraView.Image as Bitmap;
                    picCameraView.Image = bmp;
                    if (old != null) old.Dispose();
                }));
            }
            catch { }
        }

        private void OnRawCameraFrame(byte[] data, int w, int h, bool isMono)
        {
            if (_isAlignTab) return;
            if (_hltController == null || !_hltController.IsMeasurementRunning) return;
            if (picCameraView == null || picCameraView.IsDisposed) return;

            try
            {
                Bitmap bmp = IDSCamera.CreateBitmapFromRaw(data, w, h, isMono);

                picCameraView.BeginInvoke(new Action(() =>
                {
                    if (picCameraView.IsDisposed) { bmp.Dispose(); return; }
                    Bitmap old = picCameraView.Image as Bitmap;
                    picCameraView.Image = bmp;
                    if (old != null) old.Dispose();
                }));
            }
            catch { }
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

        #endregion
    }
}
