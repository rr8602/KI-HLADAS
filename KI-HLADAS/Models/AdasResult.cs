using System;

namespace KI_HLADAS.Models
{
    public class AdasResult
    {
        // Camera calibration
        public string CamFoeX { get; set; } = "";
        public string CamFoeY { get; set; } = "";
        public string CamRoll { get; set; } = "";
        public string CamHeight { get; set; } = "";
        public string CamStatus { get; set; } = "";

        // Radar alignment
        public string RadEolResult { get; set; } = "";
        public string RadCurElev { get; set; } = "";
        public string RadCurAzNear { get; set; } = "";
        public string RadCurAzFar { get; set; } = "";
        public string RadEolElev { get; set; } = "";
        public string RadEolAzNear { get; set; } = "";
        public string RadEolAzFar { get; set; } = "";
        public string TestNo { get; set; } = "";
        public string Vin { get; set; } = "";
        public string Model { get; set; } = "";
        public string StartDateTime { get; set; } = "";
        public string FinishDateTime { get; set; } = "";
        public string AebsHor { get; set; } = "";
        public string AebsVer { get; set; } = "";
        public string AebsResult { get; set; } = "";
        public string LdwsHor { get; set; } = "";
        public string LdwsVer { get; set; } = "";
        public string LdwsResult { get; set; } = "";
        public string TotalPan { get; set; } = "";
        public string Send { get; set; } = "";
        public string TestDate { get; set; } = "";

        /// <summary>
        /// $FD11 카메라 캘리브레이션 응답 바이트 → 필드 파싱
        /// </summary>
        public void ParseCameraCalibResult(byte[] data)
        {
            if (data == null || data.Length < 11) return;

            short foeX = (short)((data[3] << 8) | data[4]);
            short foeY = (short)((data[5] << 8) | data[6]);
            short roll = (short)((data[7] << 8) | data[8]);
            ushort height = (ushort)((data[9] << 8) | data[10]);

            CamFoeX = foeX.ToString();
            CamFoeY = foeY.ToString();
            CamRoll = string.Format("{0:F4}", roll / 8192.0);
            CamHeight = height.ToString();
            CamStatus = data.Length >= 13 ? string.Format("0x{0:X2}", data[12]) : "";
        }

        /// <summary>
        /// $FEA7 레이더 정렬 데이터 바이트 → 필드 파싱
        /// </summary>
        public void ParseRadarAlignData(byte[] data, bool radarPass)
        {
            RadEolResult = radarPass ? "PASS" : "FAIL";
            if (data == null || data.Length < 27) return;

            int off = 3;
            RadCurElev = ParseFloat(data, off);
            RadCurAzNear = ParseFloat(data, off + 4);
            RadCurAzFar = ParseFloat(data, off + 8);
            RadEolElev = ParseFloat(data, off + 12);
            RadEolAzNear = ParseFloat(data, off + 16);
            RadEolAzFar = ParseFloat(data, off + 20);
        }

        private static string ParseFloat(byte[] data, int offset)
        {
            if (data == null || offset + 4 > data.Length) return "";
            byte[] le = { data[offset + 3], data[offset + 2], data[offset + 1], data[offset] };
            return string.Format("{0:F4}", BitConverter.ToSingle(le, 0));
        }
    }
}
