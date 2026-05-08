using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace KI_HLADAS
{
    public class DBController : _SQLiteController
    {
        private static readonly System.Reflection.FieldInfo[] _modelFields
            = typeof(ST_MODEL).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        private static readonly System.Reflection.FieldInfo[] _resultFields
            = typeof(DB_RESULT).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);


        public DBController()
        {
            SetDBFile("KI-HLT_ADAS.db");
            EnsureResultColumns();
        }
        public int GetColumnNameData(String TableName, out DB_DATA dbData)
        {

            List<string> colList = GetColumnNames(TableName);

            dbData = new DB_DATA(colList.Count);

            colList = GetColumnNames(TableName);

            for (int i = 0; i < colList.Count; i++)
            {
                dbData.ColName[i] = colList[i].ToString();
            }

            return 0;
        }


        public List<DB_DATA> GetModelList()
        {
            String TableName = "CAR_MODEL";

            if (String.IsNullOrWhiteSpace(TableName)) return null;

            List<DB_DATA> dbData = new List<DB_DATA>();

            String strSQL = "SELECT DISTINCT MODEL_NAME FROM " + TableName + " WHERE IS_USE = 'Y' ORDER BY MODEL_NAME";


            GWA.STM(strSQL);
            dbData = LoadData(strSQL);
            return dbData;
        }
        public List<DB_DATA> GetModelData(String ModelName)
        {

            if (String.IsNullOrWhiteSpace(ModelName)) return null;

            List<DB_DATA> dbData = new List<DB_DATA>();

            String strSQL = "";

            strSQL = "SELECT *  FROM CAR_MODEL  WHERE MODEL_NAME = '" + ModelName + "' and IS_USE = 'Y'";

            GWA.STM(strSQL);
            dbData = LoadData(strSQL);
            return dbData;
        }

        public ST_MODEL GetModel(String ModelName)
        {
            ST_MODEL model = new ST_MODEL();

            if (String.IsNullOrWhiteSpace(ModelName)) return model;

            String strSQL = "SELECT * FROM CAR_MODEL WHERE MODEL_NAME = '" + ModelName + "' and IS_USE = 'Y'";
            GWA.STM(strSQL);
            List<DB_DATA> dbData = LoadData(strSQL);

            if (dbData == null || dbData.Count == 0) return model;

            DB_DATA data = dbData[0];
            object boxed = model;

            foreach (var field in _modelFields)
            {
                Type ft = field.FieldType;

                if (ft == typeof(String))
                    field.SetValue(boxed, data.Get(field.Name) ?? "");
                else if (ft == typeof(int))
                    field.SetValue(boxed, data.GetInt(field.Name));
                else if (ft == typeof(double))
                    field.SetValue(boxed, data.GetDouble(field.Name));
                else if (ft.IsEnum)
                    field.SetValue(boxed, Enum.ToObject(ft, data.GetInt(field.Name)));
            }

            model = (ST_MODEL)boxed;
            return model;
        }

        public int InsertCarModel(DB_DATA dbData, String ModelName)
        {
            String TableName = "CAR_MODEL";
            String strSQL = "UPDATE " + TableName + " Set IS_USE = 'N' WHERE MODEL_NAME = '" + ModelName + "'";
            Exec(strSQL);
            return InsertRow(dbData, TableName);
        }

        public int DeleteCarModel(String ModelName)
        {
            String TableName = "CAR_MODEL";
            String strSQL = "UPDATE " + TableName + " Set IS_USE = 'N' WHERE MODEL_NAME = '" + ModelName + "'";
            return Exec(strSQL);

        }

        public List<DB_DATA> GetResultData(DateTime dtStart, DateTime dtEnd)  //strDate == 2026-03-12
        {


            DateTime end = dtEnd.AddDays(1);      // 2026-03-13 00:00:00

            String StartDate = dtStart.ToString("yyyy-MM-dd HH:mm:ss");
            String EndDate = end.ToString("yyyy-MM-dd HH:mm:ss");

            String TableName = "APP_RESULT";

            String strSQL = @"
            SELECT N_ID, VIN, MODEL, START_DATE_TIME, TOTALPAN
            FROM (
                SELECT N_ID, VIN, MODEL, START_DATE_TIME, TOTALPAN,
                       ROW_NUMBER() OVER (PARTITION BY VIN ORDER BY START_DATE_TIME DESC) AS RN
                FROM " + TableName + @"
                WHERE START_DATE_TIME >= '" + StartDate + @"'
                  AND START_DATE_TIME < '" + EndDate + @"'
            ) A
            WHERE RN = 1";

            GWA.STM(strSQL);

            List<DB_DATA> dbData = new List<DB_DATA>();

            //String strSQL = "SELECT * FROM " + TableName + " WHERE START_DATE >= '" + StartDate + "'  and START_DATE < '" + EndDate + "'";
            dbData = LoadData(strSQL);
            return dbData;
        }

        public List<DB_DATA> GetResultData(String strDate)  //strDate == 2026-03-12 15:55:44
        {
            DateTime date = DateTime.Parse(strDate);
            DateTime start = date.Date;           // 2026-03-12 00:00:00
            DateTime end = start.AddDays(1);      // 2026-03-13 00:00:00

            String StartDate = start.ToString("yyyy-MM-dd HH:mm:ss");
            String EndDate = end.ToString("yyyy-MM-dd HH:mm:ss");

            List<DB_DATA> dbData = new List<DB_DATA>();
            String TableName = "APP_RESULT";
            String strSQL = "SELECT * FROM " + TableName + " WHERE START_DATE_TIME >= '" + StartDate + "'  and START_DATE_TIME < '" + EndDate + "'";
            GWA.STM(strSQL);
            dbData = LoadData(strSQL);
            return dbData;
        }

        public List<DB_DATA> GetResultDataFromVin(String VIN, String High)  //strDate == 2026-03-12 15:55:44
        {
            List<DB_DATA> dbData = new List<DB_DATA>();
            String TableName = "APP_RESULT";
            String strSQL = "SELECT * FROM " + TableName + " WHERE VIN = '" + VIN + "' ";

            if (High == "HIGH") strSQL = strSQL + "AND BEAM_TYPE = 'HIGH'";
            else strSQL = strSQL + "AND BEAM_TYPE = 'LOW'";

            strSQL = strSQL + " ORDER BY N_ID DESC";

            GWA.STM(strSQL);

            dbData = LoadData(strSQL);

            return dbData;
        }

        //너무 복잡해져서 사용하지 않음. HIGH, LOW 정렬문제
        public List<DB_DATA> GetResultDataFromVinList(List<string> vinList, String High)  //strDate == 2026-03-12 15:55:44
        {


            List<DB_DATA> dbData = new List<DB_DATA>();
            String TableName = "APP_RESULT";
            String strSQL = $"SELECT * FROM APP_RESULT WHERE VIN IN ({string.Join(",", vinList.Select(v => $"'{v}'"))})";

            if (High == "Y") strSQL = strSQL + "AND BEAM_TYPE = 'HIGH'";
            else strSQL = strSQL + "AND BEAM_TYPE = 'LOW'";

            strSQL = strSQL + " ORDER BY N_ID DESC";

            GWA.STM(strSQL);

            dbData = LoadData(strSQL);

            return dbData;
        }


        public int InsertRegInfo(DB_DATA dbData)
        {
            String TableName = "APP_RESULT";
            return InsertRow(dbData, TableName);
        }
        public String GetTestNo()
        {
            String strTestNo = "";
            String strToDay = DateTime.Now.ToString("yyyyMMdd");
            List<DB_DATA> dbData = new List<DB_DATA>();
            String TableName = "APP_RESULT";
            String strSQL = "SELECT * FROM " + TableName + " WHERE TEST_NO >= '" + strToDay + "' ORDER BY TEST_NO DESC ";
            dbData = LoadData(strSQL);

            if (dbData == null || dbData.Count == 0)
            {
                strTestNo = strToDay + "-0001";
            }
            else
            {
                strTestNo = dbData[0].Get("TEST_NO");
                strTestNo = strTestNo.Replace(strToDay + "-", "");

                //가장 큰 숫자를 찾는다. 포멧 이슈 문제가 발생할수 있어서 이렇게 처리함   ex : 20260312-15, 20260312-0016
                int nMaxNo = 0;
                for (int i = 0; i < dbData.Count; i++)
                {
                    String strNo = dbData[i].Get("TEST_NO");
                    strNo = strNo.Replace(strToDay + "-", "");

                    if (int.TryParse(strNo, out int testNo))
                    {
                        if (nMaxNo < testNo) nMaxNo = testNo;
                    }

                }

                strTestNo = strToDay + "-" + (nMaxNo + 1).ToString("D4");

            }

            return strTestNo;
        }

        public int InsertResult(DB_DATA dbData)
        {
            String TableName = "APP_RESULT";
            return InsertRow(dbData, TableName);
        }

        private const string PIVOT_SELECT =
            "SELECT MAX(N_ID) AS N_ID, VIN, MAX(MODEL) AS MODEL, " +
            "MAX(CASE WHEN BEAM_TYPE='HIGH' THEN TOTALPAN ELSE '' END) AS HIGH_RESULT, " +
            "MAX(CASE WHEN BEAM_TYPE='LOW' THEN TOTALPAN ELSE '' END) AS LOW_RESULT, " +
            "MAX(START_DATE_TIME) AS START_DATE_TIME FROM APP_RESULT ";

        // 오늘 날짜 기준 VIN별 1행
        public List<DB_DATA> GetTodayResultsPivot()
        {
            string startStr = DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss");
            string endStr = DateTime.Now.Date.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss");
            string strSQL = PIVOT_SELECT +
                "WHERE START_DATE_TIME >= ? AND START_DATE_TIME < ? " +
                "GROUP BY VIN ORDER BY MAX(N_ID) DESC";
            return LoadDataWithParam(strSQL, startStr, endStr);
        }

        // 날짜 필터 VIN별 1행
        public List<DB_DATA> GetResultDataPivot(string strDate)
        {
            DateTime date = DateTime.Parse(strDate);
            string startStr = date.Date.ToString("yyyy-MM-dd HH:mm:ss");
            string endStr = date.Date.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss");
            string strSQL = PIVOT_SELECT +
                "WHERE START_DATE_TIME >= ? AND START_DATE_TIME < ? " +
                "GROUP BY VIN ORDER BY MAX(N_ID) DESC";
            return LoadDataWithParam(strSQL, startStr, endStr);
        }

        // 전체 DB에서 해당 VIN 존재 여부 확인
        public bool VinExists(string vin)
        {
            if (string.IsNullOrEmpty(vin)) return false;
            List<DB_DATA> rows = LoadDataWithParam(
                "SELECT COUNT(*) AS CNT FROM APP_RESULT WHERE VIN=?", vin);
            if (rows == null || rows.Count == 0) return false;
            string cnt = rows[0].Get("CNT") ?? "0";
            int.TryParse(cnt, out int n);
            return n > 0;
        }

        // 가장 최근 완료된 VIN의 합산 1행
        public List<DB_DATA> GetLatestVinResultPivot()
        {
            string strSQL = PIVOT_SELECT +
                "WHERE VIN = " +
                "(SELECT VIN FROM APP_RESULT ORDER BY N_ID DESC LIMIT 1) " +
                "GROUP BY VIN";
            return LoadData(strSQL);
        }

        private void EnsureResultColumns()
        {
            try
            {
                List<string> existing = GetColumnNames("APP_RESULT");
                foreach (var field in _resultFields)
                {
                    if (existing != null && existing.Contains(field.Name))
                        continue;
                    Exec("ALTER TABLE APP_RESULT ADD COLUMN " + field.Name + " TEXT DEFAULT ''");
                }
            }
            catch { }
        }

        public int InsertHLTResult(string testNo, string beamType,
            DB_RESULT result, string startDateTime, string finishDateTime)
        {
            result.TEST_NO = testNo;
            result.BEAM_TYPE = beamType;
            result.START_DATE_TIME = startDateTime;
            result.FINISH_DATE_TIME = finishDateTime;
            result.TEST_OK = result.TOTALPAN;

            DB_DATA data = new DB_DATA(_resultFields.Length);
            object boxed = result;
            int idx = 0;
            for (int i = 0; i < _resultFields.Length; i++)
            {
                if (_resultFields[i].Name == "N_ID") continue;
                data.ColName[idx] = _resultFields[i].Name;
                data.ColValue[idx] = (_resultFields[i].GetValue(boxed) as string) ?? "";
                idx++;
            }
            return InsertResult(data);
        }

        #region ADAS 결과

        public void InsertADASResult(string vin, string model,
            string camFoeX, string camFoeY, string camRoll, string camHeight, string camStatus,
            string radEolResult, string radCurElev, string radCurAzNear, string radCurAzFar,
            string radEolElev, string radEolAzNear, string radEolAzFar)
        {
            string sql = string.Format(
                "INSERT OR REPLACE INTO APP_ADAS_RESULT (VIN, MODEL, " +
                "CAM_FOEX, CAM_FOEY, CAM_ROLL, CAM_HEIGHT, CAM_STATUS, " +
                "RAD_EOL_RESULT, RAD_CUR_ELEV, RAD_CUR_AZ_NEAR, RAD_CUR_AZ_FAR, " +
                "RAD_EOL_ELEV, RAD_EOL_AZ_NEAR, RAD_EOL_AZ_FAR, " +
                "TEST_DATE, CREATE_DATE, IS_USE) VALUES (" +
                "'{0}','{1}'," +
                "'{2}','{3}','{4}','{5}','{6}'," +
                "'{7}','{8}','{9}','{10}'," +
                "'{11}','{12}','{13}'," +
                "'{14}','{15}','Y')",
                Esc(vin), Esc(model),
                Esc(camFoeX), Esc(camFoeY), Esc(camRoll), Esc(camHeight), Esc(camStatus),
                Esc(radEolResult), Esc(radCurElev), Esc(radCurAzNear), Esc(radCurAzFar),
                Esc(radEolElev), Esc(radEolAzNear), Esc(radEolAzFar),
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            Exec(sql);
        }

        public DB_DATA FindADASResultByVIN(string vin)
        {
            string sql = string.Format(
                "SELECT * FROM APP_ADAS_RESULT WHERE VIN = '{0}' AND IS_USE = 'Y' ORDER BY N_ID DESC LIMIT 1",
                Esc(vin));
            List<DB_DATA> rows = LoadData(sql);
            if (rows != null && rows.Count > 0)
                return rows[0];
            return null;
        }

        private string Esc(string val)
        {
            if (val == null) return "";
            return val.Replace("'", "''");
        }

        #endregion

        #region 모델 부분 UPDATE

        public void UpdateModelOffset(string modelName, int offsetLX, int offsetLY, int offsetRX, int offsetRY, int cutoffType)
        {
            string sql = string.Format(
                "UPDATE CAR_MODEL SET ADM_OFFSET_LX='{0}', ADM_OFFSET_LY='{1}', ADM_OFFSET_RX='{2}', ADM_OFFSET_RY='{3}', ADM_CUTOFF_TYPE='{4}' WHERE MODEL_NAME='{5}' AND IS_USE='Y'",
                offsetLX, offsetLY, offsetRX, offsetRY, cutoffType, Esc(modelName));
            Exec(sql);
        }

        public int UpdateCarModel(DB_DATA data, string modelName)
        {
            if (data == null || string.IsNullOrEmpty(modelName)) return -1;

            StringBuilder sb = new StringBuilder("UPDATE CAR_MODEL SET ");
            bool first = true;
            for (int i = 0; i < data.ColCount; i++)
            {
                string col = data.ColName[i];
                if (string.IsNullOrEmpty(col)) continue;
                if (col == "N_ID" || col == "IS_USE" || col == "CREATE_DATE") continue;

                if (!first) sb.Append(", ");
                sb.AppendFormat("{0}='{1}'", col, Esc(data.ColValue[i] ?? ""));
                first = false;
            }
            sb.AppendFormat(" WHERE MODEL_NAME='{0}' AND IS_USE='Y'", Esc(modelName));
            return Exec(sb.ToString());
        }

        #endregion
    }
}