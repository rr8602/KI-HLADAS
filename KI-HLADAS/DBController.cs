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

        public List<DB_DATA> GetSettingData()
        {
            List<DB_DATA> dbData = new List<DB_DATA>();
            String TableName = "APP_SETTING";
            String strSQL = "SELECT * FROM "+ TableName + " WHERE IS_USE = 'Y' LIMIT 1";
            dbData = LoadData(strSQL);
            return dbData;
        }

        public int InsertSetting(DB_DATA dbData)
        {
            String TableName = "APP_SETTING";
            String strSQL = "UPDATE " + TableName + " Set IS_USE = 'N'";
            Exec(strSQL);


            return InsertRow(dbData, TableName);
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
