using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.Helpers;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.Models;
using KI_HLADAS.HLT.Models;
using KI_HLADAS.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace KI_HLADAS
{
    public partial class Frm_HLTViewMeasure : Form
    {
        private readonly HLTController _hlt;
        private readonly TestThread _testThread;
        private Frm_HLTResult _resultForm;

        private Bitmap _displayBuffer;

        private int _cachedPicW, _cachedPicH;
        private Timer _timer_measureCopy;
        private CrossControl _crossControl;

        private float _brightnessGain = 1.0f;

        private DateTime _lastDisplayTime = DateTime.MinValue;
        private const int MIN_FRAME_INTERVAL_MS = 50;

        private Bitmap _lastFrame;
        private readonly object _frameLock = new object();

        private Point _currentHotPoint;
        private Point _currentMeasurePoint;
        private bool _hasAnalysisData = false;

        private readonly object _measureLock = new object();
        private string _lastBeamType = "";

        public Frm_HLTViewMeasure()
            : this(Program.Services.GetService<HLTController>(),
                   Program.Services.GetService<TestThread>()) { }

        public Frm_HLTViewMeasure(HLTController hlt, TestThread testThread)
        {
            InitializeComponent();
            _hlt = hlt;
            _testThread = testThread;
            ThemeManager.Apply(this);
            ThemeManager.ApplyPanel(panelControls);
            ThemeManager.ApplyPanel(panelMeasureControls);
            ThemeManager.ApplyPanel(panelResultControls);
        }

        private void Frm_HLTViewMeasure_Load(object sender, EventArgs e)
        {
            if (!_hlt.IsMeasurementRunning)
            {
                _hlt.StopMeasurement();

                _hlt.StartMeasurement();
            }

            Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnTestStepChanged);
            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);
            Broker.HLTBroker.Subscribe(Topics.HLT.Result, OnHLTResult);

            if (_hlt != null)
            {
                _hlt.MeasureCameraFrameReceived += HLTController_OnMeasurementRawFrame;
                _hlt.ErrorOccurred += HLTController_OnError;
                _hlt.CameraConnectionChanged += HLTController_OnCameraConnectionChanged;
            }

            _cachedPicW = picMainView.Width;
            _cachedPicH = picMainView.Height;
            picMainView.Resize += (s, ev) => { _cachedPicW = picMainView.Width; _cachedPicH = picMainView.Height; };

            _crossControl = new CrossControl();
            _crossControl.Dock = DockStyle.Fill;
            this.Controls.Add(_crossControl);
            _crossControl.BringToFront();

            picMainView.Visible = true;
            _crossControl.Visible = false;
            _crossControl.SetCanvas(_crossControl.Width, _crossControl.Height);

            _timer_measureCopy = new Timer();
            _timer_measureCopy.Interval = 500;
            _timer_measureCopy.Tick += MeasureCopy_Tick;
            _timer_measureCopy.Start();
        }

        private void Frm_HLTViewMeasure_FormClosing(object sender, FormClosingEventArgs e)
        {
            Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnTestStepChanged);
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTPositionMessage);
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Result, OnHLTResult);

            if (_hlt != null)
            {
                _hlt.MeasureCameraFrameReceived -= HLTController_OnMeasurementRawFrame;
                _hlt.ErrorOccurred -= HLTController_OnError;
                _hlt.CameraConnectionChanged -= HLTController_OnCameraConnectionChanged;
            }

            if (_displayBuffer != null) { _displayBuffer.Dispose(); _displayBuffer = null; }
            if (_resultForm != null) { _resultForm.Close(); _resultForm.Dispose(); _resultForm = null; }
        }

        private void MeasureCopy_Tick(object sender, EventArgs e)
        {
            pic_copy.Visible = false;
            return;

            if (_testThread.MeasureActive)
            {
                Rectangle area = new Rectangle(150, 100, 1296, 869);
                GWA.CaptureScreenAreaToPictureBox(pic_copy, area);
                pic_copy.Visible = true;
            }
            else
            {
                pic_copy.Visible = false;
            }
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
                case "STEP_HLT_MEASURE":
                case "STEP_HLT_MEASURE_CHECK":
                    AutoSetSide();
                    if (_crossControl != null)
                    {
                        _crossControl.Visible = true;
                        _crossControl.BringToFront();
                    }
                    break;

                case "STEP_HLT_FINISH":
                case "STEP_SAVE_DATA":
                    panelControls.Visible = false;
                    if (_crossControl != null) _crossControl.Visible = false;
                    picMainView.Visible = true;
                    break;

                case "STEP_WAIT":
                case "STEP_END_CYCLE":
                case "STEP_EMERGENCY_STOP":
                    lock (_measureLock) { _hasAnalysisData = false; }
                    _lastBeamType = "";
                    if (_crossControl != null) _crossControl.Visible = false;
                    picMainView.Visible = true;
                    break;

                default:
                    if (_crossControl != null) _crossControl.Visible = false;
                    picMainView.Visible = true;
                    break;
            }
        }

        private void AutoSetSide()
        {
            if (_hlt == null) return;

            bool isLow = _hlt.CurrentBeamType == BeamType.LowBeam;
        }

        #endregion

        #region 측정 카메라 프레임 처리

        private void HLTController_OnMeasurementRawFrame(byte[] data, int w, int h, bool isMono)
        {
            DisplayFrame(data, w, h, isMono);
        }

        private void DisplayFrame(byte[] data, int w, int h, bool isMono)
        {
            if (!ControlHelper.IsReallyVisible(this)) return;
            DateTime now = DateTime.UtcNow;
            if ((now - _lastDisplayTime).TotalMilliseconds < MIN_FRAME_INTERVAL_MS)
                return;

            Bitmap cloned;
            try { cloned = CameraDisplayHelper.ConvertRawToBitmap(data, w, h, isMono); }
            catch { return; }

            lock (_frameLock)
            {
                if (_lastFrame != null) _lastFrame.Dispose();
                _lastFrame = cloned;
            }

            _lastDisplayTime = now;

            if (this.IsHandleCreated && !this.IsDisposed)
            {
                try { this.BeginInvoke(new Action(UpdateCameraView)); }
                catch { }
            }
        }

        private void UpdateCameraView()
        {
            Bitmap frame;
            lock (_frameLock)
            {
                if (_lastFrame == null) return;
                frame = _lastFrame;
                _lastFrame = null;
            }

            try
            {
                Bitmap enhanced = CameraDisplayHelper.ApplyBrightness(frame, _brightnessGain);
                frame.Dispose();

                Point hp, mp;
                bool hasData;
                lock (_measureLock)
                {
                    hp = _currentHotPoint;
                    mp = _currentMeasurePoint;
                    hasData = _hasAnalysisData
                        && _hlt != null
                        && _hlt.IsMeasurementRunning;
                }

                bool isHigh = _hlt.CurrentBeamType == BeamType.HighBeam;
                var cal = _hlt.Calibration;
                Point zeroPoint = (cal != null)
                    ? (isHigh
                        ? new Point(cal.HighZeroX, cal.HighZeroY)
                        : new Point(cal.LowShiftZeroX, cal.LowShiftZeroY))
                    : Point.Empty;
                CameraDisplayHelper.DrawOverlay(enhanced, isHigh, hp, mp, hasData, zeroPoint);

                CameraDisplayHelper.SwapImage(picMainView, enhanced);
            }
            catch
            {
                frame.Dispose();
            }
        }

        #endregion

        #region 측정 오버레이 / 판정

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

        #region 버튼 핸들러

        private void btnMeasureNext_Click(object sender, EventArgs e)
        {
            if (_testThread != null)
            {
                _testThread.ForceMeasurePass();
            }
        }

        private void btnBackToAlign_Click(object sender, EventArgs e)
        {
            if (_hlt == null) return;

            ClearMainView();

            if (_testThread != null)
                _testThread.BackToAlign();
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

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (_testThread != null)
                _testThread.StopCycle();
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

        private void OnHLTPositionMessage(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnHLTPositionMessage), data);
                return;
            }

            HltStatusMessage msg = (HltStatusMessage)data;
            double dCMX = 0, dCMY = 0;

            // cm 값 저장 후 현재 단위로 표시 (CrossControl 포함)
            double.TryParse(msg.HAngle, out dCMX);
            double.TryParse(msg.VAngle, out dCMY);

            int nX = 0, nY = 0;
            int.TryParse(msg.PointBeforeOffsetX, out nX);
            int.TryParse(msg.PointBeforeOffsetY, out nY);

            _currentHotPoint = new Point(nX, nY);

            int.TryParse(msg.PointAfterOffsetX, out nX);
            int.TryParse(msg.PointAfterOffsetY, out nY);

            _currentMeasurePoint = new Point(nX, nY);
            _hasAnalysisData = true;

            if (_crossControl != null && _crossControl.Visible)
            {
                _crossControl.IsActive = msg.IsValid;
                _crossControl.SetCrossPosition((float)dCMX, (float)dCMY);
                UpdatePassRange(msg.BeamType);
            }
        }

        private void UpdatePassRange(string beamType)
        {
            if (_hlt == null) return;
            var model = _hlt.CurrentModel;
            var side = _hlt.CurrentSide;

            string key = beamType + "_" + side;
            if (key == _lastBeamType) return;
            _lastBeamType = key;
            _crossControl.IsHighBeam = (beamType == "High");

            bool isHigh = (beamType == "High");
            bool isLeft = (side == LampSide.Left);
            var spec = model.GetJudgment(isHigh, isLeft);
            _crossControl.SetPassRange(spec.LeftLimit, spec.RightLimit, spec.HighLimit, spec.LowLimit);
        }

        private void ClearMainView()
        {
            Image oldImage = picMainView.Image;
            picMainView.Image = null;
            if (oldImage != null && oldImage != _displayBuffer)
                oldImage.Dispose();
        }

        #endregion
    }
}
