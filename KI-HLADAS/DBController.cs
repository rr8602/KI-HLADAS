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
        public DBController()
        {
            SetDBFile("KI-HLT_ADAS.db");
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




        private void CreateSettingDB()
        {
            //String strSQL = "CREATE TABLE APP_SETTING (\r\n    N_ID INTEGER PRIMARY KEY AUTOINCREMENT,\r\n    CAM1_IP TEXT,\r\n    CAM2_IP TEXT,\r\n    CREATE_DATE TEXT,\r\n    IS_USE TEXT\r\n);";

        }
    }
}
