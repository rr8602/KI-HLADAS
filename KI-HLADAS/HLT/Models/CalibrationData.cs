using System;
using KI_HLADAS.Models;

namespace KI_HLADAS.HLT.Models
{
    /// <summary>
    /// CalibrationModel(DB 데이터)을 상속하고, 변환 로직을 추가한 클래스.
    /// 속성은 CalibrationModel에서 상속. 여기서는 변환 메서드와 CD 배열만 관리.
    /// </summary>
    public class CalibrationData : CalibrationModel
    {
        // 반복 연산용 배열 — Model의 개별 CD 속성과 동기화
        public int[] HighCD { get; set; }
        public int[] LowCD { get; set; }

        public static readonly int[] HighCDKeys = { 10000, 20000, 30000, 40000, 50000, 60000, 70000, 80000, 90000, 100000 };
        public static readonly int[] LowCDKeys  = { 2000, 5000, 8000, 10000, 15000, 20000, 25000, 30000, 35000, 40000 };

        public CalibrationData()
        {
            HighZeroX = 640; HighZeroY = 480;
            LowZeroX = 640; LowZeroY = 480;
            LowShiftZeroX = 640; LowShiftZeroY = 480;
            HighCD = new int[10];
            LowCD = new int[10];
        }

        #region CalibrationModel 변환

        public static CalibrationData FromModel(CalibrationModel m)
        {
            var d = new CalibrationData();
            CopyModelProperties(m, d);
            d.SyncArraysFromModel();
            return d;
        }

        public CalibrationModel ToModel()
        {
            SyncModelFromArrays();
            var m = new CalibrationModel();
            CopyModelProperties(this, m);
            return m;
        }

        /// <summary>Model 개별 CD 속성 → 배열 동기화</summary>
        public void SyncArraysFromModel()
        {
            HighCD = new int[] {
                HighCD_10000, HighCD_20000, HighCD_30000, HighCD_40000, HighCD_50000,
                HighCD_60000, HighCD_70000, HighCD_80000, HighCD_90000, HighCD_100000 };
            LowCD = new int[] {
                LowCD_2000, LowCD_5000, LowCD_8000, LowCD_10000, LowCD_15000,
                LowCD_20000, LowCD_25000, LowCD_30000, LowCD_35000, LowCD_40000 };
        }

        /// <summary>배열 → Model 개별 CD 속성 동기화</summary>
        public void SyncModelFromArrays()
        {
            if (HighCD != null && HighCD.Length >= 10)
            {
                HighCD_10000 = HighCD[0]; HighCD_20000 = HighCD[1]; HighCD_30000 = HighCD[2];
                HighCD_40000 = HighCD[3]; HighCD_50000 = HighCD[4]; HighCD_60000 = HighCD[5];
                HighCD_70000 = HighCD[6]; HighCD_80000 = HighCD[7]; HighCD_90000 = HighCD[8];
                HighCD_100000 = HighCD[9];
            }
            if (LowCD != null && LowCD.Length >= 10)
            {
                LowCD_2000 = LowCD[0]; LowCD_5000 = LowCD[1]; LowCD_8000 = LowCD[2];
                LowCD_10000 = LowCD[3]; LowCD_15000 = LowCD[4]; LowCD_20000 = LowCD[5];
                LowCD_25000 = LowCD[6]; LowCD_30000 = LowCD[7]; LowCD_35000 = LowCD[8];
                LowCD_40000 = LowCD[9];
            }
        }

        private static void CopyModelProperties(CalibrationModel src, CalibrationModel dst)
        {
            dst.HighCDZero = src.HighCDZero;
            dst.HighCD_10000 = src.HighCD_10000; dst.HighCD_20000 = src.HighCD_20000;
            dst.HighCD_30000 = src.HighCD_30000; dst.HighCD_40000 = src.HighCD_40000;
            dst.HighCD_50000 = src.HighCD_50000; dst.HighCD_60000 = src.HighCD_60000;
            dst.HighCD_70000 = src.HighCD_70000; dst.HighCD_80000 = src.HighCD_80000;
            dst.HighCD_90000 = src.HighCD_90000; dst.HighCD_100000 = src.HighCD_100000;
            dst.HighBaseExposure = src.HighBaseExposure;

            dst.HighZeroX = src.HighZeroX; dst.HighZeroY = src.HighZeroY;
            dst.HighAngleL1X = src.HighAngleL1X; dst.HighAngleL1Y = src.HighAngleL1Y;
            dst.HighAngleL2X = src.HighAngleL2X; dst.HighAngleL2Y = src.HighAngleL2Y;
            dst.HighAngleR1X = src.HighAngleR1X; dst.HighAngleR1Y = src.HighAngleR1Y;
            dst.HighAngleR2X = src.HighAngleR2X; dst.HighAngleR2Y = src.HighAngleR2Y;
            dst.HighAngleU1X = src.HighAngleU1X; dst.HighAngleU1Y = src.HighAngleU1Y;
            dst.HighAngleU2X = src.HighAngleU2X; dst.HighAngleU2Y = src.HighAngleU2Y;
            dst.HighAngleD1X = src.HighAngleD1X; dst.HighAngleD1Y = src.HighAngleD1Y;
            dst.HighAngleD2X = src.HighAngleD2X; dst.HighAngleD2Y = src.HighAngleD2Y;

            dst.LowCDZero = src.LowCDZero;
            dst.LowCD_2000 = src.LowCD_2000; dst.LowCD_5000 = src.LowCD_5000;
            dst.LowCD_8000 = src.LowCD_8000; dst.LowCD_10000 = src.LowCD_10000;
            dst.LowCD_15000 = src.LowCD_15000; dst.LowCD_20000 = src.LowCD_20000;
            dst.LowCD_25000 = src.LowCD_25000; dst.LowCD_30000 = src.LowCD_30000;
            dst.LowCD_35000 = src.LowCD_35000; dst.LowCD_40000 = src.LowCD_40000;
            dst.LowBaseExposure = src.LowBaseExposure;

            dst.LowZeroX = src.LowZeroX; dst.LowZeroY = src.LowZeroY;
            dst.LowShiftZeroX = src.LowShiftZeroX; dst.LowShiftZeroY = src.LowShiftZeroY;
            dst.LowAngleL1X = src.LowAngleL1X; dst.LowAngleL1Y = src.LowAngleL1Y;
            dst.LowAngleL2X = src.LowAngleL2X; dst.LowAngleL2Y = src.LowAngleL2Y;
            dst.LowAngleR1X = src.LowAngleR1X; dst.LowAngleR1Y = src.LowAngleR1Y;
            dst.LowAngleR2X = src.LowAngleR2X; dst.LowAngleR2Y = src.LowAngleR2Y;
            dst.LowAngleU1X = src.LowAngleU1X; dst.LowAngleU1Y = src.LowAngleU1Y;
            dst.LowAngleU2X = src.LowAngleU2X; dst.LowAngleU2Y = src.LowAngleU2Y;
            dst.LowAngleD1X = src.LowAngleD1X; dst.LowAngleD1Y = src.LowAngleD1Y;
            dst.LowAngleD2X = src.LowAngleD2X; dst.LowAngleD2Y = src.LowAngleD2Y;
        }

        #endregion

        #region 변환 메서드 — 픽셀 ↔ 각도

        public double GetPixelsPerDegreeHighLeft()
        {
            int diff = Math.Abs(HighZeroX - HighAngleL1X);
            return diff > 0 ? diff : 100;
        }

        public double GetPixelsPerDegreeHighRight()
        {
            int diff = Math.Abs(HighZeroX - HighAngleR1X);
            return diff > 0 ? diff : 100;
        }

        public double GetPixelsPerDegreeHighUp()
        {
            int diff = Math.Abs(HighZeroY - HighAngleU1Y);
            return diff > 0 ? diff : 100;
        }

        public double GetPixelsPerDegreeHighDown()
        {
            int diff = Math.Abs(HighZeroY - HighAngleD1Y);
            return diff > 0 ? diff : 100;
        }

        public double GetPixelsPerDegreeLowLeft()
        {
            int diff = Math.Abs(LowZeroX - LowAngleL1X);
            return diff > 0 ? diff : 100;
        }

        public double GetPixelsPerDegreeLowRight()
        {
            int diff = Math.Abs(LowZeroX - LowAngleR1X);
            return diff > 0 ? diff : 100;
        }

        public void PixelToAngleHigh(int pixelX, int pixelY, out double angleX, out double angleY)
        {
            double ppX = pixelX < HighZeroX ? GetPixelsPerDegreeHighLeft() : GetPixelsPerDegreeHighRight();
            double ppY = pixelY < HighZeroY ? GetPixelsPerDegreeHighUp() : GetPixelsPerDegreeHighDown();
            angleX = (pixelX - HighZeroX) / ppX;
            angleY = (pixelY - HighZeroY) / ppY;
        }

        public void PixelToAngleLow(int pixelX, int pixelY, out double angleX, out double angleY)
        {
            double ppX = pixelX < LowZeroX ? GetPixelsPerDegreeLowLeft() : GetPixelsPerDegreeLowRight();
            angleX = (pixelX - LowZeroX) / ppX;
            angleY = (pixelY - LowZeroY) / 100.0;
        }

        public void AngleToPixelHigh(double angleX, double angleY, out int pixelX, out int pixelY)
        {
            double ppX = angleX < 0 ? GetPixelsPerDegreeHighLeft() : GetPixelsPerDegreeHighRight();
            double ppY = angleY < 0 ? GetPixelsPerDegreeHighUp() : GetPixelsPerDegreeHighDown();
            pixelX = HighZeroX + (int)(angleX * ppX);
            pixelY = HighZeroY + (int)(angleY * ppY);
        }

        #endregion

        #region 변환 메서드 — 픽셀 → 광도 (cd)

        public int PixelToCandela(int pixelValue, bool isHighBeam,
            double currentExposure = 0, double baseExposure = 0)
        {
            if (baseExposure > 0 && currentExposure > 0 && currentExposure != baseExposure)
                pixelValue = (int)(pixelValue * (baseExposure / currentExposure));
            return PixelToCandelaCore(pixelValue, isHighBeam);
        }

        public int PixelToCandelaHigh(int pixelValue) { return PixelToCandela(pixelValue, true); }
        public int PixelToCandelaLow(int pixelValue) { return PixelToCandela(pixelValue, false); }

        private int PixelToCandelaCore(int pixelValue, bool isHighBeam)
        {
            int[] keys = isHighBeam ? HighCDKeys : LowCDKeys;
            int[] values = isHighBeam ? HighCD : LowCD;
            int zeroValue = isHighBeam ? HighCDZero : LowCDZero;

            int count = 0;
            int[] vk = new int[values.Length];
            int[] vv = new int[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] > 0) { vk[count] = keys[i]; vv[count] = values[i]; count++; }
            }
            if (count == 0) return pixelValue;

            pixelValue = Math.Max(0, pixelValue - zeroValue);

            if (pixelValue <= vv[0])
                return vv[0] == 0 ? 0 : (int)(pixelValue * ((double)vk[0] / vv[0]));
            if (pixelValue >= vv[count - 1])
                return vv[count - 1] == 0 ? vk[count - 1] : (int)(pixelValue * ((double)vk[count - 1] / vv[count - 1]));

            for (int i = 1; i < count; i++)
            {
                if (pixelValue <= vv[i])
                {
                    double span = (double)(vk[i] - vk[i - 1]) / (vv[i] - vv[i - 1]);
                    return vk[i - 1] + (int)((pixelValue - vv[i - 1]) * span);
                }
            }
            return pixelValue;
        }

        #endregion

        #region 변환 메서드 — 픽셀 → cm (구간 선형 보간)

        private static readonly double[] ANG_KEY = { 0.0, 174.5, 349.0 };

        private static double CalcDirection(int inputPixel, int[] angleVal, bool leftOrUp)
        {
            if (inputPixel == angleVal[0]) return 0;

            double[] span = new double[2];
            for (int i = 0; i < 2; i++)
            {
                double keyDiff = ANG_KEY[i + 1] - ANG_KEY[i];
                double valDiff = Math.Abs((double)(angleVal[i + 1] - angleVal[i]));
                span[i] = valDiff > 0 ? keyDiff / valDiff : 0;
            }

            double result;
            if (leftOrUp)
            {
                if (inputPixel <= angleVal[0] && inputPixel > angleVal[1])
                    result = (angleVal[0] - inputPixel) * span[0] + ANG_KEY[0];
                else
                    result = (angleVal[1] - inputPixel) * span[1] + ANG_KEY[1];
            }
            else
            {
                if (inputPixel >= angleVal[0] && inputPixel < angleVal[1])
                    result = (inputPixel - angleVal[0]) * span[0] + ANG_KEY[0];
                else
                    result = (inputPixel - angleVal[1]) * span[1] + ANG_KEY[1];
            }

            return result != 0 ? result / 10.0 : 0;
        }

        public void PixelToCmHigh(int pixelX, int pixelY, out double cmX, out double cmY)
        {
            cmX = pixelX <= HighZeroX
                ? -CalcDirection(pixelX, new[] { HighZeroX, HighAngleL1X, HighAngleL2X }, true)
                :  CalcDirection(pixelX, new[] { HighZeroX, HighAngleR1X, HighAngleR2X }, false);
            cmY = pixelY <= HighZeroY
                ?  CalcDirection(pixelY, new[] { HighZeroY, HighAngleU1Y, HighAngleU2Y }, true)
                : -CalcDirection(pixelY, new[] { HighZeroY, HighAngleD1Y, HighAngleD2Y }, false);
        }

        public void PixelToCmLow(int pixelX, int pixelY, out double cmX, out double cmY)
        {
            cmX = pixelX <= LowZeroX
                ? -CalcDirection(pixelX, new[] { LowZeroX, LowAngleL1X, LowAngleL2X }, true)
                :  CalcDirection(pixelX, new[] { LowZeroX, LowAngleR1X, LowAngleR2X }, false);
            cmY = pixelY <= LowZeroY
                ?  CalcDirection(pixelY, new[] { LowZeroY, LowAngleU1Y, LowAngleU2Y }, true)
                : -CalcDirection(pixelY, new[] { LowZeroY, LowAngleD1Y, LowAngleD2Y }, false);
        }

        public void PixelToCm(int pixelX, int pixelY, bool isHighBeam, out double cmX, out double cmY)
        {
            if (isHighBeam) PixelToCmHigh(pixelX, pixelY, out cmX, out cmY);
            else            PixelToCmLow(pixelX, pixelY, out cmX, out cmY);
        }

        #endregion

        #region 기본값 / 복사

        public static CalibrationData CreateDefault(int imageWidth = 1280, int imageHeight = 960)
        {
            int cx = imageWidth / 2, cy = imageHeight / 2, ppd = 100;
            var d = new CalibrationData();
            d.HighZeroX = cx; d.HighZeroY = cy;
            d.HighAngleL1X = cx - ppd; d.HighAngleL1Y = cy;
            d.HighAngleL2X = cx - ppd * 2; d.HighAngleL2Y = cy;
            d.HighAngleR1X = cx + ppd; d.HighAngleR1Y = cy;
            d.HighAngleR2X = cx + ppd * 2; d.HighAngleR2Y = cy;
            d.HighAngleU1X = cx; d.HighAngleU1Y = cy - ppd;
            d.HighAngleU2X = cx; d.HighAngleU2Y = cy - ppd * 2;
            d.HighAngleD1X = cx; d.HighAngleD1Y = cy + ppd;
            d.HighAngleD2X = cx; d.HighAngleD2Y = cy + ppd * 2;

            d.LowZeroX = cx; d.LowZeroY = cy;
            d.LowShiftZeroX = cx; d.LowShiftZeroY = cy;
            d.LowAngleL1X = cx - ppd; d.LowAngleL1Y = cy;
            d.LowAngleL2X = cx - ppd * 2; d.LowAngleL2Y = cy;
            d.LowAngleR1X = cx + ppd; d.LowAngleR1Y = cy;
            d.LowAngleR2X = cx + ppd * 2; d.LowAngleR2Y = cy;
            return d;
        }

        public void CopyTo(CalibrationData target)
        {
            if (target == null) return;
            CopyModelProperties(this, target);
            if (HighCD != null) target.HighCD = (int[])HighCD.Clone();
            if (LowCD != null) target.LowCD = (int[])LowCD.Clone();
        }

        #endregion
    }
}
