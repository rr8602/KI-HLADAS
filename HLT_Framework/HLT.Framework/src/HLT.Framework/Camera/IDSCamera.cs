using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using System.Diagnostics;
using System.Runtime.InteropServices;
using uEye;
using uEye.Defines;
using uEye.Types;
using HLT.Framework.Core;

namespace HLT.Framework.Camera
{
    /// <summary>IDS uEye 카메라 제어 (P/Invoke 기반 노출/게인/블랙레벨 제어 포함)</summary>
    public class IDSCamera : ICamera
    {
        #region Native API (P/Invoke)

        private const string UEYE_DLL = "ueye_api.dll";

        private const uint IS_BLACKLEVEL_CMD_GET_CAPS = 1;
        private const uint IS_BLACKLEVEL_CMD_GET_OFFSET_RANGE = 6;
        private const uint IS_BLACKLEVEL_CMD_GET_OFFSET = 7;
        private const uint IS_BLACKLEVEL_CMD_SET_OFFSET = 8;
        private const uint IS_BLACKLEVEL_CMD_GET_MODE = 3;
        private const uint IS_BLACKLEVEL_CMD_SET_MODE = 4;

        private const uint IS_SET_ENABLE_AUTO_GAIN = 0x8800;
        private const uint IS_GET_ENABLE_AUTO_GAIN = 0x8801;
        private const uint IS_SET_ENABLE_AUTO_SHUTTER = 0x8802;
        private const uint IS_GET_ENABLE_AUTO_SHUTTER = 0x8803;
        private const uint IS_SET_AUTO_REFERENCE = 0x8000;
        private const uint IS_GET_AUTO_REFERENCE = 0x8001;
        private const uint IS_SET_AUTO_GAIN_MAX = 0x8002;
        private const uint IS_GET_AUTO_GAIN_MAX = 0x8003;
        private const uint IS_SET_AUTO_SHUTTER_MAX = 0x8004;
        private const uint IS_GET_AUTO_SHUTTER_MAX = 0x8005;

        private const uint IS_EXPOSURE_CMD_GET_EXPOSURE = 7;
        private const uint IS_EXPOSURE_CMD_GET_EXPOSURE_RANGE_MIN = 3;
        private const uint IS_EXPOSURE_CMD_GET_EXPOSURE_RANGE_MAX = 4;

        private const int IS_SUBSAMPLING_DISABLE = 0x0000;
        private const int IS_SUBSAMPLING_2X_VERTICAL = 0x0001;
        private const int IS_SUBSAMPLING_2X_HORIZONTAL = 0x0002;
        private const int IS_SUBSAMPLING_4X_VERTICAL = 0x0004;
        private const int IS_SUBSAMPLING_4X_HORIZONTAL = 0x0008;

        private const int IS_SET_DM_DIB = 1;
        private const int IS_RENDER_FIT_TO_WINDOW = 1;

        [StructLayout(LayoutKind.Sequential)]
        private struct IS_RANGE_S32
        {
            public int s32Min;
            public int s32Max;
            public int s32Inc;
        }

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_Blacklevel(int hCam, uint nCommand, ref int pParam, uint cbSizeOfParam);

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_Blacklevel(int hCam, uint nCommand, ref IS_RANGE_S32 pParam, uint cbSizeOfParam);

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_SetAutoParameter(int hCam, int param, ref double pval1, ref double pval2);

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_GetCameraHandle(IntPtr hCamera, out int hCam);

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_SetExposureTime(int hCam, double exposure, ref double newExposure);

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_ParameterSet(int hCam, uint nCommand, IntPtr pParam, uint cbSizeOfParam);

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_Exposure(int hCam, uint nCommand, ref double pParam, uint cbSizeOfParam);

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_SetFrameRate(int hCam, double fps, ref double newFps);

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_SetSubSampling(int hCam, int mode);

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_SetDisplayMode(int hCam, int mode);

        [DllImport(UEYE_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int is_RenderBitmap(int hCam, int nMemID, IntPtr hwnd, int nMode);

        #endregion

        #region Events
        public event Action<byte[], int, int, bool> OnFrameReceived;
        public event EventHandler<(uint frameCount, uint errorCount)> CounterChanged;
        public event EventHandler<string> ErrorOccurred;
        #endregion

        #region Private Fields
        private uEye.Camera _camera;
        private int _cameraHandle;
        private volatile bool _isRunning;
        private uint _frameCounter;
        private uint _errorCounter;
        private bool _disposed;

        private int _memoryId;

        private volatile byte[] _latestFrame;
        private readonly object _frameLock = new object();
        private int _width;
        private int _height;
        private bool _isMono;

        private Stopwatch _sw = Stopwatch.StartNew();
        private long _lastTicks = 0;

        private volatile bool _frameProcessing;
        private byte[][] _framePool = new byte[3][];
        private int _poolIndex;
        private IntPtr _renderHwnd = IntPtr.Zero;
        private volatile bool _sdkRenderOk;
        #endregion

        #region ICamera Properties
        public bool IsConnected => _camera != null && _camera.Information.GetCameraInfo(out _) == Status.Success;

        public int Gain
        {
            get { return GetGain(); }
            set { SetGain(value); }
        }

        public int BlackLevel
        {
            get { return GetBlacklevelOffset(); }
            set { SetBlacklevelOffset(value); }
        }

        public double Exposure
        {
            get { return GetExposureTime(); }
            set { SetExposureTime(value); }
        }

        public int Gamma
        {
            get { return 0; }
            set { SetGamma(value); }
        }
        #endregion

        #region Extra Properties
        public int CameraHandle => _cameraHandle;
        public int MemoryId => _memoryId;
        public bool IsAcquiring => _isRunning;
        public uint FrameCounter => _frameCounter;
        public uint ErrorCounter => _errorCounter;
        public int ImageWidth { get; private set; }
        public int ImageHeight { get; private set; }
        public int BitsPerPixel { get; private set; }
        public bool IsMonoMode { get; private set; }
        public bool IsSdkRendering => _sdkRenderOk && _renderHwnd != IntPtr.Zero;
        #endregion

        #region Constructor
        public IDSCamera()
        {
            Debug.WriteLine("[IDSCamera] Created");
        }
        #endregion

        #region Static Methods
        /// <summary>연결된 IDS 카메라 목록 조회 (모델명, ID, 시리얼)</summary>
        public static List<string> GetAvailableCameras()
        {
            var cameras = new List<string>();

            uEye.Info.Camera.GetCameraList(out uEye.Types.CameraInformation[] cameraList);

            if (cameraList != null)
            {
                foreach (var cam in cameraList)
                {
                    cameras.Add(string.Format("{0} (ID: {1}, S/N: {2})", cam.Model, cam.CameraID, cam.SerialNumber));
                }
            }

            return cameras;
        }

        /// <summary>시리얼 번호로 카메라 ID 검색 (없으면 -1)</summary>
        public static int FindCameraIndexBySerialNumber(string serialNumber)
        {
            uEye.Info.Camera.GetCameraList(out uEye.Types.CameraInformation[] cameraList);
            if (cameraList == null) return -1;

            for (int i = 0; i < cameraList.Length; i++)
            {
                if (cameraList[i].SerialNumber == serialNumber)
                    return cameraList[i].CameraID;
            }
            return -1;
        }

        /// <summary>Raw 바이트 배열을 Mono8 또는 BGR24 Bitmap으로 변환</summary>
        public static Bitmap CreateBitmapFromRaw(byte[] data, int width, int height, bool isMono)
        {
            if (isMono)
            {
                Bitmap bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
                BitmapData bd = bmp.LockBits(
                    new Rectangle(0, 0, width, height),
                    ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
                if (bd.Stride == width)
                    Marshal.Copy(data, 0, bd.Scan0, width * height);
                else
                    for (int y = 0; y < height; y++)
                        Marshal.Copy(data, y * width, bd.Scan0 + y * bd.Stride, width);
                bmp.UnlockBits(bd);
                ColorPalette pal = bmp.Palette;
                for (int i = 0; i < 256; i++)
                    pal.Entries[i] = System.Drawing.Color.FromArgb(i, i, i);
                bmp.Palette = pal;
                return bmp;
            }
            else
            {
                Bitmap bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                BitmapData bd = bmp.LockBits(
                    new Rectangle(0, 0, width, height),
                    ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                Marshal.Copy(data, 0, bd.Scan0, Math.Min(data.Length, bd.Stride * height));
                bmp.UnlockBits(bd);
                return bmp;
            }
        }
        #endregion

        #region Public Methods

        /// <summary>카메라 초기화 — Mono8, 2x서브샘플링, DIB모드 설정 후 메모리 할당</summary>
        public bool Open(int cameraIndex = 0)
        {
            try
            {
                _camera = new uEye.Camera();
                int initId = cameraIndex;
                Status status = _camera.Init(initId);

                if (status != Status.Success)
                {
                    OnError(string.Format("카메라 초기화 실패: {0}", status));
                    _camera = null;
                    _cameraHandle = 0;
                    return false;
                }

                _camera.Information.GetCameraInfo(out uEye.Types.CameraInfo info);

                _cameraHandle = 0;
                double probeExposureA = 20.0;
                double probeExposureB = 40.0;

                for (int probe = 1; probe <= 10; probe++)
                {
                    double appliedA = 0, appliedB = 0;
                    int rA = is_SetExposureTime(probe, probeExposureA, ref appliedA);
                    int rB = is_SetExposureTime(probe, probeExposureB, ref appliedB);

                    bool works = (rA == 0 && rB == 0 && Math.Abs(appliedA - appliedB) > 1.0);
                    Debug.WriteLine(string.Format(
                        "[IDSCamera] Handle probe {0}: setA={1:F1}ms->{2:F1}ms, setB={3:F1}ms->{4:F1}ms, works={5}",
                        probe, probeExposureA, appliedA, probeExposureB, appliedB, works));

                    if (works)
                    {
                        _cameraHandle = probe;
                        double resetApplied = 0;
                        is_SetExposureTime(probe, 0.067, ref resetApplied);
                        Debug.WriteLine(string.Format("[IDSCamera] Found working P/Invoke handle: {0} (exposure reset to {1:F3}ms)", probe, resetApplied));
                        break;
                    }
                }
                _cameraHandle = initId;
                if (_cameraHandle == 0)
                {
                }

                Status pixelStatus = _camera.PixelFormat.Set(uEye.Defines.ColorMode.Mono8);
                if (pixelStatus != Status.Success)
                {
                    Debug.WriteLine(string.Format("[IDSCamera] Mono8 not supported (Status: {0}), falling back to BGR8", pixelStatus));
                    _camera.PixelFormat.Set(uEye.Defines.ColorMode.BGR8Packed);
                    BitsPerPixel = 24;
                    IsMonoMode = false;
                }
                else
                {
                    Debug.WriteLine("[IDSCamera] Mono8 mode set successfully");
                    BitsPerPixel = 8;
                    IsMonoMode = true;
                }

                _camera.PixelFormat.Get(out uEye.Defines.ColorMode currentMode);
                Debug.WriteLine(string.Format("[IDSCamera] Current color mode: {0}, BitsPerPixel: {1}, IsMonoMode: {2}", currentMode, BitsPerPixel, IsMonoMode));

                try
                {
                    int subMode = IS_SUBSAMPLING_2X_VERTICAL | IS_SUBSAMPLING_2X_HORIZONTAL;
                    int subResult = is_SetSubSampling(_cameraHandle, subMode);
                    Debug.WriteLine(string.Format("[IDSCamera] Hardware 2x subsampling: result={0} (0=OK)", subResult));
                    if (subResult != 0)
                    {
                        Debug.WriteLine("[IDSCamera] 2x subsampling not supported, trying without");
                        is_SetSubSampling(_cameraHandle, IS_SUBSAMPLING_DISABLE);
                    }
                }
                catch (Exception subEx)
                {
                    Debug.WriteLine(string.Format("[IDSCamera] Subsampling failed: {0}", subEx.Message));
                }

                try
                {
                    int dmResult = is_SetDisplayMode(_cameraHandle, IS_SET_DM_DIB);
                    Debug.WriteLine(string.Format("[IDSCamera] DisplayMode DIB: result={0}", dmResult));
                }
                catch (Exception dmEx)
                {
                    Debug.WriteLine(string.Format("[IDSCamera] DisplayMode failed: {0}", dmEx.Message));
                }

                try
                {
                    double newFps = 0;
                    is_SetFrameRate(_cameraHandle, 10.0, ref newFps);
                    Debug.WriteLine(string.Format("[IDSCamera] FrameRate set to: {0:F1} fps", newFps));
                }
                catch (Exception fpsEx)
                {
                    Debug.WriteLine(string.Format("[IDSCamera] FrameRate set failed: {0}", fpsEx.Message));
                }

                _camera.Size.AOI.Get(out Rectangle aoi);
                ImageWidth = aoi.Width;
                ImageHeight = aoi.Height;

                Debug.WriteLine(string.Format("[IDSCamera] Image size after subsampling: {0}x{1}", ImageWidth, ImageHeight));

                AllocateMemory();

                return true;
            }
            catch (Exception ex)
            {
                OnError(string.Format("카메라 연결 실패: {0}", ex.Message));
                return false;
            }
        }

        public void Close()
        {
            StopAcquisition();

            if (_camera != null)
            {
                try
                {
                    FreeMemory();
                    _camera.Exit();
                    _camera = null;
                    Debug.WriteLine("[IDSCamera] Camera closed");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(string.Format("[IDSCamera] Close error: {0}", ex.Message));
                }
            }
        }

        /// <summary>EEPROM 파라미터 로드 후 Capture 시작, 자동 노출/게인 비활성화</summary>
        public bool StartAcquisition()
        {
            if (_camera == null)
            {
                OnError("카메라가 연결되어 있지 않습니다.");
                return false;
            }

            if (_isRunning) return true;

            try
            {
                _frameCounter = 0;
                _errorCounter = 0;

                uint IS_PARAMETERSET_CMD_LOAD_EEPROM = 1;
                int nn = is_ParameterSet(_cameraHandle, IS_PARAMETERSET_CMD_LOAD_EEPROM, IntPtr.Zero, 0);

                double currentExposure = 0;
                int nRes = is_Exposure(_cameraHandle, IS_EXPOSURE_CMD_GET_EXPOSURE, ref currentExposure, sizeof(double));

                _camera.EventFrame += Camera_EventFrame;

                Status status = _camera.Acquisition.Capture();
                if (status != Status.Success)
                {
                    OnError(string.Format("취득 시작 실패: {0}", status));
                    _camera.EventFrame -= Camera_EventFrame;
                    return false;
                }

                SetAutoExposureEnabled(false);
                SetAutoGainEnabled(false);
                Debug.WriteLine(string.Format("[IDSCamera] Post-Capture auto-disable applied (handle={0})", _cameraHandle));

                _isRunning = true;

                Debug.WriteLine("[IDSCamera] Acquisition started");
                return true;
            }
            catch (Exception ex)
            {
                OnError(string.Format("취득 시작 실패: {0}", ex.Message));
                return false;
            }
        }

        public bool StopAcquisition()
        {
            if (!_isRunning) return true;

            _isRunning = false;

            if (_camera != null)
            {
                try
                {
                    _camera.EventFrame -= Camera_EventFrame;
                    _camera.Acquisition.Stop();
                    Debug.WriteLine("[IDSCamera] Acquisition stopped");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(string.Format("[IDSCamera] Stop error: {0}", ex.Message));
                    return false;
                }
            }
            return true;
        }

        /// <summary>노출 시간 설정 (ms 단위, P/Invoke)</summary>
        public bool SetExposureTime(double exposureTimeMs)
        {
            if (_cameraHandle == 0) return false;

            try
            {
                double newExposure = 0;
                int result = is_SetExposureTime(_cameraHandle, exposureTimeMs, ref newExposure);

                Debug.WriteLine(string.Format(
                    "[IDSCamera] is_SetExposureTime: handle={0}, requested={1:F2}ms, applied={2:F2}ms, result={3}",
                    _cameraHandle, exposureTimeMs, newExposure, result));

                return result == 0;
            }
            catch (Exception ex)
            {
                OnError(string.Format("노출 설정 실패: {0}", ex.Message));
                return false;
            }
        }

        public double GetExposureTime()
        {
            if (_cameraHandle == 0) return 0;

            try
            {
                double currentExposure = 0;
                is_SetExposureTime(_cameraHandle, 0, ref currentExposure);
                return currentExposure;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>카메라 지원 노출 시간 범위 조회 (min, max)</summary>
        public (double min, double max) GetExposureRange()
        {
            if (_camera == null) return (0, 0);

            try
            {
                _camera.Timing.Exposure.GetRange(out double min, out double max, out double inc);
                return (min, max);
            }
            catch
            {
                return (0, 0);
            }
        }

        /// <summary>마스터 게인 설정 (0~100)</summary>
        public bool SetGain(int gain)
        {
            if (_camera == null) return false;

            try
            {
                gain = Math.Min(Math.Max(gain, 0), 100);
                Status status = _camera.Gain.Hardware.Scaled.SetMaster(gain);
                if (status == Status.Success)
                {
                    Debug.WriteLine(string.Format("[IDSCamera] Gain set to {0}", gain));
                    return true;
                }
                else
                {
                    Debug.WriteLine(string.Format("[IDSCamera] Gain set failed: {0}", status));
                    return false;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] Gain set error: {0}", ex.Message));
                return false;
            }
        }

        public int GetGain()
        {
            if (_camera == null) return 0;

            try
            {
                _camera.Gain.Hardware.Scaled.GetMaster(out int gain);
                return gain;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>소프트웨어 자동 게인/화이트밸런스 비활성화</summary>
        public bool DisableAutoFeatures()
        {
            if (_camera == null) return false;

            try
            {
                _camera.AutoFeatures.Software.Gain.SetEnable(false);
                _camera.AutoFeatures.Software.WhiteBalance.SetEnable(false);

                Debug.WriteLine("[IDSCamera] Auto features disabled");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] DisableAutoFeatures error: {0}", ex.Message));
                return false;
            }
        }

        /// <summary>최소 노출+게인0+블랙레벨0으로 암흑 모드 진입</summary>
        public bool SetDarkMode()
        {
            if (_camera == null) return false;

            try
            {
                bool autoExpOff = SetAutoExposureEnabled(false);
                bool autoGainOff = SetAutoGainEnabled(false);
                bool brightOff = SetAutoBrightnessReference(0);
                Debug.WriteLine(string.Format(
                    "[IDSCamera] P/Invoke auto-disable (handle={0}): Exposure={1}, Gain={2}, Brightness={3}",
                    _cameraHandle, autoExpOff, autoGainOff, brightOff));

                double minExposure = 0.067;
                try { _camera.Timing.Exposure.GetRange(out minExposure, out _, out _); } catch { }

                double appliedMin = 0;
                int expResult = is_SetExposureTime(_cameraHandle, minExposure, ref appliedMin);
                Debug.WriteLine(string.Format("[IDSCamera] Exposure set to min: requested={0:F3}ms, applied={1:F3}ms, result={2}", minExposure, appliedMin, expResult));

                Status gainStatus = _camera.Gain.Hardware.Scaled.SetMaster(0);
                Debug.WriteLine(string.Format("[IDSCamera] Master gain set to 0 (Status: {0})", gainStatus));

                SetBlacklevelOffset(0);

                double verifyExp = 0;
                is_SetExposureTime(_cameraHandle, 0, ref verifyExp);
                _camera.Gain.Hardware.Scaled.GetMaster(out int actualGain);
                int actualBlacklevel = GetBlacklevelOffset();
                Debug.WriteLine(string.Format(
                    "[IDSCamera] Dark mode result - Exposure: {0:F3}ms, Gain: {1}, Blacklevel: {2}",
                    verifyExp, actualGain, actualBlacklevel));
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] SetDarkMode error: {0}", ex.Message));
                return false;
            }
        }

        #region Blacklevel control

        /// <summary>블랙레벨 오프셋 설정 가능 범위 조회</summary>
        public (int min, int max, int inc) GetBlacklevelOffsetRange()
        {
            if (_cameraHandle == 0) return (0, 255, 1);

            try
            {
                IS_RANGE_S32 range = new IS_RANGE_S32();
                int result = is_Blacklevel(_cameraHandle, IS_BLACKLEVEL_CMD_GET_OFFSET_RANGE,
                    ref range, (uint)Marshal.SizeOf(typeof(IS_RANGE_S32)));

                if (result == 0)
                {
                    Debug.WriteLine(string.Format("[IDSCamera] Blacklevel range: {0} ~ {1}", range.s32Min, range.s32Max));
                    return (range.s32Min, range.s32Max, range.s32Inc);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] GetBlacklevelOffsetRange error: {0}", ex.Message));
            }

            return (0, 255, 1);
        }

        /// <summary>블랙레벨 오프셋 설정 (P/Invoke)</summary>
        public bool SetBlacklevelOffset(int offset)
        {
            if (_cameraHandle == 0) return false;

            try
            {
                int result = is_Blacklevel(_cameraHandle, IS_BLACKLEVEL_CMD_SET_OFFSET,
                    ref offset, sizeof(int));
                Debug.WriteLine(string.Format("[IDSCamera] Blacklevel offset set to {0}: result={1}", offset, result));
                return result == 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] SetBlacklevelOffset error: {0}", ex.Message));
                return false;
            }
        }

        public int GetBlacklevelOffset()
        {
            if (_cameraHandle == 0) return 0;

            try
            {
                int offset = 0;
                int result = is_Blacklevel(_cameraHandle, IS_BLACKLEVEL_CMD_GET_OFFSET,
                    ref offset, sizeof(int));
                if (result == 0) return offset;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] GetBlacklevelOffset error: {0}", ex.Message));
            }

            return 0;
        }

        #endregion

        #region Auto brightness/exposure/gain control

        /// <summary>자동 밝기 조절 기준값 설정</summary>
        public bool SetAutoBrightnessReference(int reference)
        {
            if (_cameraHandle == 0) return false;

            try
            {
                double val1 = reference;
                double val2 = 0;
                int result = is_SetAutoParameter(_cameraHandle, (int)IS_SET_AUTO_REFERENCE, ref val1, ref val2);
                Debug.WriteLine(string.Format("[IDSCamera] Auto brightness reference set to {0}: result={1}", reference, result));
                return result == 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] SetAutoBrightnessReference error: {0}", ex.Message));
                return false;
            }
        }

        public int GetAutoBrightnessReference()
        {
            if (_cameraHandle == 0) return 128;

            try
            {
                double val1 = 0;
                double val2 = 0;
                int result = is_SetAutoParameter(_cameraHandle, (int)IS_GET_AUTO_REFERENCE, ref val1, ref val2);
                if (result == 0) return (int)val1;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] GetAutoBrightnessReference error: {0}", ex.Message));
            }

            return 128;
        }

        /// <summary>자동 노출 활성화/비활성화 (P/Invoke)</summary>
        public bool SetAutoExposureEnabled(bool enabled)
        {
            if (_cameraHandle == 0) return false;

            try
            {
                double val1 = enabled ? 1 : 0;
                double val2 = 0;
                int result = is_SetAutoParameter(_cameraHandle, (int)IS_SET_ENABLE_AUTO_SHUTTER, ref val1, ref val2);
                Debug.WriteLine(string.Format("[IDSCamera] Auto exposure {0}: result={1}", (enabled ? "enabled" : "disabled"), result));
                return result == 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] SetAutoExposureEnabled error: {0}", ex.Message));
                return false;
            }
        }

        /// <summary>자동 노출 최대 시간 제한 설정 (ms)</summary>
        public bool SetAutoExposureMax(double maxMs)
        {
            if (_cameraHandle == 0) return false;

            try
            {
                double val1 = maxMs;
                double val2 = 0;
                int result = is_SetAutoParameter(_cameraHandle, (int)IS_SET_AUTO_SHUTTER_MAX, ref val1, ref val2);
                Debug.WriteLine(string.Format("[IDSCamera] Auto exposure max set to {0}ms: result={1}", maxMs, result));
                return result == 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] SetAutoExposureMax error: {0}", ex.Message));
                return false;
            }
        }

        /// <summary>자동 게인 활성화/비활성화 (P/Invoke)</summary>
        public bool SetAutoGainEnabled(bool enabled)
        {
            if (_cameraHandle == 0) return false;

            try
            {
                double val1 = enabled ? 1 : 0;
                double val2 = 0;
                int result = is_SetAutoParameter(_cameraHandle, (int)IS_SET_ENABLE_AUTO_GAIN, ref val1, ref val2);
                Debug.WriteLine(string.Format("[IDSCamera] Auto gain {0}: result={1}", (enabled ? "enabled" : "disabled"), result));
                return result == 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] SetAutoGainEnabled error: {0}", ex.Message));
                return false;
            }
        }

        /// <summary>자동 게인 최대값 제한 설정 (%)</summary>
        public bool SetAutoGainMax(int maxPercent)
        {
            if (_cameraHandle == 0) return false;

            try
            {
                double val1 = maxPercent;
                double val2 = 0;
                int result = is_SetAutoParameter(_cameraHandle, (int)IS_SET_AUTO_GAIN_MAX, ref val1, ref val2);
                Debug.WriteLine(string.Format("[IDSCamera] Auto gain max set to {0}%: result={1}", maxPercent, result));
                return result == 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] SetAutoGainMax error: {0}", ex.Message));
                return false;
            }
        }

        #endregion

        /// <summary>카메라 설정 파일(.ini) 로드</summary>
        public bool LoadParameterFile(string filePath)
        {
            if (_camera == null) return false;

            try
            {
                Status status = _camera.Parameter.Load(filePath);
                Debug.WriteLine(string.Format("[IDSCamera] Parameter file loaded: {0} - {1}", filePath, status));
                return status == Status.Success;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] LoadParameterFile error: {0}", ex.Message));
                return false;
            }
        }

        /// <summary>현재 카메라 설정을 파일로 저장</summary>
        public bool SaveParameterFile(string filePath)
        {
            if (_camera == null) return false;

            try
            {
                Status status = _camera.Parameter.Save(filePath);
                Debug.WriteLine(string.Format("[IDSCamera] Parameter file saved: {0} - {1}", filePath, status));
                return status == Status.Success;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] SaveParameterFile error: {0}", ex.Message));
                return false;
            }
        }

        public bool SetGamma(int gamma)
        {
            if (_camera == null) return false;

            try
            {
                Status status = _camera.Gamma.Software.Set(gamma);
                Debug.WriteLine(string.Format("[IDSCamera] Gamma set to {0}: {1}", gamma, status));
                return status == Status.Success;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] Gamma set error: {0}", ex.Message));
                return false;
            }
        }

        /// <summary>SDK 하드웨어 렌더링 대상 윈도우 핸들 지정</summary>
        public void SetRenderTarget(IntPtr hwnd)
        {
            _renderHwnd = hwnd;
            _sdkRenderOk = false;
            Debug.WriteLine(string.Format("[IDSCamera] Render target set: 0x{0:X}", hwnd.ToInt64()));
        }

        /// <summary>SDK 렌더링 일시 중지</summary>
        public void PauseRender()
        {
            _renderHwnd = IntPtr.Zero;
            _sdkRenderOk = false;
        }

        /// <summary>SDK 렌더링 재개</summary>
        public void ResumeRender(IntPtr hwnd)
        {
            _renderHwnd = hwnd;
        }

        #endregion

        #region Private Methods

        private void AllocateMemory()
        {
            if (_camera == null) return;

            _camera.Memory.Allocate(out _memoryId, false);
            _camera.Memory.SetActive(_memoryId);

            Debug.WriteLine(string.Format("[IDSCamera] Memory allocated: ID={0}", _memoryId));
        }

        private void FreeMemory()
        {
            if (_camera == null) return;

            try
            {
                _camera.Memory.Free(_memoryId);
                Debug.WriteLine("[IDSCamera] Memory freed");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("[IDSCamera] FreeMemory error: {0}", ex.Message));
            }
        }

        private void Camera_EventFrame(object sender, EventArgs e)
        {
            long currentTicks = _sw.ElapsedTicks;

            if (_lastTicks != 0)
            {
                double ms = (currentTicks - _lastTicks) * 1000.0 / Stopwatch.Frequency;
                Debug.WriteLine(string.Format("Frame interval: {0:F2} ms", ms));
            }

            _lastTicks = currentTicks;

            if (!_isRunning || _camera == null) return;

            if (_frameProcessing) return;
            _frameProcessing = true;

            try
            {
                if (_renderHwnd != IntPtr.Zero)
                {
                    int rr = is_RenderBitmap(_cameraHandle, _memoryId, _renderHwnd, IS_RENDER_FIT_TO_WINDOW);
                    if (rr == 0)
                    {
                        if (!_sdkRenderOk)
                        {
                            _sdkRenderOk = true;
                            Debug.WriteLine("[IDSCamera] SDK is_RenderBitmap OK -- hardware rendering active");
                        }
                    }
                    else if (_frameCounter < 3)
                    {
                        Debug.WriteLine(string.Format("[IDSCamera] is_RenderBitmap failed: {0}", rr));
                    }
                }

                if (OnFrameReceived != null)
                {
                    _camera.Memory.Lock(_memoryId);
                    try
                    {
                        IntPtr pSource;
                        _camera.Memory.ToIntPtr(_memoryId, out pSource);
                        if (pSource != IntPtr.Zero)
                        {
                            int bufferSize = IsMonoMode
                                ? ImageWidth * ImageHeight
                                : ImageWidth * ImageHeight * 3;

                            int idx = _poolIndex;
                            _poolIndex = (_poolIndex + 1) % _framePool.Length;

                            if (_framePool[idx] == null || _framePool[idx].Length != bufferSize)
                                _framePool[idx] = new byte[bufferSize];

                            byte[] buffer = new byte[bufferSize];
                            Marshal.Copy(pSource, buffer, 0, bufferSize);

                            lock (_frameLock)
                            {
                                _latestFrame = buffer;
                                _width = ImageWidth;
                                _height = ImageHeight;
                                _isMono = IsMonoMode;
                            }

                            OnFrameReceived(buffer, ImageWidth, ImageHeight, IsMonoMode);
                        }
                    }
                    finally
                    {
                        _camera.Memory.Unlock(_memoryId);
                    }
                }

                _frameCounter++;
                CounterChanged?.Invoke(this, (_frameCounter, _errorCounter));
            }
            catch (Exception ex)
            {
                if (_isRunning)
                {
                    _errorCounter++;
                    Debug.WriteLine(string.Format("[IDSCamera] Acquisition error: {0}", ex.Message));
                    CounterChanged?.Invoke(this, (_frameCounter, _errorCounter));
                }
            }
            finally
            {
                _frameProcessing = false;
            }
        }

        private void OnError(string message)
        {
            Debug.WriteLine(string.Format("[IDSCamera] Error: {0}", message));
            ErrorOccurred?.Invoke(this, message);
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
                Close();
            }

            _disposed = true;
        }

        ~IDSCamera()
        {
            Dispose(false);
        }

        #endregion
    }
}
