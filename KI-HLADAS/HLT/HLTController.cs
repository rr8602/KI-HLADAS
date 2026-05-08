using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;
using KI_HLADAS.HLT.Helpers;

namespace KI_HLADAS.HLT
{
    public enum InspectionState
    {
        Idle,
        Aligning,
        AlignmentComplete,
        Measuring,
        MeasurementComplete
    }

    public class HLTController : IDisposable
    {


        public  IDSCamera _alignmentCamera;
        public  IDSCamera _measurementCamera;
        private HeadlampAnalyzer _analyzer;
        public HeadlampAnalyzer Analyzer => _analyzer;
        private HeadlampAligner _aligner;

        private HLTDataManager _dataManager;

        private CalibrationData _calibration;
        public ST_MODEL _currentModel;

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
        private const int HOTPOINT_MIN_BRIGHTNESS = 40;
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

        public BeamType CurrentBeamType { get; set; }

        public LampPosition CurrentLampPosition { get; set; }

        public HeadlampSide CurrentSide { get; set; }

        public CutoffAlgorithm CurrentAlgorithm { get; set; }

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

        public ST_MODEL CurrentModel
        {
            get { return _currentModel; }
            set { _currentModel = value; _analyzer.ApplyModelParameter(_currentModel); }
        }

        public HLTController()
        {
            _analyzer = new HeadlampAnalyzer();
            _aligner = new HeadlampAligner();
            _calibration = CalibrationData.CreateDefault();
            _currentModel = new ST_MODEL();
            CurrentBeamType = BeamType.LowBeam;
            CurrentLampPosition = LampPosition.Left;
            CurrentSide = HeadlampSide.Left;
            CurrentAlgorithm = CutoffAlgorithm.None;
            _currentState = InspectionState.Idle;
        }

        public void Initialize(string dataPath = null)
        {
            try
            {
                _dataManager = new HLTDataManager(dataPath);
                _dataManager.LoadCalibration();
                _calibration = _dataManager.Calibration;

                _currentModel = new ST_MODEL();
                _analyzer.ApplyModelParameter(_currentModel);
            }
            catch (Exception ex)
            {
                RaiseError("데이터 초기화 실패: " + ex.Message);
            }
        }

        public void LoadModel(string modelName)
        {
            _currentModel = GlobalClass.Instance.DBController.GetModel(modelName);
            _analyzer.ApplyModelParameter(_currentModel);
        }

        /// <summary>
        /// INI에서 캘리브레이션 재로드. 기존 객체 참조를 유지하면서 값만 갱신.
        /// </summary>
        public void ReloadCalibration()
        {
            if (_dataManager == null) return;

            _dataManager.LoadCalibration();
            var loaded = _dataManager.Calibration;
            if (loaded != null)
                loaded.CopyTo(_calibration);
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
                AlignmentResult alignResult = _aligner.SearchLampCenter();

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
                AlignmentResult alignResult = _aligner.SearchLampCenter();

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
                    analysisResult = _analyzer.AnalyzeLowBeam(CurrentLampPosition);
                }

                if (!analysisResult.IsValid || analysisResult.HotPointValue < HOTPOINT_MIN_BRIGHTNESS)
                {
                    System.Diagnostics.Debug.WriteLine(string.Format(
                        "[HLT] Analysis SKIP — HotPointValue={0} (min={1})",
                        analysisResult.HotPointValue, HOTPOINT_MIN_BRIGHTNESS));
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
