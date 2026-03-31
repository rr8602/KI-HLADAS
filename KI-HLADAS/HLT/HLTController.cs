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
        private IDSCamera _alignmentCamera;
        private IDSCamera _measurementCamera;
        private HeadlampAnalyzer _analyzer;
        private HeadlampAligner _aligner;
        private JudgmentEngine _judgmentEngine;

        private HLTDataManager _dataManager;
        private HLTDatabase _database;
        public HLTDatabase Database { get { return _database; } }

        private CalibrationData _calibration;
        private ModelParameter _currentModel;
        private StandardData _currentStandard;

        public event Action<byte[], int, int, bool> OnRawCameraFrame;
        public event Action<byte[], int, int, bool> OnAlignmentRawFrame;
        public event Action OnAlignmentStopped;
        public event Action<AnalysisResult, JudgmentResult> OnAnalysisComplete;
        public event Action<AlignmentResult> OnAlignmentComplete;
        public event Action<InspectionState> OnStateChanged;
        public event Action<string> OnError;
        public event Action OnCameraConnectionChanged;

        private volatile bool _alignmentRunning;
        private volatile bool _measurementRunning;
        private volatile bool _isAnalyzing;
        private bool _disposed;
        private InspectionState _currentState;

        public bool IsAlignmentRunning { get { return _alignmentRunning; } }

        public bool IsMeasurementRunning { get { return _measurementRunning; } }

        public bool IsRunning { get { return _alignmentRunning || _measurementRunning; } }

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

        public string CurrentModelName
        {
            get { return _currentModel != null ? _currentModel.ModelName : "DEFAULT"; }
        }

        public CalibrationData Calibration
        {
            get { return _calibration; }
        }

        public ModelParameter CurrentModelParameter
        {
            get { return _currentModel; }
        }

        public StandardData CurrentStandard
        {
            get { return _currentStandard; }
        }

        public List<string> ModelNames
        {
            get
            {
                if (_dataManager != null)
                {
                    return _dataManager.ModelNames;
                }
                return new List<string> { "DEFAULT" };
            }
        }

        public bool IsInitialized
        {
            get { return _dataManager != null; }
        }

        public HLTController()
        {
            _analyzer = new HeadlampAnalyzer();
            _aligner = new HeadlampAligner();
            _calibration = CalibrationData.CreateDefault();
            _currentModel = ModelParameter.CreateDefault();
            _currentStandard = StandardData.CreateDefault();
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
                _dataManager.LoadAll();

                _calibration = _dataManager.Calibration;
                _currentModel = _dataManager.GetModelParameter("DEFAULT");
                _currentStandard = _dataManager.GetStandardData("DEFAULT");

                _analyzer.ApplyModelParameter(_currentModel);
            }
            catch (Exception ex)
            {
                RaiseError("데이터 초기화 실패: " + ex.Message);
            }
        }

        public void SetDatabase(HLTDatabase database)
        {
            _database = database;
        }

        public void LoadModel(string modelName)
        {
            if (_database != null)
            {
                try
                {
                    _currentStandard = _database.FindStdData(modelName);
                    if (string.IsNullOrEmpty(_currentStandard.ModelName) || _currentStandard.HighCD4DS == 0)
                        _currentStandard = StandardData.CreateDefault();
                }
                catch
                {
                    _currentStandard = StandardData.CreateDefault();
                }
            }
            else if (_dataManager != null)
            {
                _currentStandard = _dataManager.GetStandardData(modelName);
            }

            if (_dataManager != null)
            {
                _currentModel = _dataManager.GetModelParameter(modelName);
                _analyzer.ApplyModelParameter(_currentModel);
            }
        }

        public void ReloadCalibration()
        {
            if (_dataManager == null) return;

            _dataManager.LoadCalibration();
            _calibration = _dataManager.Calibration;
        }

        public bool ConnectAlignmentCamera(int cameraIndex)
        {
            if (_alignmentCamera != null && _alignmentCamera.IsConnected) return true;

            try
            {
                if (_measurementCamera != null && _measurementCamera.IsConnected)
                {
                    StopMeasurement();
                    DisconnectMeasurementCamera();
                }

                _alignmentCamera = new IDSCamera();
                _alignmentCamera.RawFrameReceived += AlignmentCamera_RawFrameReceived;
                _alignmentCamera.ErrorOccurred += AlignmentCamera_ErrorOccurred;

                if (!_alignmentCamera.Open(cameraIndex))
                {
                    RaiseError("정대 카메라 Open 실패");
                    _alignmentCamera.Dispose();
                    _alignmentCamera = null;
                    return false;
                }

                OnCameraConnectionChanged?.Invoke();
                return true;
            }
            catch (Exception ex)
            {
                RaiseError("정대 카메라 연결 실패: " + ex.Message);
                return false;
            }
        }

        public void DisconnectAlignmentCamera()
        {
            StopAlignment();

            if (_alignmentCamera != null)
            {
                _alignmentCamera.RawFrameReceived -= AlignmentCamera_RawFrameReceived;
                _alignmentCamera.ErrorOccurred -= AlignmentCamera_ErrorOccurred;
                _alignmentCamera.Close();
                _alignmentCamera.Dispose();
                _alignmentCamera = null;
                OnCameraConnectionChanged?.Invoke();
            }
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

        public void SetAlignmentRenderTarget(IntPtr hwnd)
        {
            if (_alignmentCamera != null)
                _alignmentCamera.SetRenderTarget(hwnd);
        }

        public bool StartAlignment()
        {
            if (_alignmentRunning) return true;
            if (_alignmentCamera == null || !_alignmentCamera.IsConnected)
            {
                RaiseError("정대 카메라가 연결되어 있지 않습니다. 먼저 연결하세요.");
                return false;
            }

            try
            {
                _alignmentCamera.SetDarkMode();

                if (!_alignmentCamera.StartAcquisition())
                {
                    RaiseError("정대 카메라 Acquisition 시작 실패");
                    return false;
                }

                _alignmentRunning = true;
                CurrentState = InspectionState.Aligning;
                return true;
            }
            catch (Exception ex)
            {
                RaiseError("정대 카메라 시작 실패: " + ex.Message);
                return false;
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

            if (OnAlignmentStopped != null)
                OnAlignmentStopped();
        }

        public string GetAlignmentCameraInfo()
        {
            if (_alignmentCamera == null || !_alignmentCamera.IsConnected) return "";
            return string.Format("{0}x{1}", _alignmentCamera.ImageWidth, _alignmentCamera.ImageHeight);
        }

        public bool ConnectMeasurementCamera(int cameraIndex)
        {
            if (_measurementCamera != null && _measurementCamera.IsConnected) return true;

            try
            {
                if (_alignmentCamera != null && _alignmentCamera.IsConnected)
                {
                    StopAlignment();
                    DisconnectAlignmentCamera();
                }

                _measurementCamera = new IDSCamera();
                _measurementCamera.RawFrameReceived += MeasurementCamera_RawFrameReceived;
                _measurementCamera.ErrorOccurred += MeasurementCamera_ErrorOccurred;

                if (!_measurementCamera.Open(cameraIndex))
                {
                    RaiseError("측정 카메라 Open 실패");
                    _measurementCamera.Dispose();
                    _measurementCamera = null;
                    return false;
                }

                OnCameraConnectionChanged?.Invoke();
                return true;
            }
            catch (Exception ex)
            {
                RaiseError("측정 카메라 연결 실패: " + ex.Message);
                return false;
            }
        }

        public void DisconnectMeasurementCamera()
        {
            StopMeasurement();

            if (_measurementCamera != null)
            {
                _measurementCamera.RawFrameReceived -= MeasurementCamera_RawFrameReceived;
                _measurementCamera.ErrorOccurred -= MeasurementCamera_ErrorOccurred;
                _measurementCamera.Close();
                _measurementCamera.Dispose();
                _measurementCamera = null;
                OnCameraConnectionChanged?.Invoke();
            }
        }

        public bool IsMeasurementCameraConnected
        {
            get { return _measurementCamera != null && _measurementCamera.IsConnected; }
        }

        public void SetMeasurementRenderTarget(IntPtr hwnd)
        {
            if (_measurementCamera != null)
                _measurementCamera.SetRenderTarget(hwnd);
        }

        public void PauseRender()
        {
            if (_measurementRunning && _measurementCamera != null)
                _measurementCamera.PauseRender();
            if (_alignmentRunning && _alignmentCamera != null)
                _alignmentCamera.PauseRender();
        }

        public void ResumeRender(IntPtr hwnd)
        {
            if (_measurementRunning && _measurementCamera != null)
                _measurementCamera.ResumeRender(hwnd);
            if (_alignmentRunning && _alignmentCamera != null)
                _alignmentCamera.ResumeRender(hwnd);
        }

        public bool SetMeasurementGain(int gain)
        {
            if (_measurementCamera == null || !_measurementCamera.IsConnected) return false;
            return _measurementCamera.SetGain(gain);
        }

        public int GetMeasurementGain()
        {
            if (_measurementCamera == null || !_measurementCamera.IsConnected) return 0;
            return _measurementCamera.GetGain();
        }

        public bool SetMeasurementBlackLevel(int offset)
        {
            if (_measurementCamera == null || !_measurementCamera.IsConnected) return false;
            return _measurementCamera.SetBlacklevelOffset(offset);
        }

        public int GetMeasurementBlackLevel()
        {
            if (_measurementCamera == null || !_measurementCamera.IsConnected) return 0;
            return _measurementCamera.GetBlacklevelOffset();
        }

        public bool SetMeasurementExposure(double exposureMs)
        {
            if (_measurementCamera == null || !_measurementCamera.IsConnected) return false;
            return _measurementCamera.SetExposureTime(exposureMs);
        }

        public double GetMeasurementExposure()
        {
            if (_measurementCamera == null || !_measurementCamera.IsConnected) return 0;
            return _measurementCamera.GetExposureTime();
        }

        public bool SetMeasurementGamma(int gamma)
        {
            if (_measurementCamera == null || !_measurementCamera.IsConnected) return false;
            return _measurementCamera.SetGamma(gamma);
        }

        #region 정대 카메라 파라미터

        public bool SetAlignmentGain(int gain)
        {
            if (_alignmentCamera == null || !_alignmentCamera.IsConnected) return false;
            return _alignmentCamera.SetGain(gain);
        }

        public int GetAlignmentGain()
        {
            if (_alignmentCamera == null || !_alignmentCamera.IsConnected) return 0;
            return _alignmentCamera.GetGain();
        }

        public bool SetAlignmentBlackLevel(int offset)
        {
            if (_alignmentCamera == null || !_alignmentCamera.IsConnected) return false;
            return _alignmentCamera.SetBlacklevelOffset(offset);
        }

        public int GetAlignmentBlackLevel()
        {
            if (_alignmentCamera == null || !_alignmentCamera.IsConnected) return 0;
            return _alignmentCamera.GetBlacklevelOffset();
        }

        public bool SetAlignmentExposure(double exposureMs)
        {
            if (_alignmentCamera == null || !_alignmentCamera.IsConnected) return false;
            return _alignmentCamera.SetExposureTime(exposureMs);
        }

        public double GetAlignmentExposure()
        {
            if (_alignmentCamera == null || !_alignmentCamera.IsConnected) return 0;
            return _alignmentCamera.GetExposureTime();
        }

        public bool SetAlignmentGamma(int gamma)
        {
            if (_alignmentCamera == null || !_alignmentCamera.IsConnected) return false;
            return _alignmentCamera.SetGamma(gamma);
        }

        #endregion

        public bool StartMeasurement()
        {
            if (_measurementRunning) return true;
            if (_measurementCamera == null || !_measurementCamera.IsConnected)
            {
                RaiseError("측정 카메라가 연결되어 있지 않습니다. 먼저 연결하세요.");
                return false;
            }

            try
            {
                _measurementCamera.SetDarkMode();

                if (!_measurementCamera.StartAcquisition())
                {
                    RaiseError("측정 카메라 Acquisition 시작 실패");
                    return false;
                }

                _measurementRunning = true;
                CurrentState = InspectionState.Measuring;
                return true;
            }
            catch (Exception ex)
            {
                RaiseError("측정 카메라 시작 실패: " + ex.Message);
                return false;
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

        public string GetMeasurementCameraInfo()
        {
            if (_measurementCamera == null || !_measurementCamera.IsConnected) return "";
            return string.Format("{0}x{1}", _measurementCamera.ImageWidth, _measurementCamera.ImageHeight);
        }

        public void Stop()
        {
            DisconnectAlignmentCamera();
            DisconnectMeasurementCamera();
        }

        private volatile bool _alignAnalyzing;

        private void AlignmentCamera_RawFrameReceived(byte[] data, int w, int h, bool isMono)
        {
            if (OnRawCameraFrame != null)
                OnRawCameraFrame(data, w, h, isMono);

            if (OnAlignmentRawFrame != null)
                OnAlignmentRawFrame(data, w, h, isMono);

            if (_alignAnalyzing) return;
            _alignAnalyzing = true;

            Bitmap analysisImage = IDSCamera.CreateBitmapFromRaw(data, w, h, isMono);
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    PerformAlignmentAnalysis(analysisImage);
                }
                finally
                {
                    analysisImage.Dispose();
                    _alignAnalyzing = false;
                }
            });
        }

        private void AlignmentCamera_ErrorOccurred(object sender, string errorMessage)
        {
            RaiseError("정대 카메라 에러: " + errorMessage);
        }

        private void MeasurementCamera_RawFrameReceived(byte[] data, int w, int h, bool isMono)
        {
            if (OnRawCameraFrame != null)
                OnRawCameraFrame(data, w, h, isMono);

            if (_isAnalyzing) return;

            Bitmap analysisImage = IDSCamera.CreateBitmapFromRaw(data, w, h, isMono);
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    PerformMeasurementAnalysis(analysisImage);
                }
                finally
                {
                    analysisImage.Dispose();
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
                AlignmentResult alignResult = _aligner.SearchLampCenter();

                if (OnAlignmentComplete != null)
                {
                    OnAlignmentComplete(alignResult);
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
                    analysisResult = _analyzer.AnalyzeLowBeam(CurrentLampPosition, CurrentAlgorithm);
                }

                System.Diagnostics.Debug.WriteLine(string.Format(
                    "[HLT] Analysis: IsValid={0}, HotPoint=({1},{2}), HotPointValue={3}",
                    analysisResult.IsValid,
                    analysisResult.HotPoint.X, analysisResult.HotPoint.Y,
                    analysisResult.HotPointValue));

                if (!analysisResult.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine("[HLT] Analysis INVALID — HotPointValue=0 → 이미지가 너무 어둡거나 밝음");
                    return;
                }

                _judgmentEngine = new JudgmentEngine(_calibration, _currentStandard);

                if (CurrentLampPosition == LampPosition.Left)
                {
                    _judgmentEngine.OffsetX = _currentModel.OffsetLeftX;
                    _judgmentEngine.OffsetY = _currentModel.OffsetLeftY;
                }
                else
                {
                    _judgmentEngine.OffsetX = _currentModel.OffsetRightX;
                    _judgmentEngine.OffsetY = _currentModel.OffsetRightY;
                }

                JudgmentResult judgmentResult;

                if (CurrentBeamType == BeamType.HighBeam)
                {
                    judgmentResult = _judgmentEngine.JudgeHighBeam(analysisResult, CurrentSide);
                }
                else
                {
                    judgmentResult = _judgmentEngine.JudgeLowBeam(analysisResult, CurrentSide);
                }

                System.Diagnostics.Debug.WriteLine(string.Format(
                    "[HLT] Judgment: CD={0}, Status={1}, CDZero={2}, HotPointValue={3}",
                    judgmentResult.Candela, judgmentResult.Status,
                    _calibration != null ? (CurrentBeamType == BeamType.HighBeam ? _calibration.HighCDZero : _calibration.LowCDZero) : -1,
                    analysisResult.HotPointValue));

                if (OnAnalysisComplete != null)
                {
                    OnAnalysisComplete(analysisResult, judgmentResult);
                }

                PublishToWorker(analysisResult, judgmentResult);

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
                    RaiseError("분석 에러: " + ex.Message);
            }
            finally
            {
                _isAnalyzing = false;
            }
        }

        private void PublishToWorker(AnalysisResult analysis, JudgmentResult judgment)
        {
            try
            {
                HLT_MSG msg = new HLT_MSG();
                msg.Command = "Position";
                msg.XPos = analysis.MeasurementPoint.X.ToString();
                msg.YPos = analysis.MeasurementPoint.Y.ToString();
                msg.Status = judgment.Status == JudgmentStatus.Pass ? "OK" : "NG";
                msg.BeamType = CurrentBeamType == BeamType.HighBeam ? "High" : "Low";
                msg.Candela = judgment.Candela.ToString();
                msg.HAngle = string.Format("{0:F2}", judgment.HorizontalDeviation);
                msg.VAngle = string.Format("{0:F2}", judgment.VerticalDeviation);

                Broker.HLTBroker.Publish(Topics.HLT.Msg, msg);
            }
            catch (Exception)
            {
            }
        }

        private IDSCamera GetActiveCamera()
        {
            if (_alignmentRunning && _alignmentCamera != null) return _alignmentCamera;
            if (_measurementRunning && _measurementCamera != null) return _measurementCamera;
            return null;
        }

        public bool SetExposureTime(double exposureTimeMs)
        {
            IDSCamera camera = GetActiveCamera();
            if (camera == null) return false;
            return camera.SetExposureTime(exposureTimeMs);
        }

        public bool SetGain(int gain)
        {
            IDSCamera camera = GetActiveCamera();
            if (camera == null) return false;
            return camera.SetGain(gain);
        }

        public bool SetDarkMode()
        {
            IDSCamera camera = GetActiveCamera();
            if (camera == null) return false;
            return camera.SetDarkMode();
        }

        public bool SetAutoExposure(bool enabled, double maxMs = 0)
        {
            IDSCamera camera = GetActiveCamera();
            if (camera == null) return false;
            bool result = camera.SetAutoExposureEnabled(enabled);
            if (result && enabled && maxMs > 0)
            {
                camera.SetAutoExposureMax(maxMs);
            }
            return result;
        }

        public bool SetAutoGain(bool enabled, int maxPercent = 0)
        {
            IDSCamera camera = GetActiveCamera();
            if (camera == null) return false;
            bool result = camera.SetAutoGainEnabled(enabled);
            if (result && enabled && maxPercent > 0)
            {
                camera.SetAutoGainMax(maxPercent);
            }
            return result;
        }

        public void ResetFilters()
        {
            if (_analyzer != null)
            {
                _analyzer.ResetFilters();
            }
        }

        private void RaiseError(string message)
        {
            if (OnError != null)
            {
                OnError(message);
            }
        }

        private void RaiseStateChanged(InspectionState newState)
        {
            if (OnStateChanged != null)
            {
                OnStateChanged(newState);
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
