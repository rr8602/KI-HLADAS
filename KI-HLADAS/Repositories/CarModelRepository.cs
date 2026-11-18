using System.Collections.Generic;
using System.Data.OleDb;
using KI_HLADAS.Models;

namespace KI_HLADAS.Repositories
{
    public class CarModelRepository : BaseRepository
    {
        public CarModelRepository(string mdbPath) : base(mdbPath)
        {
            EnsureTable("CAR_MODEL", SqlCreateCarModel);
            EnsureTable("MODEL_SERVO_POSITION", SqlCreateServo);
            EnsureTable("MODEL_JUDGMENT_SPEC", SqlCreateJudgment);
            EnsureTable("MODEL_ALGORITHM", SqlCreateAlgorithm);
            EnsureTable("MODEL_VEHICLE_DATA", SqlCreateVehicle);
        }

        #region Read

        public List<string> GetModelNames()
        {
            return Query(
                "SELECT MODEL_NAME FROM CAR_MODEL ORDER BY MODEL_NAME",
                r => GetStr(r, "MODEL_NAME"));
        }

        public CarModel GetModel(string name)
        {
            return QuerySingle(
                "SELECT * FROM CAR_MODEL WHERE MODEL_NAME=?",
                ReadCarModel, P(name));
        }

        public ServoPosition GetServoPosition(int modelId)
        {
            return QuerySingle(
                "SELECT * FROM MODEL_SERVO_POSITION WHERE MODEL_ID=?",
                ReadServo, P(modelId));
        }

        public List<JudgmentSpec> GetJudgmentSpecs(int modelId)
        {
            return Query(
                "SELECT * FROM MODEL_JUDGMENT_SPEC WHERE MODEL_ID=?",
                ReadJudgment, P(modelId));
        }

        public AlgorithmParam GetAlgorithmParam(int modelId)
        {
            return QuerySingle(
                "SELECT * FROM MODEL_ALGORITHM WHERE MODEL_ID=?",
                ReadAlgorithm, P(modelId));
        }

        public VehicleData GetVehicleData(int modelId)
        {
            return QuerySingle(
                "SELECT * FROM MODEL_VEHICLE_DATA WHERE MODEL_ID=?",
                ReadVehicle, P(modelId));
        }

        /// <summary>모델명으로 5개 테이블을 한번에 로드하여 ModelData로 반환</summary>
        public ModelData LoadFull(string modelName)
        {
            var data = new ModelData();
            var meta = GetModel(modelName);
            if (meta == null) return data;

            data.Meta = meta;
            data.Servo = GetServoPosition(meta.ModelId) ?? new ServoPosition { ModelId = meta.ModelId };
            data.Algorithm = GetAlgorithmParam(meta.ModelId) ?? new AlgorithmParam { ModelId = meta.ModelId };
            data.Vehicle = GetVehicleData(meta.ModelId) ?? new VehicleData { ModelId = meta.ModelId };
            data.ApplyJudgments(GetJudgmentSpecs(meta.ModelId));
            return data;
        }

        /// <summary>5개 테이블을 한번에 저장 (Insert or Update)</summary>
        public void SaveFull(ModelData data)
        {
            int modelId = SaveModel(data.Meta);
            data.Meta.ModelId = modelId;

            data.Servo.ModelId = modelId;
            SaveServoPosition(data.Servo);

            data.Algorithm.ModelId = modelId;
            SaveAlgorithmParam(data.Algorithm);

            data.Vehicle.ModelId = modelId;
            SaveVehicleData(data.Vehicle);

            foreach (var js in data.AllJudgments)
            {
                js.ModelId = modelId;
                SaveJudgmentSpec(js);
            }
        }

        /// <summary>모델명으로 삭제 (5개 테이블 cascade)</summary>
        public void DeleteByName(string modelName)
        {
            var meta = GetModel(modelName);
            if (meta == null) return;
            DeleteModel(meta.ModelId);
        }

        #endregion

        #region Write

        public int SaveModel(CarModel m)
        {
            if (m.ModelId > 0)
            {
                Execute(@"UPDATE CAR_MODEL SET MODEL_NAME=?, HANDLE_POS=?,
                    ALIGN_METHOD=?, MEASURE_TYPE=?, TEST_SEQUENCE=?
                    WHERE MODEL_ID=?",
                    P(m.ModelName), P(m.HandlePos), P(m.AlignMethod),
                    P(m.MeasureType), P(m.TestSequence), P(m.ModelId));
                return m.ModelId;
            }
            return InsertModel(m);
        }

        public void SaveServoPosition(ServoPosition sp)
        {
            Execute("DELETE FROM MODEL_SERVO_POSITION WHERE MODEL_ID=?", P(sp.ModelId));
            Execute(@"INSERT INTO MODEL_SERVO_POSITION
                (MODEL_ID, HIGH_HOR_DIST, HIGH_VER_DIST, HIGH_DEP_DIST,
                 LOW_HOR_DIST, LOW_VER_DIST, LOW_DEP_DIST,
                 AEBS_HOR_DIST, AEBS_VER_DIST, AEBS_NEAR_DIST, AEBS_FAR_DIST,
                 LDWS_HOR_DIST, LDWS_DEP_DIST)
                VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?)",
                P(sp.ModelId),
                P(sp.HighHorDist), P(sp.HighVerDist), P(sp.HighDepDist),
                P(sp.LowHorDist), P(sp.LowVerDist), P(sp.LowDepDist),
                P(sp.AebsHorDist), P(sp.AebsVerDist), P(sp.AebsNearDist),
                P(sp.AebsFarDist), P(sp.LdwsHorDist), P(sp.LdwsDepDist));
        }

        public void SaveJudgmentSpec(JudgmentSpec js)
        {
            Execute(@"DELETE FROM MODEL_JUDGMENT_SPEC
                WHERE MODEL_ID=? AND BEAM_TYPE=? AND LAMP_SIDE=?",
                P(js.ModelId), P(js.BeamType), P(js.LampSide));
            Execute(@"INSERT INTO MODEL_JUDGMENT_SPEC
                (MODEL_ID, BEAM_TYPE, LAMP_SIDE, CD_HIGH, CD_LOW,
                 HIGH_LIMIT, LOW_LIMIT, LEFT_LIMIT, RIGHT_LIMIT)
                VALUES (?,?,?,?,?,?,?,?,?)",
                P(js.ModelId), P(js.BeamType), P(js.LampSide),
                P(js.CdHigh), P(js.CdLow),
                P(js.HighLimit), P(js.LowLimit),
                P(js.LeftLimit), P(js.RightLimit));
        }

        public void SaveAlgorithmParam(AlgorithmParam ap)
        {
            Execute("DELETE FROM MODEL_ALGORITHM WHERE MODEL_ID=?", P(ap.ModelId));
            Execute(@"INSERT INTO MODEL_ALGORITHM
                (MODEL_ID, CUTOFF_TYPE, EXPOSURE, HIGH_EXPOSURE,
                 ALIGN_EXPOSURE_HIGH, ALIGN_EXPOSURE_LOW,
                 OFFSET_HIGH_LX, OFFSET_HIGH_RX, OFFSET_HIGH_LY, OFFSET_HIGH_RY,
                 OFFSET_LOW_LX, OFFSET_LOW_RX, OFFSET_LOW_LY, OFFSET_LOW_RY,
                 ALIGN_MARGIN_HIGH_X, ALIGN_MARGIN_HIGH_Y,
                 ALIGN_MARGIN_LOW_X, ALIGN_MARGIN_LOW_Y, ALIGN_MODE,
                 HIGH_LOCK_CONFIRM_FRAMES, HIGH_LOCK_THRESHOLD,
                 LOW_LOCK_CONFIRM_FRAMES, LOW_LOCK_THRESHOLD, HP_MARGIN,
                 HP_FILTER_CNT, HP_THRESHOLD, CL_FILTER_CNT, CL_THRESHOLD)
                VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)",
                P(ap.ModelId), P(ap.CutoffType),
                P(ap.Exposure), P(ap.HighExposure),
                P(ap.AlignExposureHigh), P(ap.AlignExposureLow),
                P(ap.OffsetHighLX), P(ap.OffsetHighRX),
                P(ap.OffsetHighLY), P(ap.OffsetHighRY),
                P(ap.OffsetLowLX), P(ap.OffsetLowRX),
                P(ap.OffsetLowLY), P(ap.OffsetLowRY),
                P(ap.AlignMarginHighX), P(ap.AlignMarginHighY),
                P(ap.AlignMarginLowX), P(ap.AlignMarginLowY), P(ap.AlignMode),
                P(ap.HighLockConfirmFrames), P(ap.HighLockThreshold),
                P(ap.LowLockConfirmFrames), P(ap.LowLockThreshold),
                P(ap.HpMargin),
                P(ap.HpFilterCnt), P(ap.HpThreshold),
                P(ap.ClFilterCnt), P(ap.ClThreshold));
        }

        public void SaveVehicleData(VehicleData vd)
        {
            Execute("DELETE FROM MODEL_VEHICLE_DATA WHERE MODEL_ID=?", P(vd.ModelId));
            Execute(@"INSERT INTO MODEL_VEHICLE_DATA
                (MODEL_ID, LEFT_WHEEL, RIGHT_WHEEL, DIST_HEAD, LATERAL, COUNTRY_CODE)
                VALUES (?,?,?,?,?,?)",
                P(vd.ModelId), P(vd.LeftWheel), P(vd.RightWheel),
                P(vd.DistHead), P(vd.Lateral), P(vd.CountryCode));
        }

        public void DeleteModel(int modelId)
        {
            Execute("DELETE FROM MODEL_VEHICLE_DATA WHERE MODEL_ID=?", P(modelId));
            Execute("DELETE FROM MODEL_ALGORITHM WHERE MODEL_ID=?", P(modelId));
            Execute("DELETE FROM MODEL_JUDGMENT_SPEC WHERE MODEL_ID=?", P(modelId));
            Execute("DELETE FROM MODEL_SERVO_POSITION WHERE MODEL_ID=?", P(modelId));
            Execute("DELETE FROM CAR_MODEL WHERE MODEL_ID=?", P(modelId));
        }

        #endregion

        #region Row Mappers

        private static CarModel ReadCarModel(OleDbDataReader r)
        {
            return new CarModel
            {
                ModelId = GetInt(r, "MODEL_ID"),
                ModelName = GetStr(r, "MODEL_NAME"),
                HandlePos = GetInt(r, "HANDLE_POS"),
                AlignMethod = GetInt(r, "ALIGN_METHOD"),
                MeasureType = GetInt(r, "MEASURE_TYPE"),
                TestSequence = GetStr(r, "TEST_SEQUENCE"),
                CreateDate = GetStr(r, "CREATE_DATE")
            };
        }

        private static ServoPosition ReadServo(OleDbDataReader r)
        {
            return new ServoPosition
            {
                ModelId = GetInt(r, "MODEL_ID"),
                HighHorDist = GetInt(r, "HIGH_HOR_DIST"),
                HighVerDist = GetInt(r, "HIGH_VER_DIST"),
                HighDepDist = GetInt(r, "HIGH_DEP_DIST"),
                LowHorDist = GetInt(r, "LOW_HOR_DIST"),
                LowVerDist = GetInt(r, "LOW_VER_DIST"),
                LowDepDist = GetInt(r, "LOW_DEP_DIST"),
                AebsHorDist = GetInt(r, "AEBS_HOR_DIST"),
                AebsVerDist = GetInt(r, "AEBS_VER_DIST"),
                AebsNearDist = GetInt(r, "AEBS_NEAR_DIST"),
                AebsFarDist = GetInt(r, "AEBS_FAR_DIST"),
                LdwsHorDist = GetInt(r, "LDWS_HOR_DIST"),
                LdwsDepDist = GetInt(r, "LDWS_DEP_DIST")
            };
        }

        private static JudgmentSpec ReadJudgment(OleDbDataReader r)
        {
            return new JudgmentSpec
            {
                ModelId = GetInt(r, "MODEL_ID"),
                BeamType = GetStr(r, "BEAM_TYPE"),
                LampSide = GetStr(r, "LAMP_SIDE"),
                CdHigh = GetInt(r, "CD_HIGH"),
                CdLow = GetInt(r, "CD_LOW"),
                HighLimit = GetInt(r, "HIGH_LIMIT"),
                LowLimit = GetInt(r, "LOW_LIMIT"),
                LeftLimit = GetInt(r, "LEFT_LIMIT"),
                RightLimit = GetInt(r, "RIGHT_LIMIT")
            };
        }

        private static AlgorithmParam ReadAlgorithm(OleDbDataReader r)
        {
            return new AlgorithmParam
            {
                ModelId = GetInt(r, "MODEL_ID"),
                CutoffType = GetInt(r, "CUTOFF_TYPE"),
                Exposure = GetDbl(r, "EXPOSURE"),
                HighExposure = GetDbl(r, "HIGH_EXPOSURE"),
                AlignExposureHigh = GetDbl(r, "ALIGN_EXPOSURE_HIGH"),
                AlignExposureLow = GetDbl(r, "ALIGN_EXPOSURE_LOW"),
                OffsetHighLX = GetInt(r, "OFFSET_HIGH_LX"),
                OffsetHighRX = GetInt(r, "OFFSET_HIGH_RX"),
                OffsetHighLY = GetInt(r, "OFFSET_HIGH_LY"),
                OffsetHighRY = GetInt(r, "OFFSET_HIGH_RY"),
                OffsetLowLX = GetInt(r, "OFFSET_LOW_LX"),
                OffsetLowRX = GetInt(r, "OFFSET_LOW_RX"),
                OffsetLowLY = GetInt(r, "OFFSET_LOW_LY"),
                OffsetLowRY = GetInt(r, "OFFSET_LOW_RY"),
                AlignMarginHighX = GetInt(r, "ALIGN_MARGIN_HIGH_X"),
                AlignMarginHighY = GetInt(r, "ALIGN_MARGIN_HIGH_Y"),
                AlignMarginLowX = GetInt(r, "ALIGN_MARGIN_LOW_X"),
                AlignMarginLowY = GetInt(r, "ALIGN_MARGIN_LOW_Y"),
                AlignMode = GetInt(r, "ALIGN_MODE"),
                HighLockConfirmFrames = GetInt(r, "HIGH_LOCK_CONFIRM_FRAMES"),
                HighLockThreshold = GetInt(r, "HIGH_LOCK_THRESHOLD"),
                LowLockConfirmFrames = GetInt(r, "LOW_LOCK_CONFIRM_FRAMES"),
                LowLockThreshold = GetInt(r, "LOW_LOCK_THRESHOLD"),
                HpMargin = GetInt(r, "HP_MARGIN"),
                HpFilterCnt = GetInt(r, "HP_FILTER_CNT"),
                HpThreshold = GetInt(r, "HP_THRESHOLD"),
                ClFilterCnt = GetInt(r, "CL_FILTER_CNT"),
                ClThreshold = GetInt(r, "CL_THRESHOLD")
            };
        }

        private static VehicleData ReadVehicle(OleDbDataReader r)
        {
            return new VehicleData
            {
                ModelId = GetInt(r, "MODEL_ID"),
                LeftWheel = GetStr(r, "LEFT_WHEEL"),
                RightWheel = GetStr(r, "RIGHT_WHEEL"),
                DistHead = GetStr(r, "DIST_HEAD"),
                Lateral = GetStr(r, "LATERAL"),
                CountryCode = GetStr(r, "COUNTRY_CODE")
            };
        }

        #endregion

        #region Private

        private int InsertModel(CarModel m)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(@"INSERT INTO CAR_MODEL
                    (MODEL_NAME, HANDLE_POS, ALIGN_METHOD, MEASURE_TYPE,
                     TEST_SEQUENCE, CREATE_DATE)
                    VALUES (?,?,?,?,?,?)", conn))
                {
                    cmd.Parameters.AddRange(new[] {
                        P(m.ModelName), P(m.HandlePos), P(m.AlignMethod),
                        P(m.MeasureType), P(m.TestSequence), P(m.CreateDate)
                    });
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new OleDbCommand("SELECT @@IDENTITY", conn))
                {
                    return System.Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        #endregion

        #region DDL (Jet 4.0)

        private const string SqlCreateCarModel = @"
CREATE TABLE CAR_MODEL (
    MODEL_ID     COUNTER PRIMARY KEY,
    MODEL_NAME   TEXT(100) NOT NULL UNIQUE,
    HANDLE_POS   LONG DEFAULT 0,
    ALIGN_METHOD LONG DEFAULT 0,
    MEASURE_TYPE LONG DEFAULT 2,
    TEST_SEQUENCE TEXT(100),
    CREATE_DATE  TEXT(50)
)";

        private const string SqlCreateServo = @"
CREATE TABLE MODEL_SERVO_POSITION (
    MODEL_ID      LONG PRIMARY KEY,
    HIGH_HOR_DIST LONG DEFAULT 0,
    HIGH_VER_DIST LONG DEFAULT 0,
    HIGH_DEP_DIST LONG DEFAULT 0,
    LOW_HOR_DIST  LONG DEFAULT 0,
    LOW_VER_DIST  LONG DEFAULT 0,
    LOW_DEP_DIST  LONG DEFAULT 0,
    AEBS_HOR_DIST  LONG DEFAULT 0,
    AEBS_VER_DIST  LONG DEFAULT 0,
    AEBS_NEAR_DIST LONG DEFAULT 0,
    AEBS_FAR_DIST  LONG DEFAULT 0,
    LDWS_HOR_DIST  LONG DEFAULT 0,
    LDWS_DEP_DIST  LONG DEFAULT 0
)";

        private const string SqlCreateJudgment = @"
CREATE TABLE MODEL_JUDGMENT_SPEC (
    MODEL_ID    LONG NOT NULL,
    BEAM_TYPE   TEXT(10) NOT NULL,
    LAMP_SIDE   TEXT(10) NOT NULL,
    CD_HIGH     LONG DEFAULT 0,
    CD_LOW      LONG DEFAULT 0,
    HIGH_LIMIT  LONG DEFAULT 0,
    LOW_LIMIT   LONG DEFAULT 0,
    LEFT_LIMIT  LONG DEFAULT 0,
    RIGHT_LIMIT LONG DEFAULT 0,
    CONSTRAINT PK_JUDGMENT PRIMARY KEY (MODEL_ID, BEAM_TYPE, LAMP_SIDE)
)";

        private const string SqlCreateAlgorithm = @"
CREATE TABLE MODEL_ALGORITHM (
    MODEL_ID              LONG PRIMARY KEY,
    CUTOFF_TYPE           LONG DEFAULT 1,
    EXPOSURE              DOUBLE DEFAULT 0.5,
    HIGH_EXPOSURE         DOUBLE DEFAULT 0,
    ALIGN_EXPOSURE_HIGH   DOUBLE DEFAULT 0,
    ALIGN_EXPOSURE_LOW    DOUBLE DEFAULT 0,
    OFFSET_HIGH_LX        LONG DEFAULT 0,
    OFFSET_HIGH_RX        LONG DEFAULT 0,
    OFFSET_HIGH_LY        LONG DEFAULT 0,
    OFFSET_HIGH_RY        LONG DEFAULT 0,
    OFFSET_LOW_LX         LONG DEFAULT 0,
    OFFSET_LOW_RX         LONG DEFAULT 0,
    OFFSET_LOW_LY         LONG DEFAULT 0,
    OFFSET_LOW_RY         LONG DEFAULT 0,
    ALIGN_MARGIN_HIGH_X   LONG DEFAULT 0,
    ALIGN_MARGIN_HIGH_Y   LONG DEFAULT 0,
    ALIGN_MARGIN_LOW_X    LONG DEFAULT 0,
    ALIGN_MARGIN_LOW_Y    LONG DEFAULT 0,
    ALIGN_MODE            LONG DEFAULT 0,
    HIGH_LOCK_CONFIRM_FRAMES LONG DEFAULT 5,
    HIGH_LOCK_THRESHOLD      LONG DEFAULT 30,
    LOW_LOCK_CONFIRM_FRAMES  LONG DEFAULT 5,
    LOW_LOCK_THRESHOLD       LONG DEFAULT 30,
    HP_MARGIN             LONG DEFAULT 0,
    HP_FILTER_CNT         LONG DEFAULT 0,
    HP_THRESHOLD          LONG DEFAULT 0,
    CL_FILTER_CNT         LONG DEFAULT 0,
    CL_THRESHOLD          LONG DEFAULT 0
)";

        private const string SqlCreateVehicle = @"
CREATE TABLE MODEL_VEHICLE_DATA (
    MODEL_ID     LONG PRIMARY KEY,
    LEFT_WHEEL   TEXT(50),
    RIGHT_WHEEL  TEXT(50),
    DIST_HEAD    TEXT(50),
    LATERAL      TEXT(50),
    COUNTRY_CODE TEXT(10)
)";

        #endregion
    }
}
