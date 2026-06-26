using System;
using System.IO;
using HLT.Framework.Helpers;

namespace HLT.Framework.Models
{
    /// <summary>캘리브레이션 데이터 — 픽셀-각도/광도 변환 기준</summary>
    public class CalibrationData
    {
        #region High Beam Calibration

        public int HighZeroX { get; set; }
        public int HighZeroY { get; set; }

        public int HighAngleL1X { get; set; }
        public int HighAngleL1Y { get; set; }
        public int HighAngleL2X { get; set; }
        public int HighAngleL2Y { get; set; }

        public int HighAngleR1X { get; set; }
        public int HighAngleR1Y { get; set; }
        public int HighAngleR2X { get; set; }
        public int HighAngleR2Y { get; set; }

        public int HighAngleU1X { get; set; }
        public int HighAngleU1Y { get; set; }
        public int HighAngleU2X { get; set; }
        public int HighAngleU2Y { get; set; }

        public int HighAngleD1X { get; set; }
        public int HighAngleD1Y { get; set; }
        public int HighAngleD2X { get; set; }
        public int HighAngleD2Y { get; set; }

        public int[] HighCD { get; set; }
        public int HighCDZero { get; set; }

        #endregion

        #region Low Beam Calibration

        public int LowZeroX { get; set; }
        public int LowZeroY { get; set; }

        public int LowAngleL1X { get; set; }
        public int LowAngleL1Y { get; set; }
        public int LowAngleL2X { get; set; }
        public int LowAngleL2Y { get; set; }

        public int LowAngleR1X { get; set; }
        public int LowAngleR1Y { get; set; }
        public int LowAngleR2X { get; set; }
        public int LowAngleR2Y { get; set; }

        public int LowAngleU1X { get; set; }
        public int LowAngleU1Y { get; set; }
        public int LowAngleU2X { get; set; }
        public int LowAngleU2Y { get; set; }

        public int LowAngleD1X { get; set; }
        public int LowAngleD1Y { get; set; }
        public int LowAngleD2X { get; set; }
        public int LowAngleD2Y { get; set; }

        public int[] LowCD { get; set; }
        public int LowCDZero { get; set; }
        public int LowCD2000 { get; set; }
        public int LowCD5000 { get; set; }
        public int LowCD8000 { get; set; }
        public int LowCD10000 { get; set; }
        public int LowCD15000 { get; set; }

        #endregion

        public int[] HighCDKeys { get; set; }
        public int[] LowCDKeys { get; set; }

        public CalibrationData()
        {
            HighZeroX = 640;
            HighZeroY = 480;
            LowZeroX = 640;
            LowZeroY = 480;
            HighCD = new int[10];
            LowCD = new int[10];
            HighCDKeys = new int[] { 10000, 20000, 30000, 40000, 50000, 60000, 70000, 80000, 90000, 100000 };
            LowCDKeys = new int[] { 2000, 5000, 8000, 10000, 15000, 20000, 25000, 30000, 35000, 40000 };
        }

        #region 변환 메서드

        /// <summary>상향등 좌측 1도당 픽셀 수</summary>
        public double GetPixelsPerDegreeHighLeft()
        {
            int diff = Math.Abs(HighZeroX - HighAngleL1X);
            return diff > 0 ? diff : 100;
        }

        /// <summary>상향등 우측 1도당 픽셀 수</summary>
        public double GetPixelsPerDegreeHighRight()
        {
            int diff = Math.Abs(HighZeroX - HighAngleR1X);
            return diff > 0 ? diff : 100;
        }

        /// <summary>상향등 상방 1도당 픽셀 수</summary>
        public double GetPixelsPerDegreeHighUp()
        {
            int diff = Math.Abs(HighZeroY - HighAngleU1Y);
            return diff > 0 ? diff : 100;
        }

        /// <summary>상향등 하방 1도당 픽셀 수</summary>
        public double GetPixelsPerDegreeHighDown()
        {
            int diff = Math.Abs(HighZeroY - HighAngleD1Y);
            return diff > 0 ? diff : 100;
        }

        /// <summary>하향등 좌측 1도당 픽셀 수</summary>
        public double GetPixelsPerDegreeLowLeft()
        {
            int diff = Math.Abs(LowZeroX - LowAngleL1X);
            return diff > 0 ? diff : 100;
        }

        /// <summary>하향등 우측 1도당 픽셀 수</summary>
        public double GetPixelsPerDegreeLowRight()
        {
            int diff = Math.Abs(LowZeroX - LowAngleR1X);
            return diff > 0 ? diff : 100;
        }

        /// <summary>픽셀 좌표를 각도로 변환 — 상향등 기준</summary>
        public void PixelToAngleHigh(int pixelX, int pixelY, out double angleX, out double angleY)
        {
            double pixelsPerDegreeX = pixelX < HighZeroX ? GetPixelsPerDegreeHighLeft() : GetPixelsPerDegreeHighRight();
            double pixelsPerDegreeY = pixelY < HighZeroY ? GetPixelsPerDegreeHighUp() : GetPixelsPerDegreeHighDown();

            angleX = (pixelX - HighZeroX) / pixelsPerDegreeX;
            angleY = (pixelY - HighZeroY) / pixelsPerDegreeY;
        }

        /// <summary>픽셀 좌표를 각도로 변환 — 하향등 기준</summary>
        public void PixelToAngleLow(int pixelX, int pixelY, out double angleX, out double angleY)
        {
            double pixelsPerDegreeX = pixelX < LowZeroX ? GetPixelsPerDegreeLowLeft() : GetPixelsPerDegreeLowRight();
            double pixelsPerDegreeY = 100;

            angleX = (pixelX - LowZeroX) / pixelsPerDegreeX;
            angleY = (pixelY - LowZeroY) / pixelsPerDegreeY;
        }

        /// <summary>각도를 픽셀 좌표로 변환 — 상향등 기준</summary>
        public void AngleToPixelHigh(double angleX, double angleY, out int pixelX, out int pixelY)
        {
            double pixelsPerDegreeX = angleX < 0 ? GetPixelsPerDegreeHighLeft() : GetPixelsPerDegreeHighRight();
            double pixelsPerDegreeY = angleY < 0 ? GetPixelsPerDegreeHighUp() : GetPixelsPerDegreeHighDown();

            pixelX = HighZeroX + (int)(angleX * pixelsPerDegreeX);
            pixelY = HighZeroY + (int)(angleY * pixelsPerDegreeY);
        }

        #endregion

        /// <summary>픽셀 밝기값을 광도(cd)로 변환 — 보간 방식</summary>
        public int PixelToCandela(int pixelValue, bool isHighBeam)
        {
            int[] keys = isHighBeam ? HighCDKeys : LowCDKeys;
            int[] values = isHighBeam ? HighCD : LowCD;
            int zeroValue = isHighBeam ? HighCDZero : LowCDZero;

            int count = 0;
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] > 0) count++;
                else break;
            }

            if (count == 0) return pixelValue;

            pixelValue = Math.Max(0, pixelValue - zeroValue);

            if (pixelValue <= values[0])
            {
                if (values[0] == 0) return 0;
                return (int)(pixelValue * ((double)keys[0] / values[0]));
            }
            else if (pixelValue >= values[count - 1])
            {
                if (values[count - 1] == 0) return keys[count - 1];
                return (int)(pixelValue * ((double)keys[count - 1] / values[count - 1]));
            }

            for (int i = 1; i < count; i++)
            {
                if (pixelValue <= values[i])
                {
                    double span = (double)(keys[i] - keys[i - 1]) / (values[i] - values[i - 1]);
                    return keys[i - 1] + (int)((pixelValue - values[i - 1]) * span);
                }
            }

            return pixelValue;
        }

        /// <summary>상향등 픽셀값 → 광도 변환</summary>
        public int PixelToCandelaHigh(int pixelValue)
        {
            return PixelToCandela(pixelValue, true);
        }

        /// <summary>하향등 픽셀값 → 광도 변환</summary>
        public int PixelToCandelaLow(int pixelValue)
        {
            return PixelToCandela(pixelValue, false);
        }

        /// <summary>현재 데이터를 대상 객체에 복사</summary>
        public void CopyTo(CalibrationData target)
        {
            target.HighZeroX = HighZeroX;
            target.HighZeroY = HighZeroY;
            target.HighAngleL1X = HighAngleL1X;
            target.HighAngleL1Y = HighAngleL1Y;
            target.HighAngleL2X = HighAngleL2X;
            target.HighAngleL2Y = HighAngleL2Y;
            target.HighAngleR1X = HighAngleR1X;
            target.HighAngleR1Y = HighAngleR1Y;
            target.HighAngleR2X = HighAngleR2X;
            target.HighAngleR2Y = HighAngleR2Y;
            target.HighAngleU1X = HighAngleU1X;
            target.HighAngleU1Y = HighAngleU1Y;
            target.HighAngleU2X = HighAngleU2X;
            target.HighAngleU2Y = HighAngleU2Y;
            target.HighAngleD1X = HighAngleD1X;
            target.HighAngleD1Y = HighAngleD1Y;
            target.HighAngleD2X = HighAngleD2X;
            target.HighAngleD2Y = HighAngleD2Y;
            target.HighCDZero = HighCDZero;
            Array.Copy(HighCD, target.HighCD, HighCD.Length);

            target.LowZeroX = LowZeroX;
            target.LowZeroY = LowZeroY;
            target.LowAngleL1X = LowAngleL1X;
            target.LowAngleL1Y = LowAngleL1Y;
            target.LowAngleL2X = LowAngleL2X;
            target.LowAngleL2Y = LowAngleL2Y;
            target.LowAngleR1X = LowAngleR1X;
            target.LowAngleR1Y = LowAngleR1Y;
            target.LowAngleR2X = LowAngleR2X;
            target.LowAngleR2Y = LowAngleR2Y;
            target.LowAngleU1X = LowAngleU1X;
            target.LowAngleU1Y = LowAngleU1Y;
            target.LowAngleU2X = LowAngleU2X;
            target.LowAngleU2Y = LowAngleU2Y;
            target.LowAngleD1X = LowAngleD1X;
            target.LowAngleD1Y = LowAngleD1Y;
            target.LowAngleD2X = LowAngleD2X;
            target.LowAngleD2Y = LowAngleD2Y;
            target.LowCDZero = LowCDZero;
            target.LowCD2000 = LowCD2000;
            target.LowCD5000 = LowCD5000;
            target.LowCD8000 = LowCD8000;
            target.LowCD10000 = LowCD10000;
            target.LowCD15000 = LowCD15000;
            Array.Copy(LowCD, target.LowCD, LowCD.Length);

            Array.Copy(HighCDKeys, target.HighCDKeys, HighCDKeys.Length);
            Array.Copy(LowCDKeys, target.LowCDKeys, LowCDKeys.Length);
        }

        #region 기본값 생성

        /// <summary>기본값 캘리브레이션 데이터 생성</summary>
        public static CalibrationData CreateDefault(int imageWidth = 1280, int imageHeight = 960)
        {
            int centerX = imageWidth / 2;
            int centerY = imageHeight / 2;
            int pixelsPerDegree = 100;

            var data = new CalibrationData();
            data.HighZeroX = centerX;
            data.HighZeroY = centerY;
            data.HighAngleL1X = centerX - pixelsPerDegree;
            data.HighAngleL1Y = centerY;
            data.HighAngleL2X = centerX - pixelsPerDegree * 2;
            data.HighAngleL2Y = centerY;
            data.HighAngleR1X = centerX + pixelsPerDegree;
            data.HighAngleR1Y = centerY;
            data.HighAngleR2X = centerX + pixelsPerDegree * 2;
            data.HighAngleR2Y = centerY;
            data.HighAngleU1X = centerX;
            data.HighAngleU1Y = centerY - pixelsPerDegree;
            data.HighAngleU2X = centerX;
            data.HighAngleU2Y = centerY - pixelsPerDegree * 2;
            data.HighAngleD1X = centerX;
            data.HighAngleD1Y = centerY + pixelsPerDegree;
            data.HighAngleD2X = centerX;
            data.HighAngleD2Y = centerY + pixelsPerDegree * 2;

            data.LowZeroX = centerX;
            data.LowZeroY = centerY;
            data.LowAngleL1X = centerX - pixelsPerDegree;
            data.LowAngleL1Y = centerY;
            data.LowAngleL2X = centerX - pixelsPerDegree * 2;
            data.LowAngleL2Y = centerY;
            data.LowAngleR1X = centerX + pixelsPerDegree;
            data.LowAngleR1Y = centerY;
            data.LowAngleR2X = centerX + pixelsPerDegree * 2;
            data.LowAngleR2Y = centerY;

            return data;
        }

        #endregion

        #region INI 파일 로드/저장

        /// <summary>INI 파일에서 캘리브레이션 데이터 로드</summary>
        public static CalibrationData LoadFromIni(string filePath)
        {
            if (!File.Exists(filePath))
            {
                IniFileHelper.CreateDefaultCalibrationFile(filePath);
            }

            var data = new CalibrationData();

            data.HighCDZero = IniFileHelper.ReadInt("HIGH_CD", "ZERO", filePath, 10);
            data.HighCD[0] = IniFileHelper.ReadInt("HIGH_CD", "10000", filePath);
            data.HighCD[1] = IniFileHelper.ReadInt("HIGH_CD", "20000", filePath);
            data.HighCD[2] = IniFileHelper.ReadInt("HIGH_CD", "30000", filePath);
            data.HighCD[3] = IniFileHelper.ReadInt("HIGH_CD", "40000", filePath);
            data.HighCD[4] = IniFileHelper.ReadInt("HIGH_CD", "50000", filePath);
            data.HighCD[5] = IniFileHelper.ReadInt("HIGH_CD", "60000", filePath);
            data.HighCD[6] = IniFileHelper.ReadInt("HIGH_CD", "70000", filePath);
            data.HighCD[7] = IniFileHelper.ReadInt("HIGH_CD", "80000", filePath);
            data.HighCD[8] = IniFileHelper.ReadInt("HIGH_CD", "90000", filePath);
            data.HighCD[9] = IniFileHelper.ReadInt("HIGH_CD", "100000", filePath);

            data.HighZeroX = IniFileHelper.ReadInt("HIGH_ANGLE", "ZEROX", filePath, 640);
            data.HighZeroY = IniFileHelper.ReadInt("HIGH_ANGLE", "ZEROY", filePath, 480);
            data.HighAngleL1X = IniFileHelper.ReadInt("HIGH_ANGLE", "LEFT1_X", filePath);
            data.HighAngleL1Y = IniFileHelper.ReadInt("HIGH_ANGLE", "LEFT1_Y", filePath);
            data.HighAngleL2X = IniFileHelper.ReadInt("HIGH_ANGLE", "LEFT2_X", filePath);
            data.HighAngleL2Y = IniFileHelper.ReadInt("HIGH_ANGLE", "LEFT2_Y", filePath);
            data.HighAngleR1X = IniFileHelper.ReadInt("HIGH_ANGLE", "RIGHT1_X", filePath);
            data.HighAngleR1Y = IniFileHelper.ReadInt("HIGH_ANGLE", "RIGHT1_Y", filePath);
            data.HighAngleR2X = IniFileHelper.ReadInt("HIGH_ANGLE", "RIGHT2_X", filePath);
            data.HighAngleR2Y = IniFileHelper.ReadInt("HIGH_ANGLE", "RIGHT2_Y", filePath);
            data.HighAngleU1X = IniFileHelper.ReadInt("HIGH_ANGLE", "UP1_X", filePath);
            data.HighAngleU1Y = IniFileHelper.ReadInt("HIGH_ANGLE", "UP1_Y", filePath);
            data.HighAngleU2X = IniFileHelper.ReadInt("HIGH_ANGLE", "UP2_X", filePath);
            data.HighAngleU2Y = IniFileHelper.ReadInt("HIGH_ANGLE", "UP2_Y", filePath);
            data.HighAngleD1X = IniFileHelper.ReadInt("HIGH_ANGLE", "DOWN1_X", filePath);
            data.HighAngleD1Y = IniFileHelper.ReadInt("HIGH_ANGLE", "DOWN1_Y", filePath);
            data.HighAngleD2X = IniFileHelper.ReadInt("HIGH_ANGLE", "DOWN2_X", filePath);
            data.HighAngleD2Y = IniFileHelper.ReadInt("HIGH_ANGLE", "DOWN2_Y", filePath);

            data.LowCDZero = IniFileHelper.ReadInt("LOW_CD", "ZERO", filePath, 5);
            data.LowCD[0] = IniFileHelper.ReadInt("LOW_CD", "2000", filePath);
            data.LowCD[1] = IniFileHelper.ReadInt("LOW_CD", "5000", filePath);
            data.LowCD[2] = IniFileHelper.ReadInt("LOW_CD", "8000", filePath);
            data.LowCD[3] = IniFileHelper.ReadInt("LOW_CD", "10000", filePath);
            data.LowCD[4] = IniFileHelper.ReadInt("LOW_CD", "15000", filePath);
            data.LowCD[5] = IniFileHelper.ReadInt("LOW_CD", "20000", filePath);
            data.LowCD[6] = IniFileHelper.ReadInt("LOW_CD", "25000", filePath);
            data.LowCD[7] = IniFileHelper.ReadInt("LOW_CD", "30000", filePath);
            data.LowCD[8] = IniFileHelper.ReadInt("LOW_CD", "35000", filePath);
            data.LowCD[9] = IniFileHelper.ReadInt("LOW_CD", "40000", filePath);

            data.LowZeroX = IniFileHelper.ReadInt("LOW_ANGLE", "ZEROX", filePath, 640);
            data.LowZeroY = IniFileHelper.ReadInt("LOW_ANGLE", "ZEROY", filePath, 512);
            data.LowAngleL1X = IniFileHelper.ReadInt("LOW_ANGLE", "LEFT1_X", filePath);
            data.LowAngleL1Y = IniFileHelper.ReadInt("LOW_ANGLE", "LEFT1_Y", filePath);
            data.LowAngleL2X = IniFileHelper.ReadInt("LOW_ANGLE", "LEFT2_X", filePath);
            data.LowAngleL2Y = IniFileHelper.ReadInt("LOW_ANGLE", "LEFT2_Y", filePath);
            data.LowAngleR1X = IniFileHelper.ReadInt("LOW_ANGLE", "RIGHT1_X", filePath);
            data.LowAngleR1Y = IniFileHelper.ReadInt("LOW_ANGLE", "RIGHT1_Y", filePath);
            data.LowAngleR2X = IniFileHelper.ReadInt("LOW_ANGLE", "RIGHT2_X", filePath);
            data.LowAngleR2Y = IniFileHelper.ReadInt("LOW_ANGLE", "RIGHT2_Y", filePath);
            data.LowAngleU1X = IniFileHelper.ReadInt("LOW_ANGLE", "UP1_X", filePath);
            data.LowAngleU1Y = IniFileHelper.ReadInt("LOW_ANGLE", "UP1_Y", filePath);
            data.LowAngleU2X = IniFileHelper.ReadInt("LOW_ANGLE", "UP2_X", filePath);
            data.LowAngleU2Y = IniFileHelper.ReadInt("LOW_ANGLE", "UP2_Y", filePath);
            data.LowAngleD1X = IniFileHelper.ReadInt("LOW_ANGLE", "DOWN1_X", filePath);
            data.LowAngleD1Y = IniFileHelper.ReadInt("LOW_ANGLE", "DOWN1_Y", filePath);
            data.LowAngleD2X = IniFileHelper.ReadInt("LOW_ANGLE", "DOWN2_X", filePath);
            data.LowAngleD2Y = IniFileHelper.ReadInt("LOW_ANGLE", "DOWN2_Y", filePath);

            return data;
        }

        /// <summary>상향등 캘리브레이션을 INI 파일에 저장</summary>
        public void SaveHighToIni(string filePath)
        {
            IniFileHelper.WriteInt("HIGH_CD", "ZERO", HighCDZero, filePath);
            for (int i = 0; i < 10; i++)
                IniFileHelper.WriteInt("HIGH_CD", HighCDKeys[i].ToString(), HighCD[i], filePath);

            IniFileHelper.WriteInt("HIGH_ANGLE", "ZEROX", HighZeroX, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "ZEROY", HighZeroY, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "LEFT1_X", HighAngleL1X, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "LEFT1_Y", HighAngleL1Y, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "LEFT2_X", HighAngleL2X, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "LEFT2_Y", HighAngleL2Y, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "RIGHT1_X", HighAngleR1X, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "RIGHT1_Y", HighAngleR1Y, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "RIGHT2_X", HighAngleR2X, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "RIGHT2_Y", HighAngleR2Y, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "UP1_X", HighAngleU1X, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "UP1_Y", HighAngleU1Y, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "UP2_X", HighAngleU2X, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "UP2_Y", HighAngleU2Y, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "DOWN1_X", HighAngleD1X, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "DOWN1_Y", HighAngleD1Y, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "DOWN2_X", HighAngleD2X, filePath);
            IniFileHelper.WriteInt("HIGH_ANGLE", "DOWN2_Y", HighAngleD2Y, filePath);
        }

        /// <summary>하향등 캘리브레이션을 INI 파일에 저장</summary>
        public void SaveLowToIni(string filePath)
        {
            IniFileHelper.WriteInt("LOW_CD", "ZERO", LowCDZero, filePath);
            for (int i = 0; i < 10; i++)
                IniFileHelper.WriteInt("LOW_CD", LowCDKeys[i].ToString(), LowCD[i], filePath);

            IniFileHelper.WriteInt("LOW_ANGLE", "ZEROX", LowZeroX, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "ZEROY", LowZeroY, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "LEFT1_X", LowAngleL1X, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "LEFT1_Y", LowAngleL1Y, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "LEFT2_X", LowAngleL2X, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "LEFT2_Y", LowAngleL2Y, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "RIGHT1_X", LowAngleR1X, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "RIGHT1_Y", LowAngleR1Y, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "RIGHT2_X", LowAngleR2X, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "RIGHT2_Y", LowAngleR2Y, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "UP1_X", LowAngleU1X, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "UP1_Y", LowAngleU1Y, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "UP2_X", LowAngleU2X, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "UP2_Y", LowAngleU2Y, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "DOWN1_X", LowAngleD1X, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "DOWN1_Y", LowAngleD1Y, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "DOWN2_X", LowAngleD2X, filePath);
            IniFileHelper.WriteInt("LOW_ANGLE", "DOWN2_Y", LowAngleD2Y, filePath);
        }

        /// <summary>전체 캘리브레이션을 INI 파일에 저장</summary>
        public void SaveToIni(string filePath)
        {
            SaveHighToIni(filePath);
            SaveLowToIni(filePath);
        }

        #endregion
    }
}
