using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;
using KI_HLADAS.Models;
using KI_HLADAS.Repositories;
using KI_HLADAS.Services;

namespace KI_HLADAS.HLT
{
    public class HLTController : IDisposable
    {
        public  IDSCamera _alignmentCamera;
        public  IDSCamera _measurementCamera;
        private HeadlampAnalyzer _analyzer;
        public HeadlampAnalyzer Analyzer => _analyzer;
        private HeadlampAligner _aligner;
        private readonly FileLog _log;

        private CalibrationData _calibration;
        private CalibrationRepository _calibrationRepo;
        public ModelService ModelService { get; private set; }
        private string _dataPath;
        private ModelData _currentModel;

        /// <summary>카메라 뷰어 창 열림 상태 (폼 간 공유)</summary>
        public bool ViewerActive { get; set; }

        public event Action<byte[], int, int, bool> AlignCameraFrameReceived;
        public event Action<byte[], int, int, bool> MeasureCameraFrameReceived;
        public event Action AlignCameraStopped;
        public event Action<AnalysisResult> MeasureAnalysisCompleted;
        public event Action<AlignmentResult> AlignAnalysisCompleted;
        public event Action<AlignmentResult> AlignAnalysisCompletedEx;

        public event Action<InspectionState> InspectionStateChanged;
        public event Action<string> ErrorOccurred;
        public event Action CameraConnectionChanged;
        public event Action<double> ExposureChanged;

        private volatile bool _alignmentRunning;
        private volatile bool _measurementRunning;
        private volatile bool _isAnalyzing;
        private bool _disposed;

        // HotPoint 최소 밝기 기준 (이 이하면 노이즈로 판단, 프레임 무시)
        // FindHotPointCpp는 BoxFilter 7×7 합산값(0~12495)을 반환
        private const int HOTPOINT_MIN_BRIGHTNESS = 80;

        // ── Auto Exposure (Ratio → Binary Search) ──
        public bool UseAutoExposure { get; set; } = false;
        private const double AE_EXPOSURE_MIN = 0.1;    // 최소 노출 (ms)
        private const double AE_EXPOSURE_MAX = 100;     // 최대 노출 (ms)
        private const int AE_SKIP_FRAMES = 4;           // 노출 변경 후 무시할 프레임 수 (파이프라인 ~3프레임)
        private const int AE_DEAD_LOW = 30;             // dead band 하한 (maxPixel)
        private const int AE_DEAD_HIGH = 240;           // dead band 상한 (maxPixel)
        private const int AE_PIXEL_TARGET = 140;        // 목표 maxPixel
        private int _aeSkipCount = 0;
        private const int EXPOSURE_SETTLE_FRAMES = 4;     // 노출 변경 후 카메라 안정화 대기 프레임
        private volatile int _exposureSkipCount = 0;
        private double _aeBrightExp = -1;               // 너무 밝았던 노출값
        private double _aeDarkExp = -1;                 // 너무 어두웠던 노출값

        private InspectionState _currentState;

        public bool IsAlignmentRunning { get { return _alignmentRunning; } }

        public bool IsMeasurementRunning { get { return _measurementRunning; } }

        public InspectionState CurrentState
        {
            get { return _currentState; }
            private set
            {
                if (_currentState != value)
                {
                    _currentState = value;
                    RaiseStateChanged(value);
                }
            }
        }

        private BeamType _currentBeamType;
        public BeamType CurrentBeamType
        {
            get { return _currentBeamType; }
            set
            {
                _currentBeamType = value;
                _analyzer?.ApplyBeamLockParams(value == BeamType.HighBeam);
            }
        }

        public LampSide CurrentLampSide { get; set; }

        public LampSide CurrentSide { get; set; }

        public CutoffAlgorithm CurrentAlgorithm { get; set; }

        /// <summary>
        /// 검사 스텝에 따라 BeamType/LampSide 설정 + 서보 목표 좌표 반환
        /// </summary>
        public (short x, short y, short z) GetTestPosition(HLTTestStep step, int hltCenter, int hltStdHeight)
        {
            bool isHigh = (step == HLTTestStep.HighLeft || step == HLTTestStep.HighRight);
            bool isLeft = (step == HLTTestStep.HighLeft || step == HLTTestStep.LowLeft);

            CurrentBeamType = isHigh ? BeamType.HighBeam : BeamType.LowBeam;
            CurrentLampSide = isLeft ? LampSide.Left : LampSide.Right;
            CurrentSide = CurrentLampSide;

            var srv = _currentModel.Servo;
            int horDist = isHigh ? srv.HighHorDist : srv.LowHorDist;
            int verDist = isHigh ? srv.HighVerDist : srv.LowVerDist;
            int depDist = isHigh ? srv.HighDepDist : srv.LowDepDist;

            short x = (short)(isLeft
                ? hltCenter - (horDist / 2)
                : hltCenter + (horDist / 2));
            short z = (short)(verDist - hltStdHeight);
            short y = (short)depDist;

            return (x, y, z);
        }

        /// <summary>측정 모드 진입 시 빔 종류에 맞는 노출값 적용</summary>
        public bool SetMeasurementExposureForStep(bool isHigh)
        {
            var alg = _currentModel.Algorithm;
            double exp = isHigh
                ? (alg.HighExposure > 0 ? alg.HighExposure : 3.8)
                : (alg.Exposure > 0 ? alg.Exposure : 17.0);
            return SetMeasurementExposure(exp);
        }

        /// <summary>정대 모드 진입 시 빔 종류에 맞는 노출값 적용</summary>
        public void SetAlignmentExposureForStep(bool isHigh)
        {
            var alg = _currentModel.Algorithm;
            double exp = isHigh ? alg.AlignExposureHigh : alg.AlignExposureLow;
            if (exp > 0) SetAlignmentExposure(exp);
        }

        /// <summary>ADAS 서보 목표 위치 계산</summary>
        public (short x, short y, short z) GetADASTestPosition(int adasStdHeight)
        {
            var srv = _currentModel.Servo;
            short x = (short)srv.AebsHorDist;
            short z = (short)(srv.AebsVerDist - adasStdHeight);
            short y = (short)srv.AebsNearDist;
            return (x, y, z);
        }

        public CalibrationData Calibration
        {
            get { return _calibration; }
        }

        /// <summary>
        /// 캘리브레이션 데이터 객체 교체 (CalibrationHLT와 동일 객체 공유)
        /// </summary>
        public void SetCalibration(CalibrationData cal)
        {
            _calibration = cal;
        }

        public ModelData CurrentModel
        {
            get { return _currentModel; }
        }

        public HLTController(FileLog log)
        {
            _log = log;
            _analyzer = new HeadlampAnalyzer(log);
            _aligner = new HeadlampAligner();
            _calibration = CalibrationData.CreateDefault();
            _currentModel = new ModelData();
            CurrentBeamType = BeamType.LowBeam;
            CurrentLampSide = LampSide.Left;
            CurrentSide = LampSide.Left;
            CurrentAlgorithm = CutoffAlgorithm.None;
            _currentState = InspectionState.Idle;
        }

        public void Initialize(string dataPath = null)
        {
            try
            {
                _dataPath = dataPath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                if (!Directory.Exists(_dataPath))
                    Directory.CreateDirectory(_dataPath);

                string mdbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "KI-HLT_ADAS.mdb");
                _calibrationRepo = new CalibrationRepository(mdbPath);
                ModelService = new ModelService(new CarModelRepository(mdbPath));
                LoadCalibrationFromDb();

                _currentModel = new ModelData();
                _analyzer.ApplyModelParameter(_currentModel);
            }
            catch (Exception ex)
            {
                RaiseError("데이터 초기화 실패: " + ex.Message);
            }
        }

        private void LoadCalibrationFromDb()
        {
            try
            {
                var model = _calibrationRepo.Load();
                _calibration = CalibrationData.FromModel(model);
            }
            catch (Exception)
            {
                _calibration = CalibrationData.CreateDefault();
            }
        }

        public void LoadModel(string modelName)
        {
            _currentModel = ModelService.Load(modelName);
            _analyzer.ApplyModelParameter(_currentModel);
            ApplyModelExposure();
        }

        private void ApplyModelExposure()
        {
            bool isHigh = CurrentBeamType == BeamType.HighBeam;
            var alg = _currentModel.Algorithm;
            double measureExp = isHigh ? alg.HighExposure : alg.Exposure;
            if (measureExp > 0) SetMeasurementExposure(measureExp);
            double alignExp = isHigh ? alg.AlignExposureHigh : alg.AlignExposureLow;
            if (alignExp > 0) SetAlignmentExposure(alignExp);
        }

        /// <summary>
        /// 런타겟 기준값을 DB에 저장하고 현재 모델을 갱신한다.
        /// </summary>
        /// <returns>성공 true, 모델 없음/DB 오류 false</returns>
        public bool SetRunTarget(string modelName, bool isLeft, int u, int d, int l, int r)
        {
            try
            {
                var spec = _currentModel.GetJudgment(false, isLeft);
                spec.HighLimit = u;
                spec.LowLimit = d;
                spec.LeftLimit = l;
                spec.RightLimit = r;
                ModelService.SaveJudgment(spec);

                LoadModel(modelName);
                GWA.STM("런타겟 적용 완료: " + modelName);
                return true;
            }
            catch
            {
                return false;
            }
        }

        #region 모델 데이터 접근 API

        public bool HasModel => _currentModel.HasModel;
        public string ModelName => _currentModel.Meta.ModelName;

        public (int x, int y) GetOffset(bool isHigh, bool isLeft)
        {
            var a = _currentModel.Algorithm;
            if (isHigh)
                return isLeft ? (a.OffsetHighLX, a.OffsetHighLY) : (a.OffsetHighRX, a.OffsetHighRY);
            return isLeft ? (a.OffsetLowLX, a.OffsetLowLY) : (a.OffsetLowRX, a.OffsetLowRY);
        }

        public void SetOffset(bool isHigh, int x, int y)
        {
            var a = _currentModel.Algorithm;
            if (isHigh) { a.OffsetHighLX = x; a.OffsetHighLY = y; a.OffsetHighRX = x; a.OffsetHighRY = y; }
            else        { a.OffsetLowLX  = x; a.OffsetLowLY  = y; a.OffsetLowRX  = x; a.OffsetLowRY  = y; }
        }

        public void AdjustOffset(bool isHigh, int dx, int dy)
        {
            var a = _currentModel.Algorithm;
            if (isHigh) { a.OffsetHighLX += dx; a.OffsetHighLY += dy; a.OffsetHighRX += dx; a.OffsetHighRY += dy; }
            else        { a.OffsetLowLX  += dx; a.OffsetLowLY  += dy; a.OffsetLowRX  += dx; a.OffsetLowRY  += dy; }
        }

        public void SaveOffset()
        {
            ModelService.SaveAlgorithm(_currentModel.Algorithm);
        }

        public JudgmentSpec GetJudgment(bool isHigh, bool isLeft)
        {
            return _currentModel.GetJudgment(isHigh, isLeft);
        }

        #endregion

        /// <summary>
        /// DB에서 캘리브레이션 재로드. 기존 객체 참조를 유지하면서 값만 갱신.
        /// </summary>
        public void ReloadCalibration()
        {
            if (_calibrationRepo == null) return;

            try
            {
                var model = _calibrationRepo.Load();
                var loaded = CalibrationData.FromModel(model);
                loaded.CopyTo(_calibration);
            }
            catch (Exception)
            {
                // 로드 실패 시 기존 데이터 유지
            }
        }

        #region 카메라 연결/해제 공통 헬퍼

        private bool ConnectCamera(ref IDSCamera camera, int cameraIndex,
            Action<byte[], int, int, bool> frameHandler,
            EventHandler<string> errorHandler, string cameraName)
        {
            try
            {
                camera = new IDSCamera();
                camera.RawFrameReceived += frameHandler;
                camera.ErrorOccurred += errorHandler;

                if (!camera.Open(cameraIndex))
                {
                    RaiseError(cameraName + " 카메라 Open 실패");
                    camera.Dispose();
                    camera = null;
                    return false;
                }

                CameraConnectionChanged?.Invoke();
                return true;
            }
            catch (Exception ex)
            {
                RaiseError(cameraName + " 카메라 연결 실패: " + ex.Message);
                return false;
            }
        }

        private void DisconnectCamera(ref IDSCamera camera,
            Action<byte[], int, int, bool> frameHandler,
            EventHandler<string> errorHandler)
        {
            if (camera != null)
            {
                camera.RawFrameReceived -= frameHandler;
                camera.ErrorOccurred -= errorHandler;
                camera.Close();
                camera.Dispose();
                camera = null;
                CameraConnectionChanged?.Invoke();
            }
        }

        #endregion

        public bool ConnectAlignmentCamera(int cameraIndex)
        {
            if (_alignmentCamera != null && _alignmentCamera.IsConnected) return true;

            return ConnectCamera(ref _alignmentCamera, cameraIndex,
                AlignmentCamera_RawFrameReceived, AlignmentCamera_ErrorOccurred, "정대");
        }

        public void DisconnectAlignmentCamera()
        {
            StopAlignment();
            DisconnectCamera(ref _alignmentCamera,
                AlignmentCamera_RawFrameReceived, AlignmentCamera_ErrorOccurred);
        }

        public bool IsAlignmentCameraConnected
        {
            get { return _alignmentCamera != null && _alignmentCamera.IsConnected; }
        }

        public bool IsSdkRendering
        {
            get
            {
                if (_alignmentRunning && _alignmentCamera != null) return _alignmentCamera.IsSdkRendering;
                if (_measurementRunning && _measurementCamera != null) return _measurementCamera.IsSdkRendering;
                return false;
            }
        }

        public void StartAlignment()
        {
            if (_alignmentRunning)
                StopAlignment();

            if (_alignmentCamera == null || !_alignmentCamera.IsConnected)
                return;

            try
            {
                _alignmentCamera.SetDarkMode();

                if (!_alignmentCamera.StartAcquisition())
                    RaiseError("정대 카메라 Acquisition 시작 실패");

                _alignmentRunning = true;
                CurrentState = InspectionState.Aligning;
            }
            catch (Exception ex)
            {
                RaiseError("정대 카메라 시작 실패: " + ex.Message);
            }
        }

        public void StopAlignment()
        {
            _alignmentRunning = false;

            if (_alignmentCamera != null && _alignmentCamera.IsAcquiring)
            {
                _alignmentCamera.StopAcquisition();
            }

            if (_currentState == InspectionState.Aligning)
            {
                CurrentState = InspectionState.Idle;
            }

            if (AlignCameraStopped != null)
                AlignCameraStopped();
        }

        public bool ConnectMeasurementCamera(int cameraIndex)
        {
            if (_measurementCamera != null && _measurementCamera.IsConnected) return true;

            return ConnectCamera(ref _measurementCamera, cameraIndex,
                MeasurementCamera_RawFrameReceived, MeasurementCamera_ErrorOccurred, "측정");
        }

        public void DisconnectMeasurementCamera()
        {
            StopMeasurement();
            DisconnectCamera(ref _measurementCamera,
                MeasurementCamera_RawFrameReceived, MeasurementCamera_ErrorOccurred);
        }

        public bool IsMeasurementCameraConnected
        {
            get { return _measurementCamera != null && _measurementCamera.IsConnected; }
        }

        #region 카메라 파라미터 헬퍼

        /// <summary>카메라 파라미터 읽기 (null/미연결 시 기본값 반환)</summary>
        private T GetCameraParam<T>(IDSCamera cam, Func<IDSCamera, T> getter, T defaultVal)
        {
            if (cam == null || !cam.IsConnected) return defaultVal;
            return getter(cam);
        }

        /// <summary>카메라 파라미터 쓰기 (null/미연결 시 false 반환)</summary>
        private bool SetCameraParam(IDSCamera cam, Func<IDSCamera, bool> setter)
        {
            if (cam == null || !cam.IsConnected) return false;
            return setter(cam);
        }

        #endregion

        #region 측정 카메라 파라미터

        public bool SetMeasurementGain(int gain) => SetCameraParam(_measurementCamera, c => c.SetGain(gain));
        public int GetMeasurementGain() => GetCameraParam(_measurementCamera, c => c.GetGain(), 0);
        public bool SetMeasurementBlackLevel(int offset) => SetCameraParam(_measurementCamera, c => c.SetBlacklevelOffset(offset));
        public int GetMeasurementBlackLevel() => GetCameraParam(_measurementCamera, c => c.GetBlacklevelOffset(), 0);
        private double _lastMeasureExposure;
        public double LastMeasureExposure { get { return _lastMeasureExposure; } }

        public bool SetMeasurementExposure(double exposureMs)
        {
            bool ok = SetCameraParam(_measurementCamera, c => c.SetExposureTime(exposureMs));
            if (ok)
            {
                _lastMeasureExposure = exposureMs;
                _exposureSkipCount = EXPOSURE_SETTLE_FRAMES;
                if (ExposureChanged != null) ExposureChanged(exposureMs);
            }
            return ok;
        }
        public double GetMeasurementExposure() => GetCameraParam(_measurementCamera, c => c.GetExposureTime(), 0);
        public bool SetMeasurementGamma(int gamma) => SetCameraParam(_measurementCamera, c => c.SetGamma(gamma));

        #endregion

        #region 정대 카메라 파라미터

        public bool SetAlignmentGain(int gain) => SetCameraParam(_alignmentCamera, c => c.SetGain(gain));
        public int GetAlignmentGain() => GetCameraParam(_alignmentCamera, c => c.GetGain(), 0);
        public bool SetAlignmentBlackLevel(int offset) => SetCameraParam(_alignmentCamera, c => c.SetBlacklevelOffset(offset));
        public int GetAlignmentBlackLevel() => GetCameraParam(_alignmentCamera, c => c.GetBlacklevelOffset(), 0);
        public bool SetAlignmentExposure(double exposureMs) => SetCameraParam(_alignmentCamera, c => c.SetExposureTime(exposureMs));
        public double GetAlignmentExposure() => GetCameraParam(_alignmentCamera, c => c.GetExposureTime(), 0);
        public bool SetAlignmentGamma(int gamma) => SetCameraParam(_alignmentCamera, c => c.SetGamma(gamma));

        public void ApplyDevConfig(Config.DevConfig config)
        {
            // 초기 연결 시 하향등 설정 적용 (기본 beam type = Low)
            SetMeasurementGain(config.DevMeasureLowGain);
            SetMeasurementBlackLevel(config.DevMeasureLowBlackLevel);
            if (config.DevMeasureLowExposure > 0) SetMeasurementExposure(config.DevMeasureLowExposure);
            SetMeasurementGamma(100);
            // 초기 연결 시 하향등 설정 적용 (기본 beam type = Low)
            SetAlignmentGain(config.DevAlignLowGain);
            SetAlignmentBlackLevel(config.DevAlignLowBlackLevel);
            if (config.DevAlignLowExposure > 0) SetAlignmentExposure(config.DevAlignLowExposure);
            SetAlignmentGamma(config.DevAlignLowGamma);
            if (_analyzer != null)
            {
                // 초기 연결 시 하향등 설정 적용 (기본 beam type = Low)
                _analyzer.LockThreshold = config.DevLockLowThreshold;
                _analyzer.LockConfirmFrames = config.DevLockLowConfirmFrames;
            }
        }

        #endregion

        public void StartMeasurement()
        {
            if (_measurementRunning)
                StopMeasurement();

            if (_measurementCamera == null || !_measurementCamera.IsConnected)
                return;

            try
            {
                _measurementCamera.SetDarkMode();

                if (!_measurementCamera.StartAcquisition())
                    RaiseError("측정 카메라 Acquisition 시작 실패");

                _measurementRunning = true;
                _lastMeasureExposure = GetMeasurementExposure();
                CurrentState = InspectionState.Measuring;
            }
            catch (Exception ex)
            {
                RaiseError("측정 카메라 시작 실패: " + ex.Message);
            }
        }

        public void StopMeasurement()
        {
            _measurementRunning = false;

            if (_measurementCamera != null && _measurementCamera.IsAcquiring)
            {
                _measurementCamera.StopAcquisition();
            }

            if (_currentState == InspectionState.Measuring)
            {
                CurrentState = InspectionState.Idle;
            }
        }

        public void Stop()
        {
            DisconnectAlignmentCamera();
            DisconnectMeasurementCamera();
        }

        private int _alignAnalyzing;
        private readonly object _alignerLock = new object();

        // 정대 카메라 프레임
        private void AlignmentCamera_RawFrameReceived(byte[] data, int w, int h, bool isMono)
        {
            AlignCameraFrameReceived?.Invoke(data, w, h, isMono);

            if (Interlocked.CompareExchange(ref _alignAnalyzing, 1, 0) != 0) return;

            Bitmap analysisImage = IDSCamera.CreateBitmapFromRaw(data, w, h, isMono);
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    lock (_alignerLock)
                    {
                        PerformAlignmentAnalysis(analysisImage);
                    }
                }
                finally
                {
                    analysisImage.Dispose();
                    Interlocked.Exchange(ref _alignAnalyzing, 0);
                }
            });
        }

        private void AlignmentCamera_ErrorOccurred(object sender, string errorMessage)
        {
            RaiseError("정대 카메라 에러: " + errorMessage);
        }

        private int _measureAnalyzing;
        private readonly object _analyzerLock = new object();

        // 측정 카메라 프레임
        private void MeasurementCamera_RawFrameReceived(byte[] data, int w, int h, bool isMono)
        {
            MeasureCameraFrameReceived?.Invoke(data, w, h, isMono);

            if (Interlocked.CompareExchange(ref _measureAnalyzing, 1, 0) != 0) return;

            Bitmap analysisImage = IDSCamera.CreateBitmapFromRaw(data, w, h, isMono);
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    lock (_analyzerLock)
                    {
                        PerformMeasurementAnalysis(analysisImage);
                        PerformAlignmentAnalysisEx(analysisImage);
                    }
                }
                finally
                {
                    analysisImage.Dispose();
                    Interlocked.Exchange(ref _measureAnalyzing, 0);
                }
            });
        }

        private void MeasurementCamera_ErrorOccurred(object sender, string errorMessage)
        {
            RaiseError("측정 카메라 에러: " + errorMessage);
        }

        private void PerformAlignmentAnalysisEx(Bitmap image)
        {
            if (_disposed || _aligner == null) return;

            try
            {
                _aligner.SetImage(image);
                bool isHighEx = CurrentBeamType == BeamType.HighBeam;
                var algEx = _currentModel.Algorithm;
                int marginXEx = isHighEx ? algEx.AlignMarginHighX : algEx.AlignMarginLowX;
                int marginYEx = isHighEx ? algEx.AlignMarginHighY : algEx.AlignMarginLowY;
                AlignmentResult alignResult = _aligner.SearchLampCenter(marginXEx, marginYEx);

                if (AlignAnalysisCompletedEx != null)
                {
                    AlignAnalysisCompletedEx(alignResult);
                }

                if (_currentState == InspectionState.Aligning)
                {
                    CurrentState = InspectionState.AlignmentComplete;
                }
            }
            catch (ObjectDisposedException) { }
            catch (NullReferenceException) { }
            catch (Exception ex)
            {
                if (!_disposed)
                    RaiseError("정대 분석 에러: " + ex.Message);
            }
        }

        private void PerformAlignmentAnalysis(Bitmap image)
        {
            if (_disposed || _aligner == null) return;

            try
            {
                _aligner.SetImage(image);
                bool isHigh = CurrentBeamType == BeamType.HighBeam;
                var alg = _currentModel.Algorithm;
                int marginX = isHigh ? alg.AlignMarginHighX : alg.AlignMarginLowX;
                int marginY = isHigh ? alg.AlignMarginHighY : alg.AlignMarginLowY;
                AlignmentResult alignResult = _aligner.SearchLampCenter(marginX, marginY);

                if (AlignAnalysisCompleted != null)
                {
                    AlignAnalysisCompleted(alignResult);
                }

                if (_currentState == InspectionState.Aligning)
                {
                    CurrentState = InspectionState.AlignmentComplete;
                }
            }
            catch (ObjectDisposedException) { }
            catch (NullReferenceException) { }
            catch (Exception ex)
            {
                if (!_disposed)
                    RaiseError("정대 분석 에러: " + ex.Message);
            }
        }

        private void PerformMeasurementAnalysis(Bitmap image)
        {
            if (_isAnalyzing || _disposed || _analyzer == null) return;
            if (_exposureSkipCount > 0) { _exposureSkipCount--; return; }
            _isAnalyzing = true;

            try
            {
                _analyzer.SetImage(image);

                AnalysisResult analysisResult;

                if (CurrentBeamType == BeamType.HighBeam)
                {
                    analysisResult = _analyzer.AnalyzeHighBeam();
                }
                else
                {
                    analysisResult = _analyzer.AnalyzeLowBeam(CurrentLampSide);
                }

                if (UseAutoExposure)
                    AdjustExposure(_analyzer.GetMaxBrightness());

                if (!analysisResult.IsValid || analysisResult.HotPointValue < HOTPOINT_MIN_BRIGHTNESS)
                {
                    if (MeasureAnalysisCompleted != null)
                        MeasureAnalysisCompleted(analysisResult);
                    return;
                }

                if (MeasureAnalysisCompleted != null)
                {
                    MeasureAnalysisCompleted(analysisResult);
                }

                if (_currentState == InspectionState.Measuring)
                {
                    CurrentState = InspectionState.MeasurementComplete;
                }
            }
            catch (ObjectDisposedException) { }
            catch (NullReferenceException) { }
            catch (Exception ex)
            {
                if (!_disposed)
                    RaiseError("측정 분석 에러: " + ex.Message);
            }
            finally
            {
                _isAnalyzing = false;
            }
        }

        /// <summary>
        /// 이미지 max pixel 기반 노출 자동 조절.
        /// Phase 1: 공격적 비율로 빠르게 접근 (포화→×0.15, 어두움→×3)
        /// Phase 2: 밝/어 경계 양쪽 확보 후 이분탐색으로 정밀 수렴
        /// 프레임 스킵으로 카메라 파이프라인 지연 극복.
        /// </summary>
        private void AdjustExposure(int maxPixel)
        {
            if (_aeSkipCount > 0) { _aeSkipCount--; return; }

            double cur = _lastMeasureExposure;
            if (cur <= 0) return;

            if (maxPixel >= AE_DEAD_LOW && maxPixel <= AE_DEAD_HIGH)
            {
                _aeBrightExp = -1;
                _aeDarkExp = -1;
                return;
            }

            bool tooBright = maxPixel > AE_DEAD_HIGH;
            if (tooBright) _aeBrightExp = cur;
            else           _aeDarkExp = cur;

            double newExp;

            if (_aeBrightExp > 0 && _aeDarkExp > 0)
            {
                // 양쪽 경계 확보 → 이분탐색
                newExp = (_aeDarkExp + _aeBrightExp) / 2.0;
                if (Math.Abs(_aeBrightExp - _aeDarkExp) < 0.05)
                {
                    WriteLog(string.Format(
                        "[AE] Converged. exp={0:F3}", newExp));
                    _aeBrightExp = -1;
                    _aeDarkExp = -1;
                    return;
                }
            }
            else if (tooBright)
            {
                // 포화(≥250): 85% 감소 / 약간 밝음: 50% 감소
                newExp = (maxPixel >= 250) ? cur * 0.15 : cur * 0.5;
            }
            else
            {
                // 어두움: 비례 증가 (최대 3배 제한)
                double ratio = Math.Min((double)AE_PIXEL_TARGET / Math.Max(maxPixel, 1), 3.0);
                newExp = cur * ratio;
            }

            newExp = Math.Max(AE_EXPOSURE_MIN, Math.Min(AE_EXPOSURE_MAX, newExp));

            WriteLog(string.Format(
                "[AE] maxPx={0}, cur={1:F3}, new={2:F3}", maxPixel, cur, newExp));

            SetMeasurementExposure(newExp);
            _aeSkipCount = AE_SKIP_FRAMES;
        }

        private void WriteLog(string msg)
        {
            _log.WriteLog(msg);
            GWA.STM(msg);
        }

        private void RaiseError(string message)
        {
            if (ErrorOccurred != null)
            {
                ErrorOccurred(message);
            }
        }

        private void RaiseStateChanged(InspectionState newState)
        {
            if (InspectionStateChanged != null)
            {
                InspectionStateChanged(newState);
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                Stop();

                if (_analyzer != null)
                {
                    _analyzer.Dispose();
                    _analyzer = null;
                }

                if (_aligner != null)
                {
                    _aligner.Dispose();
                    _aligner = null;
                }
            }

            _disposed = true;
        }
    }
}
