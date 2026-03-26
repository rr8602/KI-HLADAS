using System;
using System.Drawing;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;

namespace KI_HLADAS.HLT
{
    /// <summary>
    /// 헤드라이트 검사 시퀀스 관리자
    /// 시퀀스: Main → [N01→Align→Measure] → [N02→Align→Measure] → [N03→Align→Measure] → [N04→Align→Measure] → Result
    /// 4항목: 상향좌, 하향좌, 상향우, 하향우 (순서는 SidePriority + BeamPriority로 결정)
    /// UI 스레드에서 버튼 클릭으로 진행 (스레드 미사용)
    /// </summary>
    public class HLTInspectionManager
    {
        #region 필드

        private InspectionStep _step = InspectionStep.N00;
        private ViewState _currentView = ViewState.Main;

        // 검사 순서 설정
        private SidePriority _sidePriority = SidePriority.LeftFirst;
        private BeamPriority _beamPriority = BeamPriority.HighFirst;

        // 4항목 시퀀스 (SidePriority + BeamPriority에 따라 빌드)
        private InspectionItem[] _sequence = new InspectionItem[4];

        // 검사 결과 (HIGH / LOW)
        private HLTInspectionResult _resultHigh = new HLTInspectionResult();
        private HLTInspectionResult _resultLow = new HLTInspectionResult();

        // 차량 정보
        private string _jsno = "";
        private string _cno = "";
        private string _kind = "";
        private string _type = "";

        // 현재 측정값 (ViewMesure의 m_nResCD, m_dResCMX, m_dResCMY 등)
        private int _currentCD;
        private double _currentAngleX;
        private double _currentAngleY;
        private string _signX = "";  // "좌" or "우"
        private string _signY = "";  // "상" or "하"
        private Point _hotPoint;

        // 판정 기준값 (ViewMesure의 m_nSTD_CD, m_nSTD_UP 등)
        private int _stdCD;
        private int _stdUp;
        private int _stdDn;
        private int _stdLe;
        private int _stdRi;
        private int _angleRefX;
        private int _angleRefY;

        // DB 및 서버
        private HLTDatabase _database;
        private HLTDataClient _dataClient;

        #endregion

        #region 내부 구조체

        /// <summary>
        /// 시퀀스 한 항목의 빔 타입 + 측 정보
        /// </summary>
        private struct InspectionItem
        {
            public BeamType Beam;
            public int Side; // 0=좌, 1=우
            public string DisplayName;

            public InspectionItem(BeamType beam, int side, string name)
            {
                Beam = beam;
                Side = side;
                DisplayName = name;
            }
        }

        #endregion

        #region 이벤트

        public event Action<ViewState> OnViewChanged;
        public event Action<string> OnLog;
        public event Action<HLTInspectionResult, HLTInspectionResult> OnInspectionComplete;

        #endregion

        #region 속성

        public InspectionStep Step { get { return _step; } }
        public ViewState CurrentView { get { return _currentView; } }
        public HLTInspectionResult ResultHigh { get { return _resultHigh; } }
        public HLTInspectionResult ResultLow { get { return _resultLow; } }
        public SidePriority SidePriority { get { return _sidePriority; } set { _sidePriority = value; BuildSequence(); } }
        public BeamPriority BeamPriority { get { return _beamPriority; } set { _beamPriority = value; BuildSequence(); } }

        /// <summary>
        /// 현재 단계의 빔 타입
        /// </summary>
        public BeamType CurrentBeamType
        {
            get
            {
                int idx = StepToIndex(_step);
                if (idx < 0 || idx >= 4) return BeamType.HighBeam;
                return _sequence[idx].Beam;
            }
        }

        /// <summary>
        /// 현재 단계에서 측정 중인 측 (0=좌, 1=우)
        /// </summary>
        public int CurrentSide
        {
            get
            {
                int idx = StepToIndex(_step);
                if (idx < 0 || idx >= 4) return 0;
                return _sequence[idx].Side;
            }
        }

        /// <summary>
        /// 현재 측 이름 (표시용)
        /// </summary>
        public string CurrentSideName
        {
            get { return CurrentSide == 0 ? "좌측" : "우측"; }
        }

        /// <summary>
        /// 현재 항목 이름 (표시용: "상향좌", "하향우" 등)
        /// </summary>
        public string CurrentItemName
        {
            get
            {
                int idx = StepToIndex(_step);
                if (idx < 0 || idx >= 4) return "";
                return _sequence[idx].DisplayName;
            }
        }

        #endregion

        #region 초기화

        public HLTInspectionManager(HLTDatabase database, HLTDataClient dataClient)
        {
            _database = database;
            _dataClient = dataClient;
            BuildSequence();
        }

        /// <summary>
        /// SidePriority + BeamPriority에 따라 4항목 시퀀스 빌드
        /// </summary>
        private void BuildSequence()
        {
            // 좌→우, 상향→하향 (기본)
            // N01: 상향좌, N02: 하향좌, N03: 상향우, N04: 하향우
            if (_sidePriority == SidePriority.LeftFirst && _beamPriority == BeamPriority.HighFirst)
            {
                _sequence[0] = new InspectionItem(BeamType.HighBeam, 0, "상향좌");
                _sequence[1] = new InspectionItem(BeamType.LowBeam, 0, "하향좌");
                _sequence[2] = new InspectionItem(BeamType.HighBeam, 1, "상향우");
                _sequence[3] = new InspectionItem(BeamType.LowBeam, 1, "하향우");
            }
            // 좌→우, 하향→상향
            else if (_sidePriority == SidePriority.LeftFirst && _beamPriority == BeamPriority.LowFirst)
            {
                _sequence[0] = new InspectionItem(BeamType.LowBeam, 0, "하향좌");
                _sequence[1] = new InspectionItem(BeamType.HighBeam, 0, "상향좌");
                _sequence[2] = new InspectionItem(BeamType.LowBeam, 1, "하향우");
                _sequence[3] = new InspectionItem(BeamType.HighBeam, 1, "상향우");
            }
            // 우→좌, 상향→하향
            else if (_sidePriority == SidePriority.RightFirst && _beamPriority == BeamPriority.HighFirst)
            {
                _sequence[0] = new InspectionItem(BeamType.HighBeam, 1, "상향우");
                _sequence[1] = new InspectionItem(BeamType.LowBeam, 1, "하향우");
                _sequence[2] = new InspectionItem(BeamType.HighBeam, 0, "상향좌");
                _sequence[3] = new InspectionItem(BeamType.LowBeam, 0, "하향좌");
            }
            // 우→좌, 하향→상향
            else
            {
                _sequence[0] = new InspectionItem(BeamType.LowBeam, 1, "하향우");
                _sequence[1] = new InspectionItem(BeamType.HighBeam, 1, "상향우");
                _sequence[2] = new InspectionItem(BeamType.LowBeam, 0, "하향좌");
                _sequence[3] = new InspectionItem(BeamType.HighBeam, 0, "상향좌");
            }
        }

        /// <summary>
        /// 검사 시작 — Main 화면에서 호출
        /// </summary>
        public void StartInspection(string jsno, string cno, string kind, string type)
        {
            _jsno = jsno;
            _cno = cno;
            _kind = kind;
            _type = type;

            _step = InspectionStep.N01;

            // DB에서 기존 결과 조회 (재측정 시 이전 데이터 복원)
            _resultHigh = RestoreOrCreate(jsno, cno, kind, type, 0);
            _resultLow = RestoreOrCreate(jsno, cno, kind, type, 1);

            Log("검사 시작: {0}, {1}, 시퀀스=[{2}→{3}→{4}→{5}]",
                jsno, cno,
                _sequence[0].DisplayName, _sequence[1].DisplayName,
                _sequence[2].DisplayName, _sequence[3].DisplayName);

            ChangeView(ViewState.Align);
        }

        /// <summary>
        /// 기존 StartInspection 호환 (BeamType 파라미터 무시)
        /// </summary>
        public void StartInspection(BeamType beamType, string jsno, string cno, string kind, string type)
        {
            StartInspection(jsno, cno, kind, type);
        }

        private HLTInspectionResult RestoreOrCreate(string jsno, string cno, string kind, string type, int nHorL)
        {
            HLTInspectionResult result = null;

            if (_database != null)
            {
                try { result = _database.FindResultByJSNO(jsno, nHorL); }
                catch { result = null; }
            }

            if (result == null || string.IsNullOrEmpty(result.JSNO))
            {
                result = new HLTInspectionResult();
            }

            result.JSNO = jsno;
            result.C_NO = cno;
            result.KIND = kind;
            result.TYPE = type;
            result.SEND = "N";

            return result;
        }

        #endregion

        #region 판정 기준 설정

        /// <summary>
        /// 현재 측에 맞는 판정 기준값 설정
        /// </summary>
        public void SetStandards(int stdCD, int stdUp, int stdDn, int stdLe, int stdRi, int angleRefX, int angleRefY)
        {
            _stdCD = stdCD;
            _stdUp = stdUp;
            _stdDn = stdDn;
            _stdLe = stdLe;
            _stdRi = stdRi;
            _angleRefX = angleRefX;
            _angleRefY = angleRefY;
        }

        #endregion

        #region 높이 설정

        /// <summary>
        /// 정대 화면에서 작업자가 입력한 높이값 저장
        /// </summary>
        public void SetHeight(string height)
        {
            var result = GetCurrentResult();
            if (CurrentSide == 0)
                result.HEIGHT_L = height;
            else
                result.HEIGHT_R = height;
        }

        #endregion

        #region 측정값 업데이트

        /// <summary>
        /// 측정 카메라에서 분석된 값 업데이트
        /// </summary>
        public void UpdateMeasurement(int cd, double angleX, double angleY,
            string signX, string signY, Point hotPoint)
        {
            _currentCD = cd;
            _currentAngleX = angleX;
            _currentAngleY = angleY;
            _signX = signX;
            _signY = signY;
            _hotPoint = hotPoint;
        }

        #endregion

        #region NEXT 버튼 처리

        /// <summary>
        /// 정대 화면에서 NEXT 클릭 → 측정 화면으로
        /// </summary>
        public void AlignNext()
        {
            if (_step == InspectionStep.N00) return;

            Log("정대 완료 ({0}, {1})", _step, CurrentItemName);
            ChangeView(ViewState.Measure);
        }

        /// <summary>
        /// 측정 화면에서 NEXT 클릭 → 결과 저장 + 다음 단계
        /// N01→N02→N03→N04→완료
        /// </summary>
        public void MeasureNext()
        {
            if (_step == InspectionStep.N00) return;

            var result = GetCurrentResult();
            int side = CurrentSide;

            // 측정 데이터 → 결과 구조체
            MakeResultData(result, side);

            Log("{0} 측정 완료 ({1}, {2}={3})",
                CurrentItemName, CurrentBeamType, side == 0 ? "좌" : "우", _step);

            if (_step == InspectionStep.N01)
            {
                _step = InspectionStep.N02;
                Log("→ 2번째 항목 ({0}) 정대로", _sequence[1].DisplayName);
                ChangeView(ViewState.Align);
            }
            else if (_step == InspectionStep.N02)
            {
                _step = InspectionStep.N03;
                Log("→ 3번째 항목 ({0}) 정대로", _sequence[2].DisplayName);
                ChangeView(ViewState.Align);
            }
            else if (_step == InspectionStep.N03)
            {
                _step = InspectionStep.N04;
                Log("→ 4번째 항목 ({0}) 정대로", _sequence[3].DisplayName);
                ChangeView(ViewState.Align);
            }
            else if (_step == InspectionStep.N04)
            {
                // 4번째 항목 완료 → 종합판정 → DB저장 → 서버전송 → 결과화면
                _step = InspectionStep.N00;

                // HIGH/LOW 모두 종합판정
                _resultHigh.CalcTotalPan();
                _resultLow.CalcTotalPan();

                string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                _resultHigh.TEST_DATE = now;
                _resultLow.TEST_DATE = now;

                Log("4항목 완료 → HIGH 판정: {0}, LOW 판정: {1}",
                    _resultHigh.TOTALPAN, _resultLow.TOTALPAN);

                // DB 저장 (HIGH + LOW 모두)
                SaveResult(_resultHigh, BeamType.HighBeam);
                SaveResult(_resultLow, BeamType.LowBeam);

                // 서버 전송 (HIGH + LOW 모두)
                SendResult(_resultHigh, BeamType.HighBeam);
                SendResult(_resultLow, BeamType.LowBeam);

                // 완료 이벤트
                OnInspectionComplete?.Invoke(_resultHigh, _resultLow);

                // 결과 화면으로
                ChangeView(ViewState.Result);
            }
        }

        #endregion

        #region MakeResultData

        /// <summary>
        /// 측정값으로 결과 데이터 생성 + 개별 항목 판정
        /// </summary>
        private void MakeResultData(HLTInspectionResult data, int nLorR)
        {
            if (nLorR == 0) // 좌측
            {
                data.L_CD = _currentCD.ToString();
                data.L_LR = string.Format("{0}{1:F1}", _signX, _currentAngleX);
                data.L_UD = string.Format("{0}{1:F1}", _signY, _currentAngleY);

                // CD 판정
                data.L_CD_PAN = (_stdCD < _currentCD) ? "OK" : "NG";

                // LR 판정
                if (_hotPoint.X <= _angleRefX)
                    data.L_LR_PAN = (_stdLe > _currentAngleX) ? "OK" : "NG";
                else
                    data.L_LR_PAN = (_stdRi > _currentAngleX) ? "OK" : "NG";

                // UD 판정
                if (_hotPoint.Y <= _angleRefY)
                    data.L_UD_PAN = (_stdUp > _currentAngleY) ? "OK" : "NG";
                else
                    data.L_UD_PAN = (_stdDn > _currentAngleY) ? "OK" : "NG";
            }
            else // 우측
            {
                data.R_CD = _currentCD.ToString();
                data.R_LR = string.Format("{0}{1:F1}", _signX, _currentAngleX);
                data.R_UD = string.Format("{0}{1:F1}", _signY, _currentAngleY);

                // CD 판정
                data.R_CD_PAN = (_stdCD < _currentCD) ? "OK" : "NG";

                // LR 판정
                if (_hotPoint.X <= _angleRefX)
                    data.R_LR_PAN = (_stdLe > _currentAngleX) ? "OK" : "NG";
                else
                    data.R_LR_PAN = (_stdRi > _currentAngleX) ? "OK" : "NG";

                // UD 판정
                if (_hotPoint.Y <= _angleRefY)
                    data.R_UD_PAN = (_stdUp > _currentAngleY) ? "OK" : "NG";
                else
                    data.R_UD_PAN = (_stdDn > _currentAngleY) ? "OK" : "NG";
            }
        }

        #endregion

        #region DB 저장

        private void SaveResult(HLTInspectionResult result, BeamType beamType)
        {
            try
            {
                if (_database == null) return;

                int tableType = (beamType == BeamType.HighBeam) ? 0 : 1;
                _database.InsertResult(result, tableType);
                Log("DB 저장 완료: {0}", beamType);
            }
            catch (Exception ex)
            {
                Log("DB 저장 실패: {0}", ex.Message);
            }
        }

        #endregion

        #region 서버 전송

        private void SendResult(HLTInspectionResult result, BeamType beamType)
        {
            try
            {
                if (_dataClient == null || !_dataClient.IsConnected) return;

                var data = new HLTResultData
                {
                    TestNo = result.JSNO,
                    VIN = result.C_NO,
                    Kind = result.KIND,
                    Type = result.TYPE,
                    LeftCdVal = result.L_CD,
                    LeftCdResult = result.L_CD_PAN,
                    LeftUdVal = result.L_UD,
                    LeftUdResult = result.L_UD_PAN,
                    LeftLrVal = result.L_LR,
                    LeftLrResult = result.L_LR_PAN,
                    RightCdVal = result.R_CD,
                    RightCdResult = result.R_CD_PAN,
                    RightUdVal = result.R_UD,
                    RightUdResult = result.R_UD_PAN,
                    RightLrVal = result.R_LR,
                    RightLrResult = result.R_LR_PAN,
                    LeftResult = result.L_CD_PAN == "OK" && result.L_UD_PAN == "OK" && result.L_LR_PAN == "OK" ? "OK" : "NG",
                    RightResult = result.R_CD_PAN == "OK" && result.R_UD_PAN == "OK" && result.R_LR_PAN == "OK" ? "OK" : "NG",
                    TotalResult = result.TOTALPAN,
                    LeftHeight = result.HEIGHT_L,
                    RightHeight = result.HEIGHT_R,
                    TestDate = result.TEST_DATE
                };

                SendResult sendResult;
                if (beamType == BeamType.LowBeam)
                    sendResult = _dataClient.SendLowResult(data);
                else
                    sendResult = _dataClient.SendHighResult(data);

                if (sendResult.Success)
                {
                    result.SEND = "Y";
                    Log("서버 전송 성공: {0}", beamType);
                }
                else
                {
                    Log("서버 전송 실패: {0}", sendResult.Message);
                }
            }
            catch (Exception ex)
            {
                Log("서버 전송 오류: {0}", ex.Message);
            }
        }

        #endregion

        #region 메인으로 돌아가기

        public void BackToMain()
        {
            _step = InspectionStep.N00;
            ChangeView(ViewState.Main);
        }

        #endregion

        #region 내부 유틸

        /// <summary>
        /// 현재 단계의 빔 타입에 따라 HIGH 또는 LOW 결과 반환
        /// </summary>
        private HLTInspectionResult GetCurrentResult()
        {
            return CurrentBeamType == BeamType.HighBeam ? _resultHigh : _resultLow;
        }

        /// <summary>
        /// InspectionStep → 시퀀스 배열 인덱스 (0-based)
        /// </summary>
        private int StepToIndex(InspectionStep step)
        {
            switch (step)
            {
                case InspectionStep.N01: return 0;
                case InspectionStep.N02: return 1;
                case InspectionStep.N03: return 2;
                case InspectionStep.N04: return 3;
                default: return -1;
            }
        }

        private void ChangeView(ViewState view)
        {
            _currentView = view;
            OnViewChanged?.Invoke(view);
        }

        private void Log(string format, params object[] args)
        {
            string msg = string.Format(format, args);
            System.Diagnostics.Debug.WriteLine("[InspectionMgr] " + msg);
            OnLog?.Invoke(msg);
        }

        #endregion
    }
}
