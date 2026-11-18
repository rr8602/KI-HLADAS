using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.Helpers;
using KI_HLADAS.Repositories;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;
using KI_HLADAS.Messaging;

namespace KI_HLADAS
{
    public partial class Frm_CalibrationHLT : Form
    {
        #region 필드
        private readonly HLTController _hlt;

        private CalibrationData _calibration;
        private bool _initialized = false;
        private bool _eventsWired = false;

        private Point _currentHotPoint;
        private Point _currentMeasurePoint;
        private int _currentPixelValue;
        private int _currentCandela;
        private bool _hasAnalysisData = false;
        private readonly object _measureLock = new object();

        private Bitmap _lastFrame;
        private readonly object _frameLock = new object();

        private DateTime _lastDisplayTime = DateTime.MinValue;
        private const int MIN_FRAME_INTERVAL_MS = 50;

        private int[] _highCDState;
        private int[] _lowCDState;
        private Button[] btnHighCD;
        private Button[] btnLowCD;
        private CalibrationRepository _calibrationRepo;
        private float _brightnessGain = 1.0f;
        private volatile bool _isHighBeamTab = false;

        private static readonly Color COLOR_UNUSED = Color.FromArgb(80, 80, 85);
        private static readonly Color COLOR_LOADED = Color.FromArgb(100, 140, 180);
        private static readonly Color COLOR_MODIFIED = Color.FromArgb(50, 180, 50);
        private static readonly Color COLOR_ZERO = Color.FromArgb(180, 100, 30);

        #endregion

        #region 생성자

        public Frm_CalibrationHLT()
            : this(Program.Services.GetService<HLTController>()) { }

        public Frm_CalibrationHLT(HLTController hlt)
        {
            InitializeComponent();
            _hlt = hlt;
            this.DoubleBuffered = true;

            btnHighCD = new Button[] { btnHighCD0, btnHighCD1, btnHighCD2, btnHighCD3, btnHighCD4, btnHighCD5, btnHighCD6, btnHighCD7, btnHighCD8, btnHighCD9 };
            btnLowCD = new Button[] { btnLowCD0, btnLowCD1, btnLowCD2, btnLowCD3, btnLowCD4, btnLowCD5, btnLowCD6, btnLowCD7, btnLowCD8, btnLowCD9 };
            _highCDState = new int[10];
            _lowCDState = new int[10];
        }

        #endregion

        #region 초기화 / 종료

        public void InitializeIfNeeded()
        {
            if (!_initialized) DoInitialize();
        }

        private void Frm_CalibrationHLT_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            if (!_initialized) DoInitialize();
        }

        private void DoInitialize()
        {
            try
            {
                if (_hlt == null)
                {
                    UpdateStatusLabels("Hot Point: (컨트롤러 없음)", Color.Red, "Pixel Value: -", "Candela: - cd");
                    return;
                }

                if (!_eventsWired)
                {
                    _hlt.MeasureCameraFrameReceived += OnMeasureCameraFrame;
                    _hlt.CameraConnectionChanged += OnCameraConnectionChanged;
                    Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);

                    _eventsWired = true;
                }

                string mdbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "KI-HLT_ADAS.mdb");
                _calibrationRepo = new CalibrationRepository(mdbPath);

                // calibration 모델 로드 → ADM_CUTOFF_TYPE 등 파라미터 적용
                _hlt.LoadModel("CALIBRATOR");

                LoadCalibrationData();
                WireButtonEvents();
                RefreshAllDisplayValues();
                _initialized = true;

                ResetAnalysisData();
                Broker.HLTBroker.Publish(Topics.HLT.CalibrationActive, true);

                UpdateStatusLabels("Hot Point: (측정 대기)", Color.Gray, "Pixel Value: -", "Candela: - cd");
            }
            catch (Exception ex)
            {
                UpdateStatusLabels("초기화 오류: " + ex.Message, Color.Red, ex.GetType().Name, "");
                System.Diagnostics.Debug.WriteLine("[Frm_CalibrationHLT] DoInitialize: " + ex.ToString());
            }
        }

        private void OnHLTPositionMessage(object data)
        {
            HltStatusMessage msg = (HltStatusMessage)data;

            if (!msg.IsValid)
            {
                lock (_measureLock)
                {
                    _hasAnalysisData = false;
                    _currentHotPoint = new Point(0, 0);
                    _currentMeasurePoint = new Point(0, 0);
                    _currentPixelValue = 0;
                    _currentCandela = 0;
                }
                return;
            }

            double dCMX = 0, dCMY = 0;

            // cm 값 저장 후 현재 단위로 표시 (CrossControl 포함)
            double.TryParse(msg.HAngle, out dCMX);
            double.TryParse(msg.VAngle, out dCMY);

            int nHotX = 0, nHotY = 0;
            int.TryParse(msg.PointBeforeOffsetX, out nHotX);
            int.TryParse(msg.PointBeforeOffsetY, out nHotY);

            _currentHotPoint = new Point(nHotX, nHotY);

            int CrossX = 0, CrossY = 0;
            int.TryParse(msg.PointAfterOffsetX, out CrossX);
            int.TryParse(msg.PointAfterOffsetY, out CrossY);

            _currentMeasurePoint = new Point(CrossX, CrossY);
            _currentPixelValue = Convert.ToInt32(msg.HotValue);
            _currentCandela = Convert.ToInt32(msg.Candela);
            _hasAnalysisData = true;
        }

        private void UpdateStatusLabels(string hotText, Color hotColor, string pixelText, string cdText, string clText = "Crossline: (-, -)")
        {
            if (lblHotPoint.InvokeRequired)
            {
                try { this.BeginInvoke(new Action(() => UpdateStatusLabels(hotText, hotColor, pixelText, cdText, clText))); }
                catch { }
                return;
            }
            if (!string.IsNullOrEmpty(hotText)) lblHotPoint.Text = hotText;
            if (hotColor != Color.Gray || !string.IsNullOrEmpty(hotText)) lblHotPoint.ForeColor = hotColor;
            if (!string.IsNullOrEmpty(pixelText)) lblPixelValue.Text = pixelText;
            if (!string.IsNullOrEmpty(cdText)) lblCandelaValue.Text = cdText;
            if (lblCrossline != null) lblCrossline.Text = clText;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 분석 데이터 초기화 + Worker에 리셋 신호
            lock (_measureLock)
            {
                _hasAnalysisData = false;
                _currentHotPoint = new Point(0, 0);
                _currentMeasurePoint = new Point(0, 0);
                _currentPixelValue = 0;
            }

            Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTPositionMessage);

            if (_hlt != null && _eventsWired)
            {
                _hlt.MeasureCameraFrameReceived -= OnMeasureCameraFrame;
                _hlt.CameraConnectionChanged -= OnCameraConnectionChanged;
                _eventsWired = false;
            }

            Broker.HLTBroker.Publish(Topics.HLT.CalibrationActive, false);

            lock (_frameLock)
            {
                if (_lastFrame != null) { _lastFrame.Dispose(); _lastFrame = null; }
            }

            base.OnFormClosing(e);
        }

        #endregion

        #region 실시간 카메라 연동

        private void OnMeasureCameraFrame(byte[] data, int w, int h, bool isMono)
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
            if (!_initialized) DoInitialize();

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
                        && (_hlt.IsMeasurementRunning || _hlt.IsAlignmentRunning);
                }

                bool isHighTab = (tabCalibration.SelectedIndex == 1);
                Point zeroPoint = (_calibration != null)
                    ? (isHighTab
                        ? new Point(_calibration.HighZeroX, _calibration.HighZeroY)
                        : new Point(_calibration.LowZeroX,  _calibration.LowZeroY))
                    : Point.Empty;

                // ShiftImage: 하향등은 컷오프 상단(MeasurePoint) 기준으로 이미지 이동
                Point shiftPoint = (!isHighTab && _calibration != null)
                    ? new Point(_calibration.LowShiftZeroX, _calibration.LowShiftZeroY)
                    : zeroPoint;
                enhanced = CameraDisplayHelper.ShiftImage(enhanced, shiftPoint);
                CameraDisplayHelper.DrawOverlay(enhanced, isHighTab, hp, mp, hasData, shiftPoint);

                Bitmap forWorker = (Bitmap)enhanced.Clone();
                Broker.HLTBroker.Publish(Topics.HLT.CalibrationFrame, forWorker);

                CameraDisplayHelper.SwapImage(picCameraView, enhanced);
            }
            catch
            {
                frame.Dispose();
            }

            UpdateMeasurementLabels();
        }

        private void UpdateMeasurementLabels()
        {
            Point hp, mp;
            int pv;
            bool hasData;
            lock (_measureLock)
            {
                hp = _currentHotPoint;
                mp = _currentMeasurePoint;
                pv = _currentPixelValue;
                hasData = _hasAnalysisData
                    && _hlt != null
                    && (_hlt.IsMeasurementRunning || _hlt.IsAlignmentRunning);
            }

            UpdateExposureLabel();

            if (!hasData)
            {
                if (_hlt != null && (_hlt.IsMeasurementRunning || _hlt.IsAlignmentRunning))
                {
                    lblHotPoint.Text = "Hot Point: (분석 중...)";
                    lblHotPoint.ForeColor = Color.Yellow;
                }
                else
                {
                    lblHotPoint.Text = "Hot Point: (측정 대기)";
                    lblHotPoint.ForeColor = Color.Gray;
                }
                lblPixelValue.Text = "Pixel Value: -";
                lblCandelaValue.Text = "Candela: - cd";
                UpdateStatusLabels("", Color.Gray, "", "", "Crossline: (-, -)");
                return;
            }

            lblHotPoint.ForeColor = Color.Cyan;
            lblHotPoint.Text = string.Format("Hot Point: ({0}, {1})", hp.X, hp.Y);
            lblCandelaValue.Text = string.Format("Candela: {0} cd", _currentCandela);
            lblPixelValue.Text = string.Format("Pixel Value: {0}", pv);
            UpdateStatusLabels("", Color.Gray, "", "", string.Format("Crossline: ({0}, {1})", mp.X, mp.Y));
        }

        private void UpdateExposureLabel()
        {
            if (_hlt == null)
            {
                lblExposure.Text = "Exposure: - ms";
                return;
            }
            double exp = _hlt.LastMeasureExposure;
            lblExposure.Text = exp > 0
                ? string.Format("Exposure: {0:F2} ms", exp)
                : "Exposure: - ms";
        }

        /// <summary>
        /// 카메라 연결/해제 시 분석 데이터 초기화 (핫포인트/크로스라인 숨김)
        /// </summary>
        private void OnCameraConnectionChanged()
        {
            if (_hlt == null) { ResetAnalysisData(); return; }

            bool anyRunning = _hlt.IsMeasurementRunning || _hlt.IsAlignmentRunning;
            if (!anyRunning) ResetAnalysisData();
        }

        private void ResetAnalysisData()
        {
            lock (_measureLock)
            {
                _hasAnalysisData = false;
                _currentHotPoint = new Point(0, 0);
                _currentMeasurePoint = new Point(0, 0);
                _currentPixelValue = 0;
            }
            UpdateStatusLabels("Hot Point: (측정 대기)", Color.Gray, "Pixel Value: -", "Candela: - cd", "Crossline: (-, -)");

            // 마지막 프레임의 오버레이 제거 — 카메라 화면 클리어
            try
            {
                if (picCameraView != null && !picCameraView.IsDisposed)
                {
                    if (picCameraView.InvokeRequired)
                        picCameraView.BeginInvoke(new Action(() =>
                        {
                            Bitmap old = picCameraView.Image as Bitmap;
                            picCameraView.Image = null;
                            if (old != null) old.Dispose();
                        }));
                    else
                    {
                        Bitmap old = picCameraView.Image as Bitmap;
                        picCameraView.Image = null;
                        if (old != null) old.Dispose();
                    }
                }
            }
            catch { }
        }

        #endregion

        private void tabCalibration_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_hlt == null) return;

            _isHighBeamTab = (tabCalibration.SelectedIndex == 1);
            ResetAnalysisData();

            // 노출을 빔 타입보다 먼저 설정 → 전환 시 과도 현상 방지
            var model = _hlt.CurrentModel;
            double exp = _isHighBeamTab
                ? model.Algorithm.HighExposure
                : model.Algorithm.Exposure;
            if (exp > 0) _hlt.SetMeasurementExposure(exp);

            _hlt.CurrentBeamType = _isHighBeamTab ? BeamType.HighBeam : BeamType.LowBeam;
        }

        #region 캘리브레이션 데이터 로드/저장

        private void LoadCalibrationData()
        {
            var model = _calibrationRepo.Load();
            _calibration = CalibrationData.FromModel(model);

            if (_hlt != null)
                _hlt.SetCalibration(_calibration);

            for (int i = 0; i < 10; i++)
            {
                _highCDState[i] = _calibration.HighCD[i] > 0 ? 1 : 0;
                _lowCDState[i] = _calibration.LowCD[i] > 0 ? 1 : 0;
            }
        }

        private void SaveCalibrationData()
        {
            if (_calibration == null) return;
            _calibrationRepo.Save(_calibration.ToModel());
            if (_hlt != null) _hlt.SetCalibration(_calibration);
            MessageBox.Show("캘리브레이션 데이터가 저장되었습니다.", "저장 완료",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region 버튼 이벤트 연결

        private void WireButtonEvents()
        {
            btnSave.Click += (s, e) => SaveCalibrationData();

            btnHighCDZero.Click += (s, e) => SetHighCDZero();

            for (int i = 0; i < 10; i++) { int idx = i; btnHighCD[idx].Click += (s, e) => CycleHighCD(idx); }

            btnHighAngleZero.Click += (s, e) => SetHighAngleZero();
            btnHighAngleL1.Click += (s, e) => SetHighAngle("L1");
            btnHighAngleL2.Click += (s, e) => SetHighAngle("L2");
            btnHighAngleR1.Click += (s, e) => SetHighAngle("R1");
            btnHighAngleR2.Click += (s, e) => SetHighAngle("R2");
            btnHighAngleU1.Click += (s, e) => SetHighAngle("U1");
            btnHighAngleU2.Click += (s, e) => SetHighAngle("U2");
            btnHighAngleD1.Click += (s, e) => SetHighAngle("D1");
            btnHighAngleD2.Click += (s, e) => SetHighAngle("D2");

            btnLowCDZero.Click += (s, e) => SetLowCDZero();
            for (int i = 0; i < 10; i++) { int idx = i; btnLowCD[idx].Click += (s, e) => CycleLowCD(idx); }

            btnLowAngleZero.Click += (s, e) => SetLowAngleZero();
            btnLowAngleL1.Click += (s, e) => SetLowAngle("L1");
            btnLowAngleL2.Click += (s, e) => SetLowAngle("L2");
            btnLowAngleR1.Click += (s, e) => SetLowAngle("R1");
            btnLowAngleR2.Click += (s, e) => SetLowAngle("R2");
            btnLowAngleU1.Click += (s, e) => SetLowAngle("U1");
            btnLowAngleU2.Click += (s, e) => SetLowAngle("U2");
            btnLowAngleD1.Click += (s, e) => SetLowAngle("D1");
            btnLowAngleD2.Click += (s, e) => SetLowAngle("D2");
        }

        #endregion

        #region 노출 정규화

        /// <summary>
        /// Auto Exposure 환경에서 현재 노출의 픽셀값을 기준 노출 스케일로 환산
        /// </summary>
        private int NormalizePixelValue(int rawPixel, double baseExposure)
        {
            if (baseExposure <= 0 || _hlt == null) return rawPixel;
            double currentExposure = _hlt.LastMeasureExposure;
            if (currentExposure <= 0 || currentExposure == baseExposure) return rawPixel;
            return (int)(rawPixel * (baseExposure / currentExposure));
        }

        #endregion

        #region HIGH CD 교정

        private void SetHighCDZero()
        {
            int pv; lock (_measureLock) { pv = _currentPixelValue; }
            _calibration.HighBaseExposure = _hlt?.LastMeasureExposure ?? 0;
            _calibration.HighCDZero = pv;
            btnHighCDZero.BackColor = COLOR_MODIFIED;
            RefreshHighCDDisplay();
        }

        private void CycleHighCD(int index)
        {
            switch (_highCDState[index])
            {
                case 0:
                case 1:
                    int pv; lock (_measureLock) { pv = _currentPixelValue; }
                    int normalized = NormalizePixelValue(pv, _calibration.HighBaseExposure);
                    int savedVal = Math.Max(0, normalized - _calibration.HighCDZero);
                    _calibration.HighCD[index] = savedVal; _highCDState[index] = 2;
                    btnHighCD[index].BackColor = COLOR_MODIFIED;
                    break;
                case 2:
                    _calibration.HighCD[index] = 0; _highCDState[index] = 0;
                    btnHighCD[index].BackColor = COLOR_UNUSED; break;
            }
            RefreshHighCDDisplay();
        }

        #endregion

        #region LOW CD 교정

        private void SetLowCDZero()
        {
            int pv; lock (_measureLock) { pv = _currentPixelValue; }
            _calibration.LowBaseExposure = _hlt?.LastMeasureExposure ?? 0;
            _calibration.LowCDZero = pv;
            btnLowCDZero.BackColor = COLOR_MODIFIED;
            RefreshLowCDDisplay();
        }

        private void CycleLowCD(int index)
        {
            switch (_lowCDState[index])
            {
                case 0:
                case 1:
                    int pv; lock (_measureLock) { pv = _currentPixelValue; }
                    int normalized = NormalizePixelValue(pv, _calibration.LowBaseExposure);
                    _calibration.LowCD[index] = Math.Max(0, normalized - _calibration.LowCDZero); _lowCDState[index] = 2;
                    btnLowCD[index].BackColor = COLOR_MODIFIED; break;
                case 2:
                    _calibration.LowCD[index] = 0; _lowCDState[index] = 0;
                    btnLowCD[index].BackColor = COLOR_UNUSED; break;
            }
            RefreshLowCDDisplay();
        }

        #endregion

        #region HIGH Angle 교정

        private void SetHighAngleZero()
        {
            Point hp;
            lock (_measureLock) { hp = _currentHotPoint; }

            if (hp.X <= 0 && hp.Y <= 0)
            { MessageBox.Show("현재 측정 포인트가 검출되지 않았습니다.\n측정 카메라를 실행한 상태에서 시도하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            _calibration.HighZeroX = hp.X; _calibration.HighZeroY = hp.Y;

            btnHighAngleZero.BackColor = COLOR_MODIFIED;
            RefreshHighAngleDisplay();
        }

        private void SetHighAngle(string dir)
        {
            Point mp; lock (_measureLock) { mp = _currentMeasurePoint; }
            if (mp.X <= 0 && mp.Y <= 0)
            { MessageBox.Show("현재 측정 포인트가 검출되지 않았습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            switch (dir)
            {
                case "L1": _calibration.HighAngleL1X = mp.X; _calibration.HighAngleL1Y = mp.Y; btnHighAngleL1.BackColor = COLOR_MODIFIED; break;
                case "L2": _calibration.HighAngleL2X = mp.X; _calibration.HighAngleL2Y = mp.Y; btnHighAngleL2.BackColor = COLOR_MODIFIED; break;
                case "R1": _calibration.HighAngleR1X = mp.X; _calibration.HighAngleR1Y = mp.Y; btnHighAngleR1.BackColor = COLOR_MODIFIED; break;
                case "R2": _calibration.HighAngleR2X = mp.X; _calibration.HighAngleR2Y = mp.Y; btnHighAngleR2.BackColor = COLOR_MODIFIED; break;
                case "U1": _calibration.HighAngleU1X = mp.X; _calibration.HighAngleU1Y = mp.Y; btnHighAngleU1.BackColor = COLOR_MODIFIED; break;
                case "U2": _calibration.HighAngleU2X = mp.X; _calibration.HighAngleU2Y = mp.Y; btnHighAngleU2.BackColor = COLOR_MODIFIED; break;
                case "D1": _calibration.HighAngleD1X = mp.X; _calibration.HighAngleD1Y = mp.Y; btnHighAngleD1.BackColor = COLOR_MODIFIED; break;
                case "D2": _calibration.HighAngleD2X = mp.X; _calibration.HighAngleD2Y = mp.Y; btnHighAngleD2.BackColor = COLOR_MODIFIED; break;
            }
            RefreshHighAngleDisplay();
            PublishCalibrationPoint(mp);
        }

        /// <summary>
        /// 보정점 저장 후 해당 좌표로 HltStatusMessage 발행 → yellow 이동 + stcCamera 동기화
        /// </summary>
        private void PublishCalibrationPoint(Point pt)
        {
            if (_calibration == null) return;
            double cmX, cmY;
            _calibration.PixelToCmHigh(pt.X, pt.Y, out cmX, out cmY);

            HltStatusMessage msg = new HltStatusMessage();
            msg.Command    = "Position";
            msg.IsValid    = true;
            msg.HAngle     = string.Format("{0:F2}", cmX);
            msg.VAngle     = string.Format("{0:F2}", cmY);
            msg.PointBeforeOffsetX = pt.X.ToString();
            msg.PointBeforeOffsetY = pt.Y.ToString();
            msg.PointAfterOffsetX  = pt.X.ToString();
            msg.PointAfterOffsetY  = pt.Y.ToString();
            Broker.HLTBroker.Publish(Topics.HLT.Msg, msg);
        }

        #endregion

        #region LOW Angle 교정

        private void SetLowAngleZero()
        {
            Point hp, mp;
            lock (_measureLock) { hp = _currentHotPoint; mp = _currentMeasurePoint; }

            if (hp.X <= 0 && hp.Y <= 0)
            { MessageBox.Show("현재 측정 포인트가 검출되지 않았습니다.\n측정 카메라를 실행한 상태에서 시도하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            _calibration.LowZeroX = hp.X; _calibration.LowZeroY = hp.Y;
            _calibration.LowShiftZeroX = mp.X; _calibration.LowShiftZeroY = mp.Y;

            btnLowAngleZero.BackColor = COLOR_MODIFIED;
            RefreshLowAngleDisplay();
        }

        private void SetLowAngle(string dir)
        {
            Point hp;
            lock (_measureLock) { hp = _currentHotPoint; }

            if (hp.X <= 0 && hp.Y <= 0)
            { MessageBox.Show("현재 측정 포인트가 검출되지 않았습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            switch (dir)
            {
                case "L1": _calibration.LowAngleL1X = hp.X; _calibration.LowAngleL1Y = hp.Y; btnLowAngleL1.BackColor = COLOR_MODIFIED; break;
                case "L2": _calibration.LowAngleL2X = hp.X; _calibration.LowAngleL2Y = hp.Y; btnLowAngleL2.BackColor = COLOR_MODIFIED; break;
                case "R1": _calibration.LowAngleR1X = hp.X; _calibration.LowAngleR1Y = hp.Y; btnLowAngleR1.BackColor = COLOR_MODIFIED; break;
                case "R2": _calibration.LowAngleR2X = hp.X; _calibration.LowAngleR2Y = hp.Y; btnLowAngleR2.BackColor = COLOR_MODIFIED; break;
                case "U1": _calibration.LowAngleU1X = hp.X; _calibration.LowAngleU1Y = hp.Y; btnLowAngleU1.BackColor = COLOR_MODIFIED; break;
                case "U2": _calibration.LowAngleU2X = hp.X; _calibration.LowAngleU2Y = hp.Y; btnLowAngleU2.BackColor = COLOR_MODIFIED; break;
                case "D1": _calibration.LowAngleD1X = hp.X; _calibration.LowAngleD1Y = hp.Y; btnLowAngleD1.BackColor = COLOR_MODIFIED; break;
                case "D2": _calibration.LowAngleD2X = hp.X; _calibration.LowAngleD2Y = hp.Y; btnLowAngleD2.BackColor = COLOR_MODIFIED; break;
            }
            RefreshLowAngleDisplay();
        }

        #endregion

        #region UI 갱신

        private void RefreshAllDisplayValues()
        {
            RefreshHighCDDisplay(); RefreshLowCDDisplay();
            RefreshHighAngleDisplay(); RefreshLowAngleDisplay();
        }

        private void RefreshHighCDDisplay()
        {
            if (_calibration == null) return;
            btnHighCDZero.Text = string.Format("ZERO\n{0}", _calibration.HighCDZero);
            for (int i = 0; i < 10; i++)
            {
                if (i < CalibrationData.HighCDKeys.Length)
                    btnHighCD[i].Text = (CalibrationData.HighCDKeys[i] / 10000) + "만";
                Label lbl = FindLabelByName(grpHighCD, "lblHighCDVal" + i);
                if (lbl != null) lbl.Text = _calibration.HighCD[i].ToString();
                switch (_highCDState[i])
                { case 0: btnHighCD[i].BackColor = COLOR_UNUSED; break; case 1: btnHighCD[i].BackColor = COLOR_LOADED; break; case 2: btnHighCD[i].BackColor = COLOR_MODIFIED; break; }
            }
        }

        private void RefreshLowCDDisplay()
        {
            if (_calibration == null) return;
            btnLowCDZero.Text = string.Format("ZERO\n{0}", _calibration.LowCDZero);
            for (int i = 0; i < 10; i++)
            {
                Label lbl = FindLabelByName(grpLowCD, "lblLowCDVal" + i);
                if (lbl != null) lbl.Text = _calibration.LowCD[i].ToString();
                switch (_lowCDState[i])
                { case 0: btnLowCD[i].BackColor = COLOR_UNUSED; break; case 1: btnLowCD[i].BackColor = COLOR_LOADED; break; case 2: btnLowCD[i].BackColor = COLOR_MODIFIED; break; }
            }
        }

        private void RefreshHighAngleDisplay()
        {
            if (_calibration == null) return;
            SetAngleLabelText(grpHighAngle, "lblHighZeroVal", _calibration.HighZeroX, _calibration.HighZeroY);
            SetAngleLabelText(grpHighAngle, "lblHighL1Val", _calibration.HighAngleL1X, _calibration.HighAngleL1Y);
            SetAngleLabelText(grpHighAngle, "lblHighL2Val", _calibration.HighAngleL2X, _calibration.HighAngleL2Y);
            SetAngleLabelText(grpHighAngle, "lblHighR1Val", _calibration.HighAngleR1X, _calibration.HighAngleR1Y);
            SetAngleLabelText(grpHighAngle, "lblHighR2Val", _calibration.HighAngleR2X, _calibration.HighAngleR2Y);
            SetAngleLabelText(grpHighAngle, "lblHighU1Val", _calibration.HighAngleU1X, _calibration.HighAngleU1Y);
            SetAngleLabelText(grpHighAngle, "lblHighU2Val", _calibration.HighAngleU2X, _calibration.HighAngleU2Y);
            SetAngleLabelText(grpHighAngle, "lblHighD1Val", _calibration.HighAngleD1X, _calibration.HighAngleD1Y);
            SetAngleLabelText(grpHighAngle, "lblHighD2Val", _calibration.HighAngleD2X, _calibration.HighAngleD2Y);
        }

        private void RefreshLowAngleDisplay()
        {
            if (_calibration == null) return;
            SetAngleLabelText(grpLowAngle, "lblLowZeroVal", _calibration.LowZeroX, _calibration.LowZeroY);
            SetAngleLabelText(grpLowAngle, "lblLowL1Val", _calibration.LowAngleL1X, _calibration.LowAngleL1Y);
            SetAngleLabelText(grpLowAngle, "lblLowL2Val", _calibration.LowAngleL2X, _calibration.LowAngleL2Y);
            SetAngleLabelText(grpLowAngle, "lblLowR1Val", _calibration.LowAngleR1X, _calibration.LowAngleR1Y);
            SetAngleLabelText(grpLowAngle, "lblLowR2Val", _calibration.LowAngleR2X, _calibration.LowAngleR2Y);
            SetAngleLabelText(grpLowAngle, "lblLowU1Val", _calibration.LowAngleU1X, _calibration.LowAngleU1Y);
            SetAngleLabelText(grpLowAngle, "lblLowU2Val", _calibration.LowAngleU2X, _calibration.LowAngleU2Y);
            SetAngleLabelText(grpLowAngle, "lblLowD1Val", _calibration.LowAngleD1X, _calibration.LowAngleD1Y);
            SetAngleLabelText(grpLowAngle, "lblLowD2Val", _calibration.LowAngleD2X, _calibration.LowAngleD2Y);
        }

        #endregion

        #region 유틸리티

        private Label FindLabelByName(Control parent, string name)
        {
            Control[] found = parent.Controls.Find(name, false);
            return (found.Length > 0 && found[0] is Label) ? (Label)found[0] : null;
        }

        private void SetAngleLabelText(Control parent, string name, int x, int y)
        {
            Label lbl = FindLabelByName(parent, name);
            if (lbl != null) lbl.Text = string.Format("({0},{1})", x, y);
        }

        #endregion

        private Frm_OffsetAdjust _offsetDlg;

        private void btnOffsetAdjust_Click(object sender, EventArgs e)
        {

            if (_offsetDlg != null && !_offsetDlg.IsDisposed)
            {
                _offsetDlg.BringToFront();
                return;
            }
            _offsetDlg = new Frm_OffsetAdjust();
            _offsetDlg.Show();
        }
    }
}
