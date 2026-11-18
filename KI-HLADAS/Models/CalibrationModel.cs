namespace KI_HLADAS.Models
{
    /// <summary>
    /// Calibration DB 모델 — CALIBRATION 테이블과 1:1 매칭
    /// </summary>
    public class CalibrationModel
    {
        #region High Beam — 광도 (CD)

        public int HighCDZero { get; set; }
        public int HighCD_10000 { get; set; }
        public int HighCD_20000 { get; set; }
        public int HighCD_30000 { get; set; }
        public int HighCD_40000 { get; set; }
        public int HighCD_50000 { get; set; }
        public int HighCD_60000 { get; set; }
        public int HighCD_70000 { get; set; }
        public int HighCD_80000 { get; set; }
        public int HighCD_90000 { get; set; }
        public int HighCD_100000 { get; set; }
        public double HighBaseExposure { get; set; }

        #endregion

        #region High Beam — 각도 (ANGLE)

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

        #endregion

        #region Low Beam — 광도 (CD)

        public int LowCDZero { get; set; }
        public int LowCD_2000 { get; set; }
        public int LowCD_5000 { get; set; }
        public int LowCD_8000 { get; set; }
        public int LowCD_10000 { get; set; }
        public int LowCD_15000 { get; set; }
        public int LowCD_20000 { get; set; }
        public int LowCD_25000 { get; set; }
        public int LowCD_30000 { get; set; }
        public int LowCD_35000 { get; set; }
        public int LowCD_40000 { get; set; }
        public double LowBaseExposure { get; set; }

        #endregion

        #region Low Beam — 각도 (ANGLE)

        public int LowZeroX { get; set; }
        public int LowZeroY { get; set; }
        public int LowShiftZeroX { get; set; }
        public int LowShiftZeroY { get; set; }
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

        #endregion
    }
}
