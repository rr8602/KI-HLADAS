using System;
using System.Drawing;
using System.Threading;
using HLT.Framework.Core;
using HLT.Framework.Models;
using HLT.Framework.Helpers;
using HLT.Framework.Camera;
using HLT.Framework.ImageProcessing;

namespace HLT.Framework.Controller
{
    /// <summary>듀얼 카메라 + 분석 엔진 통합 컨트롤러</summary>
    public class HLTController : IDisposable
    {
        #region Fields

        private ICamera _alignmentCamera;
        private ICamera _measurementCamera;
        private IAligner _aligner;
        private IAnalyzer _analyzer;
        private IJudgmentEngine _judgmentEngine;
        private IDataStore _dataStore;
        private IResultPublisher _resultPublisher;
        private HLTDataManager _dataManager;

        private volatile bool _alignmentRunning;
        private volatile bool _measurementRunning;
        private volatile bool _isAnalyzing;
        private bool _disposed;
        private InspectionState _currentState;

        private const int HOTPOINT_MIN_BRIGHTNESS = 40;

        private int _alignAnalyzing;
        private int _measureAnalyzing;
        private readonly object _alignerLock = new object();
        private readonly object _analyzerLock = new object();

        private double _lastMeasureExposure;

        #endregion

        #region Events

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

        #endregion

        #region Properties

        public ICamera AlignmentCamera { get { return _alignmentCamera; } }
        public ICamera MeasurementCamera { get { return _measurementCamera; } }
        public IAligner Aligner { get { return _aligner; } }
        public IAnalyzer Analyzer { get { return _analyzer; } }
        public IJudgmentEngine JudgmentEngine { get { return _judgmentEngine; } }
        public IDataStore DataStore { get { return _dataStore; } }
        public IResultPublisher ResultPublisher { get { return _resultPublisher; } }
        public HLTDataManager DataManager { get { return _dataManager; } }

        public ModelParameter CurrentModelParameter { get; private set; }
        public StandardData CurrentStandard { get; private set; }
        public CalibrationData CurrentCalibration { get; private set; }
        public string CurrentModelName { get; private set; }

        public bool IsAlignmentRunning { get { return _alignmentRunning; } }
        public bool IsMeasurementRunning { get { return _measurementRunning; } }
        public bool IsAlignmentCameraConnected { get { return _alignmentCamera != null && _alignmentCamera.IsConnected; } }
        public bool IsMeasurementCameraConnected { get { return _measurementCamera != null && _measurementCamera.IsConnected; } }
        public double LastMeasureExposure { get { return _lastMeasureExposure; } }

        public BeamType CurrentBeamType { get; set; }
        public LampPosition CurrentLampPosition { get; set; }
        public CutoffAlgorithm CurrentAlgorithm { get; set; }

        public InspectionState CurrentState
        {
            get { return _currentState; }
            private set
            {
                if (_currentState != value)
                {
                    _currentState = value;
                    if (InspectionStateChanged != null)
                        InspectionStateChanged(value);
                }
            }
        }

        #endregion

        #region Constructor

        public HLTController(
            IAligner aligner = null,
            IAnalyzer analyzer = null,
            IJudgmentEngine judgmentEngine = null,
            IDataStore dataStore = null,
            IResultPublisher resultPublisher = null,
            HLTDataManager dataManager = null)
        {
            _aligner = aligner ?? new HeadlampAligner();
            _analyzer = analyzer ?? new HeadlampAnalyzer();
            _judgmentEngine = judgmentEngine ?? new JudgmentEngine();
            _dataStore = dataStore;
            _resultPublisher = resultPublisher;
            _dataManager = dataManager;

            CurrentCalibration = CalibrationData.CreateDefault();
            CurrentBeamType = BeamType.LowBeam;
            CurrentLampPosition = LampPosition.Left;
            CurrentAlgorithm = CutoffAlgorithm.None;
            _currentState = InspectionState.Idle;
        }

        #endregion

        #region Initialization

        /// <summary>DataManager 초기화 및 캘리브레이션 로드</summary>
        public void Initialize(string dataPath = null)
        {
            try
            {
                if (_dataManager == null && dataPath != null)
                    _dataManager = new HLTDataManager(dataPath);

                if (_dataManager != null)
                {
                    _dataManager.LoadCalibration();
                    CurrentCalibration = _dataManager.Calibration ?? CalibrationData.CreateDefault();
                }
            }
            catch (Exception ex)
            {
                RaiseError("데이터 초기화 실패: " + ex.Message);
            }
        }

        /// <summary>캘리브레이션 데이터 수동 설정</summary>
        public void SetCalibration(CalibrationData cal)
        {
            CurrentCalibration = cal;
        }

        /// <summary>DataManager에서 캘리브레이션 다시 로드</summary>
        public void ReloadCalibration()
        {
            if (_dataManager == null) return;

            _dataManager.LoadCalibration();
            var loaded = _dataManager.Calibration;
            if (loaded != null && CurrentCalibration != null)
                loaded.CopyTo(CurrentCalibration);
        }

        #endregion

        #region Model Loading

        /// <summary>모델 파라미터 + 기준값 로드 후 분석기·판정엔진에 반영</summary>
        public void LoadModel(string modelName)
        {
            CurrentModelName = modelName;

            if (_dataManager != null)
            {
                CurrentModelParameter = _dataManager.GetModelParameter(modelName);
                CurrentStandard = _dataManager.GetStandardData(modelName);
                if (_dataManager.Calibration != null)
                    CurrentCalibration = _dataManager.Calibration;
            }
            else if (_dataStore != null)
            {
                CurrentModelParameter = _dataStore.LoadModelParameter(modelName);
                CurrentStandard = _dataStore.LoadStandardData(modelName);
            }

            if (CurrentModelParameter == null)
                CurrentModelParameter = ModelParameter.CreateDefault();
            if (CurrentStandard == null)
                CurrentStandard = StandardData.CreateDefault();
            if (CurrentCalibration == null)
                CurrentCalibration = CalibrationData.CreateDefault();

            _analyzer.SetModelParameter(CurrentModelParameter);
            _judgmentEngine.SetCalibration(CurrentCalibration);
            _judgmentEngine.SetStandard(CurrentStandard);

            Log("모델 로드: {0}", modelName);
        }

        #endregion

        #region Camera Connection

        /// <summary>정대 카메라 연결 (IDSCamera 기본 생성)</summary>
        public bool ConnectAlignmentCamera(int cameraIndex)
        {
            if (_alignmentCamera != null && _alignmentCamera.IsConnected)
                return true;

            try
            {
                var camera = new IDSCamera();
                camera.OnFrameReceived += AlignmentCamera_FrameReceived;
                camera.ErrorOccurred += AlignmentCamera_ErrorOccurred;

                if (!camera.Open(cameraIndex))
                {
                    RaiseError("정대 카메라 Open 실패");
                    camera.Dispose();
                    return false;
                }

                _alignmentCamera = camera;
                if (CameraConnectionChanged != null)
                    CameraConnectionChanged();
                return true;
            }
            catch (Exception ex)
            {
                RaiseError("정대 카메라 연결 실패: " + ex.Message);
                return false;
            }
        }

        /// <summary>외부 생성 카메라 인스턴스를 정대 카메라로 설정</summary>
        public void SetAlignmentCamera(ICamera camera)
        {
            if (_alignmentCamera != null)
                DisconnectAlignmentCamera();

            _alignmentCamera = camera;
            _alignmentCamera.OnFrameReceived += AlignmentCamera_FrameReceived;

            if (CameraConnectionChanged != null)
                CameraConnectionChanged();
        }

        /// <summary>정대 카메라 정지 후 연결 해제</summary>
        public void DisconnectAlignmentCamera()
        {
            StopAlignment();

            if (_alignmentCamera != null)
            {
                _alignmentCamera.OnFrameReceived -= AlignmentCamera_FrameReceived;

                var idsCamera = _alignmentCamera as IDSCamera;
                if (idsCamera != null)
                    idsCamera.ErrorOccurred -= AlignmentCamera_ErrorOccurred;

                _alignmentCamera.Close();
                _alignmentCamera.Dispose();
                _alignmentCamera = null;

                if (CameraConnectionChanged != null)
                    CameraConnectionChanged();
            }
        }

        /// <summary>측정 카메라 연결 (IDSCamera 기본 생성)</summary>
        public bool ConnectMeasurementCamera(int cameraIndex)
        {
            if (_measurementCamera != null && _measurementCamera.IsConnected)
                return true;

            try
            {
                var camera = new IDSCamera();
                camera.OnFrameReceived += MeasurementCamera_FrameReceived;
                camera.ErrorOccurred += MeasurementCamera_ErrorOccurred;

                if (!camera.Open(cameraIndex))
                {
                    RaiseError("측정 카메라 Open 실패");
                    camera.Dispose();
                    return false;
                }

                _measurementCamera = camera;
                if (CameraConnectionChanged != null)
                    CameraConnectionChanged();
                return true;
            }
            catch (Exception ex)
            {
                RaiseError("측정 카메라 연결 실패: " + ex.Message);
                return false;
            }
        }

        /// <summary>외부 생성 카메라 인스턴스를 측정 카메라로 설정</summary>
        public void SetMeasurementCamera(ICamera camera)
        {
            if (_measurementCamera != null)
                DisconnectMeasurementCamera();

            _measurementCamera = camera;
            _measurementCamera.OnFrameReceived += MeasurementCamera_FrameReceived;

            if (CameraConnectionChanged != null)
                CameraConnectionChanged();
        }

        /// <summary>측정 카메라 정지 후 연결 해제</summary>
        public void DisconnectMeasurementCamera()
        {
            StopMeasurement();

            if (_measurementCamera != null)
            {
                _measurementCamera.OnFrameReceived -= MeasurementCamera_FrameReceived;

                var idsCamera = _measurementCamera as IDSCamera;
                if (idsCamera != null)
                    idsCamera.ErrorOccurred -= MeasurementCamera_ErrorOccurred;

                _measurementCamera.Close();
                _measurementCamera.Dispose();
                _measurementCamera = null;

                if (CameraConnectionChanged != null)
                    CameraConnectionChanged();
            }
        }

        #endregion

        #region Start/Stop Alignment & Measurement

        /// <summary>정대 카메라 Acquisition 시작 (DarkMode 적용)</summary>
        public void StartAlignment()
        {
            if (_alignmentRunning)
                StopAlignment();

            if (_alignmentCamera == null || !_alignmentCamera.IsConnected)
                return;

            try
            {
                var idsCamera = _alignmentCamera as IDSCamera;
                if (idsCamera != null)
                    idsCamera.SetDarkMode();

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

        /// <summary>정대 카메라 Acquisition 중지</summary>
        public void StopAlignment()
        {
            _alignmentRunning = false;

            if (_alignmentCamera != null && _alignmentCamera.IsAcquiring)
                _alignmentCamera.StopAcquisition();

            if (_currentState == InspectionState.Aligning)
                CurrentState = InspectionState.Idle;

            if (AlignCameraStopped != null)
                AlignCameraStopped();
        }

        /// <summary>측정 카메라 Acquisition 시작 (DarkMode 적용)</summary>
        public void StartMeasurement()
        {
            if (_measurementRunning)
                StopMeasurement();

            if (_measurementCamera == null || !_measurementCamera.IsConnected)
                return;

            try
            {
                var idsCamera = _measurementCamera as IDSCamera;
                if (idsCamera != null)
                    idsCamera.SetDarkMode();

                if (!_measurementCamera.StartAcquisition())
                    RaiseError("측정 카메라 Acquisition 시작 실패");

                _measurementRunning = true;
                CurrentState = InspectionState.Measuring;
            }
            catch (Exception ex)
            {
                RaiseError("측정 카메라 시작 실패: " + ex.Message);
            }
        }

        /// <summary>측정 카메라 Acquisition 중지</summary>
        public void StopMeasurement()
        {
            _measurementRunning = false;

            if (_measurementCamera != null && _measurementCamera.IsAcquiring)
                _measurementCamera.StopAcquisition();

            if (_currentState == InspectionState.Measuring)
                CurrentState = InspectionState.Idle;
        }

        /// <summary>양쪽 카메라 모두 연결 해제</summary>
        public void Stop()
        {
            DisconnectAlignmentCamera();
            DisconnectMeasurementCamera();
        }

        #endregion

        #region Camera Parameter Helpers

        private T GetCameraParam<T>(ICamera cam, Func<ICamera, T> getter, T defaultVal)
        {
            if (cam == null || !cam.IsConnected) return defaultVal;
            return getter(cam);
        }

        private bool SetCameraParam(ICamera cam, Action<ICamera> setter)
        {
            if (cam == null || !cam.IsConnected) return false;
            try { setter(cam); return true; }
            catch { return false; }
        }

        // Measurement camera parameters
        public bool SetMeasurementGain(int gain) { return SetCameraParam(_measurementCamera, c => c.Gain = gain); }
        public int GetMeasurementGain() { return GetCameraParam(_measurementCamera, c => c.Gain, 0); }
        public bool SetMeasurementBlackLevel(int offset) { return SetCameraParam(_measurementCamera, c => c.BlackLevel = offset); }
        public int GetMeasurementBlackLevel() { return GetCameraParam(_measurementCamera, c => c.BlackLevel, 0); }

        /// <summary>측정 카메라 노출 설정 및 ExposureChanged 이벤트 발행</summary>
        public bool SetMeasurementExposure(double exposureMs)
        {
            bool ok = SetCameraParam(_measurementCamera, c => c.Exposure = exposureMs);
            if (ok)
            {
                _lastMeasureExposure = exposureMs;
                if (ExposureChanged != null) ExposureChanged(exposureMs);
            }
            return ok;
        }

        public double GetMeasurementExposure() { return GetCameraParam(_measurementCamera, c => c.Exposure, 0); }
        public bool SetMeasurementGamma(int gamma) { return SetCameraParam(_measurementCamera, c => c.Gamma = gamma); }

        // Alignment camera parameters
        public bool SetAlignmentGain(int gain) { return SetCameraParam(_alignmentCamera, c => c.Gain = gain); }
        public int GetAlignmentGain() { return GetCameraParam(_alignmentCamera, c => c.Gain, 0); }
        public bool SetAlignmentBlackLevel(int offset) { return SetCameraParam(_alignmentCamera, c => c.BlackLevel = offset); }
        public int GetAlignmentBlackLevel() { return GetCameraParam(_alignmentCamera, c => c.BlackLevel, 0); }
        public bool SetAlignmentExposure(double exposureMs) { return SetCameraParam(_alignmentCamera, c => c.Exposure = exposureMs); }
        public double GetAlignmentExposure() { return GetCameraParam(_alignmentCamera, c => c.Exposure, 0); }
        public bool SetAlignmentGamma(int gamma) { return SetCameraParam(_alignmentCamera, c => c.Gamma = gamma); }

        #endregion

        #region Frame Processing (ThreadPool async)

        private void AlignmentCamera_FrameReceived(byte[] data, int w, int h, bool isMono)
        {
            if (AlignCameraFrameReceived != null)
                AlignCameraFrameReceived(data, w, h, isMono);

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

        private void MeasurementCamera_FrameReceived(byte[] data, int w, int h, bool isMono)
        {
            if (MeasureCameraFrameReceived != null)
                MeasureCameraFrameReceived(data, w, h, isMono);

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

        private void PerformAlignmentAnalysis(Bitmap image)
        {
            if (_disposed || _aligner == null) return;

            try
            {
                _aligner.SetImage(image);
                AlignmentResult alignResult = _aligner.Align();

                if (AlignAnalysisCompleted != null)
                    AlignAnalysisCompleted(alignResult);

                if (_currentState == InspectionState.Aligning)
                    CurrentState = InspectionState.AlignmentComplete;
            }
            catch (ObjectDisposedException) { }
            catch (NullReferenceException) { }
            catch (Exception ex)
            {
                if (!_disposed)
                    RaiseError("정대 분석 에러: " + ex.Message);
            }
        }

        private void PerformAlignmentAnalysisEx(Bitmap image)
        {
            if (_disposed || _aligner == null) return;

            try
            {
                _aligner.SetImage(image);
                AlignmentResult alignResult = _aligner.Align();

                if (AlignAnalysisCompletedEx != null)
                    AlignAnalysisCompletedEx(alignResult);
            }
            catch (ObjectDisposedException) { }
            catch (NullReferenceException) { }
            catch (Exception ex)
            {
                if (!_disposed)
                    RaiseError("정대 분석(Ex) 에러: " + ex.Message);
            }
        }

        private void PerformMeasurementAnalysis(Bitmap image)
        {
            if (_isAnalyzing || _disposed || _analyzer == null) return;
            _isAnalyzing = true;

            try
            {
                _analyzer.SetImage(image);

                AnalysisResult analysisResult;
                if (CurrentBeamType == BeamType.HighBeam)
                    analysisResult = _analyzer.AnalyzeHighBeam(CurrentLampPosition);
                else
                    analysisResult = _analyzer.AnalyzeLowBeam(CurrentLampPosition);

                if (!analysisResult.IsValid || analysisResult.HotPointValue < HOTPOINT_MIN_BRIGHTNESS)
                {
                    System.Diagnostics.Debug.WriteLine(string.Format(
                        "[HLT] Analysis SKIP — HotPointValue={0} (min={1})",
                        analysisResult.HotPointValue, HOTPOINT_MIN_BRIGHTNESS));
                    return;
                }

                if (MeasureAnalysisCompleted != null)
                    MeasureAnalysisCompleted(analysisResult);

                if (_currentState == InspectionState.Measuring)
                    CurrentState = InspectionState.MeasurementComplete;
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

        #endregion

        #region Manual Analysis (single frame)

        /// <summary>단일 프레임 정대 분석 (수동 호출용)</summary>
        public AlignmentResult Align(Bitmap image)
        {
            CurrentState = InspectionState.Aligning;
            _aligner.SetImage(image);
            var result = _aligner.Align();
            CurrentState = InspectionState.AlignmentComplete;
            return result;
        }

        /// <summary>단일 프레임 측정 분석 — 빔 타입에 따라 High/Low 분석 수행</summary>
        public AnalysisResult Measure(Bitmap image, BeamType beam, LampPosition position)
        {
            CurrentState = InspectionState.Measuring;
            _analyzer.SetImage(image);

            AnalysisResult result;
            if (beam == BeamType.HighBeam)
                result = _analyzer.AnalyzeHighBeam(position);
            else
                result = _analyzer.AnalyzeLowBeam(position);

            CurrentState = InspectionState.MeasurementComplete;
            return result;
        }

        /// <summary>분석 결과에 대한 합격/불합격 판정</summary>
        public JudgmentResult Judge(AnalysisResult analysis, BeamType beam, LampPosition position)
        {
            return _judgmentEngine.Judge(analysis, beam, position);
        }

        #endregion

        #region Data Operations

        /// <summary>검사 결과를 DataStore에 저장</summary>
        public void SaveResult(HLTInspectionResult result, BeamType beam)
        {
            if (_dataStore != null)
                _dataStore.SaveResult(result, beam);
        }

        /// <summary>검사 결과를 서버로 전송</summary>
        public bool PublishResult(HLTInspectionResult result, BeamType beam)
        {
            if (_resultPublisher != null && _resultPublisher.IsConnected)
                return _resultPublisher.SendResult(result, beam);
            return false;
        }

        /// <summary>결과 전송용 서버 연결</summary>
        public bool ConnectServer(string ip, int port)
        {
            if (_resultPublisher == null) return false;
            return _resultPublisher.Connect(ip, port);
        }

        /// <summary>서버 연결 해제</summary>
        public void DisconnectServer()
        {
            if (_resultPublisher != null)
                _resultPublisher.Disconnect();
        }

        #endregion

        #region Reset / Utility

        /// <summary>분석기·정렬기 초기화 및 Idle 상태 전환</summary>
        public void Reset()
        {
            _aligner.Reset();
            _analyzer.Reset();
            CurrentState = InspectionState.Idle;
        }

        private void RaiseError(string message)
        {
            System.Diagnostics.Debug.WriteLine("[HLTController] " + message);
            if (ErrorOccurred != null)
                ErrorOccurred(message);
        }

        private void Log(string format, params object[] args)
        {
            string msg = string.Format(format, args);
            System.Diagnostics.Debug.WriteLine("[HLTController] " + msg);
        }

        #endregion

        #region IDisposable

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

                var analyzerDisposable = _analyzer as IDisposable;
                if (analyzerDisposable != null) analyzerDisposable.Dispose();
                _analyzer = null;

                var alignerDisposable = _aligner as IDisposable;
                if (alignerDisposable != null) alignerDisposable.Dispose();
                _aligner = null;

                var dataStoreDisposable = _dataStore as IDisposable;
                if (dataStoreDisposable != null) dataStoreDisposable.Dispose();

                var publisherDisposable = _resultPublisher as IDisposable;
                if (publisherDisposable != null) publisherDisposable.Dispose();
            }

            _disposed = true;
        }

        #endregion
    }
}
