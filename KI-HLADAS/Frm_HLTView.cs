using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;

namespace KI_HLADAS
{
    public partial class Frm_HLTView : Form
    {
        private HLTController _hltController;

        private HLTInspectionManager _inspectionMgr;
        private HLTDatabase _database;
        private HLTDataClient _dataClient;
        private HLTConfig _config;
        private Frm_HLTResult _resultForm;

        private AnalysisResult _lastAnalysis;
        private JudgmentResult _lastJudgment;
        private AlignmentResult _lastAlignment;

        private byte[] _lastRawFrame;
        private int _rawWidth, _rawHeight;
        private bool _rawIsMono;

        private volatile bool _suppressRawDisplay;
        private volatile bool _uiFramePending;
        private Bitmap _displayBuffer;
        private int _displayBufferW, _displayBufferH;

        private byte[] _scaledPixels;
        private int _scaledStride;
        private double _lastScale;
        private int _lastOffsetX, _lastOffsetY;
        private int _cachedPicW, _cachedPicH;

        private readonly Color COLOR_SELECTED = Color.FromArgb(0, 122, 204);
        private readonly Color COLOR_UNSELECTED = Color.FromArgb(80, 80, 85);

        public Frm_HLTView()
        {
            InitializeComponent();
            txtHeight.KeyPress += (s, ev) =>
            {
                if (!char.IsDigit(ev.KeyChar) && ev.KeyChar != '\b')
                    ev.Handled = true;
            };
        }


        public void StartInspectionSequence(BeamType beamType, string vin, string model, string type)
        {
            if (_inspectionMgr == null) return;

            if (_config != null)
            {
                _inspectionMgr.SidePriority = _config.Priority == "1"
                    ? SidePriority.RightFirst : SidePriority.LeftFirst;
                _inspectionMgr.BeamPriority = _config.BeamPriority == "1"
                    ? BeamPriority.LowFirst : BeamPriority.HighFirst;
            }

            _inspectionMgr.StartInspection(vin, model, type);
        }



        private void InspectionMgr_OnViewChanged(ViewState view)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<ViewState>(InspectionMgr_OnViewChanged), view);
                return;
            }

            switch (view)
            {
                case ViewState.Align:
                    _suppressRawDisplay = false;
                    _hltController.ResumeRender(picMainView.Handle);
                    if (_hltController.IsMeasurementRunning)
                        _hltController.StopMeasurement();

                    SwitchToAlignmentMode();
                    lblStepInfo.Visible = true;
                    lblStepInfo.Text = string.Format("[ {0} — {1} ({2}) ]",
                        _inspectionMgr.Step, _inspectionMgr.CurrentItemName, _inspectionMgr.CurrentSideName);
                    // 새 측(좌→우 전환) 진입 시 높이 초기화
                    if (_inspectionMgr.Step == InspectionStep.N03)
                        txtHeight.Text = "0";
                    txtHeight.Focus();

                    AutoSetSide();
                    break;

                case ViewState.Measure:
                    SwitchToMeasurementMode();
                    lblStepInfo.Visible = true;
                    lblStepInfo.Text = string.Format("[ {0} — {1} ({2}) — 측정 중 ]",
                        _inspectionMgr.Step, _inspectionMgr.CurrentItemName, _inspectionMgr.CurrentSideName);
                    AutoSetSide();
                    break;

                case ViewState.Result:
                    lblStepInfo.Visible = false;
                    panelControls.Visible = false;
                    ShowResultForm();
                    break;

                case ViewState.Main:
                    lblStepInfo.Visible = false;
                    break;
            }
        }

        private void AutoSetSide()
        {
            if (_inspectionMgr == null || _hltController == null) return;

            int side = _inspectionMgr.CurrentSide;
            if (side == 0) // 좌측
            {
                _hltController.CurrentLampPosition = LampPosition.Left;
                _hltController.CurrentSide = HeadlampSide.Left;
                lblSide.Text = "LEFT";
            }
            else // 우측
            {
                _hltController.CurrentLampPosition = LampPosition.Right;
                _hltController.CurrentSide = HeadlampSide.Right;
                lblSide.Text = "RIGHT";
            }
            UpdateSideButtons();
        }

        private void ShowResultForm()
        {
            if (_resultForm == null)
            {
                _resultForm = new Frm_HLTResult();
                _resultForm.TopLevel = false;
                _resultForm.FormBorderStyle = FormBorderStyle.None;
                _resultForm.Dock = DockStyle.Fill;
                _resultForm.OnBackToMain += () =>
                {
                    _resultForm.Hide();
                    panelControls.Visible = true;
                    _inspectionMgr.BackToMain();
                    SwitchToAlignmentMode();
                    lblStepInfo.Visible = false;

                    Broker.HLTBroker.Publish(Topics.HLT.Result, new HLT_RESULT_MSG { Show = false });
                };
                this.Controls.Add(_resultForm);
            }

            _resultForm.ShowReport(_inspectionMgr.ResultHigh, _inspectionMgr.ResultLow);
            _resultForm.BringToFront();
            _resultForm.Show();

            Broker.HLTBroker.Publish(Topics.HLT.Result, new HLT_RESULT_MSG
            {
                Show = true,
                HighResult = _inspectionMgr.ResultHigh,
                LowResult = _inspectionMgr.ResultLow
            });
        }



        private async void Frm_HLTView_Load(object sender, EventArgs e)
        {
            _hltController = GlobalClass.Instance.HLTController;

            _database = new HLTDatabase("KI-HLT_ADAS.db");
            try { _database.InitDB(); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[HLTView] DB 초기화 실패: " + ex.Message); }

            _hltController.SetDatabase(_database);

            string iniPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Config.ini");
            _config = new HLTConfig(iniPath);
            _config.Load();

            _dataClient = new HLTDataClient();
            var connectTask = System.Threading.Tasks.Task.Run(() =>
            {
                try { _dataClient.Connect(); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[HLTView] 서버 연결 실패: " + ex.Message); }
            });

            _inspectionMgr = new HLTInspectionManager(_database, _dataClient);
            _inspectionMgr.OnViewChanged += InspectionMgr_OnViewChanged;
            _inspectionMgr.OnLog += msg => System.Diagnostics.Debug.WriteLine("[InspMgr] " + msg);
            _inspectionMgr.SidePriority = _config.Priority == "1"
                ? SidePriority.RightFirst : SidePriority.LeftFirst;
            _inspectionMgr.BeamPriority = _config.BeamPriority == "1"
                ? BeamPriority.LowFirst : BeamPriority.HighFirst;

            _hltController.OnRawCameraFrame += HLTController_OnRawCameraFrame;
            _hltController.OnAnalysisComplete += HLTController_OnAnalysisComplete;
            _hltController.OnAlignmentComplete += HLTController_OnAlignmentComplete;
            _hltController.OnStateChanged += HLTController_OnStateChanged;
            _hltController.OnError += HLTController_OnError;
            _hltController.OnCameraConnectionChanged += HLTController_OnCameraConnectionChanged;

            typeof(System.Windows.Forms.PictureBox).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, picMainView, new object[] { true });

            _cachedPicW = picMainView.Width;
            _cachedPicH = picMainView.Height;
            picMainView.Resize += (s, ev) => { _cachedPicW = picMainView.Width; _cachedPicH = picMainView.Height; };

            _crossControl = new CrossControl();
            _crossControl.Dock = DockStyle.Fill;
            _crossControl.Visible = false;
            this.Controls.Add(_crossControl);
            _crossControl.BringToFront();

            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);

            cboAlgorithm.SelectedIndexChanged += cboAlgorithm_SelectedIndexChanged;
            LoadModelList();
            SwitchToAlignmentMode();
            UpdateStatusDisplay();

            await System.Threading.Tasks.Task.Run(() => { });
            UpdateCameraList();
            await connectTask;
        }

        private void OnHLTPositionMessage(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnHLTPositionMessage), data);
                return;
            }

            HLT_MSG msg = (HLT_MSG)data;
            if (msg.Command == "Position" && _crossControl != null && _crossControl.Visible)
            {
                float xPos, yPos;
                float.TryParse(msg.XPos, out xPos);
                float.TryParse(msg.YPos, out yPos);
                _crossControl.SetCrossPosition(xPos, yPos);
            }
        }

        private void Frm_HLTView_FormClosing(object sender, FormClosingEventArgs e)
        {
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTPositionMessage);

            if (_hltController != null)
            {
                _hltController.DisconnectAlignmentCamera();
                _hltController.DisconnectMeasurementCamera();

                _hltController.OnRawCameraFrame -= HLTController_OnRawCameraFrame;
                _hltController.OnAnalysisComplete -= HLTController_OnAnalysisComplete;
                _hltController.OnAlignmentComplete -= HLTController_OnAlignmentComplete;
                _hltController.OnStateChanged -= HLTController_OnStateChanged;
                _hltController.OnError -= HLTController_OnError;
                _hltController.OnCameraConnectionChanged -= HLTController_OnCameraConnectionChanged;
            }

            _lastRawFrame = null;

            if (_displayBuffer != null) { _displayBuffer.Dispose(); _displayBuffer = null; }

            if (_resultForm != null) { _resultForm.Close(); _resultForm.Dispose(); _resultForm = null; }
            if (_dataClient != null) { _dataClient.Dispose(); _dataClient = null; }
            if (_database != null) { _database.Dispose(); _database = null; }
        }



        private void UpdateCameraList()
        {
            cboAlignCamera.Items.Clear();
            cboMeasureCamera.Items.Clear();

            List<string> cameras = IDSCamera.GetAvailableCameras();

            if (cameras.Count == 0)
            {
                cboAlignCamera.Items.Add("카메라 없음");
                cboMeasureCamera.Items.Add("카메라 없음");
            }
            else
            {
                foreach (string cam in cameras)
                {
                    cboAlignCamera.Items.Add(cam);
                    cboMeasureCamera.Items.Add(cam);
                }
            }

            if (cboAlignCamera.Items.Count > 0)
                cboAlignCamera.SelectedIndex = 0;
            if (cboMeasureCamera.Items.Count > 0)
                cboMeasureCamera.SelectedIndex = Math.Min(1, cboMeasureCamera.Items.Count - 1);
        }



        /// <summary>카메라 프레임 수신 — SDK 렌더링 또는 C# 폴백</summary>
        private void HLTController_OnRawCameraFrame(byte[] data, int w, int h, bool isMono)
        {
            _lastRawFrame = data;
            _rawWidth = w;
            _rawHeight = h;
            _rawIsMono = isMono;

            if (_suppressRawDisplay) return;
            if (_uiFramePending) return;
            _uiFramePending = true;

            if (_hltController != null && _hltController.IsSdkRendering)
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

            double scale = Math.Min((double)pw / w, (double)ph / h);
            int dw = (int)(w * scale);
            int dh = (int)(h * scale);
            int offsetX = (pw - dw) / 2;
            int offsetY = (ph - dh) / 2;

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
            _lastScale = scale;
            _lastOffsetX = offsetX;
            _lastOffsetY = offsetY;

            this.BeginInvoke(new Action(ApplyScaledFrame));
        }

        /// <summary>SDK 렌더링 위에 오버레이만 그리기</summary>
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

            double scale = Math.Min((double)pw / _rawWidth, (double)ph / _rawHeight);
            int offsetX = (pw - (int)(_rawWidth * scale)) / 2;
            int offsetY = (ph - (int)(_rawHeight * scale)) / 2;

            using (Graphics g = picMainView.CreateGraphics())
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                DrawAlignmentOverlayScaled(g, alignment, scale, offsetX, offsetY);
            }
        }

        /// <summary>C# 폴백: 서브샘플링된 프레임 표시</summary>
        private void ApplyScaledFrame()
        {
            _uiFramePending = false;

            int pw = picMainView.Width;
            int ph = picMainView.Height;
            if (pw <= 0 || ph <= 0) return;

            if (_displayBuffer == null || _displayBufferW != pw || _displayBufferH != ph)
            {
                if (_displayBuffer != null) _displayBuffer.Dispose();
                _displayBuffer = new Bitmap(pw, ph, PixelFormat.Format24bppRgb);
                _displayBufferW = pw;
                _displayBufferH = ph;
            }

            var dstData = _displayBuffer.LockBits(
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

            _displayBuffer.UnlockBits(dstData);

            AlignmentResult alignment = _lastAlignment;
            if (alignment != null)
            {
                using (Graphics g = Graphics.FromImage(_displayBuffer))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    DrawAlignmentOverlayScaled(g, alignment, _lastScale, _lastOffsetX, _lastOffsetY);
                }
            }

            if (picMainView.Image != _displayBuffer)
            {
                Image oldImage = picMainView.Image;
                picMainView.Image = _displayBuffer;
                if (oldImage != null && oldImage != _displayBuffer)
                    oldImage.Dispose();
            }
            else
            {
                picMainView.Invalidate();
            }
        }

        /// <summary>정대 오버레이 (스케일 좌표)</summary>
        private void DrawAlignmentOverlayScaled(Graphics g, AlignmentResult alignment, double scale, int offsetX, int offsetY)
        {
            if (alignment.IsValid && alignment.LampCount > 0)
            {
                int lx = (int)(alignment.LeftLampCenter.X * scale) + offsetX;
                int ly = (int)(alignment.LeftLampCenter.Y * scale) + offsetY;
                if (lx > 0 || ly > 0)
                {
                    using (Pen p = new Pen(Color.Cyan, 2))
                    {
                        g.DrawLine(p, lx - 25, ly, lx + 25, ly);
                        g.DrawLine(p, lx, ly - 25, lx, ly + 25);
                    }
                    using (Font f = new Font("Arial", 14, FontStyle.Bold))
                    using (SolidBrush b = new SolidBrush(Color.Cyan))
                        g.DrawString("L", f, b, lx + 15, ly - 20);
                }

                if (alignment.LampCount >= 2)
                {
                    int rx = (int)(alignment.RightLampCenter.X * scale) + offsetX;
                    int ry = (int)(alignment.RightLampCenter.Y * scale) + offsetY;
                    if (rx > 0 || ry > 0)
                    {
                        using (Pen p = new Pen(Color.Cyan, 2))
                        {
                            g.DrawLine(p, rx - 25, ry, rx + 25, ry);
                            g.DrawLine(p, rx, ry - 25, rx, ry + 25);
                        }
                        using (Font f = new Font("Arial", 14, FontStyle.Bold))
                        using (SolidBrush b = new SolidBrush(Color.Cyan))
                            g.DrawString("R", f, b, rx + 15, ry - 20);
                    }
                }

                int bcx = (int)(alignment.BoundaryCenter.X * scale) + offsetX;
                int bcy = (int)(alignment.BoundaryCenter.Y * scale) + offsetY;
                if (bcx > 0 || bcy > 0)
                {
                    using (Pen p = new Pen(Color.Yellow, 2))
                    {
                        g.DrawLine(p, bcx - 30, bcy, bcx + 30, bcy);
                        g.DrawLine(p, bcx, bcy - 30, bcx, bcy + 30);
                        g.DrawEllipse(p, bcx - 15, bcy - 15, 30, 30);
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

        private void HLTController_OnAnalysisComplete(AnalysisResult analysis, JudgmentResult judgment)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<AnalysisResult, JudgmentResult>(HLTController_OnAnalysisComplete), analysis, judgment);
                return;
            }

            _lastAnalysis = analysis;
            _lastJudgment = judgment;

            DrawMeasurementOverlay(analysis, judgment);
            UpdateJudgmentDisplay(judgment);
        }

        private void HLTController_OnAlignmentComplete(AlignmentResult alignment)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<AlignmentResult>(HLTController_OnAlignmentComplete), alignment);
                return;
            }

            _lastAlignment = alignment;

            UpdateAlignmentStatus(alignment);
        }

        private void HLTController_OnStateChanged(InspectionState newState)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<InspectionState>(HLTController_OnStateChanged), newState);
                return;
            }

            switch (newState)
            {
                case InspectionState.Idle:
                    lblMessage.Text = "대기 중";
                    lblMessage.ForeColor = Color.LightGray;
                    break;

                case InspectionState.Aligning:
                    lblMessage.Text = "정대 카메라 실행 중...";
                    lblMessage.ForeColor = Color.Cyan;
                    break;

                case InspectionState.AlignmentComplete:
                    lblMessage.Text = "정대 완료 - NEXT를 눌러 측정으로 전환하세요";
                    lblMessage.ForeColor = Color.LimeGreen;
                    break;

                case InspectionState.Measuring:
                    lblMessage.Text = "측정 카메라 실행 중...";
                    lblMessage.ForeColor = Color.Yellow;
                    break;

                case InspectionState.MeasurementComplete:
                    lblMessage.Text = "측정 완료";
                    lblMessage.ForeColor = Color.LimeGreen;
                    break;
            }
        }

        private void HLTController_OnError(string message)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<string>(HLTController_OnError), message);
                return;
            }

            lblMessage.Text = message;
            lblMessage.ForeColor = Color.Red;
        }



        private void ActivatePanel(Panel target)
        {
            panelControls.SuspendLayout();
            panelAlignControls.Visible = (target == panelAlignControls);
            panelMeasureControls.Visible = (target == panelMeasureControls);
            panelResultControls.Visible = (target == panelResultControls);
            target.BringToFront();
            panelControls.ResumeLayout(true);
            panelControls.Update();
        }

        private void SwitchToAlignmentMode()
        {
            ActivatePanel(panelAlignControls);

            if (_crossControl != null)
                _crossControl.Visible = false;

            lblPhaseIndicator.Text = "[ 정대 모드 ]";
            lblPhaseIndicator.ForeColor = Color.Cyan;

            btnStartAlign.Enabled = _hltController != null && _hltController.IsAlignmentCameraConnected;
            btnStopAlign.Enabled = false;
            btnAlignNext.Enabled = false;
            lblAlignStatus.Text = "카메라를 선택하고 연결하세요";
            lblAlignStatus.ForeColor = Color.LimeGreen;

            lblJudgment.Text = "";
            lblJudgment.ForeColor = Color.White;
            lblAngle.Text = "";
            lblCandela.Text = "";
            ClearMainView();

            SetStatusBarAlignMode();
            lblMessage.Text = "카메라를 선택 후 연결하고 START를 누르세요";
            lblMessage.ForeColor = Color.LightGray;

            Broker.HLTBroker.Publish(Topics.HLT.Msg, new HLT_MSG { Command = "AlignMode" });
        }

        private void SwitchToMeasurementMode()
        {
            ActivatePanel(panelMeasureControls);

            lblPhaseIndicator.Text = "[ 측정 모드 ]";
            lblPhaseIndicator.ForeColor = Color.Yellow;

            btnStartMeasure.Enabled = _hltController != null && _hltController.IsMeasurementCameraConnected;
            btnStopMeasure.Enabled = false;

            UpdateBeamButtons();
            UpdateSideButtons();

            if (_hltController != null)
            {
                bool isLowBeam = (_hltController.CurrentBeamType == BeamType.LowBeam);
                cboAlgorithm.Enabled = isLowBeam;
                lblAlgorithmLabel.ForeColor = isLowBeam ? Color.White : Color.Gray;
            }

            lblJudgment.Text = "NOT TESTED";
            lblJudgment.ForeColor = Color.White;
            lblAngle.Text = "H: 0.0'  V: 0.0'";
            lblCandela.Text = "0 cd";
            ClearMainView();

            if (_crossControl != null)
            {
                _crossControl.SetCanvas(picMainView.Width, picMainView.Height);
                _crossControl.Visible = true;
                _crossControl.BringToFront();
            }

            SetStatusBarMeasureMode();
            lblMessage.Text = "카메라를 선택 후 연결하고 START를 누르세요";
            lblMessage.ForeColor = Color.LightGray;

            Broker.HLTBroker.Publish(Topics.HLT.Msg, new HLT_MSG { Command = "MeasureMode" });
        }

        private void ClearMainView()
        {
            Image oldImage = picMainView.Image;
            picMainView.Image = null;
            if (oldImage != null && oldImage != _displayBuffer)
                oldImage.Dispose();

            _lastRawFrame = null;
            _lastAnalysis = null;
            _lastJudgment = null;
            _lastAlignment = null;
        }



        private void DrawMeasurementOverlay(AnalysisResult analysis, JudgmentResult judgment)
        {
            if (_lastRawFrame == null) return;

            byte[] data = _lastRawFrame;
            int fw = _rawWidth;
            int fh = _rawHeight;
            bool isMono = _rawIsMono;
            int pw = picMainView.Width;
            int ph = picMainView.Height;
            if (pw <= 0 || ph <= 0) return;

            double scaleX = (double)pw / fw;
            double scaleY = (double)ph / fh;
            int dw = pw;
            int dh = ph;
            int offsetX = 0;
            int offsetY = 0;

            int srcStride = isMono ? fw : fw * 3;

            Bitmap overlay = new Bitmap(pw, ph, PixelFormat.Format24bppRgb);
            var dstData = overlay.LockBits(
                new Rectangle(0, 0, pw, ph),
                ImageLockMode.WriteOnly,
                PixelFormat.Format24bppRgb);

            int dstStride = dstData.Stride;
            int dstBytes = dstStride * ph;
            byte[] dstPx = new byte[dstBytes];

            for (int y = 0; y < dh; y++)
            {
                int srcY = y * fh / dh;
                if (srcY >= fh) srcY = fh - 1;
                int dstRow = (y + offsetY) * dstStride;
                int srcRow = srcY * srcStride;

                for (int x = 0; x < dw; x++)
                {
                    int srcX = x * fw / dw;
                    if (srcX >= fw) srcX = fw - 1;
                    int di = dstRow + (x + offsetX) * 3;

                    if (isMono)
                    {
                        byte v = data[srcRow + srcX];
                        dstPx[di] = v; dstPx[di + 1] = v; dstPx[di + 2] = v;
                    }
                    else
                    {
                        int si = srcRow + srcX * 3;
                        dstPx[di] = data[si]; dstPx[di + 1] = data[si + 1]; dstPx[di + 2] = data[si + 2];
                    }
                }
            }

            Marshal.Copy(dstPx, 0, dstData.Scan0, dstBytes);
            overlay.UnlockBits(dstData);

            using (Graphics g = Graphics.FromImage(overlay))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Hot Point
                if (analysis.HotPoint.X > 0 && analysis.HotPoint.Y > 0)
                {
                    int hx = (int)(analysis.HotPoint.X * scaleX) + offsetX;
                    int hy = (int)(analysis.HotPoint.Y * scaleY) + offsetY;
                    using (Pen redPen = new Pen(Color.Red, 2))
                    {
                        g.DrawLine(redPen, hx - 15, hy, hx + 15, hy);
                        g.DrawLine(redPen, hx, hy - 15, hx, hy + 15);
                    }
                    using (Pen redCircle = new Pen(Color.Red, 1))
                        g.DrawEllipse(redCircle, hx - 10, hy - 10, 20, 20);
                    using (Font valFont = new Font("Arial", 9, FontStyle.Bold))
                    using (SolidBrush valBrush = new SolidBrush(Color.Red))
                        g.DrawString(string.Format("HP:{0}", analysis.HotPointValue), valFont, valBrush, hx + 15, hy - 20);
                }

                // Cutoff Lines
                if (analysis.CutoffLines != null && analysis.CutoffLines.Count > 0)
                {
                    using (Pen yellowPen = new Pen(Color.Yellow, 2))
                    {
                        for (int i = 0; i < analysis.CutoffLines.Count; i++)
                        {
                            LineSegment line = analysis.CutoffLines[i];
                            g.DrawLine(yellowPen,
                                (int)(line.Left.X * scaleX) + offsetX, (int)(line.Left.Y * scaleY) + offsetY,
                                (int)(line.Right.X * scaleX) + offsetX, (int)(line.Right.Y * scaleY) + offsetY);
                        }
                    }
                }

                // Cross Point
                if (judgment.HasCrossPoint)
                {
                    int cx = (int)(judgment.CrossPoint.X * scaleX) + offsetX;
                    int cy = (int)(judgment.CrossPoint.Y * scaleY) + offsetY;
                    using (Pen greenPen = new Pen(Color.LimeGreen, 2))
                    {
                        g.DrawLine(greenPen, cx - 20, cy, cx + 20, cy);
                        g.DrawLine(greenPen, cx, cy - 20, cx, cy + 20);
                    }
                    using (Pen greenCircle = new Pen(Color.LimeGreen, 1))
                        g.DrawEllipse(greenCircle, cx - 8, cy - 8, 16, 16);
                    using (Font cpFont = new Font("Arial", 9, FontStyle.Bold))
                    using (SolidBrush cpBrush = new SolidBrush(Color.LimeGreen))
                        g.DrawString(string.Format("CP:({0},{1})", (int)judgment.CrossPoint.X, (int)judgment.CrossPoint.Y), cpFont, cpBrush, cx + 12, cy + 12);
                }

                // 판정 결과
                string statusText = judgment.Status == JudgmentStatus.Pass ? "OK" : "NG";
                Color statusColor = judgment.Status == JudgmentStatus.Pass ? Color.LimeGreen : Color.Red;
                using (Font statusFont = new Font("Arial", 28, FontStyle.Bold))
                using (SolidBrush statusBrush = new SolidBrush(statusColor))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(128, 0, 0, 0)))
                {
                    g.DrawString(statusText, statusFont, shadowBrush, 12, 12);
                    g.DrawString(statusText, statusFont, statusBrush, 10, 10);
                }

                DisplayUnit ovlUnit = DisplayUnit.DegreeMinute;
                if (_config != null && _config.DisplayType == "1")
                    ovlUnit = DisplayUnit.Centimeter;
                string hOvl = DisplayUnitConverter.FormatValue(
                    judgment.HorizontalDeviation, judgment.HorizontalDeviation >= 0 ? "L" : "R", ovlUnit);
                string vOvl = DisplayUnitConverter.FormatValue(
                    judgment.VerticalDeviation, judgment.VerticalDeviation >= 0 ? "U" : "D", ovlUnit);
                string deviationText = string.Format("H:{0}  V:{1}", hOvl, vOvl);
                using (Font devFont = new Font("Arial", 12, FontStyle.Bold))
                using (SolidBrush devBrush = new SolidBrush(Color.White))
                using (SolidBrush shadowBrush2 = new SolidBrush(Color.FromArgb(128, 0, 0, 0)))
                {
                    SizeF textSize = g.MeasureString(deviationText, devFont);
                    float tx = pw - textSize.Width - 15;
                    g.DrawString(deviationText, devFont, shadowBrush2, tx + 1, 11);
                    g.DrawString(deviationText, devFont, devBrush, tx, 10);
                }
            }

            Image oldImage = picMainView.Image;
            picMainView.Image = overlay;
            if (oldImage != null && oldImage != _displayBuffer)
                oldImage.Dispose();
        }



        private void UpdateJudgmentDisplay(JudgmentResult judgment)
        {
            DisplayUnit unit = DisplayUnit.DegreeMinute;
            if (_config != null && _config.DisplayType == "1")
                unit = DisplayUnit.Centimeter;

            string hText = DisplayUnitConverter.FormatValue(
                judgment.HorizontalDeviation, judgment.HorizontalDeviation >= 0 ? "좌" : "우", unit);
            string vText = DisplayUnitConverter.FormatValue(
                judgment.VerticalDeviation, judgment.VerticalDeviation >= 0 ? "상" : "하", unit);
            lblAngle.Text = string.Format("H: {0}  V: {1}", hText, vText);

            lblCandela.Text = string.Format("{0} cd", judgment.Candela);

            if (judgment.Status == JudgmentStatus.Pass)
            {
                lblJudgment.Text = "OK";
                lblJudgment.ForeColor = Color.LimeGreen;
            }
            else if (judgment.Status == JudgmentStatus.Fail)
            {
                lblJudgment.Text = "NG";
                lblJudgment.ForeColor = Color.Red;
            }
            else
            {
                lblJudgment.Text = "NOT TESTED";
                lblJudgment.ForeColor = Color.White;
            }

            lblMessage.Text = judgment.Message;
            lblMessage.ForeColor = Color.LightGray;
        }

        private void UpdateAlignmentStatus(AlignmentResult alignment)
        {
            if (alignment.IsValid)
            {
                lblAlignStatus.Text = string.Format(
                    "검출 램프: {0}개\n" +
                    "좌측 중심: ({1:F0}, {2:F0})\n" +
                    "우측 중심: ({3:F0}, {4:F0})\n" +
                    "경계 중심: ({5:F0}, {6:F0})\n\n" +
                    "상태: 정대 완료",
                    alignment.LampCount,
                    alignment.LeftLampCenter.X, alignment.LeftLampCenter.Y,
                    alignment.RightLampCenter.X, alignment.RightLampCenter.Y,
                    alignment.BoundaryCenter.X, alignment.BoundaryCenter.Y);
                lblAlignStatus.ForeColor = Color.LimeGreen;
                btnAlignNext.Enabled = true;
            }
            else
            {
                lblAlignStatus.Text = string.Format(
                    "상태: {0}\n\n" +
                    "램프를 검출할 수 없습니다.\n" +
                    "차량 위치를 조정해 주세요.",
                    alignment.Message);
                lblAlignStatus.ForeColor = Color.Orange;
                btnAlignNext.Enabled = false;
            }
        }



        private bool _statusBarMeasureMode = false;

        private void panelStatus_Resize(object sender, EventArgs e)
        {
            LayoutStatusBar();
        }

        private void panelStatus_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(80, 80, 85), 1))
            {
                e.Graphics.DrawLine(pen, 0, 0, panelStatus.Width, 0);
            }
        }

        private void SetStatusBarAlignMode()
        {
            _statusBarMeasureMode = false;
            lblAngle.Visible = false;
            lblCandela.Visible = false;
            lblJudgment.Visible = false;
            LayoutStatusBar();
        }

        private void SetStatusBarMeasureMode()
        {
            _statusBarMeasureMode = true;
            lblAngle.Visible = true;
            lblCandela.Visible = true;
            lblJudgment.Visible = true;
            LayoutStatusBar();
        }

        private void LayoutStatusBar()
        {
            int w = panelStatus.ClientSize.Width;
            int h = panelStatus.ClientSize.Height;
            if (w < 100 || h < 30) return;

            int pad = 8;
            int sepW = 1;

            if (_statusBarMeasureMode)
            {
                int row1H = (h * 2) / 3;
                int row2H = h - row1H;
                int y1 = 0;
                int y2 = row1H;

                int wBeam = (int)(w * 0.08);
                int wModel = (int)(w * 0.18);
                int wSide = (int)(w * 0.08);
                int wAngle = (int)(w * 0.22);
                int wCandela = (int)(w * 0.14);
                int wJudgment = w - wBeam - wModel - wSide - wAngle - wCandela;

                int x = 0;
                lblBeamType.SetBounds(x, y1, wBeam, row1H);
                x += wBeam + sepW;
                lblModelName.SetBounds(x + pad, y1, wModel - pad, row1H);
                x += wModel + sepW;
                lblSide.SetBounds(x, y1, wSide, row1H);
                x += wSide + sepW;
                lblAngle.SetBounds(x, y1, wAngle, row1H);
                x += wAngle + sepW;
                lblCandela.SetBounds(x, y1, wCandela, row1H);
                x += wCandela + sepW;
                lblJudgment.SetBounds(x, y1, wJudgment, row1H);

                lblMessage.SetBounds(pad, y2, w - pad * 2, row2H);
            }
            else
            {
                int rowH = h;
                int wBeam = (int)(w * 0.08);
                int wModel = (int)(w * 0.18);
                int wSide = (int)(w * 0.08);
                int wMsg = w - wBeam - wModel - wSide;

                int x = 0;
                lblBeamType.SetBounds(x, 0, wBeam, rowH);
                x += wBeam + sepW;
                lblModelName.SetBounds(x + pad, 0, wModel - pad, rowH);
                x += wModel + sepW;
                lblSide.SetBounds(x, 0, wSide, rowH);
                x += wSide + sepW;
                lblMessage.SetBounds(x + pad, 0, wMsg - pad * 2, rowH);
            }
        }



        private void HLTController_OnCameraConnectionChanged()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(HLTController_OnCameraConnectionChanged));
                return;
            }
            if (_hltController == null) return;

            // 정대 카메라 버튼 상태 동기화
            if (_hltController.IsAlignmentCameraConnected)
            {
                btnAlignConnect.Text = "해제";
                btnAlignConnect.BackColor = Color.FromArgb(200, 50, 50);
                lblAlignCameraStatus.Text = "연결됨";
                lblAlignCameraStatus.ForeColor = Color.LimeGreen;
            }
            else
            {
                btnAlignConnect.Text = "연결";
                btnAlignConnect.BackColor = Color.FromArgb(0, 122, 204);
                lblAlignCameraStatus.Text = "연결 해제됨";
                lblAlignCameraStatus.ForeColor = Color.Red;
            }

            // 측정 카메라 버튼 상태 동기화
            if (_hltController.IsMeasurementCameraConnected)
            {
                btnMeasureConnect.Text = "해제";
                btnMeasureConnect.BackColor = Color.FromArgb(200, 50, 50);
                lblMeasureCameraStatus.Text = "연결됨";
                lblMeasureCameraStatus.ForeColor = Color.LimeGreen;
            }
            else
            {
                btnMeasureConnect.Text = "연결";
                btnMeasureConnect.BackColor = Color.FromArgb(0, 122, 204);
                lblMeasureCameraStatus.Text = "연결 해제됨";
                lblMeasureCameraStatus.ForeColor = Color.Red;
            }
        }

        private void btnAlignConnect_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            if (_hltController.IsAlignmentCameraConnected)
            {
                _hltController.DisconnectAlignmentCamera();
                btnAlignConnect.Text = "연결";
                btnAlignConnect.BackColor = Color.FromArgb(0, 122, 204);
                lblAlignCameraStatus.Text = "연결 해제됨";
                lblAlignCameraStatus.ForeColor = Color.Red;
                btnStartAlign.Enabled = false;
                btnStopAlign.Enabled = false;
                return;
            }

            int selectedIndex = cboAlignCamera.SelectedIndex;
            if (selectedIndex < 0)
            {
                lblAlignCameraStatus.Text = "카메라를 선택하세요";
                lblAlignCameraStatus.ForeColor = Color.Orange;
                return;
            }

            btnAlignConnect.Enabled = false;
            lblAlignCameraStatus.Text = "연결 중...";
            lblAlignCameraStatus.ForeColor = Color.Yellow;

            if (_hltController.ConnectAlignmentCamera(selectedIndex))
            {
                _hltController.SetAlignmentRenderTarget(picMainView.Handle);

                string cameraInfo = _hltController.GetAlignmentCameraInfo();
                lblAlignCameraStatus.Text = string.Format("연결됨 ({0})", cameraInfo);
                lblAlignCameraStatus.ForeColor = Color.LimeGreen;
                btnAlignConnect.Text = "해제";
                btnAlignConnect.BackColor = Color.FromArgb(200, 50, 50);
                btnStartAlign.Enabled = true;
                lblAlignStatus.Text = "카메라 연결 완료\nSTART를 눌러 암흑모드로 시작하세요";
                lblAlignStatus.ForeColor = Color.Cyan;
            }
            else
            {
                lblAlignCameraStatus.Text = "연결 실패";
                lblAlignCameraStatus.ForeColor = Color.Red;
            }

            btnAlignConnect.Enabled = true;
        }

        private void btnMeasureConnect_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            if (_hltController.IsMeasurementCameraConnected)
            {
                _hltController.DisconnectMeasurementCamera();
                btnMeasureConnect.Text = "연결";
                btnMeasureConnect.BackColor = Color.FromArgb(0, 122, 204);
                lblMeasureCameraStatus.Text = "연결 해제됨";
                lblMeasureCameraStatus.ForeColor = Color.Red;
                btnStartMeasure.Enabled = false;
                btnStopMeasure.Enabled = false;
                return;
            }

            int selectedIndex = cboMeasureCamera.SelectedIndex;
            if (selectedIndex < 0)
            {
                lblMeasureCameraStatus.Text = "카메라를 선택하세요";
                lblMeasureCameraStatus.ForeColor = Color.Orange;
                return;
            }

            btnMeasureConnect.Enabled = false;
            lblMeasureCameraStatus.Text = "연결 중...";
            lblMeasureCameraStatus.ForeColor = Color.Yellow;

            if (_hltController.ConnectMeasurementCamera(selectedIndex))
            {
                _hltController.SetMeasurementRenderTarget(picMainView.Handle);

                string cameraInfo = _hltController.GetMeasurementCameraInfo();
                lblMeasureCameraStatus.Text = string.Format("연결됨 ({0})", cameraInfo);
                lblMeasureCameraStatus.ForeColor = Color.LimeGreen;
                btnMeasureConnect.Text = "해제";
                btnMeasureConnect.BackColor = Color.FromArgb(200, 50, 50);
                btnStartMeasure.Enabled = true;
            }
            else
            {
                lblMeasureCameraStatus.Text = "연결 실패";
                lblMeasureCameraStatus.ForeColor = Color.Red;
            }

            btnMeasureConnect.Enabled = true;
        }



        private void btnStartAlign_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            if (!_hltController.IsAlignmentCameraConnected)
            {
                lblMessage.Text = "정대 카메라가 연결되어 있지 않습니다. 먼저 연결하세요.";
                lblMessage.ForeColor = Color.Red;
                return;
            }

            if (_inspectionMgr != null && _inspectionMgr.Step == InspectionStep.N00)
            {
                BeamType beam = _hltController.CurrentBeamType;
                string vin = DateTime.Now.ToString("yyyyMMddHHmmss");
                string model = "4";
                string type = beam == BeamType.HighBeam ? "상향" : "하향";
                _inspectionMgr.StartInspection(beam, vin, model, type);
            }

            if (_hltController.StartAlignment())
            {
                btnStartAlign.Enabled = false;
                btnStopAlign.Enabled = true;
                btnAlignConnect.Enabled = false;
                cboAlignCamera.Enabled = false;
                lblAlignStatus.Text = "정대 카메라 실행 중 (암흑모드)...\n램프 검출 대기";
                lblAlignStatus.ForeColor = Color.Cyan;
            }
            else
            {
                lblMessage.Text = "정대 카메라 시작 실패";
                lblMessage.ForeColor = Color.Red;
            }
        }

        private void btnStopAlign_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _hltController.StopAlignment();
            btnStartAlign.Enabled = true;
            btnStopAlign.Enabled = false;
            btnAlignConnect.Enabled = true;
            cboAlignCamera.Enabled = true;
            lblAlignStatus.Text = "정대 중지됨";
            lblAlignStatus.ForeColor = Color.LightGray;
        }

        private void btnAlignNext_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _hltController.StopAlignment();
            btnAlignConnect.Enabled = true;
            cboAlignCamera.Enabled = true;

            if (_inspectionMgr != null && _inspectionMgr.Step != InspectionStep.N00)
            {
                _inspectionMgr.SetHeight(txtHeight.Text);
                _inspectionMgr.AlignNext();
            }
            else
            {
                SwitchToMeasurementMode();
            }
        }

        private void btnMeasureNext_Click(object sender, EventArgs e)
        {
            if (_inspectionMgr == null || _hltController == null) return;

            if (_hltController.CurrentStandard != null && _hltController.Calibration != null)
            {
                var std = _hltController.CurrentStandard;
                var cal = _hltController.Calibration;
                bool isLeft = (_inspectionMgr.CurrentSide == 0);

                int stdCD, stdUp, stdDn, stdLe, stdRi;
                if (_hltController.CurrentBeamType == BeamType.HighBeam)
                {
                    stdCD = std.HighCD4DS;
                    stdUp = isLeft ? std.HighLeftUp : std.HighRightUp;
                    stdDn = isLeft ? std.HighLeftDown : std.HighRightDown;
                    stdLe = isLeft ? std.HighLeftLeft : std.HighRightLeft;
                    stdRi = isLeft ? std.HighLeftRight : std.HighRightRight;
                }
                else
                {
                    stdCD = std.LowCDMin;
                    stdUp = std.LowCutoffMin;
                    stdDn = std.LowCutoffMax;
                    stdLe = std.LowHorizontalMin;
                    stdRi = std.LowHorizontalMax;
                }

                int angleRefX = cal.HighZeroX;
                int angleRefY = cal.HighZeroY;
                _inspectionMgr.SetStandards(stdCD, stdUp, stdDn, stdLe, stdRi, angleRefX, angleRefY);
            }

            if (_lastJudgment == null)
            {
                // 측정 데이터가 없으면 진행 불가
                lblMessage.Text = "측정 데이터가 없습니다. START를 눌러 측정을 먼저 실행하세요.";
                lblMessage.ForeColor = Color.OrangeRed;
                return;
            }

            {
                string signX = _lastJudgment.HorizontalDeviation >= 0 ? "좌" : "우";
                string signY = _lastJudgment.VerticalDeviation >= 0 ? "상" : "하";

                Point hp = Point.Empty;
                if (_lastAnalysis != null)
                    hp = new Point(_lastAnalysis.HotPoint.X, _lastAnalysis.HotPoint.Y);
                _inspectionMgr.UpdateMeasurement(
                    _lastJudgment.Candela,
                    Math.Abs(_lastJudgment.HorizontalDeviation),
                    Math.Abs(_lastJudgment.VerticalDeviation),
                    signX, signY, hp);
            }

            _suppressRawDisplay = false;
            _hltController.ResumeRender(picMainView.Handle);
            _hltController.StopMeasurement();
            btnMeasureConnect.Enabled = true;
            cboMeasureCamera.Enabled = true;
            _inspectionMgr.MeasureNext();
        }



        private void btnStartMeasure_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            if (!_hltController.IsMeasurementCameraConnected)
            {
                lblMessage.Text = "측정 카메라가 연결되어 있지 않습니다. 먼저 연결하세요.";
                lblMessage.ForeColor = Color.Red;
                return;
            }

            ApplySelectedAlgorithm();

            if (_hltController.StartMeasurement())
            {
                _suppressRawDisplay = true;
                _hltController.PauseRender();
                btnStartMeasure.Enabled = false;
                btnStopMeasure.Enabled = true;
                btnMeasureConnect.Enabled = false;
                cboMeasureCamera.Enabled = false;
            }
            else
            {
                lblMessage.Text = "측정 카메라 시작 실패";
                lblMessage.ForeColor = Color.Red;
            }
        }

        private void btnStopMeasure_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _suppressRawDisplay = false;
            _hltController.ResumeRender(picMainView.Handle);
            _hltController.StopMeasurement();
            btnStartMeasure.Enabled = true;
            btnStopMeasure.Enabled = false;
            btnMeasureConnect.Enabled = true;
            cboMeasureCamera.Enabled = true;
            lblMessage.Text = "측정 중지됨";
            lblMessage.ForeColor = Color.LightGray;
        }

        private void btnMainFromResult_Click(object sender, EventArgs e)
        {
            if (_resultForm != null)
                _resultForm.Hide();

            panelControls.Visible = true;
            _inspectionMgr?.BackToMain();
            SwitchToAlignmentMode();
            lblStepInfo.Visible = false;
        }

        private void btnBackToAlign_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _suppressRawDisplay = false;
            _hltController.ResumeRender(picMainView.Handle);

            // 측정 카메라 완전 해제
            if (_hltController.IsMeasurementRunning)
                _hltController.StopMeasurement();
            if (_hltController.IsMeasurementCameraConnected)
                _hltController.DisconnectMeasurementCamera();

            btnMeasureConnect.Text = "연결";
            btnMeasureConnect.BackColor = Color.FromArgb(0, 122, 204);
            btnMeasureConnect.Enabled = true;
            cboMeasureCamera.Enabled = true;
            lblMeasureCameraStatus.Text = "연결 해제됨";
            lblMeasureCameraStatus.ForeColor = Color.Red;
            btnStartMeasure.Enabled = false;
            btnStopMeasure.Enabled = false;

            // 정대 카메라 재연결
            int alignIdx = cboAlignCamera.SelectedIndex;
            if (alignIdx >= 0 && !_hltController.IsAlignmentCameraConnected)
            {
                _hltController.ConnectAlignmentCamera(alignIdx);
                _hltController.SetAlignmentRenderTarget(picMainView.Handle);
            }

            SwitchToAlignmentMode();
        }

        private void btnHighBeam_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _hltController.CurrentBeamType = BeamType.HighBeam;
            _hltController.ResetFilters();
            lblBeamType.Text = "HIGH";
            UpdateBeamButtons();

            cboAlgorithm.Enabled = false;
            lblAlgorithmLabel.ForeColor = Color.Gray;
        }

        private void btnLowBeam_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _hltController.CurrentBeamType = BeamType.LowBeam;
            _hltController.ResetFilters();
            lblBeamType.Text = "LOW";
            UpdateBeamButtons();

            cboAlgorithm.Enabled = true;
            lblAlgorithmLabel.ForeColor = Color.White;
            ApplySelectedAlgorithm();
        }

        private void btnLeftLamp_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _hltController.CurrentLampPosition = LampPosition.Left;
            _hltController.CurrentSide = HeadlampSide.Left;
            _hltController.ResetFilters();
            lblSide.Text = "LEFT";
            UpdateSideButtons();
        }

        private void btnRightLamp_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _hltController.CurrentLampPosition = LampPosition.Right;
            _hltController.CurrentSide = HeadlampSide.Right;
            _hltController.ResetFilters();
            lblSide.Text = "RIGHT";
            UpdateSideButtons();
        }

        private void cboAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplySelectedAlgorithm();
        }

        private void btnCalibration_Click(object sender, EventArgs e)
        {
            using (Frm_Calibration calForm = new Frm_Calibration())
            {
                calForm.ShowDialog(this);
            }

            if (_hltController != null)
            {
                _hltController.ReloadCalibration();
            }
        }

        private void cboModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_hltController == null) return;
            if (cboModel.SelectedItem == null) return;

            string modelName = cboModel.SelectedItem.ToString();
            _hltController.LoadModel(modelName);
            _hltController.ResetFilters();
            lblModelName.Text = modelName;

            _hltController.ReloadCalibration();

        }



        private void LoadModelList()
        {
            cboModel.Items.Clear();

            if (_hltController != null && _hltController.IsInitialized)
            {
                foreach (string modelName in _hltController.ModelNames)
                {
                    cboModel.Items.Add(modelName);
                }
            }
            else
            {
                cboModel.Items.Add("DEFAULT");
            }

            if (cboModel.Items.Count > 0)
            {
                cboModel.SelectedIndex = 0;
            }
        }

        private void ApplySelectedAlgorithm()
        {
            if (_hltController == null) return;

            switch (cboAlgorithm.SelectedIndex)
            {
                case 0:
                    _hltController.CurrentAlgorithm = CutoffAlgorithm.None;
                    break;
                case 1:
                    _hltController.CurrentAlgorithm = CutoffAlgorithm.Edge;
                    break;
                case 2:
                    _hltController.CurrentAlgorithm = CutoffAlgorithm.Fog;
                    break;
                case 3:
                    _hltController.CurrentAlgorithm = CutoffAlgorithm.Combined;
                    break;
                default:
                    _hltController.CurrentAlgorithm = CutoffAlgorithm.None;
                    break;
            }
        }

        private void UpdateBeamButtons()
        {
            if (_hltController.CurrentBeamType == BeamType.HighBeam)
            {
                btnHighBeam.BackColor = COLOR_SELECTED;
                btnHighBeam.FlatAppearance.BorderColor = COLOR_SELECTED;
                btnLowBeam.BackColor = COLOR_UNSELECTED;
                btnLowBeam.FlatAppearance.BorderColor = Color.Gray;
            }
            else
            {
                btnLowBeam.BackColor = COLOR_SELECTED;
                btnLowBeam.FlatAppearance.BorderColor = COLOR_SELECTED;
                btnHighBeam.BackColor = COLOR_UNSELECTED;
                btnHighBeam.FlatAppearance.BorderColor = Color.Gray;
            }
        }

        private void UpdateSideButtons()
        {
            if (_hltController.CurrentLampPosition == LampPosition.Left)
            {
                btnLeftLamp.BackColor = COLOR_SELECTED;
                btnLeftLamp.FlatAppearance.BorderColor = COLOR_SELECTED;
                btnRightLamp.BackColor = COLOR_UNSELECTED;
                btnRightLamp.FlatAppearance.BorderColor = Color.Gray;
            }
            else
            {
                btnRightLamp.BackColor = COLOR_SELECTED;
                btnRightLamp.FlatAppearance.BorderColor = COLOR_SELECTED;
                btnLeftLamp.BackColor = COLOR_UNSELECTED;
                btnLeftLamp.FlatAppearance.BorderColor = Color.Gray;
            }
        }

        private void UpdateStatusDisplay()
        {
            if (_hltController == null) return;

            lblBeamType.Text = _hltController.CurrentBeamType == BeamType.HighBeam ? "HIGH" : "LOW";
            lblModelName.Text = _hltController.CurrentModelName;
            lblSide.Text = _hltController.CurrentLampPosition == LampPosition.Left ? "LEFT" : "RIGHT";

            lblJudgment.Text = "NOT TESTED";
            lblJudgment.ForeColor = Color.White;
        }

    }
}
