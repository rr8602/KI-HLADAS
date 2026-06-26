using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace KI_HLADAS.HLT.Helpers
{
    /// <summary>
    /// INI 파일 읽기/쓰기 헬퍼
    /// </summary>
    public static class IniFileHelper
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetPrivateProfileString(
            string section, string key, string defaultValue,
            StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern long WritePrivateProfileString(
            string section, string key, string value, string filePath);

        /// <summary>
        /// INI 파일에서 정수 값 읽기
        /// </summary>
        public static int ReadInt(string section, string key, string filePath, int defaultValue = 0)
        {
            StringBuilder sb = new StringBuilder(255);
            GetPrivateProfileString(section, key, defaultValue.ToString(), sb, 255, filePath);

            int result;
            if (int.TryParse(sb.ToString(), out result))
                return result;

            return defaultValue;
        }

        /// <summary>
        /// INI 파일에서 문자열 값 읽기
        /// </summary>
        public static string ReadString(string section, string key, string filePath, string defaultValue = "")
        {
            StringBuilder sb = new StringBuilder(255);
            GetPrivateProfileString(section, key, defaultValue, sb, 255, filePath);
            return sb.ToString();
        }

        /// <summary>
        /// INI 파일에 정수 값 쓰기
        /// </summary>
        public static bool WriteInt(string section, string key, int value, string filePath)
        {
            return WritePrivateProfileString(section, key, value.ToString(), filePath) != 0;
        }

        /// <summary>
        /// INI 파일에 문자열 값 쓰기
        /// </summary>
        public static bool WriteString(string section, string key, string value, string filePath)
        {
            return WritePrivateProfileString(section, key, value, filePath) != 0;
        }

        /// <summary>
        /// INI 파일에서 실수 값 읽기
        /// </summary>
        public static double ReadDouble(string section, string key, string filePath, double defaultValue = 0.0)
        {
            StringBuilder sb = new StringBuilder(255);
            GetPrivateProfileString(section, key, defaultValue.ToString("F2"), sb, 255, filePath);

            double result;
            if (double.TryParse(sb.ToString(), out result))
                return result;

            return defaultValue;
        }

        /// <summary>
        /// INI 파일에 실수 값 쓰기
        /// </summary>
        public static bool WriteDouble(string section, string key, double value, string filePath)
        {
            return WritePrivateProfileString(section, key, value.ToString("F2"), filePath) != 0;
        }

        /// <summary>
        /// INI 파일의 특정 섹션에서 모든 키 이름 읽기
        /// </summary>
        public static string[] GetSectionKeys(string section, string filePath)
        {
            byte[] buffer = new byte[32768];
            int len = GetPrivateProfileStringRaw(section, null, "", buffer, buffer.Length, filePath);
            if (len == 0) return new string[0];

            string raw = System.Text.Encoding.Default.GetString(buffer, 0, len);
            return raw.Split(new char[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern int GetPrivateProfileStringRaw(
            string section, string key, string defaultValue,
            byte[] retVal, int size, string filePath);

        /// <summary>
        /// 기본 Calibration.ini 파일 생성
        /// </summary>
        public static void CreateDefaultCalibrationFile(string filePath)
        {
            // HIGH_CD 섹션 (8-bit 카메라용: 픽셀값 0~255 범위)
            WriteInt("HIGH_CD", "ZERO", 10, filePath);
            WriteInt("HIGH_CD", "10000", 75, filePath);
            WriteInt("HIGH_CD", "20000", 150, filePath);
            WriteInt("HIGH_CD", "30000", 200, filePath);
            WriteInt("HIGH_CD", "40000", 230, filePath);
            WriteInt("HIGH_CD", "50000", 245, filePath);
            WriteInt("HIGH_CD", "60000", 0, filePath);
            WriteInt("HIGH_CD", "70000", 0, filePath);
            WriteInt("HIGH_CD", "80000", 0, filePath);
            WriteInt("HIGH_CD", "90000", 0, filePath);
            WriteInt("HIGH_CD", "100000", 0, filePath);

            // HIGH_ANGLE 섹션
            WriteInt("HIGH_ANGLE", "ZEROX", 640, filePath);
            WriteInt("HIGH_ANGLE", "ZEROY", 480, filePath);
            WriteInt("HIGH_ANGLE", "LEFT1_X", 605, filePath);
            WriteInt("HIGH_ANGLE", "LEFT1_Y", 480, filePath);
            WriteInt("HIGH_ANGLE", "LEFT2_X", 570, filePath);
            WriteInt("HIGH_ANGLE", "LEFT2_Y", 480, filePath);
            WriteInt("HIGH_ANGLE", "RIGHT1_X", 675, filePath);
            WriteInt("HIGH_ANGLE", "RIGHT1_Y", 480, filePath);
            WriteInt("HIGH_ANGLE", "RIGHT2_X", 710, filePath);
            WriteInt("HIGH_ANGLE", "RIGHT2_Y", 480, filePath);
            WriteInt("HIGH_ANGLE", "UP1_X", 640, filePath);
            WriteInt("HIGH_ANGLE", "UP1_Y", 445, filePath);
            WriteInt("HIGH_ANGLE", "UP2_X", 640, filePath);
            WriteInt("HIGH_ANGLE", "UP2_Y", 410, filePath);
            WriteInt("HIGH_ANGLE", "DOWN1_X", 640, filePath);
            WriteInt("HIGH_ANGLE", "DOWN1_Y", 515, filePath);
            WriteInt("HIGH_ANGLE", "DOWN2_X", 640, filePath);
            WriteInt("HIGH_ANGLE", "DOWN2_Y", 550, filePath);

            // LOW_CD 섹션 (8-bit 카메라용)
            WriteInt("LOW_CD", "ZERO", 5, filePath);
            WriteInt("LOW_CD", "2000", 30, filePath);
            WriteInt("LOW_CD", "5000", 80, filePath);
            WriteInt("LOW_CD", "8000", 130, filePath);
            WriteInt("LOW_CD", "10000", 170, filePath);
            WriteInt("LOW_CD", "15000", 220, filePath);
            WriteInt("LOW_CD", "20000", 0, filePath);
            WriteInt("LOW_CD", "25000", 0, filePath);
            WriteInt("LOW_CD", "30000", 0, filePath);
            WriteInt("LOW_CD", "35000", 0, filePath);
            WriteInt("LOW_CD", "40000", 0, filePath);

            // LOW_ANGLE 섹션
            WriteInt("LOW_ANGLE", "ZEROX", 640, filePath);
            WriteInt("LOW_ANGLE", "ZEROY", 512, filePath);
            WriteInt("LOW_ANGLE", "LEFT1_X", 600, filePath);
            WriteInt("LOW_ANGLE", "LEFT1_Y", 512, filePath);
            WriteInt("LOW_ANGLE", "LEFT2_X", 560, filePath);
            WriteInt("LOW_ANGLE", "LEFT2_Y", 512, filePath);
            WriteInt("LOW_ANGLE", "RIGHT1_X", 680, filePath);
            WriteInt("LOW_ANGLE", "RIGHT1_Y", 512, filePath);
            WriteInt("LOW_ANGLE", "RIGHT2_X", 720, filePath);
            WriteInt("LOW_ANGLE", "RIGHT2_Y", 512, filePath);
            WriteInt("LOW_ANGLE", "UP1_X", 640, filePath);
            WriteInt("LOW_ANGLE", "UP1_Y", 472, filePath);
            WriteInt("LOW_ANGLE", "UP2_X", 640, filePath);
            WriteInt("LOW_ANGLE", "UP2_Y", 432, filePath);
            WriteInt("LOW_ANGLE", "DOWN1_X", 640, filePath);
            WriteInt("LOW_ANGLE", "DOWN1_Y", 552, filePath);
            WriteInt("LOW_ANGLE", "DOWN2_X", 640, filePath);
            WriteInt("LOW_ANGLE", "DOWN2_Y", 592, filePath);
        }
    }
}
