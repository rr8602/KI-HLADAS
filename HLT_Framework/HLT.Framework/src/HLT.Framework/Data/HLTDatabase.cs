using System;
using System.Collections.Generic;
using System.IO;
using HLT.Framework.Core;
using HLT.Framework.Models;

namespace HLT.Framework.Data
{
    /// <summary>HLT 전용 SQLite DB — 모델 파라미터, 기준값, 검사 결과 관리</summary>
    public class HLTDatabase : _SQLiteController, IDataStore, IDisposable
    {
        private bool _disposed = false;

        public HLTDatabase(string dbPath)
        {
            SetDBFile(dbPath);
        }

        /// <summary>DB 파일 존재 여부 확인</summary>
        public void InitDB()
        {
            if (!File.Exists(DBFileName))
            {
                System.Diagnostics.Debug.WriteLine("[HLTDatabase] DB 파일 없음: " + DBFileName);
            }
        }

        #region IDataStore

        /// <summary>검사 결과 저장 (High=0, Low=1)</summary>
        public void SaveResult(HLTInspectionResult result, BeamType beamType)
        {
            int nHorL = (beamType == BeamType.HighBeam) ? 0 : 1;
            InsertResult(result, nHorL);
        }

        /// <summary>JSNO로 검사 결과 조회</summary>
        public HLTInspectionResult LoadResult(string jsno, BeamType beamType)
        {
            int nHorL = (beamType == BeamType.HighBeam) ? 0 : 1;
            return FindResultByJSNO(jsno, nHorL);
        }

        /// <summary>사용 가능한 모델명 목록 조회</summary>
        public List<string> GetModelList()
        {
            return GetModelParamList();
        }

        /// <summary>DB에서 모델 파라미터 로드 (오프셋 값 포함)</summary>
        public ModelParameter LoadModelParameter(string modelName)
        {
            var dbData = FindModelParamRaw(modelName);
            if (dbData == null) return ModelParameter.CreateDefault();

            var param = ModelParameter.CreateDefault();
            param.ModelName = modelName;
            param.OffsetLeftX = ToInt(dbData, "ADM_OFFSET_LX");
            param.OffsetRightX = ToInt(dbData, "ADM_OFFSET_RX");
            param.OffsetLeftY = ToInt(dbData, "ADM_OFFSET_LY");
            param.OffsetRightY = ToInt(dbData, "ADM_OFFSET_RY");
            return param;
        }

        /// <summary>DB에서 합격 기준 데이터 로드</summary>
        public StandardData LoadStandardData(string modelName)
        {
            return FindStdData(modelName);
        }

        public void SaveModelParameter(ModelParameter param)
        {
            // DB에서는 SaveModelAndStd()로 통합 저장 필요
            // 단독 호출 시 기존 StandardData와 합쳐서 저장
        }

        /// <summary>합격 기준 데이터 저장</summary>
        public void SaveStandardData(StandardData std)
        {
            SaveStdData(std);
        }

        #endregion

        #region CAR_MODEL

        private DB_DATA FindModelParamRaw(string modelNM)
        {
            string sql = "SELECT * FROM CAR_MODEL WHERE MODEL_NAME = '"
                + EscapeSql(modelNM) + "' AND IS_USE = 'Y'";

            List<DB_DATA> rows = LoadData(sql);
            if (rows == null || rows.Count == 0) return null;
            return rows[0];
        }

        /// <summary>CAR_MODEL 테이블에서 사용 중인 모델명 목록 조회</summary>
        public List<string> GetModelParamList()
        {
            var list = new List<string>();
            string sql = "SELECT DISTINCT MODEL_NAME FROM CAR_MODEL WHERE IS_USE = 'Y' ORDER BY MODEL_NAME";

            List<DB_DATA> rows = LoadData(sql);
            if (rows == null) return list;

            foreach (var r in rows)
            {
                string nm = r.Get("MODEL_NAME") ?? "";
                if (!string.IsNullOrEmpty(nm)) list.Add(nm);
            }
            return list;
        }

        /// <summary>모델별 합격 기준값 조회 (CAR_MODEL 테이블)</summary>
        public StandardData FindStdData(string modelNM)
        {
            var data = new StandardData();
            data.ModelName = modelNM;

            string sql = "SELECT * FROM CAR_MODEL WHERE MODEL_NAME = '"
                + EscapeSql(modelNM) + "' AND IS_USE = 'Y'";

            List<DB_DATA> rows = LoadData(sql);
            if (rows == null || rows.Count == 0) return data;

            DB_DATA r = rows[0];
            data.HighCD1DS = ToInt(r, "STD_HIGH_CD_HIGH");
            data.HighCD2DS = ToInt(r, "STD_HIGH_CD_LOW");
            data.HighLeftUp = ToInt(r, "STD_HIGH_LEFT_LAMP_HIGH_LIMIT");
            data.HighLeftDown = ToInt(r, "STD_HIGH_LEFT_LAMP_LOW_LIMIT");
            data.HighLeftLeft = ToInt(r, "STD_HIGH_LEFT_LAMP_LEFT_LIMIT");
            data.HighLeftRight = ToInt(r, "STD_HIGH_LEFT_LAMP_RIGHT_LIMIT");
            data.HighRightUp = ToInt(r, "STD_HIGH_RIGHT_LAMP_HIGH_LIMIT");
            data.HighRightDown = ToInt(r, "STD_HIGH_RIGHT_LAMP_LOW_LIMIT");
            data.HighRightLeft = ToInt(r, "STD_HIGH_RIGHT_LAMP_LEFT_LIMIT");
            data.HighRightRight = ToInt(r, "STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT");
            data.LowCDMax = ToInt(r, "STD_LOW_CD_HIGH");
            data.LowCDMin = ToInt(r, "STD_LOW_CD_LOW");
            data.LowLeftUp = ToInt(r, "STD_LOW_LEFT_LAMP_HIGH_LIMIT");
            data.LowLeftDown = ToInt(r, "STD_LOW_LEFT_LAMP_LOW_LIMIT");
            data.LowLeftLeft = ToInt(r, "STD_LOW_LEFT_LAMP_LEFT_LIMIT");
            data.LowLeftRight = ToInt(r, "STD_LOW_LEFT_LAMP_RIGHT_LIMIT");
            data.LowRightUp = ToInt(r, "STD_LOW_RIGHT_LAMP_HIGH_LIMIT");
            data.LowRightDown = ToInt(r, "STD_LOW_RIGHT_LAMP_LOW_LIMIT");
            data.LowRightLeft = ToInt(r, "STD_LOW_RIGHT_LAMP_LEFT_LIMIT");
            data.LowRightRight = ToInt(r, "STD_LOW_RIGHT_LAMP_RIGHT_LIMIT");

            return data;
        }

        /// <summary>기준값 저장 — 기존 행 IS_USE='N' 처리 후 신규 INSERT</summary>
        public void SaveStdData(StandardData d)
        {
            Exec("UPDATE CAR_MODEL SET IS_USE = 'N' WHERE MODEL_NAME = '"
                + EscapeSql(d.ModelName) + "' AND IS_USE = 'Y'");

            string sql = string.Format(
                "INSERT INTO CAR_MODEL (" +
                "MODEL_NAME, " +
                "STD_LOW_CD_HIGH, STD_LOW_CD_LOW, " +
                "STD_LOW_LEFT_LAMP_HIGH_LIMIT, STD_LOW_LEFT_LAMP_LOW_LIMIT, " +
                "STD_LOW_LEFT_LAMP_LEFT_LIMIT, STD_LOW_LEFT_LAMP_RIGHT_LIMIT, " +
                "STD_LOW_RIGHT_LAMP_HIGH_LIMIT, STD_LOW_RIGHT_LAMP_LOW_LIMIT, " +
                "STD_LOW_RIGHT_LAMP_LEFT_LIMIT, STD_LOW_RIGHT_LAMP_RIGHT_LIMIT, " +
                "STD_HIGH_CD_HIGH, STD_HIGH_CD_LOW, " +
                "STD_HIGH_LEFT_LAMP_HIGH_LIMIT, STD_HIGH_LEFT_LAMP_LOW_LIMIT, " +
                "STD_HIGH_LEFT_LAMP_LEFT_LIMIT, STD_HIGH_LEFT_LAMP_RIGHT_LIMIT, " +
                "STD_HIGH_RIGHT_LAMP_HIGH_LIMIT, STD_HIGH_RIGHT_LAMP_LOW_LIMIT, " +
                "STD_HIGH_RIGHT_LAMP_LEFT_LIMIT, STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT, " +
                "CREATE_DATE, IS_USE" +
                ") VALUES ('{0}', " +
                "'{1}', '{2}', '{3}', '{4}', '{5}', '{6}', " +
                "'{7}', '{8}', '{9}', '{10}', " +
                "'{11}', '{12}', '{13}', '{14}', '{15}', '{16}', " +
                "'{17}', '{18}', '{19}', '{20}', " +
                "'{21}', 'Y')",
                EscapeSql(d.ModelName),
                d.LowCDMax, d.LowCDMin,
                d.LowLeftUp, d.LowLeftDown, d.LowLeftLeft, d.LowLeftRight,
                d.LowRightUp, d.LowRightDown, d.LowRightLeft, d.LowRightRight,
                d.HighCD1DS, d.HighCD2DS,
                d.HighLeftUp, d.HighLeftDown, d.HighLeftLeft, d.HighLeftRight,
                d.HighRightUp, d.HighRightDown, d.HighRightLeft, d.HighRightRight,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            Exec(sql);
        }

        #endregion

        #region APP_RESULT

        /// <summary>APP_RESULT 테이블에 검사 결과 INSERT</summary>
        public void InsertResult(HLTInspectionResult data, int nHorL)
        {
            string beamType = (nHorL == 0) ? "HIGH" : "LOW";
            string testOK = (data.TOTALPAN == "합격" || data.TOTALPAN == "OK") ? "OK" : "NG";

            string sql = string.Format(
                "INSERT INTO APP_RESULT (" +
                "TEST_NO, VIN, BARCODE, MODEL, TEST_OK, " +
                "START_DATE_TIME, FINISH_DATE_TIME, CREATE_DATE, IS_USE" +
                ") VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', 'Y')",
                EscapeSql(data.JSNO ?? ""),
                EscapeSql(data.C_NO ?? ""),
                EscapeSql(beamType),
                EscapeSql(data.KIND ?? ""),
                EscapeSql(testOK),
                EscapeSql(data.TEST_DATE ?? ""),
                EscapeSql(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            Exec(sql);
        }

        /// <summary>JSNO로 최신 검사 결과 1건 조회</summary>
        public HLTInspectionResult FindResultByJSNO(string jsno, int nHorL)
        {
            var result = new HLTInspectionResult();

            string sql = "SELECT * FROM APP_RESULT WHERE TEST_NO = '"
                + EscapeSql(jsno) + "' AND IS_USE = 'Y' ORDER BY N_ID DESC LIMIT 1";

            List<DB_DATA> rows = LoadData(sql);
            if (rows == null || rows.Count == 0) return result;

            DB_DATA r = rows[0];
            result.JSNO = r.Get("TEST_NO") ?? "";
            result.C_NO = r.Get("VIN") ?? "";
            result.KIND = r.Get("MODEL") ?? "";
            result.TOTALPAN = (r.Get("TEST_OK") == "OK") ? "합격" : "불합격";
            result.TEST_DATE = r.Get("CREATE_DATE") ?? "";

            return result;
        }

        #endregion

        #region Util

        private int ToInt(DB_DATA r, string col)
        {
            string val = r.Get(col) ?? "0";
            int result;
            return int.TryParse(val, out result) ? result : 0;
        }

        #endregion

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }
    }
}
