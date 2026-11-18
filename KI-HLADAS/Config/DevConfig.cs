using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace KI_HLADAS.Config
{
    /// <summary>
    /// dev.ini 관리 — 개발/장비 설정 (카메라, 영상처리, Lock 파라미터)
    /// </summary>
    public class DevConfig
    {
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        private string _iniPath;

        #region CONFIG 섹션

        public string IP { get; set; } = "192.168.10.119";
        public string Port { get; set; } = "50001";
        public string Priority { get; set; } = "0";
        public string BeamPriority { get; set; } = "0";
        public string DisplayType { get; set; } = "0";
        public string BoardPort { get; set; } = "0";
        public string PCPort { get; set; } = "0";
        public string BikeMode { get; set; } = "0";
        public string ModelNM { get; set; } = "DEFAULT";
        public string InCamID { get; set; } = "1";
        public string OutCamID { get; set; } = "2";
        public string SaveImage { get; set; } = "0";
        public string DBPath { get; set; } = "KI-HLT_ADAS.db";
        public string BoardType { get; set; } = "0";
        public string ItemCount { get; set; } = "0";

        #endregion

        #region PARAM 섹션

        public int HotAvg { get; set; } = 50;
        public int HotTh { get; set; } = 30;
        public int CutAvg { get; set; } = 50;
        public int CutTh { get; set; } = 30;
        public int HotAlgorithm { get; set; } = 0;
        public bool UseBeforeData { get; set; } = true;
        public int BeforeDataCount { get; set; } = 20;
        public double Exposure { get; set; } = 0.5;
        public int OffsetXL { get; set; } = 0;
        public int OffsetYL { get; set; } = 0;
        public int OffsetXR { get; set; } = 0;
        public int OffsetYR { get; set; } = 0;

        #endregion

        #region DEV_CAM 섹션

        public int DevAlignHighGain { get; set; } = 0;
        public int DevAlignHighBlackLevel { get; set; } = 0;
        public double DevAlignHighExposure { get; set; } = 0;
        public int DevAlignHighGamma { get; set; } = 0;
        public int DevAlignLowGain { get; set; } = 0;
        public int DevAlignLowBlackLevel { get; set; } = 0;
        public double DevAlignLowExposure { get; set; } = 0;
        public int DevAlignLowGamma { get; set; } = 0;
        public int DevMeasureHighGain { get; set; } = 0;
        public int DevMeasureHighBlackLevel { get; set; } = 0;
        public double DevMeasureHighExposure { get; set; } = 0;
        public int DevMeasureHighGamma { get; set; } = 0;
        public int DevMeasureLowGain { get; set; } = 0;
        public int DevMeasureLowBlackLevel { get; set; } = 0;
        public double DevMeasureLowExposure { get; set; } = 0;
        public int DevMeasureLowGamma { get; set; } = 0;

        #endregion

        #region DEV_LOCK 섹션

        public float DevLockHighThreshold { get; set; } = 40f;
        public int DevLockHighConfirmFrames { get; set; } = 2;
        public float DevLockLowThreshold { get; set; } = 40f;
        public int DevLockLowConfirmFrames { get; set; } = 2;

        #endregion

        public DevConfig(string iniPath)
        {
            _iniPath = iniPath;
        }

        #region 로드

        public void Load()
        {
            if (!File.Exists(_iniPath)) return;

            LoadConfigSection();
            LoadParamSection();
            LoadDevCamSection();
            LoadDevLockSection();
        }

        private void LoadConfigSection()
        {
            IP = ReadString("CONFIG", "IP", IP);
            Port = ReadString("CONFIG", "PORT", Port);
            Priority = ReadString("CONFIG", "PRIORITY", Priority);
            BeamPriority = ReadString("CONFIG", "BEAM_PRIORITY", BeamPriority);
            DisplayType = ReadString("CONFIG", "DISPLAY_TYPE", DisplayType);
            BoardPort = ReadString("CONFIG", "BOARD_PORT", BoardPort);
            PCPort = ReadString("CONFIG", "PC_PORT", PCPort);
            BikeMode = ReadString("CONFIG", "BIKE_MODE", BikeMode);
            ModelNM = ReadString("CONFIG", "MODEL_NM", ModelNM);
            InCamID = ReadString("CONFIG", "INCAM_ID", InCamID);
            OutCamID = ReadString("CONFIG", "OUTCAMID", OutCamID);
            SaveImage = ReadString("CONFIG", "SAVE_IMAGE", SaveImage);
            DBPath = ReadString("CONFIG", "DBPATH", DBPath);
            BoardType = ReadString("CONFIG", "BOARD_TYPE", BoardType);
            ItemCount = ReadString("CONFIG", "ITEM_COUNT", ItemCount);
        }

        private void LoadParamSection()
        {
            HotAvg = ReadInt("PARAM", "HOT_AVG", HotAvg);
            HotTh = ReadInt("PARAM", "HOT_TH", HotTh);
            CutAvg = ReadInt("PARAM", "CUT_AVG", CutAvg);
            CutTh = ReadInt("PARAM", "CUT_TH", CutTh);
            HotAlgorithm = ReadInt("PARAM", "HOT_ALGORIZM", HotAlgorithm);
            UseBeforeData = ReadInt("PARAM", "USE_BEFORE_DATA", UseBeforeData ? 1 : 0) == 1;
            BeforeDataCount = ReadInt("PARAM", "BEFORE_DATA_COUNT", BeforeDataCount);
            Exposure = ReadDouble("PARAM", "EXPOSURE", Exposure);
            OffsetXL = ReadInt("PARAM", "OFFSET_XL", OffsetXL);
            OffsetYL = ReadInt("PARAM", "OFFSET_YL", OffsetYL);
            OffsetXR = ReadInt("PARAM", "OFFSET_XR", OffsetXR);
            OffsetYR = ReadInt("PARAM", "OFFSET_YR", OffsetYR);
        }

        private void LoadDevCamSection()
        {
            DevAlignHighGain = ReadInt("DEV_CAM", "ALIGN_HIGH_GAIN", DevAlignHighGain);
            DevAlignHighBlackLevel = ReadInt("DEV_CAM", "ALIGN_HIGH_BLACKLEVEL", DevAlignHighBlackLevel);
            DevAlignHighExposure = ReadDouble("DEV_CAM", "ALIGN_HIGH_EXPOSURE", DevAlignHighExposure);
            DevAlignHighGamma = ReadInt("DEV_CAM", "ALIGN_HIGH_GAMMA", DevAlignHighGamma);
            DevAlignLowGain = ReadInt("DEV_CAM", "ALIGN_LOW_GAIN", DevAlignLowGain);
            DevAlignLowBlackLevel = ReadInt("DEV_CAM", "ALIGN_LOW_BLACKLEVEL", DevAlignLowBlackLevel);
            DevAlignLowExposure = ReadDouble("DEV_CAM", "ALIGN_LOW_EXPOSURE", DevAlignLowExposure);
            DevAlignLowGamma = ReadInt("DEV_CAM", "ALIGN_LOW_GAMMA", DevAlignLowGamma);
            DevMeasureHighGain = ReadInt("DEV_CAM", "MEASURE_HIGH_GAIN", DevMeasureHighGain);
            DevMeasureHighBlackLevel = ReadInt("DEV_CAM", "MEASURE_HIGH_BLACKLEVEL", DevMeasureHighBlackLevel);
            DevMeasureHighExposure = ReadDouble("DEV_CAM", "MEASURE_HIGH_EXPOSURE", DevMeasureHighExposure);
            DevMeasureHighGamma = ReadInt("DEV_CAM", "MEASURE_HIGH_GAMMA", DevMeasureHighGamma);
            DevMeasureLowGain = ReadInt("DEV_CAM", "MEASURE_LOW_GAIN", DevMeasureLowGain);
            DevMeasureLowBlackLevel = ReadInt("DEV_CAM", "MEASURE_LOW_BLACKLEVEL", DevMeasureLowBlackLevel);
            DevMeasureLowExposure = ReadDouble("DEV_CAM", "MEASURE_LOW_EXPOSURE", DevMeasureLowExposure);
            DevMeasureLowGamma = ReadInt("DEV_CAM", "MEASURE_LOW_GAMMA", DevMeasureLowGamma);
        }

        private void LoadDevLockSection()
        {
            DevLockHighThreshold = (float)ReadDouble("DEV_LOCK", "LOCK_HIGH_THRESHOLD", DevLockHighThreshold);
            DevLockHighConfirmFrames = ReadInt("DEV_LOCK", "LOCK_HIGH_CONFIRM_FRAMES", DevLockHighConfirmFrames);
            DevLockLowThreshold = (float)ReadDouble("DEV_LOCK", "LOCK_LOW_THRESHOLD", DevLockLowThreshold);
            DevLockLowConfirmFrames = ReadInt("DEV_LOCK", "LOCK_LOW_CONFIRM_FRAMES", DevLockLowConfirmFrames);
        }

        #endregion

        #region 저장

        public void Save()
        {
            string dir = Path.GetDirectoryName(_iniPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            SaveConfigSection();
            SaveParamSection();
            SaveDevCamSection();
            SaveDevLockSection();
        }

        private void SaveConfigSection()
        {
            WriteString("CONFIG", "IP", IP);
            WriteString("CONFIG", "PORT", Port);
            WriteString("CONFIG", "PRIORITY", Priority);
            WriteString("CONFIG", "BEAM_PRIORITY", BeamPriority);
            WriteString("CONFIG", "DISPLAY_TYPE", DisplayType);
            WriteString("CONFIG", "BOARD_PORT", BoardPort);
            WriteString("CONFIG", "PC_PORT", PCPort);
            WriteString("CONFIG", "BIKE_MODE", BikeMode);
            WriteString("CONFIG", "MODEL_NM", ModelNM);
            WriteString("CONFIG", "INCAM_ID", InCamID);
            WriteString("CONFIG", "OUTCAMID", OutCamID);
            WriteString("CONFIG", "SAVE_IMAGE", SaveImage);
            WriteString("CONFIG", "DBPATH", DBPath);
            WriteString("CONFIG", "BOARD_TYPE", BoardType);
            WriteString("CONFIG", "ITEM_COUNT", ItemCount);
        }

        private void SaveParamSection()
        {
            WriteString("PARAM", "HOT_AVG", HotAvg.ToString());
            WriteString("PARAM", "HOT_TH", HotTh.ToString());
            WriteString("PARAM", "CUT_AVG", CutAvg.ToString());
            WriteString("PARAM", "CUT_TH", CutTh.ToString());
            WriteString("PARAM", "HOT_ALGORIZM", HotAlgorithm.ToString());
            WriteString("PARAM", "USE_BEFORE_DATA", UseBeforeData ? "1" : "0");
            WriteString("PARAM", "BEFORE_DATA_COUNT", BeforeDataCount.ToString());
            WriteString("PARAM", "EXPOSURE", Exposure.ToString("F1"));
            WriteString("PARAM", "OFFSET_XL", OffsetXL.ToString());
            WriteString("PARAM", "OFFSET_YL", OffsetYL.ToString());
            WriteString("PARAM", "OFFSET_XR", OffsetXR.ToString());
            WriteString("PARAM", "OFFSET_YR", OffsetYR.ToString());
        }

        private void SaveDevCamSection()
        {
            WriteString("DEV_CAM", "ALIGN_HIGH_GAIN", DevAlignHighGain.ToString());
            WriteString("DEV_CAM", "ALIGN_HIGH_BLACKLEVEL", DevAlignHighBlackLevel.ToString());
            WriteString("DEV_CAM", "ALIGN_HIGH_EXPOSURE", DevAlignHighExposure.ToString("F1"));
            WriteString("DEV_CAM", "ALIGN_HIGH_GAMMA", DevAlignHighGamma.ToString());
            WriteString("DEV_CAM", "ALIGN_LOW_GAIN", DevAlignLowGain.ToString());
            WriteString("DEV_CAM", "ALIGN_LOW_BLACKLEVEL", DevAlignLowBlackLevel.ToString());
            WriteString("DEV_CAM", "ALIGN_LOW_EXPOSURE", DevAlignLowExposure.ToString("F1"));
            WriteString("DEV_CAM", "ALIGN_LOW_GAMMA", DevAlignLowGamma.ToString());
            WriteString("DEV_CAM", "MEASURE_HIGH_GAIN", DevMeasureHighGain.ToString());
            WriteString("DEV_CAM", "MEASURE_HIGH_BLACKLEVEL", DevMeasureHighBlackLevel.ToString());
            WriteString("DEV_CAM", "MEASURE_HIGH_EXPOSURE", DevMeasureHighExposure.ToString("F1"));
            WriteString("DEV_CAM", "MEASURE_HIGH_GAMMA", DevMeasureHighGamma.ToString());
            WriteString("DEV_CAM", "MEASURE_LOW_GAIN", DevMeasureLowGain.ToString());
            WriteString("DEV_CAM", "MEASURE_LOW_BLACKLEVEL", DevMeasureLowBlackLevel.ToString());
            WriteString("DEV_CAM", "MEASURE_LOW_EXPOSURE", DevMeasureLowExposure.ToString("F1"));
            WriteString("DEV_CAM", "MEASURE_LOW_GAMMA", DevMeasureLowGamma.ToString());
        }

        private void SaveDevLockSection()
        {
            WriteString("DEV_LOCK", "LOCK_HIGH_THRESHOLD", DevLockHighThreshold.ToString("F0"));
            WriteString("DEV_LOCK", "LOCK_HIGH_CONFIRM_FRAMES", DevLockHighConfirmFrames.ToString());
            WriteString("DEV_LOCK", "LOCK_LOW_THRESHOLD", DevLockLowThreshold.ToString("F0"));
            WriteString("DEV_LOCK", "LOCK_LOW_CONFIRM_FRAMES", DevLockLowConfirmFrames.ToString());
        }

        #endregion

        #region INI 헬퍼

        private string ReadString(string section, string key, string defaultValue)
        {
            StringBuilder sb = new StringBuilder(256);
            GetPrivateProfileString(section, key, defaultValue, sb, 256, _iniPath);
            return sb.ToString();
        }

        private int ReadInt(string section, string key, int defaultValue)
        {
            string val = ReadString(section, key, defaultValue.ToString());
            int result;
            return int.TryParse(val, out result) ? result : defaultValue;
        }

        private double ReadDouble(string section, string key, double defaultValue)
        {
            string val = ReadString(section, key, defaultValue.ToString("F1"));
            double result;
            return double.TryParse(val, out result) ? result : defaultValue;
        }

        private void WriteString(string section, string key, string value)
        {
            WritePrivateProfileString(section, key, value, _iniPath);
        }

        #endregion
    }
}
