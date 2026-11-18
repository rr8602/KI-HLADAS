using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms;

using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Helpers;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;
using KI_HLADAS.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace KI_HLADAS
{
    public partial class Frm_HLTViewAlign : Form
    {
        private readonly HLTController _hlt;
        private readonly TestThread _testThread;
        private Frm_HLTResult _resultForm;

        private AlignmentResult _lastAlignment;

        private int _rawWidth, _rawHeight;
        private bool _rawIsMono;

        private volatile bool _uiFramePending;
        private Bitmap _displayBuffer;

        private byte[] _scaledPixels;
        private int _scaledStride;
        private double _lastScaleX, _lastScaleY;
        private int _lastOffsetX, _lastOffsetY;
        private int _cachedPicW, _cachedPicH;

        public Frm_HLTViewAlign()
            : this(Program.Services.GetService<HLTController>(),
                   Program.Services.GetService<TestThread>()) { }

        public Frm_HLTViewAlign(HLTController hlt, TestThread testThread)
        {
            InitializeComponent();
            _hlt = hlt;
            _testThread = testThread;
            ThemeManager.Apply(this);
            ThemeManager.ApplyPanel(panelControls);
            ThemeManager.ApplyPanel(panelAlignControls);
            ThemeManager.ApplyPanel(panelResultControls);
        }

        private void Frm_HLTViewAlign_Load(object sender, EventArgs e)
        {
            Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnTestStepChanged);
            Broker.HLTBroker.Subscribe(Topics.HLT.Result, OnHLTResult);

            _hlt.AlignCameraFrameReceived += HLTController_OnAlignmentRawFrame;
            _hlt.AlignAnalysisCompleted += HLTController_OnAlignmentComplete;
            _hlt.ErrorOccurred += HLTController_OnError;
            _hlt.CameraConnectionChanged += HLTController_OnCameraConnectionChanged;

            _cachedPicW = picMainView.Width;
            _cachedPicH = picMainView.Height;
            picMainView.Resize += (s, ev) => { _cachedPicW = picMainView.Width; _cachedPicH = picMainView.Height; };

            HLTController_OnCameraConnectionChanged();
        }

        private void Frm_HLTViewAlign_FormClosing(object sender, FormClosingEventArgs e)
        {
            Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnTestStepChanged);
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Result, OnHLTResult);

            if (_hlt != null)
            {
                _hlt.AlignCameraFrameReceived -= HLTController_OnAlignmentRawFrame;
                _hlt.AlignAnalysisCompleted -= HLTController_OnAlignmentComplete;
                _hlt.ErrorOccurred -= HLTController_OnError;
                _hlt.CameraConnectionChanged -= HLTController_OnCameraConnectionChanged;
            }

            if (_displayBuffer != null) { _displayBuffer.Dispose(); _displayBuffer = null; }
            if (_resultForm != null) { _resultForm.Close(); _resultForm.Dispose(); _resultForm = null; }
        }

        #region TestThread 스텝 처리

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
                case "STEP_HLT_HOME_MOVE":
                case "STEP_HLT_HOME_MOVE_CHECK":
                case "STEP_HLT_MOVE":
                case "STEP_HLT_MOVE_CHECK":
                case "STEP_HLT_MOVE_ALIGN":
                case "STEP_HLT_MOVE_ALIGN_CHECK":
                    AutoSetSide();
                    break;

                case "STEP_HLT_FINISH":
                case "STEP_SAVE_DATA":
                    panelControls.Visible = false;
                    break;

                case "STEP_WAIT":
                case "STEP_END_CYCLE":
                case "STEP_EMERGENCY_STOP":
                    break;
            }
        }

        private void AutoSetSide()
        {
            if (_hlt == null) return;

            bool isLow = _hlt.CurrentBeamType == BeamType.LowBeam;
        }

        #endregion

        #region 정대 카메라 프레임 처리

        private void HLTController_OnAlignmentRawFrame(byte[] data, int w, int h, bool isMono)
        {
            ProcessRawFrame(data, w, h, isMono);
        }

        private void ProcessRawFrame(byte[] data, int w, int h, bool isMono)
        {
            if (!ControlHelper.IsReallyVisible(this)) return;
            _rawWidth = w;
            _rawHeight = h;
            _rawIsMono = isMono;

            if (_uiFramePending) return;
            _uiFramePending = true;

            if (_hlt != null && _hlt.IsSdkRendering)
            {
                if (_lastAlignment != null)
                {
                    this.BeginInvoke(new Action(DrawOverlayOnSdkRenderedFrame));
                }
                else
                {
                    _uiFramePending = false;
                }
                return;
            }

            int pw = _cachedPicW;
            int ph = _cachedPicH;
            if (pw <= 0 || ph <= 0) { _uiFramePending = false; return; }

            double scaleX = (double)pw / w;
            double scaleY = (double)ph / h;
            int dw = pw;
            int dh = ph;
            int offsetX = 0;
            int offsetY = 0;

            int dstStride = ((pw * 3 + 3) / 4) * 4;
            int dstBytes = dstStride * ph;

            if (_scaledPixels == null || _scaledPixels.Length < dstBytes)
                _scaledPixels = new byte[dstBytes];

            Array.Clear(_scaledPixels, 0, dstBytes);

            int srcStride = isMono ? w : w * 3;
            int[] xMap = new int[dw];
            for (int x = 0; x < dw; x++)
            {
                int sx = x * w / dw;
                xMap[x] = (sx >= w) ? w - 1 : sx;
            }

            for (int y = 0; y < dh; y++)
            {
                int srcY = y * h / dh;
                if (srcY >= h) srcY = h - 1;
                int dstRowBase = (y + offsetY) * dstStride + offsetX * 3;
                int srcRow = srcY * srcStride;

                if (isMono)
                {
                    for (int x = 0; x < dw; x++)
                    {
                        byte v = data[srcRow + xMap[x]];
                        int di = dstRowBase + x * 3;
                        _scaledPixels[di] = v;
                        _scaledPixels[di + 1] = v;
                        _scaledPixels[di + 2] = v;
                    }
                }
                else
                {
                    for (int x = 0; x < dw; x++)
                    {
                        int si = srcRow + xMap[x] * 3;
                        int di = dstRowBase + x * 3;
                        _scaledPixels[di] = data[si];
                        _scaledPixels[di + 1] = data[si + 1];
                        _scaledPixels[di + 2] = data[si + 2];
                    }
                }
            }

            _scaledStride = dstStride;
            _lastScaleX = scaleX;
            _lastScaleY = scaleY;
            _lastOffsetX = offsetX;
            _lastOffsetY = offsetY;

            this.BeginInvoke(new Action(ApplyScaledFrame));
        }

        private void DrawOverlayOnSdkRenderedFrame()
        {
            _uiFramePending = false;

            if (_rawWidth <= 0 || _rawHeight <= 0) return;

            if (picMainView.Image != null)
            {
                Image old = picMainView.Image;
                picMainView.Image = null;
                if (old != null && old != _displayBuffer)
                    old.Dispose();
            }

            AlignmentResult alignment = _lastAlignment;
            if (alignment == null) return;

            int pw = picMainView.Width;
            int ph = picMainView.Height;
            if (pw <= 0 || ph <= 0) return;

            double scaleX2 = (double)pw / _rawWidth;
            double scaleY2 = (double)ph / _rawHeight;

            using (Graphics g = picMainView.CreateGraphics())
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                DrawAlignmentOverlayScaled(g, alignment, scaleX2, scaleY2, 0, 0);
            }
        }

        private void ApplyScaledFrame()
        {
            _uiFramePending = false;

            int pw = picMainView.Width;
            int ph = picMainView.Height;
            if (pw <= 0 || ph <= 0) return;

            Bitmap frame = new Bitmap(pw, ph, PixelFormat.Format24bppRgb);

            var dstData = frame.LockBits(
                new Rectangle(0, 0, pw, ph),
                ImageLockMode.WriteOnly,
                PixelFormat.Format24bppRgb);

            int copyBytes = Math.Min(_scaledStride * ph, dstData.Stride * ph);
            if (_scaledPixels != null && _scaledPixels.Length >= copyBytes)
            {
                if (_scaledStride == dstData.Stride)
                {
                    Marshal.Copy(_scaledPixels, 0, dstData.Scan0, copyBytes);
                }
                else
                {
                    int rowBytes = Math.Min(_scaledStride, dstData.Stride);
                    for (int y = 0; y < ph; y++)
                    {
                        Marshal.Copy(_scaledPixels, y * _scaledStride,
                            dstData.Scan0 + y * dstData.Stride, rowBytes);
                    }
                }
            }

            frame.UnlockBits(dstData);

            AlignmentResult alignment = _lastAlignment;
            if (alignment != null)
            {
                using (Graphics g = Graphics.FromImage(frame))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    DrawAlignmentOverlayScaled(g, alignment, _lastScaleX, _lastScaleY, _lastOffsetX, _lastOffsetY);
                }
            }

            Bitmap old = picMainView.Image as Bitmap;
            picMainView.Image = frame;
            if (old != null) old.Dispose();

            PublishMirrorFrame();
        }

        #endregion

        #region 정대 오버레이 / 상태

        private void DrawAlignmentOverlayScaled(Graphics g, AlignmentResult alignment, double scaleX, double scaleY, int offsetX, int offsetY)
        {
            int pw = picMainView.Width;
            int ph = picMainView.Height;
            float cx = pw / 2f;
            float cy = ph / 2f;
            using (Pen axisPen = new Pen(Color.FromArgb(150, Color.DarkGray), 2f))
            {
                g.DrawLine(axisPen, 0, cy, pw, cy);
                g.DrawLine(axisPen, cx, 0, cx, ph);
            }

            if (alignment.IsValid && alignment.LampCount > 0)
            {
                // PrimaryCenter 십자선 (정대 기준점 — 최대 블롭 중심)
                if (alignment.PrimaryCenter.X >= 0)
                {
                    int pcx = (int)(alignment.PrimaryCenter.X * scaleX) + offsetX;
                    int pcy = (int)(alignment.PrimaryCenter.Y * scaleY) + offsetY;
                    int pSize = 40;
                    using (Pen p = new Pen(Color.Yellow, 5))
                    {
                        g.DrawLine(p, pcx - pSize, pcy, pcx + pSize, pcy);
                        g.DrawLine(p, pcx, pcy - pSize, pcx, pcy + pSize);
                    }

                    int wx = (int)(alignment.PrimaryCenter.X - _rawWidth / 2f);
                    int wy = (int)(alignment.PrimaryCenter.Y - _rawHeight / 2f);
                    using (Font f = new Font("맑은 고딕", 16, FontStyle.Bold))
                    using (SolidBrush bg = new SolidBrush(Color.FromArgb(160, 0, 0, 0)))
                    using (SolidBrush fg = new SolidBrush(Color.Yellow))
                    {
                        string coord = string.Format("X: {0}  Y: {1}", wx, wy);
                        g.DrawString(coord, f, bg, pcx + 22, pcy - 22);
                        g.DrawString(coord, f, fg, pcx + 20, pcy - 24);
                    }
                }
            }

            Color tc = alignment.IsValid ? Color.Cyan : Color.Red;
            string txt = alignment.IsValid
                ? string.Format("Alignment OK: {0} lamp(s)", alignment.LampCount)
                : string.Format("Alignment: {0}", alignment.Message);
            using (Font f = new Font("Arial", 14, FontStyle.Bold))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(128, 0, 0, 0)))
            using (SolidBrush tb = new SolidBrush(tc))
            {
                g.DrawString(txt, f, sb, 12, 12);
                g.DrawString(txt, f, tb, 10, 10);
            }
        }

        private void HLTController_OnAlignmentComplete(AlignmentResult alignment)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<AlignmentResult>(HLTController_OnAlignmentComplete), alignment);
                return;
            }

            _lastAlignment = alignment;

            if (alignment != null && alignment.IsValid && alignment.PrimaryCenter.X >= 0)
            {
                int wx = (int)(alignment.PrimaryCenter.X - _rawWidth / 2f);
                int wy = (int)(_rawHeight / 2f - alignment.PrimaryCenter.Y);
                lblAlignCoord.Text = string.Format("X: {0}  Y: {1}", wx, wy);
                lblAlignCoord.Visible = true;
            }
            else
            {
                lblAlignCoord.Visible = false;
            }
        }

        #endregion

        #region 결과 표시

        private void OnHLTResult(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnHLTResult), data);
                return;
            }

            if (!(data is HltResultMessage)) return;
            HltResultMessage msg = (HltResultMessage)data;

            if (msg.Show && msg.Result != null)
            {
                ShowResultForm();
                _resultForm.ShowReport(msg.Result);
            }
            else if (!msg.Show && _resultForm != null)
            {
                _resultForm.Hide();
                panelControls.Visible = true;
            }
        }

        private void ShowResultForm()
        {
            if (_resultForm == null)
            {
                _resultForm = new Frm_HLTResult();
                _resultForm.TopLevel = false;
                _resultForm.FormBorderStyle = FormBorderStyle.None;
                _resultForm.Dock = DockStyle.Fill;
                this.Controls.Add(_resultForm);
            }

            _resultForm.BringToFront();
            _resultForm.Show();
        }

        private void btnMainFromResult_Click(object sender, EventArgs e)
        {
            if (_resultForm != null)
                _resultForm.Hide();

            panelControls.Visible = true;
        }

        #endregion

        #region 공통 이벤트

        private void HLTController_OnError(string message)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<string>(HLTController_OnError), message);
                return;
            }
        }

        private void HLTController_OnCameraConnectionChanged()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(HLTController_OnCameraConnectionChanged));
                return;
            }
            if (_hlt == null) return;
        }

        private void btnAlignNext_Click(object sender, EventArgs e)
        {
            if (_testThread != null)
                _testThread.ForceAlignPass();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (_testThread != null)
                _testThread.StopCycle();
        }

        private void PublishMirrorFrame()
        {
            try
            {
                if (picMainView.Image == null) return;
                Bitmap mirror = (Bitmap)((Bitmap)picMainView.Image).Clone();
                Broker.HLTBroker.Publish(Topics.HLT.CameraMirrorFrame, mirror);
            }
            catch { }
        }

        #endregion
    }
}
