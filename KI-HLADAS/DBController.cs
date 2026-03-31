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
        private static readonly string[] HLT_COLUMNS = new string[]
        {
            "BEAM_TYPE",   // HIGH / LOW 구분
            "TYPE",        // 검사유형
            "L_CD",        // 좌측 광도(cd)
            "L_UD",        // 좌측 상하(mm)
            "L_LR",        // 좌측 좌우(mm)
            "R_CD",        // 우측 광도(cd)
            "R_UD",        // 우측 상하(mm)
            "R_LR",        // 우측 좌우(mm)
            "L_CD_PAN",    // 좌측 광도 판정
            "L_UD_PAN",    // 좌측 상하 판정
            "L_LR_PAN",    // 좌측 좌우 판정
            "R_CD_PAN",    // 우측 광도 판정
            "R_UD_PAN",    // 우측 상하 판정
            "R_LR_PAN",    // 우측 좌우 판정
            "TOTALPAN",    // 종합 판정
            "HEIGHT_L",    // 좌측 전조등 높이
            "HEIGHT_R",    // 우측 전조등 높이
            "SEND",        // 서버 전송 여부
            "TEST_DATE"    // 검사 일시
        };

        public DBController()
        {
            SetDBFile("KI-HLT_ADAS.db");
            EnsureHLTColumns();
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


        public List<DB_DATA> GetModelList()  //strDate == 2026-03-12 15:55:44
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

            List<DB_DATA> dbData = new List<DB_DATA>();

            String strSQL = "";

            strSQL = "SELECT *  FROM CAR_MODEL  WHERE MODEL_NAME = '" + ModelName + "' and IS_USE = 'Y'";

            GWA.STM(strSQL);
            dbData = LoadData(strSQL);

            if (dbData == null || dbData.Count == 0) return model;

            DB_DATA data = dbData[0];

            model.N_ID = data.Get("N_ID");
            model.MODEL_NAME = data.Get("MODEL_NAME");
            model.MODEL_HANDLE_POS = data.Get("MODEL_HANDLE_POS");
            model.MODEL_ALIGN_METHOD = data.Get("MODEL_ALIGN_METHOD");
            model.MODEL_MEASURE_TYPE = data.Get("MODEL_MEASURE_TYPE");
            model.MODEL_HIGH_HOR_DISTANCE = data.Get("MODEL_HIGH_HOR_DISTANCE");
            model.MODEL_HIGH_VER_DISTANCE = data.Get("MODEL_HIGH_VER_DISTANCE");
            model.MODEL_HIGH_DEP_DISTANCE = data.Get("MODEL_HIGH_DEP_DISTANCE");
            model.MODEL_LOW_HOR_DISTANCE = data.Get("MODEL_LOW_HOR_DISTANCE");
            model.MODEL_LOW_VER_DISTANCE = data.Get("MODEL_LOW_VER_DISTANCE");
            model.MODEL_LOW_DEP_DISTANCE = data.Get("MODEL_LOW_DEP_DISTANCE");
            model.STD_LOW_CD_HIGH = data.Get("STD_LOW_CD_HIGH");
            model.STD_LOW_CD_LOW = data.Get("STD_LOW_CD_LOW");
            model.STD_LOW_LEFT_LAMP_HIGH_LIMIT = data.Get("STD_LOW_LEFT_LAMP_HIGH_LIMIT");
            model.STD_LOW_LEFT_LAMP_LOW_LIMIT = data.Get("STD_LOW_LEFT_LAMP_LOW_LIMIT");
            model.STD_LOW_LEFT_LAMP_LEFT_LIMIT = data.Get("STD_LOW_LEFT_LAMP_LEFT_LIMIT");
            model.STD_LOW_LEFT_LAMP_RIGHT_LIMIT = data.Get("STD_LOW_LEFT_LAMP_RIGHT_LIMIT");
            model.STD_LOW_RIGHT_LAMP_HIGH_LIMIT = data.Get("STD_LOW_RIGHT_LAMP_HIGH_LIMIT");
            model.STD_LOW_RIGHT_LAMP_LOW_LIMIT = data.Get("STD_LOW_RIGHT_LAMP_LOW_LIMIT");
            model.STD_LOW_RIGHT_LAMP_LEFT_LIMIT = data.Get("STD_LOW_RIGHT_LAMP_LEFT_LIMIT");
            model.STD_LOW_RIGHT_LAMP_RIGHT_LIMIT = data.Get("STD_LOW_RIGHT_LAMP_RIGHT_LIMIT");
            model.STD_HIGH_CD_HIGH = data.Get("STD_HIGH_CD_HIGH");
            model.STD_HIGH_CD_LOW = data.Get("STD_HIGH_CD_LOW");
            model.STD_HIGH_LEFT_LAMP_HIGH_LIMIT = data.Get("STD_HIGH_LEFT_LAMP_HIGH_LIMIT");
            model.STD_HIGH_LEFT_LAMP_LOW_LIMIT = data.Get("STD_HIGH_LEFT_LAMP_LOW_LIMIT");
            model.STD_HIGH_LEFT_LAMP_LEFT_LIMIT = data.Get("STD_HIGH_LEFT_LAMP_LEFT_LIMIT");
            model.STD_HIGH_LEFT_LAMP_RIGHT_LIMIT = data.Get("STD_HIGH_LEFT_LAMP_RIGHT_LIMIT");
            model.STD_HIGH_RIGHT_LAMP_HIGH_LIMIT = data.Get("STD_HIGH_RIGHT_LAMP_HIGH_LIMIT");
            model.STD_HIGH_RIGHT_LAMP_LOW_LIMIT = data.Get("STD_HIGH_RIGHT_LAMP_LOW_LIMIT");
            model.STD_HIGH_RIGHT_LAMP_LEFT_LIMIT = data.Get("STD_HIGH_RIGHT_LAMP_LEFT_LIMIT");
            model.STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT = data.Get("STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT");
            model.ADAS_HOR_DISTANCE = data.Get("ADAS_HOR_DISTANCE");
            model.ADAS_VER_DISTANCE = data.Get("ADAS_VER_DISTANCE");
            model.ADAS_DEP_DISTANCE = data.Get("ADAS_DEP_DISTANCE");
            model.ADM_ALG_HOT_POINT = data.Get("ADM_ALG_HOT_POINT");
            model.ADM_ALG_CUT_OFF = data.Get("ADM_ALG_CUT_OFF");
            model.ADM_OFFSET_LX = data.Get("ADM_OFFSET_LX");
            model.ADM_OFFSET_RX = data.Get("ADM_OFFSET_RX");
            model.ADM_OFFSET_LY = data.Get("ADM_OFFSET_LY");
            model.ADM_OFFSET_RY = data.Get("ADM_OFFSET_RY");
            model.ADM_ALIGN_EXPOSURE_L = data.Get("ADM_ALIGN_EXPOSURE_L");
            model.ADM_ALIGN_EXPOSURE_R = data.Get("ADM_ALIGN_EXPOSURE_R");
            model.ADM_ALIGN_MARGIN_X = data.Get("ADM_ALIGN_MARGIN_X");
            model.ADM_ALIGN_MARGIN_Y = data.Get("ADM_ALIGN_MARGIN_Y");
            model.ADM_ALIGN_ALG_L = data.Get("ADM_ALIGN_ALG_L");
            model.ADM_ALIGN_ALG_R = data.Get("ADM_ALIGN_ALG_R");
            model.CREATE_DATE = data.Get("CREATE_DATE");
            model.IS_USE = data.Get("IS_USE");



            return model;
        }
        public List<DB_DATA> GetSettingData()
        {
            List<DB_DATA> dbData = new List<DB_DATA>();
            String TableName = "APP_SETTING";
            String strSQL = "SELECT * FROM " + TableName + " WHERE IS_USE = 'Y' LIMIT 1";
            dbData = LoadData(strSQL);
            return dbData;
        }
        public ST_SETTING GetSetting()
        {
            ST_SETTING setting = new ST_SETTING();
            List<DB_DATA> dbData = new List<DB_DATA>();
            String TableName = "APP_SETTING";
            String strSQL = "SELECT * FROM " + TableName + " WHERE IS_USE = 'Y' LIMIT 1";
            dbData = LoadData(strSQL);

            if (dbData == null || dbData.Count == 0) return setting;
            DB_DATA data = dbData[0];

            setting.N_ID = data.Get("N_ID");
            setting.PLC_IP = data.Get("PLC_IP");
            setting.PLC_PORT = data.Get("PLC_PORT");
            setting.SEC_JUDGE = data.Get("SEC_JUDGE");
            setting.SEC_DISPLAY = data.Get("SEC_DISPLAY");
            setting.MEASURE_DIRECTION = data.Get("MEASURE_DIRECTION");
            setting.MEASURE_ORDER = data.Get("MEASURE_ORDER");
            setting.MEASURE_UNIT = data.Get("MEASURE_UNIT");
            setting.MEASURE_OK_SCOPE = data.Get("MEASURE_OK_SCOPE");
            setting.DISTANCE_VEHICLE_CENTER = data.Get("DISTANCE_VEHICLE_CENTER");
            setting.DISTANCE_STD_HEIGHT = data.Get("DISTANCE_STD_HEIGHT");
            setting.DISTANCE_LR_MAX_LIMIT = data.Get("DISTANCE_LR_MAX_LIMIT");
            setting.DISTANCE_UD_MAX_LIMIT = data.Get("DISTANCE_UD_MAX_LIMIT");
            setting.AUTO_HOME_COUNT = data.Get("AUTO_HOME_COUNT");
            setting.CREATE_DATE = data.Get("CREATE_DATE");
            setting.IS_USE = data.Get("");

            return setting;
        }
        public int InsertSetting(DB_DATA dbData)
        {
            String TableName = "APP_SETTING";
            String strSQL = "UPDATE " + TableName + " Set IS_USE = 'N'";
            Exec(strSQL);


            return InsertRow(dbData, TableName);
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
            String strSQL = "SELECT * FROM " + TableName + " WHERE START_DATE >= '"+StartDate+ "'  and START_DATE < '" + EndDate+"'";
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

            strSQL = strSQL + " ORDER BY CREATE_DATE DESC";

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

            strSQL = strSQL + " ORDER BY CREATE_DATE DESC";

            GWA.STM(strSQL);

            dbData = LoadData(strSQL);



            return dbData;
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
                for(int i = 0 ; i < dbData.Count; i++)
                {
                    String strNo = dbData[i].Get("TEST_NO");
                    strNo = strNo.Replace(strToDay + "-", "");

                    if (int.TryParse(strNo, out int testNo))
                    {
                        if(nMaxNo < testNo) nMaxNo = testNo;
                    }

                }

                strTestNo = strToDay +"-"+(nMaxNo + 1).ToString("D4");

            }

            return strTestNo;
        }

        public int InsertResult(DB_DATA dbData)
        {
            String TableName = "APP_RESULT";
            return InsertRow(dbData, TableName);
        }




        private void EnsureHLTColumns()
        {
            try
            {
                List<string> existing = GetColumnNames("APP_RESULT");
                foreach (string col in HLT_COLUMNS)
                {
                    if (existing != null && existing.Contains(col))
                        continue;

                    string sql = "ALTER TABLE APP_RESULT ADD COLUMN " + col + " TEXT DEFAULT ''";
                    Exec(sql);
                }
            }
            catch { }
        }

        public int InsertHLTResult(string testNo, string beamType,
            HLT.Models.HLTInspectionResult result)
        {
            int colCount = 7 + HLT_COLUMNS.Length; // TEST_NO + CREATE_DATE + START_DATE_TIME + IS_USE + TEST_OK + VIN + MODEL + HLT columns
            DB_DATA data = new DB_DATA(colCount);

            int idx = 0;
            data.ColName[idx] = "TEST_NO";          data.ColValue[idx] = testNo; idx++;
            data.ColName[idx] = "CREATE_DATE";       data.ColValue[idx] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); idx++;
            data.ColName[idx] = "START_DATE_TIME";   data.ColValue[idx] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); idx++;
            data.ColName[idx] = "IS_USE";            data.ColValue[idx] = "Y"; idx++;
            data.ColName[idx] = "TEST_OK";           data.ColValue[idx] = result.TOTALPAN; idx++;
            data.ColName[idx] = "VIN";               data.ColValue[idx] = result.VIN; idx++;
            data.ColName[idx] = "MODEL";             data.ColValue[idx] = result.MODEL; idx++;

            data.ColName[idx] = "BEAM_TYPE";    data.ColValue[idx] = beamType; idx++;
            data.ColName[idx] = "TYPE";         data.ColValue[idx] = result.TYPE; idx++;
            data.ColName[idx] = "L_CD";         data.ColValue[idx] = result.L_CD; idx++;
            data.ColName[idx] = "L_UD";         data.ColValue[idx] = result.L_UD; idx++;
            data.ColName[idx] = "L_LR";         data.ColValue[idx] = result.L_LR; idx++;
            data.ColName[idx] = "R_CD";         data.ColValue[idx] = result.R_CD; idx++;
            data.ColName[idx] = "R_UD";         data.ColValue[idx] = result.R_UD; idx++;
            data.ColName[idx] = "R_LR";         data.ColValue[idx] = result.R_LR; idx++;
            data.ColName[idx] = "L_CD_PAN";     data.ColValue[idx] = result.L_CD_PAN; idx++;
            data.ColName[idx] = "L_UD_PAN";     data.ColValue[idx] = result.L_UD_PAN; idx++;
            data.ColName[idx] = "L_LR_PAN";     data.ColValue[idx] = result.L_LR_PAN; idx++;
            data.ColName[idx] = "R_CD_PAN";     data.ColValue[idx] = result.R_CD_PAN; idx++;
            data.ColName[idx] = "R_UD_PAN";     data.ColValue[idx] = result.R_UD_PAN; idx++;
            data.ColName[idx] = "R_LR_PAN";     data.ColValue[idx] = result.R_LR_PAN; idx++;
            data.ColName[idx] = "TOTALPAN";     data.ColValue[idx] = result.TOTALPAN; idx++;
            data.ColName[idx] = "HEIGHT_L";     data.ColValue[idx] = result.HEIGHT_L; idx++;
            data.ColName[idx] = "HEIGHT_R";     data.ColValue[idx] = result.HEIGHT_R; idx++;
            data.ColName[idx] = "SEND";         data.ColValue[idx] = result.SEND; idx++;
            data.ColName[idx] = "TEST_DATE";    data.ColValue[idx] = result.TEST_DATE; idx++;

            return InsertResult(data);
        }

        private void CreateSettingDB()
        {
            //String strSQL = "CREATE TABLE APP_SETTING (\r\n    N_ID INTEGER PRIMARY KEY AUTOINCREMENT,\r\n    CAM1_IP TEXT,\r\n    CAM2_IP TEXT,\r\n    CREATE_DATE TEXT,\r\n    IS_USE TEXT\r\n);";

        }
    }
}
