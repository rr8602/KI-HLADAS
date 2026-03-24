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

namespace KI_HLADAS
{
    public partial class Frm_CalibrationHLT : Form
    {
        #region 필드

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, bool wParam, int lParam);
        private const int WM_SETREDRAW = 0x000B;

        private HLTController _hltController;
        private CalibrationData _calibration;
        private bool _initialized = false;
        private bool _eventsWired = false;

        private Point _currentHotPoint;
        private int _currentPixelValue;
        private bool _hasAnalysisData = false;
        private readonly object _measureLock = new object();

        private Bitmap _lastFrame;
        private readonly object _frameLock = new object();

        private DateTime _lastDisplayTime = DateTime.MinValue;
        private const int MIN_FRAME_INTERVAL_MS = 50;

        private int[] _highCDState;
        private int[] _lowCDState;
        private string _calibrationIniPath;
        private float _brightnessGain = 5.0f;

        private static readonly Color COLOR_UNUSED = Color.FromArgb(80, 80, 85);
        private static readonly Color COLOR_LOADED = Color.FromArgb(100, 140, 180);
        private static readonly Color COLOR_MODIFIED = Color.FromArgb(50, 180, 50);
        private static readonly Color COLOR_ZERO = Color.FromArgb(180, 100, 30);

        #endregion

        #region 생성자

        public Frm_CalibrationHLT()
        {
            InitializeComponent();
            SetupCalibrationUI();
            this.DoubleBuffered = true;

            _highCDState = new int[10];
            _lowCDState = new int[10];
        }

        #endregion

        #region UI 구성

        private void SetupCalibrationUI()
        {
            // ── HIGH CD ──
            SetupCalButton(btnHighCDZero, "ZERO", 10, 25, 80, 35, grpHighCD);
            btnHighCDZero.BackColor = COLOR_ZERO;

            string[] highCDKeys = { "10000", "20000", "30000", "40000", "50000", "60000", "70000", "80000", "90000", "100000" };
            for (int i = 0; i < 10; i++)
            {
                int row = i / 5, col = i % 5;
                int x = 10 + col * 80, y = 72 + row * 95;
                SetupCalButton(btnHighCD[i], highCDKeys[i], x, y, 75, 35, grpHighCD);
                AddCDValueLabel(grpHighCD, "lblHighCDVal" + i, x, y + 38, 75);
            }

            // ── HIGH Angle ──
            SetupCalButton(btnHighAngleZero, "ZERO", 165, 130, 80, 40, grpHighAngle);
            btnHighAngleZero.BackColor = COLOR_ZERO;
            SetupCalButton(btnHighAngleU2, "U2", 178, 25, 55, 35, grpHighAngle);
            SetupCalButton(btnHighAngleU1, "U1", 178, 72, 55, 35, grpHighAngle);
            SetupCalButton(btnHighAngleL2, "L2", 15, 135, 55, 35, grpHighAngle);
            SetupCalButton(btnHighAngleL1, "L1", 90, 135, 55, 35, grpHighAngle);
            SetupCalButton(btnHighAngleR1, "R1", 265, 135, 55, 35, grpHighAngle);
            SetupCalButton(btnHighAngleR2, "R2", 340, 135, 55, 35, grpHighAngle);
            SetupCalButton(btnHighAngleD1, "D1", 178, 192, 55, 35, grpHighAngle);
            SetupCalButton(btnHighAngleD2, "D2", 178, 240, 55, 35, grpHighAngle);

            AddAngleValueLabel(grpHighAngle, "lblHighZeroVal", 150, 172, 110);
            AddAngleValueLabel(grpHighAngle, "lblHighU2Val", 163, 60, 85);
            AddAngleValueLabel(grpHighAngle, "lblHighU1Val", 163, 108, 85);
            AddAngleValueLabel(grpHighAngle, "lblHighL2Val", 0, 172, 85);
            AddAngleValueLabel(grpHighAngle, "lblHighL1Val", 75, 172, 85);
            AddAngleValueLabel(grpHighAngle, "lblHighR1Val", 250, 172, 85);
            AddAngleValueLabel(grpHighAngle, "lblHighR2Val", 325, 172, 85);
            AddAngleValueLabel(grpHighAngle, "lblHighD1Val", 163, 228, 85);
            AddAngleValueLabel(grpHighAngle, "lblHighD2Val", 163, 278, 85);

            // ── LOW CD ──
            SetupCalButton(btnLowCDZero, "ZERO", 10, 25, 80, 35, grpLowCD);
            btnLowCDZero.BackColor = COLOR_ZERO;

            string[] lowCDKeys = { "2000", "5000", "8000", "10000", "15000", "20000", "25000", "30000", "35000", "40000" };
            for (int i = 0; i < 10; i++)
            {
                int row = i / 5, col = i % 5;
                int x = 10 + col * 80, y = 72 + row * 95;
                SetupCalButton(btnLowCD[i], lowCDKeys[i], x, y, 75, 35, grpLowCD);
                AddCDValueLabel(grpLowCD, "lblLowCDVal" + i, x, y + 38, 75);
            }

            // ── LOW Angle ──
            SetupCalButton(btnLowAngleZero, "ZERO", 165, 130, 80, 40, grpLowAngle);
            btnLowAngleZero.BackColor = COLOR_ZERO;
            SetupCalButton(btnLowAngleU2, "U2", 178, 25, 55, 35, grpLowAngle);
            SetupCalButton(btnLowAngleU1, "U1", 178, 72, 55, 35, grpLowAngle);
            SetupCalButton(btnLowAngleL2, "L2", 15, 135, 55, 35, grpLowAngle);
            SetupCalButton(btnLowAngleL1, "L1", 90, 135, 55, 35, grpLowAngle);
            SetupCalButton(btnLowAngleR1, "R1", 265, 135, 55, 35, grpLowAngle);
            SetupCalButton(btnLowAngleR2, "R2", 340, 135, 55, 35, grpLowAngle);
            SetupCalButton(btnLowAngleD1, "D1", 178, 192, 55, 35, grpLowAngle);
            SetupCalButton(btnLowAngleD2, "D2", 178, 240, 55, 35, grpLowAngle);

            AddAngleValueLabel(grpLowAngle, "lblLowZeroVal", 150, 172, 110);
            AddAngleValueLabel(grpLowAngle, "lblLowU2Val", 163, 60, 85);
            AddAngleValueLabel(grpLowAngle, "lblLowU1Val", 163, 108, 85);
            AddAngleValueLabel(grpLowAngle, "lblLowL2Val", 0, 172, 85);
            AddAngleValueLabel(grpLowAngle, "lblLowL1Val", 75, 172, 85);
            AddAngleValueLabel(grpLowAngle, "lblLowR1Val", 250, 172, 85);
            AddAngleValueLabel(grpLowAngle, "lblLowR2Val", 325, 172, 85);
            AddAngleValueLabel(grpLowAngle, "lblLowD1Val", 163, 228, 85);
            AddAngleValueLabel(grpLowAngle, "lblLowD2Val", 163, 278, 85);
        }

        private void SetupCalButton(Button btn, string text, int x, int y, int w, int h, Control parent)
        {
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.BackColor = COLOR_UNUSED;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.Gray;
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            parent.Controls.Add(btn);
        }

        private void AddCDValueLabel(Control parent, string name, int x, int y, int w)
        {
            Label lbl = new Label();
            lbl.Name = name;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(w, 18);
            lbl.Font = new Font("맑은 고딕", 8F);
            lbl.ForeColor = Color.LightGray;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lbl.Text = "0";
            parent.Controls.Add(lbl);
        }

        private void AddAngleValueLabel(Control parent, string name, int x, int y, int w)
        {
            Label lbl = new Label();
            lbl.Name = name;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(w, 16);
            lbl.Font = new Font("맑은 고딕", 7.5F);
            lbl.ForeColor = Color.LightGray;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lbl.Text = "(0, 0)";
            parent.Controls.Add(lbl);
        }

        #endregion

        #region 초기화 / 종료

        public void InitializeIfNeeded()
        {
            if (!_initialized) DoInitialize();
        }

        private void Frm_CalibrationHLT_Load(object sender, EventArgs e)
        {
            if (!_initialized) DoInitialize();
        }

        private void DoInitialize()
        {
            try
            {
                _hltController = GlobalClass.Instance.HLTController;
                if (_hltController == null)
                {
                    UpdateStatusLabels("Hot Point: (컨트롤러 없음)", Color.Red, "Pixel Value: -", "Candela: - cd");
                    return;
                }

                if (!_eventsWired)
                {
                    _hltController.OnRawCameraFrame += OnRawCameraFrame;
                    _hltController.OnAnalysisComplete += OnAnalysisComplete;
                    _eventsWired = true;
                }

                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string dataDir = Path.Combine(appDir, "Data", "HLT");
                if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir);
                _calibrationIniPath = Path.Combine(dataDir, "Calibration.ini");

                LoadCalibrationData();
                WireButtonEvents();
                RefreshAllDisplayValues();
                _initialized = true;

                UpdateStatusLabels("Hot Point: (측정 대기)", Color.Gray, "Pixel Value: -", "Candela: - cd");
            }
            catch (Exception ex)
            {
                UpdateStatusLabels("초기화 오류: " + ex.Message, Color.Red, ex.GetType().Name, "");
                System.Diagnostics.Debug.WriteLine("[Frm_CalibrationHLT] DoInitialize: " + ex.ToString());
            }
        }

        private void UpdateStatusLabels(string hotText, Color hotColor, string pixelText, string cdText)
        {
            if (lblHotPoint.InvokeRequired)
            {
                try { this.BeginInvoke(new Action(() => UpdateStatusLabels(hotText, hotColor, pixelText, cdText))); }
                catch { }
                return;
            }
            lblHotPoint.Text = hotText;
            lblHotPoint.ForeColor = hotColor;
            lblPixelValue.Text = pixelText;
            lblCandelaValue.Text = cdText;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_hltController != null && _eventsWired)
            {
                _hltController.OnRawCameraFrame -= OnRawCameraFrame;
                _hltController.OnAnalysisComplete -= OnAnalysisComplete;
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

        private void OnRawCameraFrame(byte[] data, int w, int h, bool isMono)
        {
            DateTime now = DateTime.UtcNow;
            if ((now - _lastDisplayTime).TotalMilliseconds < MIN_FRAME_INTERVAL_MS)
                return;

            // raw 데이터로부터 24bpp Bitmap 생성 (캘리브레이션 화면은 매 프레임 필요)
            Bitmap cloned;
            try
            {
                cloned = IDSCamera.CreateBitmapFromRaw(data, w, h, isMono);
                if (isMono)
                {
                    // 8bpp → 24bpp 변환 (밝기 보정에 필요)
                    Bitmap rgb = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                    using (Graphics g = Graphics.FromImage(rgb))
                        g.DrawImage(cloned, 0, 0, w, h);
                    cloned.Dispose();
                    cloned = rgb;
                }
            }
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
                // _lastFrame 소유권 이전 (clone 불필요 — 이미 독립 24bpp 복사본)
                frame = _lastFrame;
                _lastFrame = null;
            }

            try
            {
                Bitmap enhanced = ApplyBrightnessEnhancement(frame);
                frame.Dispose();

                DrawCalibrationOverlay(enhanced);

                // WM_SETREDRAW로 배경 지우기 완전 차단
                SendMessage(picCameraView.Handle, WM_SETREDRAW, false, 0);
                Image oldImage = picCameraView.Image;
                picCameraView.Image = enhanced;
                if (oldImage != null && oldImage != enhanced)
                    oldImage.Dispose();
                SendMessage(picCameraView.Handle, WM_SETREDRAW, true, 0);
                picCameraView.Refresh();
            }
            catch
            {
                frame.Dispose();
            }

            UpdateMeasurementLabels();
        }

        private void UpdateMeasurementLabels()
        {
            Point hp;
            int pv;
            bool hasData;
            lock (_measureLock)
            {
                hp = _currentHotPoint;
                pv = _currentPixelValue;
                hasData = _hasAnalysisData;
            }

            if (!hasData)
            {
                if (_hltController != null && _hltController.IsMeasurementRunning)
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
                return;
            }

            lblHotPoint.ForeColor = Color.Cyan;
            lblHotPoint.Text = string.Format("Hot Point: ({0}, {1})", hp.X, hp.Y);
            lblPixelValue.Text = string.Format("Pixel Value: {0}", pv);

            if (_calibration != null)
            {
                bool isHigh = (tabCalibration.SelectedIndex == 0);
                int cd = _calibration.PixelToCandela(pv, isHigh);
                lblCandelaValue.Text = string.Format("Candela: {0} cd", cd);
            }
        }

        private Bitmap ApplyBrightnessEnhancement(Bitmap src)
        {
            int w = src.Width;
            int h = src.Height;

            try
            {
                // src는 이미 24bpp (OnCameraImage에서 변환 완료)
                Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                using (Graphics g = Graphics.FromImage(dst))
                {
                    float gain = _brightnessGain;
                    ColorMatrix cm = new ColorMatrix(new float[][]
                    {
                        new float[] { gain, 0, 0, 0, 0 },
                        new float[] { 0, gain, 0, 0, 0 },
                        new float[] { 0, 0, gain, 0, 0 },
                        new float[] { 0, 0, 0, 1, 0 },
                        new float[] { 0, 0, 0, 0, 1 }
                    });

                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                        g.DrawImage(src, new Rectangle(0, 0, w, h),
                            0, 0, w, h, GraphicsUnit.Pixel, ia);
                    }
                }
                return dst;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[CalibrationHLT] 밝기 보정 실패: " + ex.Message);
                return (Bitmap)src.Clone();
            }
        }

        private void DrawCalibrationOverlay(Bitmap frame)
        {
            if (_calibration == null) return;

            bool isHighTab = (tabCalibration.SelectedIndex == 0);

            using (Graphics g = Graphics.FromImage(frame))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // ZERO point
                int zx = isHighTab ? _calibration.HighZeroX : _calibration.LowZeroX;
                int zy = isHighTab ? _calibration.HighZeroY : _calibration.LowZeroY;
                if (zx > 0 && zy > 0)
                {
                    using (Pen p = new Pen(Color.Yellow, 2))
                    {
                        g.DrawLine(p, zx - 30, zy, zx + 30, zy);
                        g.DrawLine(p, zx, zy - 30, zx, zy + 30);
                    }
                    using (Pen p = new Pen(Color.Yellow, 1))
                        g.DrawEllipse(p, zx - 12, zy - 12, 24, 24);
                    using (Font f = new Font("Arial", 8, FontStyle.Bold))
                    using (SolidBrush b = new SolidBrush(Color.Yellow))
                        g.DrawString("ZERO", f, b, zx + 15, zy - 25);
                }

                // Angle points
                if (isHighTab)
                {
                    DrawAnglePoint(g, _calibration.HighAngleL1X, _calibration.HighAngleL1Y, "L1");
                    DrawAnglePoint(g, _calibration.HighAngleL2X, _calibration.HighAngleL2Y, "L2");
                    DrawAnglePoint(g, _calibration.HighAngleR1X, _calibration.HighAngleR1Y, "R1");
                    DrawAnglePoint(g, _calibration.HighAngleR2X, _calibration.HighAngleR2Y, "R2");
                    DrawAnglePoint(g, _calibration.HighAngleU1X, _calibration.HighAngleU1Y, "U1");
                    DrawAnglePoint(g, _calibration.HighAngleU2X, _calibration.HighAngleU2Y, "U2");
                    DrawAnglePoint(g, _calibration.HighAngleD1X, _calibration.HighAngleD1Y, "D1");
                    DrawAnglePoint(g, _calibration.HighAngleD2X, _calibration.HighAngleD2Y, "D2");
                }
                else
                {
                    DrawAnglePoint(g, _calibration.LowAngleL1X, _calibration.LowAngleL1Y, "L1");
                    DrawAnglePoint(g, _calibration.LowAngleL2X, _calibration.LowAngleL2Y, "L2");
                    DrawAnglePoint(g, _calibration.LowAngleR1X, _calibration.LowAngleR1Y, "R1");
                    DrawAnglePoint(g, _calibration.LowAngleR2X, _calibration.LowAngleR2Y, "R2");
                    DrawAnglePoint(g, _calibration.LowAngleU1X, _calibration.LowAngleU1Y, "U1");
                    DrawAnglePoint(g, _calibration.LowAngleU2X, _calibration.LowAngleU2Y, "U2");
                    DrawAnglePoint(g, _calibration.LowAngleD1X, _calibration.LowAngleD1Y, "D1");
                    DrawAnglePoint(g, _calibration.LowAngleD2X, _calibration.LowAngleD2Y, "D2");
                }

                // Hot Point
                Point hp;
                lock (_measureLock) { hp = _currentHotPoint; }
                if (hp.X > 0 && hp.Y > 0)
                {
                    using (Pen p = new Pen(Color.Red, 2))
                    {
                        g.DrawLine(p, hp.X - 15, hp.Y, hp.X + 15, hp.Y);
                        g.DrawLine(p, hp.X, hp.Y - 15, hp.X, hp.Y + 15);
                    }
                    using (Pen p = new Pen(Color.Red, 1))
                        g.DrawEllipse(p, hp.X - 8, hp.Y - 8, 16, 16);
                }
            }
        }

        private void DrawAnglePoint(Graphics g, int x, int y, string label)
        {
            if (x <= 0 && y <= 0) return;
            using (Pen p = new Pen(Color.Cyan, 1))
            {
                g.DrawLine(p, x - 8, y, x + 8, y);
                g.DrawLine(p, x, y - 8, x, y + 8);
            }
            using (Font f = new Font("Arial", 7, FontStyle.Bold))
            using (SolidBrush b = new SolidBrush(Color.Cyan))
                g.DrawString(label, f, b, x + 5, y - 12);
        }

        private void OnAnalysisComplete(AnalysisResult analysis, JudgmentResult judgment)
        {
            lock (_measureLock)
            {
                _currentHotPoint = new Point(analysis.HotPoint.X, analysis.HotPoint.Y);
                _currentPixelValue = analysis.HotPointValue;
                _hasAnalysisData = true;
            }
        }

        #endregion

        #region 캘리브레이션 데이터 로드/저장

        private void LoadCalibrationData()
        {
            _calibration = CalibrationData.LoadFromIni(_calibrationIniPath);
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
            if (_hltController != null) _hltController.ReloadCalibration();
            MessageBox.Show("캘리브레이션 데이터가 저장되었습니다.", "저장 완료",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void InitializeCalibrationData()
        {
            DialogResult dr = MessageBox.Show(
                "캘리브레이션 데이터를 기본값으로 초기화하시겠습니까?\n현재 값이 모두 덮어씌워집니다.",
                "초기화 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr != DialogResult.Yes) return;

            if (File.Exists(_calibrationIniPath)) File.Delete(_calibrationIniPath);
            IniFileHelper.CreateDefaultCalibrationFile(_calibrationIniPath);
            LoadCalibrationData();
            RefreshAllDisplayValues();
            if (_hltController != null) _hltController.ReloadCalibration();
        }

        #endregion

        #region 버튼 이벤트 연결

        private void WireButtonEvents()
        {
            btnSave.Click += (s, e) => SaveCalibrationData();
            btnInitialize.Click += (s, e) => InitializeCalibrationData();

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
                case 0: case 1:
                    int pv; lock (_measureLock) { pv = _currentPixelValue; }
                    _calibration.HighCD[index] = pv; _highCDState[index] = 2;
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
                case 0: case 1:
                    int pv; lock (_measureLock) { pv = _currentPixelValue; }
                    _calibration.LowCD[index] = pv; _lowCDState[index] = 2;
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
            Point hp; lock (_measureLock) { hp = _currentHotPoint; }
            if (hp.X <= 0 && hp.Y <= 0)
            { MessageBox.Show("현재 Hot Point가 검출되지 않았습니다.\n측정 카메라를 실행한 상태에서 시도하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            _calibration.HighZeroX = hp.X; _calibration.HighZeroY = hp.Y;
            int gap = 36;
            _calibration.HighAngleL1X = hp.X - gap;     _calibration.HighAngleL1Y = hp.Y;
            _calibration.HighAngleL2X = hp.X - gap * 2; _calibration.HighAngleL2Y = hp.Y;
            _calibration.HighAngleR1X = hp.X + gap;     _calibration.HighAngleR1Y = hp.Y;
            _calibration.HighAngleR2X = hp.X + gap * 2; _calibration.HighAngleR2Y = hp.Y;
            _calibration.HighAngleU1X = hp.X;           _calibration.HighAngleU1Y = hp.Y - gap;
            _calibration.HighAngleU2X = hp.X;           _calibration.HighAngleU2Y = hp.Y - gap * 2;
            _calibration.HighAngleD1X = hp.X;           _calibration.HighAngleD1Y = hp.Y + gap;
            _calibration.HighAngleD2X = hp.X;           _calibration.HighAngleD2Y = hp.Y + gap * 2;

            btnHighAngleZero.BackColor = COLOR_MODIFIED;
            RefreshHighAngleDisplay();
        }

        private void SetHighAngle(string dir)
        {
            Point hp; lock (_measureLock) { hp = _currentHotPoint; }
            if (hp.X <= 0 && hp.Y <= 0)
            { MessageBox.Show("현재 Hot Point가 검출되지 않았습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            switch (dir)
            {
                case "L1": _calibration.HighAngleL1X = hp.X; _calibration.HighAngleL1Y = hp.Y; btnHighAngleL1.BackColor = COLOR_MODIFIED; break;
                case "L2": _calibration.HighAngleL2X = hp.X; _calibration.HighAngleL2Y = hp.Y; btnHighAngleL2.BackColor = COLOR_MODIFIED; break;
                case "R1": _calibration.HighAngleR1X = hp.X; _calibration.HighAngleR1Y = hp.Y; btnHighAngleR1.BackColor = COLOR_MODIFIED; break;
                case "R2": _calibration.HighAngleR2X = hp.X; _calibration.HighAngleR2Y = hp.Y; btnHighAngleR2.BackColor = COLOR_MODIFIED; break;
                case "U1": _calibration.HighAngleU1X = hp.X; _calibration.HighAngleU1Y = hp.Y; btnHighAngleU1.BackColor = COLOR_MODIFIED; break;
                case "U2": _calibration.HighAngleU2X = hp.X; _calibration.HighAngleU2Y = hp.Y; btnHighAngleU2.BackColor = COLOR_MODIFIED; break;
                case "D1": _calibration.HighAngleD1X = hp.X; _calibration.HighAngleD1Y = hp.Y; btnHighAngleD1.BackColor = COLOR_MODIFIED; break;
                case "D2": _calibration.HighAngleD2X = hp.X; _calibration.HighAngleD2Y = hp.Y; btnHighAngleD2.BackColor = COLOR_MODIFIED; break;
            }
            RefreshHighAngleDisplay();
        }

        #endregion

        #region LOW Angle 교정

        private void SetLowAngleZero()
        {
            Point hp; lock (_measureLock) { hp = _currentHotPoint; }
            if (hp.X <= 0 && hp.Y <= 0)
            { MessageBox.Show("현재 Hot Point가 검출되지 않았습니다.\n측정 카메라를 실행한 상태에서 시도하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            _calibration.LowZeroX = hp.X; _calibration.LowZeroY = hp.Y;
            int gap = 40;
            _calibration.LowAngleL1X = hp.X - gap;     _calibration.LowAngleL1Y = hp.Y;
            _calibration.LowAngleL2X = hp.X - gap * 2; _calibration.LowAngleL2Y = hp.Y;
            _calibration.LowAngleR1X = hp.X + gap;     _calibration.LowAngleR1Y = hp.Y;
            _calibration.LowAngleR2X = hp.X + gap * 2; _calibration.LowAngleR2Y = hp.Y;
            _calibration.LowAngleU1X = hp.X;           _calibration.LowAngleU1Y = hp.Y - gap;
            _calibration.LowAngleU2X = hp.X;           _calibration.LowAngleU2Y = hp.Y - gap * 2;
            _calibration.LowAngleD1X = hp.X;           _calibration.LowAngleD1Y = hp.Y + gap;
            _calibration.LowAngleD2X = hp.X;           _calibration.LowAngleD2Y = hp.Y + gap * 2;

            btnLowAngleZero.BackColor = COLOR_MODIFIED;
            RefreshLowAngleDisplay();
        }

        private void SetLowAngle(string dir)
        {
            Point hp; lock (_measureLock) { hp = _currentHotPoint; }
            if (hp.X <= 0 && hp.Y <= 0)
            { MessageBox.Show("현재 Hot Point가 검출되지 않았습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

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
    }
}
