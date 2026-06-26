using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.Helpers;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;

/*
 * 캘리브레이션은 측정 카메라만 사용함 - HLTMessagePublisher의 OnAlignmentCompleteEx 이벤트가 상/하향등 모두에서 호출 가능함.
 */
namespace KI_HLADAS
{
    public partial class Frm_CalibrationHLT : Form
    {
        #region 필드
        GlobalClass _GV = GlobalClass.Instance;

        //private HLTController _hltController;
        private CalibrationData _calibration;
        private bool _initialized = false;
        private bool _eventsWired = false;
        private ST_MODEL _model;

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

        private bool _wasRunning = false;

        private int[] _highCDState;
        private int[] _lowCDState;
        private Button[] btnHighCD;
        private Button[] btnLowCD;
        private string _calibrationIniPath;
        private float _brightnessGain = 1.0f;
        private volatile bool _isHighBeamTab = false;

        private static readonly Color COLOR_UNUSED = Color.FromArgb(80, 80, 85);
        private static readonly Color COLOR_LOADED = Color.FromArgb(100, 140, 180);
        private static readonly Color COLOR_MODIFIED = Color.FromArgb(50, 180, 50);
        private static readonly Color COLOR_ZERO = Color.FromArgb(180, 100, 30);

        #endregion

        #region 생성자

        public Frm_CalibrationHLT()
        {
            InitializeComponent();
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
                if (_GV.HLTController == null)
                {
                    UpdateStatusLabels("Hot Point: (컨트롤러 없음)", Color.Red, "Pixel Value: -", "Candela: - cd");
                    return;
                }

                if (!_eventsWired)
                {
                    _GV.HLTController.MeasureCameraFrameReceived += OnMeasureCameraFrame;
                    _GV.HLTController.AlignCameraFrameReceived += OnAlignCameraFrame;
                    _GV.HLTController.MeasureAnalysisCompleted += OnAnalysisComplete;
                    _GV.HLTController.AlignAnalysisCompleted += OnAlignmentComplete;
                    _GV.HLTController.CameraConnectionChanged += OnCameraConnectionChanged;
                    Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);

                    _eventsWired = true;
                }

                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string dataDir = Path.Combine(appDir, "Data");
                if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir);
                _calibrationIniPath = Path.Combine(dataDir, "Calibration.ini");

                LoadCalibrationData();
                WireButtonEvents();
                RefreshAllDisplayValues();
                _initialized = true;

                ResetAnalysisData();

                // 초기 탭에 맞는 Exposure 설정
                if (_isHighBeamTab)
                    _GV.HLTController.SetMeasurementExposure(3.8);
                else
                    _GV.HLTController.SetMeasurementExposure(17);

                _GV.HLTController.LoadModel("KINT");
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
            HLT_MSG msg = (HLT_MSG)data;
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

        public void OnAlignmentComplete(AlignmentResult result)
        {
            //_GV._lastAlignment = result;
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

            if (_GV.HLTController != null && _eventsWired)
            {
                _GV.HLTController.MeasureCameraFrameReceived -= OnMeasureCameraFrame;
                _GV.HLTController.AlignCameraFrameReceived -= OnAlignCameraFrame;
                _GV.HLTController.MeasureAnalysisCompleted -= OnAnalysisComplete;
                _GV.HLTController.AlignAnalysisCompleted -= OnAlignmentComplete;
                _GV.HLTController.CameraConnectionChanged -= OnCameraConnectionChanged;
                _eventsWired = false;
            }

            lock (_frameLock)
            {
                if (_lastFrame != null) { _lastFrame.Dispose(); _lastFrame = null; }
            }

            base.OnFormClosing(e);
        }

        #endregion

        #region 실시간 카메라 연동

        // 상향등 : 직접 HotPoint 검출
        private void OnAlignCameraFrame(byte[] data, int w, int h, bool isMono)
        {
            //if (data != null && data.Length >= w * h)
            //{
            //    int maxVal = 0;
            //    int maxIdx = 0;
            //    int total = w * h;
            //    int step = isMono ? 1 : 3;
            //    for (int i = 0; i < total; i++)
            //    {
            //        byte v = data[i * step];
            //        if (v > maxVal) { maxVal = v; maxIdx = i; }
            //    }
            //    lock (_measureLock)
            //    {
            //        _currentHotPoint = new Point(maxIdx % w, maxIdx / w);
            //        _currentPixelValue = maxVal;
            //        _hasAnalysisData = true;
            //    }
            //}
            //DisplayFrame(data, w, h, isMono);
        }

        /// <summary>
        /// 하향등 : 측정 분석 결과 수신
        /// </summary>
        private void OnAnalysisComplete(AnalysisResult analysis)
        {
            //lock (_measureLock)
            //{
            //    _currentHotPoint = new Point(analysis.HotPoint.X, analysis.HotPoint.Y);
            //    _currentMeasurePoint = new Point((int)analysis.MeasurementPoint.X, (int)analysis.MeasurementPoint.Y);
            //    _currentPixelValue = analysis.HotPointValue;
            //    _hasAnalysisData = true;
            //}

            //ST_MODEL _model = _GV.HLTController.CurrentModel;
            //Console.WriteLine(_model.GetType());
            //lock (_measureLock)
            //{
            //    //_currentHotPoint = new Point(analysis.HotPoint.X, analysis.HotPoint.Y);%
            //    if (_GV._lastAlignment != null)
            //        _currentHotPoint = new Point((int)_GV._lastAlignment.Centroid.X, (int)_GV._lastAlignment.Centroid.Y);

            //    _currentMeasurePoint = new Point((int)_currentHotPoint.X + _model.ADM_OFFSET_LX, (int)_currentHotPoint.Y + _model.ADM_OFFSET_LY);
            //    _currentPixelValue = analysis.HotPointValue;
            //    _hasAnalysisData = true;
            //}
        }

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
                        && _GV.HLTController != null
                        && _GV.HLTController.IsMeasurementRunning;
                }

                bool isHighTab = (tabCalibration.SelectedIndex == 1);
                CameraDisplayHelper.DrawOverlay(enhanced, isHighTab, hp, mp, hasData);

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
                    && _GV.HLTController != null
                    && (_GV.HLTController.IsMeasurementRunning || _GV.HLTController.IsAlignmentRunning);
            }

            if (!hasData)
            {
                if (_GV.HLTController != null && (_GV.HLTController.IsMeasurementRunning || _GV.HLTController.IsAlignmentRunning))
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


        /// <summary>
        /// 카메라 연결/해제 시 분석 데이터 초기화 (핫포인트/크로스라인 숨김)
        /// </summary>
        private void OnCameraConnectionChanged()
        {
            if (_GV.HLTController == null) { ResetAnalysisData(); return; }

            bool anyRunning = _GV.HLTController.IsMeasurementRunning || _GV.HLTController.IsAlignmentRunning;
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
            if (_GV.HLTController == null) return;

            _isHighBeamTab = (tabCalibration.SelectedIndex == 1);
            ResetAnalysisData();

            if (_isHighBeamTab)
            {
                _GV.HLTController.CurrentBeamType = BeamType.HighBeam;
                _GV.HLTController.SetMeasurementExposure(3.8);
            }
            else
            {
                _GV.HLTController.CurrentBeamType = BeamType.LowBeam;
                _GV.HLTController.SetMeasurementExposure(17);
            }
        }

        #region 캘리브레이션 데이터 로드/저장

        private void LoadCalibrationData()
        {
            _calibration = CalibrationData.LoadFromIni(_calibrationIniPath);

            // HLTController와 동일 객체 공유 → HLTMessagePublisher의 PixelToCm이 즉시 반영
            if (_GV.HLTController != null)
                _GV.HLTController.SetCalibration(_calibration);

            for (int i = 0; i < 10; i++)
            {
                _highCDState[i] = _calibration.HighCD[i] > 0 ? 1 : 0;
                _lowCDState[i] = _calibration.LowCD[i] > 0 ? 1 : 0;
            }
        }

        private void SaveCalibrationData()
        {
            if (_calibration == null) return;
            _calibration.SaveToIni(_calibrationIniPath);
            // ReloadCalibration 대신 현재 객체를 직접 설정 (객체 참조 유지)
            if (_GV.HLTController != null) _GV.HLTController.SetCalibration(_calibration);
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

        #region HIGH CD 교정

        private void SetHighCDZero()
        {
            int pv; lock (_measureLock) { pv = _currentPixelValue; }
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
                    _calibration.HighCD[index] = Math.Max(0, pv - _calibration.HighCDZero); _highCDState[index] = 2;
                    btnHighCD[index].BackColor = COLOR_MODIFIED; break;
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
                    _calibration.LowCD[index] = Math.Max(0, pv - _calibration.LowCDZero); _lowCDState[index] = 2;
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
            Point mp;
            lock (_measureLock) { mp = _currentMeasurePoint; }

            if (mp.X <= 0 && mp.Y <= 0)
            { MessageBox.Show("현재 측정 포인트가 검출되지 않았습니다.\n측정 카메라를 실행한 상태에서 시도하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            // 오프셋 계산 (기존 포인트들도 동일하게 이동)
            // int dx = mp.X - _calibration.HighZeroX;
            // int dy = mp.Y - _calibration.HighZeroY;

            _calibration.HighZeroX = mp.X; _calibration.HighZeroY = mp.Y;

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
        }

        #endregion

        #region LOW Angle 교정

        private void SetLowAngleZero()
        {
            Point mp = new Point();
            lock (_measureLock) { mp = _currentMeasurePoint; }

            if (mp.X <= 0 && mp.Y <= 0)
            { MessageBox.Show("현재 측정 포인트가 검출되지 않았습니다.\n측정 카메라를 실행한 상태에서 시도하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            _calibration.LowZeroX = mp.X; _calibration.LowZeroY = mp.Y;

            btnLowAngleZero.BackColor = COLOR_MODIFIED;
            RefreshLowAngleDisplay();
        }

        private void SetLowAngle(string dir)
        {

            Point mp = new Point();
            lock (_measureLock)
            {
                mp = _currentMeasurePoint;
            }

            if (mp.X <= 0 && mp.Y <= 0)
            { MessageBox.Show("현재 측정 포인트가 검출되지 않았습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            switch (dir)
            {
                case "L1": _calibration.LowAngleL1X = mp.X; _calibration.LowAngleL1Y = mp.Y; btnLowAngleL1.BackColor = COLOR_MODIFIED; break;
                case "L2": _calibration.LowAngleL2X = mp.X; _calibration.LowAngleL2Y = mp.Y; btnLowAngleL2.BackColor = COLOR_MODIFIED; break;
                case "R1": _calibration.LowAngleR1X = mp.X; _calibration.LowAngleR1Y = mp.Y; btnLowAngleR1.BackColor = COLOR_MODIFIED; break;
                case "R2": _calibration.LowAngleR2X = mp.X; _calibration.LowAngleR2Y = mp.Y; btnLowAngleR2.BackColor = COLOR_MODIFIED; break;
                case "U1": _calibration.LowAngleU1X = mp.X; _calibration.LowAngleU1Y = mp.Y; btnLowAngleU1.BackColor = COLOR_MODIFIED; break;
                case "U2": _calibration.LowAngleU2X = mp.X; _calibration.LowAngleU2Y = mp.Y; btnLowAngleU2.BackColor = COLOR_MODIFIED; break;
                case "D1": _calibration.LowAngleD1X = mp.X; _calibration.LowAngleD1Y = mp.Y; btnLowAngleD1.BackColor = COLOR_MODIFIED; break;
                case "D2": _calibration.LowAngleD2X = mp.X; _calibration.LowAngleD2Y = mp.Y; btnLowAngleD2.BackColor = COLOR_MODIFIED; break;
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
