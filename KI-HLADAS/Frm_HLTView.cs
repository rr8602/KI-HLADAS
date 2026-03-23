using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        // 검사 시퀀스 관리
        private HLTInspectionManager _inspectionMgr;
        private HLTDatabase _database;
        private HLTDataClient _dataClient;
        private HLTConfig _config;
        private Frm_HLTResult _resultForm;

        // 분석 결과 오버레이용 마지막 결과 저장
        private AnalysisResult _lastAnalysis;
        private JudgmentResult _lastJudgment;
        private AlignmentResult _lastAlignment;

        // 마지막 카메라 프레임 (오버레이 그리기용)
        private Bitmap _lastCameraFrame;
        private readonly object _frameLock = new object();

        // 측정 모드에서 원본 프레임 직접 표시 억제 (오버레이 깜빡임 방지)
        private volatile bool _suppressRawDisplay;

        // 선택 상태 색상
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


        public void StartInspectionSequence(BeamType beamType, string jsno, string cno, string kind, string type)
        {
            if (_inspectionMgr == null) return;

            // Config에서 Priority 반영
            if (_config != null)
            {
                _inspectionMgr.Priority = _config.Priority == "1"
                    ? SidePriority.RightFirst : SidePriority.LeftFirst;
            }

            _inspectionMgr.StartInspection(beamType, jsno, cno, kind, type);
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
                    // 측정 중이면 정지
                    _suppressRawDisplay = false;
                    if (_hltController.IsMeasurementRunning)
                        _hltController.StopMeasurement();

                    SwitchToAlignmentMode();
                    lblStepInfo.Visible = true;
                    lblStepInfo.Text = string.Format("[ {0} — {1} ]",
                        _inspectionMgr.Step, _inspectionMgr.CurrentSideName);
                    // N02 (2번째 측) 진입 시에만 높이 초기화 — N01은 작업자가 이미 입력한 값 유지
                    if (_inspectionMgr.Step == InspectionStep.N02)
                        txtHeight.Text = "0";
                    txtHeight.Focus();

                    // 측 자동 설정
                    AutoSetSide();
                    break;

                case ViewState.Measure:
                    SwitchToMeasurementMode();
                    lblStepInfo.Visible = true;
                    lblStepInfo.Text = string.Format("[ {0} — {1} — 측정 중 ]",
                        _inspectionMgr.Step, _inspectionMgr.CurrentSideName);
                    btnMeasureNext.Visible = true;

                    // 측 자동 설정
                    AutoSetSide();
                    break;

                case ViewState.Result:
                    lblStepInfo.Visible = false;
                    btnMeasureNext.Visible = false;

                    // 오른쪽 패널 전체 숨기기 → 결과가 화면 전체를 사용
                    panelControls.Visible = false;

                    // 결과 화면 표시
                    ShowResultForm();
                    break;

                case ViewState.Main:
                    lblStepInfo.Visible = false;
                    btnMeasureNext.Visible = false;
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
                };
                this.Controls.Add(_resultForm);
            }

            _resultForm.ShowReport(_inspectionMgr.ResultHigh, _inspectionMgr.ResultLow);
            _resultForm.BringToFront();
            _resultForm.Show();
        }



        private async void Frm_HLTView_Load(object sender, EventArgs e)
        {
            _hltController = GlobalClass.Instance.HLTController;

            // DB 초기화
            string dbPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "..", "System", "Data.mdb");
            _database = new HLTDatabase(dbPath);
            try { _database.InitDB(); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[HLTView] DB 초기화 실패: " + ex.Message); }

            // HLTController에 DB 연결 → StandardData를 MDB에서 로드
            _hltController.SetDatabase(_database);

            // Config.ini 로드
            string iniPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Config.ini");
            _config = new HLTConfig(iniPath);
            _config.Load();

            // 서버 연결은 백그라운드에서 (UI 블로킹 방지)
            _dataClient = new HLTDataClient();
            var connectTask = System.Threading.Tasks.Task.Run(() =>
            {
                try { _dataClient.Connect(); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("[HLTView] 서버 연결 실패: " + ex.Message); }
            });

            // 검사 시퀀스 관리자 초기화 (Connect 완료 대기 불필요 — 사용 시점에 연결 확인)
            _inspectionMgr = new HLTInspectionManager(_database, _dataClient);
            _inspectionMgr.OnViewChanged += InspectionMgr_OnViewChanged;
            _inspectionMgr.OnLog += msg => System.Diagnostics.Debug.WriteLine("[InspMgr] " + msg);
            _inspectionMgr.Priority = _config.Priority == "1"
                ? SidePriority.RightFirst : SidePriority.LeftFirst;

            // HLTController 이벤트 연결
            _hltController.OnCameraImage += HLTController_OnCameraImage;
            _hltController.OnAnalysisComplete += HLTController_OnAnalysisComplete;
            _hltController.OnAlignmentComplete += HLTController_OnAlignmentComplete;
            _hltController.OnStateChanged += HLTController_OnStateChanged;
            _hltController.OnError += HLTController_OnError;

            // 알고리즘 콤보박스 이벤트 연결
            cboAlgorithm.SelectedIndexChanged += cboAlgorithm_SelectedIndexChanged;

            // 모델 콤보박스 초기화
            LoadModelList();

            // 초기 모드: 정대 모드
            SwitchToAlignmentMode();

            // 초기 상태 표시
            UpdateStatusDisplay();

            // 카메라 목록은 백그라운드에서 조회 후 UI 업데이트
            await System.Threading.Tasks.Task.Run(() => { /* 카메라 열거 대기 */ });
            UpdateCameraList();

            // 서버 연결 완료 대기 (타임아웃 무관하게 UI는 이미 표시됨)
            await connectTask;
        }

        private void Frm_HLTView_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 카메라 연결 해제
            if (_hltController != null)
            {
                _hltController.DisconnectAlignmentCamera();
                _hltController.DisconnectMeasurementCamera();

                _hltController.OnCameraImage -= HLTController_OnCameraImage;
                _hltController.OnAnalysisComplete -= HLTController_OnAnalysisComplete;
                _hltController.OnAlignmentComplete -= HLTController_OnAlignmentComplete;
                _hltController.OnStateChanged -= HLTController_OnStateChanged;
                _hltController.OnError -= HLTController_OnError;
            }

            lock (_frameLock)
            {
                if (_lastCameraFrame != null)
                {
                    _lastCameraFrame.Dispose();
                    _lastCameraFrame = null;
                }
            }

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



        private void HLTController_OnCameraImage(Bitmap image)
        {
            if (this.InvokeRequired)
            {
                // 카메라 콜백 스레드에서 복제 후 UI 스레드로 전달 (스레드 안전)
                Bitmap cloned;
                lock (_frameLock)
                {
                    cloned = (Bitmap)image.Clone();
                }
                this.BeginInvoke(new Action<Bitmap>(DisplayCameraFrame), cloned);
                return;
            }

            DisplayCameraFrame(image);
        }

        private void DisplayCameraFrame(Bitmap frame)
        {
            lock (_frameLock)
            {
                // 마지막 프레임 보관 (오버레이 그리기용)
                Bitmap oldFrame = _lastCameraFrame;
                _lastCameraFrame = frame;

                if (_suppressRawDisplay)
                {
                    // 측정 모드: 프레임만 저장, 화면 갱신은 오버레이 콜백에서 수행
                    if (oldFrame != null && oldFrame != _lastCameraFrame)
                    {
                        oldFrame.Dispose();
                    }
                    return;
                }

                // 정대 모드: 원본 프레임을 직접 화면에 표시
                Image oldImage = picMainView.Image;
                picMainView.Image = _lastCameraFrame;

                if (oldImage != null && oldImage != _lastCameraFrame && oldImage != oldFrame)
                {
                    oldImage.Dispose();
                }
                if (oldFrame != null && oldFrame != _lastCameraFrame)
                {
                    oldFrame.Dispose();
                }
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

            // 분석 오버레이 그리기
            DrawMeasurementOverlay(analysis, judgment);

            // 판정 결과 업데이트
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

            // 정대 오버레이 그리기
            DrawAlignmentOverlay(alignment);

            // 정대 상태 라벨 업데이트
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



        private void SwitchToAlignmentMode()
        {
            panelAlignControls.Visible = true;
            panelMeasureControls.Visible = false;

            lblPhaseIndicator.Text = "[ 정대 모드 ]";
            lblPhaseIndicator.ForeColor = Color.Cyan;

            // 정대 버튼 상태 초기화 - START는 카메라 연결 후에만 활성
            btnStartAlign.Enabled = _hltController != null && _hltController.IsAlignmentCameraConnected;
            btnStopAlign.Enabled = false;
            btnAlignNext.Enabled = true;
            lblAlignStatus.Text = "카메라를 선택하고 연결하세요";
            lblAlignStatus.ForeColor = Color.LimeGreen;

            // 판정 초기화
            lblJudgment.Text = "";
            lblJudgment.ForeColor = Color.White;
            lblAngle.Text = "";
            lblCandela.Text = "";

            // 이전 이미지 클리어
            ClearMainView();

            SetStatusBarAlignMode();
            lblMessage.Text = "카메라를 선택 후 연결하고 START를 누르세요";
            lblMessage.ForeColor = Color.LightGray;
        }

        private void SwitchToMeasurementMode()
        {
            panelAlignControls.Visible = false;
            panelMeasureControls.Visible = true;

            lblPhaseIndicator.Text = "[ 측정 모드 ]";
            lblPhaseIndicator.ForeColor = Color.Yellow;

            // 측정 버튼 상태 초기화 - START는 카메라 연결 후에만 활성
            btnStartMeasure.Enabled = _hltController != null && _hltController.IsMeasurementCameraConnected;
            btnStopMeasure.Enabled = false;

            // 기본 선택 상태 반영
            UpdateBeamButtons();
            UpdateSideButtons();

            // 알고리즘 콤보 활성/비활성 (High Beam이면 비활성)
            bool isLowBeam = (_hltController.CurrentBeamType == BeamType.LowBeam);
            cboAlgorithm.Enabled = isLowBeam;
            lblAlgorithmLabel.ForeColor = isLowBeam ? Color.White : Color.Gray;

            // 판정 초기화
            lblJudgment.Text = "NOT TESTED";
            lblJudgment.ForeColor = Color.White;
            lblAngle.Text = "H: 0.0'  V: 0.0'";
            lblCandela.Text = "0 cd";

            // 이전 이미지 클리어
            ClearMainView();

            SetStatusBarMeasureMode();
            lblMessage.Text = "카메라를 선택 후 연결하고 START를 누르세요";
            lblMessage.ForeColor = Color.LightGray;

            // 파라미터 표시 갱신
            RefreshParameterDisplay();
        }

        private void ClearMainView()
        {
            lock (_frameLock)
            {
                Image oldImage = picMainView.Image;
                picMainView.Image = null;
                if (oldImage != null)
                {
                    oldImage.Dispose();
                }

                if (_lastCameraFrame != null)
                {
                    _lastCameraFrame.Dispose();
                    _lastCameraFrame = null;
                }
            }

            _lastAnalysis = null;
            _lastJudgment = null;
            _lastAlignment = null;
        }



        private void DrawMeasurementOverlay(AnalysisResult analysis, JudgmentResult judgment)
        {
            Bitmap baseFrame;
            lock (_frameLock)
            {
                if (_lastCameraFrame == null) return;
                baseFrame = (Bitmap)_lastCameraFrame.Clone();
            }

            Bitmap overlay = new Bitmap(baseFrame.Width, baseFrame.Height);
            using (Graphics g = Graphics.FromImage(overlay))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // 배경 = 카메라 이미지 복사
                g.DrawImage(baseFrame, 0, 0);

                // Hot Point 표시 (빨간 십자 + 원)
                if (analysis.HotPoint.X > 0 && analysis.HotPoint.Y > 0)
                {
                    int hx = analysis.HotPoint.X;
                    int hy = analysis.HotPoint.Y;
                    using (Pen redPen = new Pen(Color.Red, 2))
                    {
                        g.DrawLine(redPen, hx - 15, hy, hx + 15, hy);
                        g.DrawLine(redPen, hx, hy - 15, hx, hy + 15);
                    }
                    using (Pen redCircle = new Pen(Color.Red, 1))
                    {
                        g.DrawEllipse(redCircle, hx - 10, hy - 10, 20, 20);
                    }

                    // Hot Point 값 표시
                    using (Font valFont = new Font("Arial", 9, FontStyle.Bold))
                    using (SolidBrush valBrush = new SolidBrush(Color.Red))
                    {
                        g.DrawString(string.Format("HP:{0}", analysis.HotPointValue),
                            valFont, valBrush, hx + 15, hy - 20);
                    }
                }

                // Cutoff Lines 표시 (노란색)
                if (analysis.CutoffLines != null && analysis.CutoffLines.Count > 0)
                {
                    using (Pen yellowPen = new Pen(Color.Yellow, 2))
                    {
                        for (int i = 0; i < analysis.CutoffLines.Count; i++)
                        {
                            LineSegment line = analysis.CutoffLines[i];
                            g.DrawLine(yellowPen, line.Left.X, line.Left.Y, line.Right.X, line.Right.Y);
                        }
                    }
                }

                // Cross Point 표시 (초록색 십자 + 원)
                if (judgment.HasCrossPoint)
                {
                    int cx = (int)judgment.CrossPoint.X;
                    int cy = (int)judgment.CrossPoint.Y;
                    using (Pen greenPen = new Pen(Color.LimeGreen, 2))
                    {
                        g.DrawLine(greenPen, cx - 20, cy, cx + 20, cy);
                        g.DrawLine(greenPen, cx, cy - 20, cx, cy + 20);
                    }
                    using (Pen greenCircle = new Pen(Color.LimeGreen, 1))
                    {
                        g.DrawEllipse(greenCircle, cx - 8, cy - 8, 16, 16);
                    }

                    // Cross Point 좌표 표시
                    using (Font cpFont = new Font("Arial", 9, FontStyle.Bold))
                    using (SolidBrush cpBrush = new SolidBrush(Color.LimeGreen))
                    {
                        g.DrawString(string.Format("CP:({0},{1})", cx, cy),
                            cpFont, cpBrush, cx + 12, cy + 12);
                    }
                }

                // 판정 결과 텍스트 오버레이 (좌측 상단)
                string statusText = judgment.Status == JudgmentStatus.Pass ? "OK" : "NG";
                Color statusColor = judgment.Status == JudgmentStatus.Pass ? Color.LimeGreen : Color.Red;
                using (Font statusFont = new Font("Arial", 28, FontStyle.Bold))
                using (SolidBrush statusBrush = new SolidBrush(statusColor))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(128, 0, 0, 0)))
                {
                    // 그림자 효과
                    g.DrawString(statusText, statusFont, shadowBrush, 12, 12);
                    g.DrawString(statusText, statusFont, statusBrush, 10, 10);
                }

                // 각도 편차 표시 (우측 상단, DisplayType 반영)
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
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(128, 0, 0, 0)))
                {
                    SizeF textSize = g.MeasureString(deviationText, devFont);
                    float x = overlay.Width - textSize.Width - 15;
                    g.DrawString(deviationText, devFont, shadowBrush, x + 1, 11);
                    g.DrawString(deviationText, devFont, devBrush, x, 10);
                }
            }

            baseFrame.Dispose();

            // 메인뷰에 오버레이 적용
            Image oldImage = picMainView.Image;
            picMainView.Image = overlay;
            if (oldImage != null)
            {
                oldImage.Dispose();
            }
        }

        private void DrawAlignmentOverlay(AlignmentResult alignment)
        {
            Bitmap baseFrame;
            lock (_frameLock)
            {
                if (_lastCameraFrame == null) return;
                baseFrame = (Bitmap)_lastCameraFrame.Clone();
            }

            Bitmap overlay = new Bitmap(baseFrame.Width, baseFrame.Height);
            using (Graphics g = Graphics.FromImage(overlay))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawImage(baseFrame, 0, 0);

                if (alignment.IsValid && alignment.LampCount > 0)
                {
                    // 좌측 램프 중심 표시 (시안)
                    int lx = (int)alignment.LeftLampCenter.X;
                    int ly = (int)alignment.LeftLampCenter.Y;
                    if (lx > 0 || ly > 0)
                    {
                        using (Pen cyanPen = new Pen(Color.Cyan, 2))
                        {
                            g.DrawLine(cyanPen, lx - 25, ly, lx + 25, ly);
                            g.DrawLine(cyanPen, lx, ly - 25, lx, ly + 25);
                        }
                        using (Font numFont = new Font("Arial", 14, FontStyle.Bold))
                        using (SolidBrush numBrush = new SolidBrush(Color.Cyan))
                        {
                            g.DrawString("L", numFont, numBrush, lx + 15, ly - 20);
                        }
                    }

                    // 우측 램프 중심 표시 (시안, 2개 이상 검출 시)
                    if (alignment.LampCount >= 2)
                    {
                        int rx = (int)alignment.RightLampCenter.X;
                        int ry = (int)alignment.RightLampCenter.Y;
                        if (rx > 0 || ry > 0)
                        {
                            using (Pen cyanPen = new Pen(Color.Cyan, 2))
                            {
                                g.DrawLine(cyanPen, rx - 25, ry, rx + 25, ry);
                                g.DrawLine(cyanPen, rx, ry - 25, rx, ry + 25);
                            }
                            using (Font numFont = new Font("Arial", 14, FontStyle.Bold))
                            using (SolidBrush numBrush = new SolidBrush(Color.Cyan))
                            {
                                g.DrawString("R", numFont, numBrush, rx + 15, ry - 20);
                            }
                        }
                    }

                    // 경계 중심 표시 (노란색)
                    int bcx = (int)alignment.BoundaryCenter.X;
                    int bcy = (int)alignment.BoundaryCenter.Y;
                    if (bcx > 0 || bcy > 0)
                    {
                        using (Pen yellowPen = new Pen(Color.Yellow, 2))
                        {
                            g.DrawLine(yellowPen, bcx - 30, bcy, bcx + 30, bcy);
                            g.DrawLine(yellowPen, bcx, bcy - 30, bcx, bcy + 30);
                            g.DrawEllipse(yellowPen, bcx - 15, bcy - 15, 30, 30);
                        }
                    }
                }

                // 정대 상태 텍스트 (좌측 상단)
                Color textColor = alignment.IsValid ? Color.Cyan : Color.Red;
                string alignText = alignment.IsValid
                    ? string.Format("Alignment OK: {0} lamp(s)", alignment.LampCount)
                    : string.Format("Alignment: {0}", alignment.Message);
                using (Font alignFont = new Font("Arial", 14, FontStyle.Bold))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(128, 0, 0, 0)))
                using (SolidBrush alignBrush = new SolidBrush(textColor))
                {
                    g.DrawString(alignText, alignFont, shadowBrush, 12, 12);
                    g.DrawString(alignText, alignFont, alignBrush, 10, 10);
                }
            }

            baseFrame.Dispose();

            // 메인뷰에 오버레이 적용
            Image oldImage = picMainView.Image;
            picMainView.Image = overlay;
            if (oldImage != null)
            {
                oldImage.Dispose();
            }
        }



        private void UpdateJudgmentDisplay(JudgmentResult judgment)
        {
            // 각도 표시 (DisplayType에 따라 단위 변환)
            DisplayUnit unit = DisplayUnit.DegreeMinute;
            if (_config != null && _config.DisplayType == "1")
                unit = DisplayUnit.Centimeter;

            string hText = DisplayUnitConverter.FormatValue(
                judgment.HorizontalDeviation, judgment.HorizontalDeviation >= 0 ? "좌" : "우", unit);
            string vText = DisplayUnitConverter.FormatValue(
                judgment.VerticalDeviation, judgment.VerticalDeviation >= 0 ? "상" : "하", unit);
            lblAngle.Text = string.Format("H: {0}  V: {1}", hText, vText);

            // 광도 표시
            lblCandela.Text = string.Format("{0} cd", judgment.Candela);

            // 판정 결과 표시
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

            // 메시지 표시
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
            }
            else
            {
                lblAlignStatus.Text = string.Format(
                    "상태: {0}\n\n" +
                    "램프를 검출할 수 없습니다.\n" +
                    "차량 위치를 조정해 주세요.",
                    alignment.Message);
                lblAlignStatus.ForeColor = Color.Orange;
            }
        }



        // 현재 상태바 모드 (정대/측정)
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
            int sepW = 1; // 구분선 간격

            if (_statusBarMeasureMode)
            {
                // 측정 모드: 상단 행에 6개 항목, 하단 행에 메시지
                int row1H = (h * 2) / 3;
                int row2H = h - row1H;
                int y1 = 0;
                int y2 = row1H;

                // 6개 항목의 폭 비율: 등화(8%), 차종(18%), 측(8%), 각도(22%), 광도(14%), 판정(30%)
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

                // 메시지: 하단 전폭
                lblMessage.SetBounds(pad, y2, w - pad * 2, row2H);
            }
            else
            {
                // 정대 모드: 1행에 3개 항목 + 메시지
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



        private void btnAlignConnect_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            // 이미 연결되어 있으면 연결 해제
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

            // 이미 연결되어 있으면 연결 해제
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

            // 카메라 연결 확인
            if (!_hltController.IsAlignmentCameraConnected)
            {
                lblMessage.Text = "정대 카메라가 연결되어 있지 않습니다. 먼저 연결하세요.";
                lblMessage.ForeColor = Color.Red;
                return;
            }

            // 검사 시퀀스가 아직 시작 안 됐으면 자동 시작
            if (_inspectionMgr != null && _inspectionMgr.Step == InspectionStep.N00)
            {
                BeamType beam = _hltController.CurrentBeamType;
                string jsno = DateTime.Now.ToString("yyyyMMddHHmmss");
                string cno = "TEST";
                string kind = "4";
                string type = beam == BeamType.HighBeam ? "상향" : "하향";
                _inspectionMgr.StartInspection(beam, jsno, cno, kind, type);
            }

            // 암흑모드 + 취득 시작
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

            // 정대 카메라 취득 중지 (연결은 유지)
            _hltController.StopAlignment();
            btnAlignConnect.Enabled = true;
            cboAlignCamera.Enabled = true;

            // 검사 시퀀스 진행 중이면 InspectionManager를 통해 전환
            if (_inspectionMgr != null && _inspectionMgr.Step != InspectionStep.N00)
            {
                _inspectionMgr.SetHeight(txtHeight.Text);
                _inspectionMgr.AlignNext();
            }
            else
            {
                // 시퀀스 미사용 시 기존 동작
                SwitchToMeasurementMode();
            }
        }

        private void btnMeasureNext_Click(object sender, EventArgs e)
        {
            if (_inspectionMgr == null || _hltController == null) return;

            // 판정 기준값 전달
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

                // 캘리브레이션 ZERO 좌표
                int angleRefX = cal.HighZeroX;
                int angleRefY = cal.HighZeroY;
                _inspectionMgr.SetStandards(stdCD, stdUp, stdDn, stdLe, stdRi, angleRefX, angleRefY);
            }

            // 현재 측정값을 InspectionManager에 전달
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

            // 측정 중지
            _suppressRawDisplay = false;
            _hltController.StopMeasurement();
            btnMeasureConnect.Enabled = true;
            cboMeasureCamera.Enabled = true;

            // 다음 단계로 진행
            _inspectionMgr.MeasureNext();
        }



        private void btnStartMeasure_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            // 카메라 연결 확인
            if (!_hltController.IsMeasurementCameraConnected)
            {
                lblMessage.Text = "측정 카메라가 연결되어 있지 않습니다. 먼저 연결하세요.";
                lblMessage.ForeColor = Color.Red;
                return;
            }

            // 알고리즘 선택 반영 (Low Beam일 때만)
            ApplySelectedAlgorithm();

            // 암흑모드 + 취득 시작 (HLTController.StartMeasurement() 내부에서 처리)
            if (_hltController.StartMeasurement())
            {
                _suppressRawDisplay = true; // 측정 중 원본 프레임 직접 표시 억제 (오버레이만 표시)
                btnStartMeasure.Enabled = false;
                btnStopMeasure.Enabled = true;
                btnMeasureConnect.Enabled = false; // 취득 중 연결 해제 방지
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

            // 측정 중이면 중지
            _suppressRawDisplay = false;
            if (_hltController.IsMeasurementRunning)
            {
                _hltController.StopMeasurement();
            }

            btnMeasureConnect.Enabled = true;
            cboMeasureCamera.Enabled = true;

            // 정대 모드로 전환
            SwitchToAlignmentMode();
        }

        private void btnHighBeam_Click(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _hltController.CurrentBeamType = BeamType.HighBeam;
            _hltController.ResetFilters();
            lblBeamType.Text = "HIGH";
            UpdateBeamButtons();

            // High Beam은 Hot Point만 사용 → 알고리즘 선택 불필요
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

            // Low Beam은 알고리즘 선택 필요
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

            // 캘리브레이션 완료 후 데이터 갱신 반영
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

            // 캘리브레이션도 다시 로드
            _hltController.ReloadCalibration();

            // 파라미터 표시 갱신
            RefreshParameterDisplay();
        }



        private void RefreshParameterDisplay()
        {
            if (_hltController == null || _hltController.CurrentModelParameter == null)
                return;

            // Gain, BlackLevel은 카메라에서 직접 읽기
            int gain = _hltController.GetMeasurementGain();
            int blackLevel = _hltController.GetMeasurementBlackLevel();
            txtGainValue.Text = gain.ToString();
            txtBlackLevelValue.Text = blackLevel.ToString();

            // TrackBar 위치 동기화
            // Gain: TrackBar 범위 0-100
            trkGain.Value = Math.Max(trkGain.Minimum, Math.Min(trkGain.Maximum, gain));
            // BlackLevel: TrackBar 범위 0-255
            trkBlackLevel.Value = Math.Max(trkBlackLevel.Minimum, Math.Min(trkBlackLevel.Maximum, blackLevel));
        }

        // --- TrackBar Scroll 핸들러 ---

        private void trkGain_Scroll(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _hltController.SetMeasurementGain(trkGain.Value);
            txtGainValue.Text = _hltController.GetMeasurementGain().ToString();
        }

        private void trkBlackLevel_Scroll(object sender, EventArgs e)
        {
            if (_hltController == null) return;

            _hltController.SetMeasurementBlackLevel(trkBlackLevel.Value);
            txtBlackLevelValue.Text = _hltController.GetMeasurementBlackLevel().ToString();
        }

        // --- TextBox 직접 입력 핸들러 (Enter 키로 값 적용) ---

        private void txtGainValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (_hltController == null) return;
            if (int.TryParse(txtGainValue.Text.Trim(), out int val) && val >= 0 && val <= 100)
            {
                _hltController.SetMeasurementGain(val);
            }
            txtGainValue.Text = _hltController.GetMeasurementGain().ToString();
        }

        private void txtBlackLevelValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (_hltController == null) return;
            if (int.TryParse(txtBlackLevelValue.Text.Trim(), out int val))
            {
                _hltController.SetMeasurementBlackLevel(val);
            }
            txtBlackLevelValue.Text = _hltController.GetMeasurementBlackLevel().ToString();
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
