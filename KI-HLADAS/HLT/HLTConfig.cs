using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace KI_HLADAS.HLT
{
    /// <summary>
    /// HLT Config.ini 로드/저장
    /// [CONFIG] 섹션: IP, PORT, PRIORITY, DISPLAY_TYPE, MODEL_NM 등
    /// [PARAM] 섹션: 영상 처리 파라미터
    /// </summary>
    public class HLTConfig
    {
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        private string _iniPath;

        #region CONFIG 섹션

        public string IP { get; set; } = "192.168.10.119";
        public string Port { get; set; } = "50001";
        public string Priority { get; set; } = "0";       // 0=좌측 우선, 1=우측 우선
        public string DisplayType { get; set; } = "0";     // 0=Degree, 1=Minute, 2=CM
        public string BoardPort { get; set; } = "0";
        public string PCPort { get; set; } = "0";
        public string BikeMode { get; set; } = "0";
        public string ModelNM { get; set; } = "DEFAULT";
        public string InCamID { get; set; } = "1";
        public string OutCamID { get; set; } = "2";
        public string SaveImage { get; set; } = "0";
        public string DBPath { get; set; } = "..\\System\\Data.mdb";
        public string BoardType { get; set; } = "0";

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

        public HLTConfig(string iniPath)
        {
            _iniPath = iniPath;
        }

        #region 로드

        public void Load()
        {
            if (!File.Exists(_iniPath)) return;

            // CONFIG 섹션
            IP = ReadString("CONFIG", "IP", IP);
            Port = ReadString("CONFIG", "PORT", Port);
            Priority = ReadString("CONFIG", "PRIORITY", Priority);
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

            // PARAM 섹션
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

        #endregion

        #region 저장

        public void Save()
        {
            string dir = Path.GetDirectoryName(_iniPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            // CONFIG 섹션
            WriteString("CONFIG", "IP", IP);
            WriteString("CONFIG", "PORT", Port);
            WriteString("CONFIG", "PRIORITY", Priority);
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

            // PARAM 섹션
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

        #endregion

        #region INI 유틸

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
