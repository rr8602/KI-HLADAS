using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace KI_HLADAS.Config
{
    /// <summary>
    /// setting.ini 관리 — 장비 설정 (PLC, 서보속도, 리밋 등)
    /// </summary>
    public class AppConfig
    {
        public enum MeasureDirection
        {
            LeftFirst = 0,
            RightFirst = 1
        }

        public enum MeasureOrder
        {
            LowFirst = 0,
            HighFirst = 1
        }

        public enum MeasureUnit
        {
            Angle = 0,
            mm = 1
        }

        // [CONFIG]
        public string PLC_IP { get; set; }
        public int PLC_PORT { get; set; }
        public string SERVER_IP { get; set; }
        public int SERVER_PORT { get; set; }
        public int ALIGN_RANGE { get; set; }
        public int OK_TIME { get; set; }
        public int DISPLAY_TIME { get; set; }
        public MeasureDirection MEASURE_DIRECTION { get; set; }
        public MeasureOrder MEASURE_ORDER { get; set; }
        public MeasureUnit MEASURE_UNIT { get; set; }
        public bool LASER_ENABLED { get; set; }
        public int HOME_INTERVAL { get; set; }
        public string LAST_MODEL { get; set; }

        // [DIST]
        public int HLT_CENTER { get; set; }
        public int HLT_STD_HEIGHT { get; set; }
        public int ADAS_STD_HEIGHT { get; set; }

        // [LIMIT]
        public int HLT_LR_MAX { get; set; }
        public int HLT_UD_MAX { get; set; }
        public int HLT_FR_MAX { get; set; }
        public int ADAS_LR_MAX { get; set; }
        public int ADAS_UD_MAX { get; set; }
        public int ADAS_FR_MAX { get; set; }

        public int HLT_LR_SPEED_MAX { get; set; }
        public int HLT_UD_SPEED_MAX { get; set; }
        public int HLT_FR_SPEED_MAX { get; set; }
        public int ADAS_LR_SPEED_MAX { get; set; }
        public int ADAS_UD_SPEED_MAX { get; set; }
        public int ADAS_FR_SPEED_MAX { get; set; }

        // [DEFAULT_SPEED]
        public int HLT_LR_SPEED { get; set; }
        public int HLT_UD_SPEED { get; set; }
        public int HLT_FR_SPEED { get; set; }
        public int ADAS_LR_SPEED { get; set; }
        public int ADAS_UD_SPEED { get; set; }
        public int ADAS_FR_SPEED { get; set; }

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        private string _iniPath;

        public AppConfig(string iniPath)
        {
            _iniPath = iniPath;
        }

        public void Load()
        {
            LoadConfig();
            LoadDist();
            LoadLimit();
            LoadDefaultSpeed();
        }

        public void Save()
        {
            SaveConfig();
            SaveDist();
            SaveLimit();
            SaveDefaultSpeed();
        }

        #region Load 섹션별

        private void LoadConfig()
        {
            PLC_IP = ReadString("CONFIG", "PLC_IP", "127.0.0.1");
            PLC_PORT = ReadInt("CONFIG", "PLC_PORT", 0);
            SERVER_IP = ReadString("CONFIG", "SERVER_IP", "192.168.10.119");
            SERVER_PORT = ReadInt("CONFIG", "SERVER_PORT", 50001);
            ALIGN_RANGE = ReadInt("CONFIG", "ALIGN_RANGE", 0);
            OK_TIME = ReadInt("CONFIG", "OK_TIME", 0);
            DISPLAY_TIME = ReadInt("CONFIG", "DISPLAY_TIME", 0);
            MEASURE_DIRECTION = (MeasureDirection)ReadInt("CONFIG", "MEASURE_DIRECTION", 0);
            MEASURE_ORDER = (MeasureOrder)ReadInt("CONFIG", "MEASURE_ORDER", 0);
            MEASURE_UNIT = (MeasureUnit)ReadInt("CONFIG", "MEASURE_UNIT", 0);
            LASER_ENABLED = ReadInt("CONFIG", "LASER_ENABLED", 1) == 1;
            HOME_INTERVAL = ReadInt("CONFIG", "HOME_INTERVAL", 0);
            LAST_MODEL = ReadString("CONFIG", "LAST_MODEL", "");
        }

        private void LoadDist()
        {
            HLT_CENTER = ReadInt("DIST", "HLT_CENTER", 0);
            HLT_STD_HEIGHT = ReadInt("DIST", "HLT_STD_HEIGHT", 0);
            ADAS_STD_HEIGHT = ReadInt("DIST", "ADAS_STD_HEIGHT", 0);
        }

        private void LoadLimit()
        {
            HLT_LR_MAX = ReadInt("LIMIT", "HLT_LR_MAX", 0);
            HLT_UD_MAX = ReadInt("LIMIT", "HLT_UD_MAX", 0);
            HLT_FR_MAX = ReadInt("LIMIT", "HLT_FR_MAX", 0);
            ADAS_LR_MAX = ReadInt("LIMIT", "ADAS_LR_MAX", 0);
            ADAS_UD_MAX = ReadInt("LIMIT", "ADAS_UD_MAX", 0);
            ADAS_FR_MAX = ReadInt("LIMIT", "ADAS_FR_MAX", 0);

            HLT_LR_SPEED_MAX = ReadInt("LIMIT", "HLT_LR_SPEED_MAX", 0);
            HLT_UD_SPEED_MAX = ReadInt("LIMIT", "HLT_UD_SPEED_MAX", 0);
            HLT_FR_SPEED_MAX = ReadInt("LIMIT", "HLT_FR_SPEED_MAX", 0);
            ADAS_LR_SPEED_MAX = ReadInt("LIMIT", "ADAS_LR_SPEED_MAX", 0);
            ADAS_UD_SPEED_MAX = ReadInt("LIMIT", "ADAS_UD_SPEED_MAX", 0);
            ADAS_FR_SPEED_MAX = ReadInt("LIMIT", "ADAS_FR_SPEED_MAX", 0);
        }

        private void LoadDefaultSpeed()
        {
            HLT_LR_SPEED = ReadInt("DEFAULT_SPEED", "HLT_LR_SPEED", 0);
            HLT_UD_SPEED = ReadInt("DEFAULT_SPEED", "HLT_UD_SPEED", 0);
            HLT_FR_SPEED = ReadInt("DEFAULT_SPEED", "HLT_FR_SPEED", 0);
            ADAS_LR_SPEED = ReadInt("DEFAULT_SPEED", "ADAS_LR_SPEED", 0);
            ADAS_UD_SPEED = ReadInt("DEFAULT_SPEED", "ADAS_UD_SPEED", 0);
            ADAS_FR_SPEED = ReadInt("DEFAULT_SPEED", "ADAS_FR_SPEED", 0);
        }

        #endregion

        #region Save 섹션별

        private void SaveConfig()
        {
            WriteString("CONFIG", "PLC_IP", PLC_IP);
            WriteString("CONFIG", "PLC_PORT", PLC_PORT.ToString());
            WriteString("CONFIG", "SERVER_IP", SERVER_IP);
            WriteString("CONFIG", "SERVER_PORT", SERVER_PORT.ToString());
            WriteString("CONFIG", "ALIGN_RANGE", ALIGN_RANGE.ToString());
            WriteString("CONFIG", "OK_TIME", OK_TIME.ToString());
            WriteString("CONFIG", "DISPLAY_TIME", DISPLAY_TIME.ToString());
            WriteString("CONFIG", "MEASURE_DIRECTION", ((int)MEASURE_DIRECTION).ToString());
            WriteString("CONFIG", "MEASURE_ORDER", ((int)MEASURE_ORDER).ToString());
            WriteString("CONFIG", "MEASURE_UNIT", ((int)MEASURE_UNIT).ToString());
            WriteString("CONFIG", "LASER_ENABLED", LASER_ENABLED ? "1" : "0");
            WriteString("CONFIG", "HOME_INTERVAL", HOME_INTERVAL.ToString());
            WriteString("CONFIG", "LAST_MODEL", LAST_MODEL ?? "");
        }

        private void SaveDist()
        {
            WriteString("DIST", "HLT_CENTER", HLT_CENTER.ToString());
            WriteString("DIST", "HLT_STD_HEIGHT", HLT_STD_HEIGHT.ToString());
            WriteString("DIST", "ADAS_STD_HEIGHT", ADAS_STD_HEIGHT.ToString());
        }

        private void SaveLimit()
        {
            WriteString("LIMIT", "HLT_LR_MAX", HLT_LR_MAX.ToString());
            WriteString("LIMIT", "HLT_UD_MAX", HLT_UD_MAX.ToString());
            WriteString("LIMIT", "HLT_FR_MAX", HLT_FR_MAX.ToString());
            WriteString("LIMIT", "ADAS_LR_MAX", ADAS_LR_MAX.ToString());
            WriteString("LIMIT", "ADAS_UD_MAX", ADAS_UD_MAX.ToString());
            WriteString("LIMIT", "ADAS_FR_MAX", ADAS_FR_MAX.ToString());
        }

        private void SaveDefaultSpeed()
        {
            WriteString("DEFAULT_SPEED", "HLT_LR_SPEED", HLT_LR_SPEED.ToString());
            WriteString("DEFAULT_SPEED", "HLT_UD_SPEED", HLT_UD_SPEED.ToString());
            WriteString("DEFAULT_SPEED", "HLT_FR_SPEED", HLT_FR_SPEED.ToString());
            WriteString("DEFAULT_SPEED", "ADAS_LR_SPEED", ADAS_LR_SPEED.ToString());
            WriteString("DEFAULT_SPEED", "ADAS_UD_SPEED", ADAS_UD_SPEED.ToString());
            WriteString("DEFAULT_SPEED", "ADAS_FR_SPEED", ADAS_FR_SPEED.ToString());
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

        private void WriteString(string section, string key, string value)
        {
            WritePrivateProfileString(section, key, value, _iniPath);
        }

        #endregion
    }
}
