using System.Data.OleDb;
using KI_HLADAS.Models;

namespace KI_HLADAS.Repositories
{
    public class CalibrationRepository : BaseRepository
    {
        public CalibrationRepository(string mdbPath) : base(mdbPath)
        {
            EnsureTable("CALIBRATION", SqlCreateTable);
        }

        public CalibrationModel Load()
        {
            return QuerySingle("SELECT * FROM CALIBRATION WHERE ID=1", ReadRow)
                ?? CreateAndInsertDefault();
        }

        public void Save(CalibrationModel m)
        {
            if (Exists())
                Update(m);
            else
                Insert(m);
        }

        public void SaveHigh(CalibrationModel m)
        {
            if (!Exists()) { Insert(m); return; }
            Execute(SqlUpdateHigh,
                P(m.HighCDZero), P(m.HighCD_10000), P(m.HighCD_20000), P(m.HighCD_30000),
                P(m.HighCD_40000), P(m.HighCD_50000), P(m.HighCD_60000), P(m.HighCD_70000),
                P(m.HighCD_80000), P(m.HighCD_90000), P(m.HighCD_100000), P(m.HighBaseExposure),
                P(m.HighZeroX), P(m.HighZeroY),
                P(m.HighAngleL1X), P(m.HighAngleL1Y), P(m.HighAngleL2X), P(m.HighAngleL2Y),
                P(m.HighAngleR1X), P(m.HighAngleR1Y), P(m.HighAngleR2X), P(m.HighAngleR2Y),
                P(m.HighAngleU1X), P(m.HighAngleU1Y), P(m.HighAngleU2X), P(m.HighAngleU2Y),
                P(m.HighAngleD1X), P(m.HighAngleD1Y), P(m.HighAngleD2X), P(m.HighAngleD2Y));
        }

        public void SaveLow(CalibrationModel m)
        {
            if (!Exists()) { Insert(m); return; }
            Execute(SqlUpdateLow,
                P(m.LowCDZero), P(m.LowCD_2000), P(m.LowCD_5000), P(m.LowCD_8000),
                P(m.LowCD_10000), P(m.LowCD_15000), P(m.LowCD_20000), P(m.LowCD_25000),
                P(m.LowCD_30000), P(m.LowCD_35000), P(m.LowCD_40000), P(m.LowBaseExposure),
                P(m.LowZeroX), P(m.LowZeroY), P(m.LowShiftZeroX), P(m.LowShiftZeroY),
                P(m.LowAngleL1X), P(m.LowAngleL1Y), P(m.LowAngleL2X), P(m.LowAngleL2Y),
                P(m.LowAngleR1X), P(m.LowAngleR1Y), P(m.LowAngleR2X), P(m.LowAngleR2Y),
                P(m.LowAngleU1X), P(m.LowAngleU1Y), P(m.LowAngleU2X), P(m.LowAngleU2Y),
                P(m.LowAngleD1X), P(m.LowAngleD1Y), P(m.LowAngleD2X), P(m.LowAngleD2Y));
        }

        #region Private

        private bool Exists()
        {
            var rows = Query("SELECT ID FROM CALIBRATION WHERE ID=1",
                r => GetInt(r, "ID"));
            return rows.Count > 0;
        }

        private CalibrationModel CreateAndInsertDefault()
        {
            var m = DefaultModel();
            Insert(m);
            return m;
        }

        private void Insert(CalibrationModel m)
        {
            Execute(SqlInsert,
                P(m.HighCDZero), P(m.HighCD_10000), P(m.HighCD_20000), P(m.HighCD_30000),
                P(m.HighCD_40000), P(m.HighCD_50000), P(m.HighCD_60000), P(m.HighCD_70000),
                P(m.HighCD_80000), P(m.HighCD_90000), P(m.HighCD_100000), P(m.HighBaseExposure),
                P(m.HighZeroX), P(m.HighZeroY),
                P(m.HighAngleL1X), P(m.HighAngleL1Y), P(m.HighAngleL2X), P(m.HighAngleL2Y),
                P(m.HighAngleR1X), P(m.HighAngleR1Y), P(m.HighAngleR2X), P(m.HighAngleR2Y),
                P(m.HighAngleU1X), P(m.HighAngleU1Y), P(m.HighAngleU2X), P(m.HighAngleU2Y),
                P(m.HighAngleD1X), P(m.HighAngleD1Y), P(m.HighAngleD2X), P(m.HighAngleD2Y),
                P(m.LowCDZero), P(m.LowCD_2000), P(m.LowCD_5000), P(m.LowCD_8000),
                P(m.LowCD_10000), P(m.LowCD_15000), P(m.LowCD_20000), P(m.LowCD_25000),
                P(m.LowCD_30000), P(m.LowCD_35000), P(m.LowCD_40000), P(m.LowBaseExposure),
                P(m.LowZeroX), P(m.LowZeroY), P(m.LowShiftZeroX), P(m.LowShiftZeroY),
                P(m.LowAngleL1X), P(m.LowAngleL1Y), P(m.LowAngleL2X), P(m.LowAngleL2Y),
                P(m.LowAngleR1X), P(m.LowAngleR1Y), P(m.LowAngleR2X), P(m.LowAngleR2Y),
                P(m.LowAngleU1X), P(m.LowAngleU1Y), P(m.LowAngleU2X), P(m.LowAngleU2Y),
                P(m.LowAngleD1X), P(m.LowAngleD1Y), P(m.LowAngleD2X), P(m.LowAngleD2Y));
        }

        private void Update(CalibrationModel m)
        {
            Execute(SqlUpdate,
                P(m.HighCDZero), P(m.HighCD_10000), P(m.HighCD_20000), P(m.HighCD_30000),
                P(m.HighCD_40000), P(m.HighCD_50000), P(m.HighCD_60000), P(m.HighCD_70000),
                P(m.HighCD_80000), P(m.HighCD_90000), P(m.HighCD_100000), P(m.HighBaseExposure),
                P(m.HighZeroX), P(m.HighZeroY),
                P(m.HighAngleL1X), P(m.HighAngleL1Y), P(m.HighAngleL2X), P(m.HighAngleL2Y),
                P(m.HighAngleR1X), P(m.HighAngleR1Y), P(m.HighAngleR2X), P(m.HighAngleR2Y),
                P(m.HighAngleU1X), P(m.HighAngleU1Y), P(m.HighAngleU2X), P(m.HighAngleU2Y),
                P(m.HighAngleD1X), P(m.HighAngleD1Y), P(m.HighAngleD2X), P(m.HighAngleD2Y),
                P(m.LowCDZero), P(m.LowCD_2000), P(m.LowCD_5000), P(m.LowCD_8000),
                P(m.LowCD_10000), P(m.LowCD_15000), P(m.LowCD_20000), P(m.LowCD_25000),
                P(m.LowCD_30000), P(m.LowCD_35000), P(m.LowCD_40000), P(m.LowBaseExposure),
                P(m.LowZeroX), P(m.LowZeroY), P(m.LowShiftZeroX), P(m.LowShiftZeroY),
                P(m.LowAngleL1X), P(m.LowAngleL1Y), P(m.LowAngleL2X), P(m.LowAngleL2Y),
                P(m.LowAngleR1X), P(m.LowAngleR1Y), P(m.LowAngleR2X), P(m.LowAngleR2Y),
                P(m.LowAngleU1X), P(m.LowAngleU1Y), P(m.LowAngleU2X), P(m.LowAngleU2Y),
                P(m.LowAngleD1X), P(m.LowAngleD1Y), P(m.LowAngleD2X), P(m.LowAngleD2Y));
        }

        /// <summary>
        /// 현재 Calibration.ini 데이터를 기반으로 한 기본값 (정도검사 데이터)
        /// </summary>
        private static CalibrationModel DefaultModel()
        {
            return new CalibrationModel
            {
                // HIGH_CD — 정도검사 측정값
                HighCDZero = 0,
                HighCD_10000 = 148, HighCD_20000 = 1491, HighCD_30000 = 2877,
                HighCD_40000 = 4218, HighCD_50000 = 5695, HighCD_60000 = 0,
                HighCD_70000 = 8558, HighCD_80000 = 0, HighCD_90000 = 0,
                HighCD_100000 = 11675,
                HighBaseExposure = 0.00,

                // HIGH_ANGLE — 정도검사 측정값
                HighZeroX = 639, HighZeroY = 494,
                HighAngleL1X = 602, HighAngleL1Y = 495,
                HighAngleL2X = 566, HighAngleL2Y = 494,
                HighAngleR1X = 674, HighAngleR1Y = 494,
                HighAngleR2X = 712, HighAngleR2Y = 494,
                HighAngleU1X = 636, HighAngleU1Y = 458,
                HighAngleU2X = 637, HighAngleU2Y = 425,
                HighAngleD1X = 638, HighAngleD1Y = 532,
                HighAngleD2X = 638, HighAngleD2Y = 567,

                // LOW_CD — 정도검사 측정값
                LowCDZero = 0,
                LowCD_2000 = 1300, LowCD_5000 = 8141, LowCD_8000 = 15450,
                LowCD_10000 = 19950, LowCD_15000 = 31111, LowCD_20000 = 0,
                LowCD_25000 = 0, LowCD_30000 = 0, LowCD_35000 = 0,
                LowCD_40000 = 0,
                LowBaseExposure = 50.00,

                // LOW_ANGLE — 정도검사 측정값
                LowZeroX = 667, LowZeroY = 533,
                LowShiftZeroX = 668, LowShiftZeroY = 503,
                LowAngleL1X = 635, LowAngleL1Y = 537,
                LowAngleL2X = 604, LowAngleL2Y = 536,
                LowAngleR1X = 699, LowAngleR1Y = 532,
                LowAngleR2X = 725, LowAngleR2Y = 534,
                LowAngleU1X = 669, LowAngleU1Y = 497,
                LowAngleU2X = 670, LowAngleU2Y = 460,
                LowAngleD1X = 666, LowAngleD1Y = 574,
                LowAngleD2X = 667, LowAngleD2Y = 603,
            };
        }

        private static CalibrationModel ReadRow(OleDbDataReader r)
        {
            return new CalibrationModel
            {
                HighCDZero = GetInt(r, "HIGH_CD_ZERO"),
                HighCD_10000 = GetInt(r, "HIGH_CD_10000"),
                HighCD_20000 = GetInt(r, "HIGH_CD_20000"),
                HighCD_30000 = GetInt(r, "HIGH_CD_30000"),
                HighCD_40000 = GetInt(r, "HIGH_CD_40000"),
                HighCD_50000 = GetInt(r, "HIGH_CD_50000"),
                HighCD_60000 = GetInt(r, "HIGH_CD_60000"),
                HighCD_70000 = GetInt(r, "HIGH_CD_70000"),
                HighCD_80000 = GetInt(r, "HIGH_CD_80000"),
                HighCD_90000 = GetInt(r, "HIGH_CD_90000"),
                HighCD_100000 = GetInt(r, "HIGH_CD_100000"),
                HighBaseExposure = GetDbl(r, "HIGH_BASE_EXPOSURE"),
                HighZeroX = GetInt(r, "HIGH_ZERO_X"),
                HighZeroY = GetInt(r, "HIGH_ZERO_Y"),
                HighAngleL1X = GetInt(r, "HIGH_ANGLE_L1X"),
                HighAngleL1Y = GetInt(r, "HIGH_ANGLE_L1Y"),
                HighAngleL2X = GetInt(r, "HIGH_ANGLE_L2X"),
                HighAngleL2Y = GetInt(r, "HIGH_ANGLE_L2Y"),
                HighAngleR1X = GetInt(r, "HIGH_ANGLE_R1X"),
                HighAngleR1Y = GetInt(r, "HIGH_ANGLE_R1Y"),
                HighAngleR2X = GetInt(r, "HIGH_ANGLE_R2X"),
                HighAngleR2Y = GetInt(r, "HIGH_ANGLE_R2Y"),
                HighAngleU1X = GetInt(r, "HIGH_ANGLE_U1X"),
                HighAngleU1Y = GetInt(r, "HIGH_ANGLE_U1Y"),
                HighAngleU2X = GetInt(r, "HIGH_ANGLE_U2X"),
                HighAngleU2Y = GetInt(r, "HIGH_ANGLE_U2Y"),
                HighAngleD1X = GetInt(r, "HIGH_ANGLE_D1X"),
                HighAngleD1Y = GetInt(r, "HIGH_ANGLE_D1Y"),
                HighAngleD2X = GetInt(r, "HIGH_ANGLE_D2X"),
                HighAngleD2Y = GetInt(r, "HIGH_ANGLE_D2Y"),
                LowCDZero = GetInt(r, "LOW_CD_ZERO"),
                LowCD_2000 = GetInt(r, "LOW_CD_2000"),
                LowCD_5000 = GetInt(r, "LOW_CD_5000"),
                LowCD_8000 = GetInt(r, "LOW_CD_8000"),
                LowCD_10000 = GetInt(r, "LOW_CD_10000"),
                LowCD_15000 = GetInt(r, "LOW_CD_15000"),
                LowCD_20000 = GetInt(r, "LOW_CD_20000"),
                LowCD_25000 = GetInt(r, "LOW_CD_25000"),
                LowCD_30000 = GetInt(r, "LOW_CD_30000"),
                LowCD_35000 = GetInt(r, "LOW_CD_35000"),
                LowCD_40000 = GetInt(r, "LOW_CD_40000"),
                LowBaseExposure = GetDbl(r, "LOW_BASE_EXPOSURE"),
                LowZeroX = GetInt(r, "LOW_ZERO_X"),
                LowZeroY = GetInt(r, "LOW_ZERO_Y"),
                LowShiftZeroX = GetInt(r, "LOW_SHIFT_ZERO_X"),
                LowShiftZeroY = GetInt(r, "LOW_SHIFT_ZERO_Y"),
                LowAngleL1X = GetInt(r, "LOW_ANGLE_L1X"),
                LowAngleL1Y = GetInt(r, "LOW_ANGLE_L1Y"),
                LowAngleL2X = GetInt(r, "LOW_ANGLE_L2X"),
                LowAngleL2Y = GetInt(r, "LOW_ANGLE_L2Y"),
                LowAngleR1X = GetInt(r, "LOW_ANGLE_R1X"),
                LowAngleR1Y = GetInt(r, "LOW_ANGLE_R1Y"),
                LowAngleR2X = GetInt(r, "LOW_ANGLE_R2X"),
                LowAngleR2Y = GetInt(r, "LOW_ANGLE_R2Y"),
                LowAngleU1X = GetInt(r, "LOW_ANGLE_U1X"),
                LowAngleU1Y = GetInt(r, "LOW_ANGLE_U1Y"),
                LowAngleU2X = GetInt(r, "LOW_ANGLE_U2X"),
                LowAngleU2Y = GetInt(r, "LOW_ANGLE_U2Y"),
                LowAngleD1X = GetInt(r, "LOW_ANGLE_D1X"),
                LowAngleD1Y = GetInt(r, "LOW_ANGLE_D1Y"),
                LowAngleD2X = GetInt(r, "LOW_ANGLE_D2X"),
                LowAngleD2Y = GetInt(r, "LOW_ANGLE_D2Y"),
            };
        }

        #endregion

        #region SQL

        private const string SqlCreateTable = @"
CREATE TABLE CALIBRATION (
    ID                  INTEGER NOT NULL PRIMARY KEY,
    HIGH_CD_ZERO        INTEGER, HIGH_CD_10000 INTEGER, HIGH_CD_20000 INTEGER,
    HIGH_CD_30000       INTEGER, HIGH_CD_40000 INTEGER, HIGH_CD_50000 INTEGER,
    HIGH_CD_60000       INTEGER, HIGH_CD_70000 INTEGER, HIGH_CD_80000 INTEGER,
    HIGH_CD_90000       INTEGER, HIGH_CD_100000 INTEGER,
    HIGH_BASE_EXPOSURE  DOUBLE,
    HIGH_ZERO_X         INTEGER, HIGH_ZERO_Y INTEGER,
    HIGH_ANGLE_L1X INTEGER, HIGH_ANGLE_L1Y INTEGER,
    HIGH_ANGLE_L2X INTEGER, HIGH_ANGLE_L2Y INTEGER,
    HIGH_ANGLE_R1X INTEGER, HIGH_ANGLE_R1Y INTEGER,
    HIGH_ANGLE_R2X INTEGER, HIGH_ANGLE_R2Y INTEGER,
    HIGH_ANGLE_U1X INTEGER, HIGH_ANGLE_U1Y INTEGER,
    HIGH_ANGLE_U2X INTEGER, HIGH_ANGLE_U2Y INTEGER,
    HIGH_ANGLE_D1X INTEGER, HIGH_ANGLE_D1Y INTEGER,
    HIGH_ANGLE_D2X INTEGER, HIGH_ANGLE_D2Y INTEGER,
    LOW_CD_ZERO         INTEGER, LOW_CD_2000 INTEGER, LOW_CD_5000 INTEGER,
    LOW_CD_8000         INTEGER, LOW_CD_10000 INTEGER, LOW_CD_15000 INTEGER,
    LOW_CD_20000        INTEGER, LOW_CD_25000 INTEGER, LOW_CD_30000 INTEGER,
    LOW_CD_35000        INTEGER, LOW_CD_40000 INTEGER,
    LOW_BASE_EXPOSURE   DOUBLE,
    LOW_ZERO_X          INTEGER, LOW_ZERO_Y INTEGER,
    LOW_SHIFT_ZERO_X    INTEGER, LOW_SHIFT_ZERO_Y INTEGER,
    LOW_ANGLE_L1X INTEGER, LOW_ANGLE_L1Y INTEGER,
    LOW_ANGLE_L2X INTEGER, LOW_ANGLE_L2Y INTEGER,
    LOW_ANGLE_R1X INTEGER, LOW_ANGLE_R1Y INTEGER,
    LOW_ANGLE_R2X INTEGER, LOW_ANGLE_R2Y INTEGER,
    LOW_ANGLE_U1X INTEGER, LOW_ANGLE_U1Y INTEGER,
    LOW_ANGLE_U2X INTEGER, LOW_ANGLE_U2Y INTEGER,
    LOW_ANGLE_D1X INTEGER, LOW_ANGLE_D1Y INTEGER,
    LOW_ANGLE_D2X INTEGER, LOW_ANGLE_D2Y INTEGER
)";

        private const string SqlInsert = @"
INSERT INTO CALIBRATION (ID,
    HIGH_CD_ZERO, HIGH_CD_10000, HIGH_CD_20000, HIGH_CD_30000,
    HIGH_CD_40000, HIGH_CD_50000, HIGH_CD_60000, HIGH_CD_70000,
    HIGH_CD_80000, HIGH_CD_90000, HIGH_CD_100000, HIGH_BASE_EXPOSURE,
    HIGH_ZERO_X, HIGH_ZERO_Y,
    HIGH_ANGLE_L1X, HIGH_ANGLE_L1Y, HIGH_ANGLE_L2X, HIGH_ANGLE_L2Y,
    HIGH_ANGLE_R1X, HIGH_ANGLE_R1Y, HIGH_ANGLE_R2X, HIGH_ANGLE_R2Y,
    HIGH_ANGLE_U1X, HIGH_ANGLE_U1Y, HIGH_ANGLE_U2X, HIGH_ANGLE_U2Y,
    HIGH_ANGLE_D1X, HIGH_ANGLE_D1Y, HIGH_ANGLE_D2X, HIGH_ANGLE_D2Y,
    LOW_CD_ZERO, LOW_CD_2000, LOW_CD_5000, LOW_CD_8000,
    LOW_CD_10000, LOW_CD_15000, LOW_CD_20000, LOW_CD_25000,
    LOW_CD_30000, LOW_CD_35000, LOW_CD_40000, LOW_BASE_EXPOSURE,
    LOW_ZERO_X, LOW_ZERO_Y, LOW_SHIFT_ZERO_X, LOW_SHIFT_ZERO_Y,
    LOW_ANGLE_L1X, LOW_ANGLE_L1Y, LOW_ANGLE_L2X, LOW_ANGLE_L2Y,
    LOW_ANGLE_R1X, LOW_ANGLE_R1Y, LOW_ANGLE_R2X, LOW_ANGLE_R2Y,
    LOW_ANGLE_U1X, LOW_ANGLE_U1Y, LOW_ANGLE_U2X, LOW_ANGLE_U2Y,
    LOW_ANGLE_D1X, LOW_ANGLE_D1Y, LOW_ANGLE_D2X, LOW_ANGLE_D2Y)
VALUES (1,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,
        ?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";

        private const string SqlUpdate = @"
UPDATE CALIBRATION SET
    HIGH_CD_ZERO=?, HIGH_CD_10000=?, HIGH_CD_20000=?, HIGH_CD_30000=?,
    HIGH_CD_40000=?, HIGH_CD_50000=?, HIGH_CD_60000=?, HIGH_CD_70000=?,
    HIGH_CD_80000=?, HIGH_CD_90000=?, HIGH_CD_100000=?, HIGH_BASE_EXPOSURE=?,
    HIGH_ZERO_X=?, HIGH_ZERO_Y=?,
    HIGH_ANGLE_L1X=?, HIGH_ANGLE_L1Y=?, HIGH_ANGLE_L2X=?, HIGH_ANGLE_L2Y=?,
    HIGH_ANGLE_R1X=?, HIGH_ANGLE_R1Y=?, HIGH_ANGLE_R2X=?, HIGH_ANGLE_R2Y=?,
    HIGH_ANGLE_U1X=?, HIGH_ANGLE_U1Y=?, HIGH_ANGLE_U2X=?, HIGH_ANGLE_U2Y=?,
    HIGH_ANGLE_D1X=?, HIGH_ANGLE_D1Y=?, HIGH_ANGLE_D2X=?, HIGH_ANGLE_D2Y=?,
    LOW_CD_ZERO=?, LOW_CD_2000=?, LOW_CD_5000=?, LOW_CD_8000=?,
    LOW_CD_10000=?, LOW_CD_15000=?, LOW_CD_20000=?, LOW_CD_25000=?,
    LOW_CD_30000=?, LOW_CD_35000=?, LOW_CD_40000=?, LOW_BASE_EXPOSURE=?,
    LOW_ZERO_X=?, LOW_ZERO_Y=?, LOW_SHIFT_ZERO_X=?, LOW_SHIFT_ZERO_Y=?,
    LOW_ANGLE_L1X=?, LOW_ANGLE_L1Y=?, LOW_ANGLE_L2X=?, LOW_ANGLE_L2Y=?,
    LOW_ANGLE_R1X=?, LOW_ANGLE_R1Y=?, LOW_ANGLE_R2X=?, LOW_ANGLE_R2Y=?,
    LOW_ANGLE_U1X=?, LOW_ANGLE_U1Y=?, LOW_ANGLE_U2X=?, LOW_ANGLE_U2Y=?,
    LOW_ANGLE_D1X=?, LOW_ANGLE_D1Y=?, LOW_ANGLE_D2X=?, LOW_ANGLE_D2Y=?
WHERE ID=1";

        private const string SqlUpdateHigh = @"
UPDATE CALIBRATION SET
    HIGH_CD_ZERO=?, HIGH_CD_10000=?, HIGH_CD_20000=?, HIGH_CD_30000=?,
    HIGH_CD_40000=?, HIGH_CD_50000=?, HIGH_CD_60000=?, HIGH_CD_70000=?,
    HIGH_CD_80000=?, HIGH_CD_90000=?, HIGH_CD_100000=?, HIGH_BASE_EXPOSURE=?,
    HIGH_ZERO_X=?, HIGH_ZERO_Y=?,
    HIGH_ANGLE_L1X=?, HIGH_ANGLE_L1Y=?, HIGH_ANGLE_L2X=?, HIGH_ANGLE_L2Y=?,
    HIGH_ANGLE_R1X=?, HIGH_ANGLE_R1Y=?, HIGH_ANGLE_R2X=?, HIGH_ANGLE_R2Y=?,
    HIGH_ANGLE_U1X=?, HIGH_ANGLE_U1Y=?, HIGH_ANGLE_U2X=?, HIGH_ANGLE_U2Y=?,
    HIGH_ANGLE_D1X=?, HIGH_ANGLE_D1Y=?, HIGH_ANGLE_D2X=?, HIGH_ANGLE_D2Y=?
WHERE ID=1";

        private const string SqlUpdateLow = @"
UPDATE CALIBRATION SET
    LOW_CD_ZERO=?, LOW_CD_2000=?, LOW_CD_5000=?, LOW_CD_8000=?,
    LOW_CD_10000=?, LOW_CD_15000=?, LOW_CD_20000=?, LOW_CD_25000=?,
    LOW_CD_30000=?, LOW_CD_35000=?, LOW_CD_40000=?, LOW_BASE_EXPOSURE=?,
    LOW_ZERO_X=?, LOW_ZERO_Y=?, LOW_SHIFT_ZERO_X=?, LOW_SHIFT_ZERO_Y=?,
    LOW_ANGLE_L1X=?, LOW_ANGLE_L1Y=?, LOW_ANGLE_L2X=?, LOW_ANGLE_L2Y=?,
    LOW_ANGLE_R1X=?, LOW_ANGLE_R1Y=?, LOW_ANGLE_R2X=?, LOW_ANGLE_R2Y=?,
    LOW_ANGLE_U1X=?, LOW_ANGLE_U1Y=?, LOW_ANGLE_U2X=?, LOW_ANGLE_U2Y=?,
    LOW_ANGLE_D1X=?, LOW_ANGLE_D1Y=?, LOW_ANGLE_D2X=?, LOW_ANGLE_D2Y=?
WHERE ID=1";

        #endregion
    }
}
