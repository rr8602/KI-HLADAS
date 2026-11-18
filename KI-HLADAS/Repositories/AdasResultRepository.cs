using System;
using System.Collections.Generic;
using System.Data.OleDb;
using KI_HLADAS.Models;

namespace KI_HLADAS.Repositories
{
    public class AdasResultRepository : BaseRepository
    {
        public AdasResultRepository(string mdbPath) : base(mdbPath)
        {
            EnsureTable("ADAS_RESULT", SqlCreateTable);
        }

        public AdasResult GetByTestNo(string testNo)
        {
            return QuerySingle(
                "SELECT * FROM ADAS_RESULT WHERE TEST_NO=?",
                ReadRow, P(testNo));
        }

        public List<AdasResult> GetByVin(string vin)
        {
            return Query(
                "SELECT * FROM ADAS_RESULT WHERE VIN=? ORDER BY TEST_NO DESC",
                ReadRow, P(vin));
        }

        public List<AdasResult> GetByDate(DateTime date)
        {
            string start = date.Date.ToString("yyyy-MM-dd HH:mm:ss");
            string end = date.Date.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss");
            return Query(
                "SELECT * FROM ADAS_RESULT WHERE START_DATE_TIME>=? AND START_DATE_TIME<?",
                ReadRow, P(start), P(end));
        }

        public void Insert(AdasResult r)
        {
            Execute(@"INSERT INTO ADAS_RESULT
                (TEST_NO, VIN, MODEL, START_DATE_TIME, FINISH_DATE_TIME,
                 CAM_FOEX, CAM_FOEY, CAM_ROLL, CAM_HEIGHT, CAM_STATUS,
                 RAD_EOL_RESULT, RAD_CUR_ELEV, RAD_CUR_AZ_NEAR, RAD_CUR_AZ_FAR,
                 RAD_EOL_ELEV, RAD_EOL_AZ_NEAR, RAD_EOL_AZ_FAR,
                 AEBS_HOR, AEBS_VER, AEBS_RESULT,
                 LDWS_HOR, LDWS_VER, LDWS_RESULT,
                 TOTAL_PAN, SEND, TEST_DATE)
                VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)",
                P(r.TestNo), P(r.Vin), P(r.Model),
                P(r.StartDateTime), P(r.FinishDateTime),
                P(r.CamFoeX), P(r.CamFoeY), P(r.CamRoll), P(r.CamHeight), P(r.CamStatus),
                P(r.RadEolResult), P(r.RadCurElev), P(r.RadCurAzNear), P(r.RadCurAzFar),
                P(r.RadEolElev), P(r.RadEolAzNear), P(r.RadEolAzFar),
                P(r.AebsHor), P(r.AebsVer), P(r.AebsResult),
                P(r.LdwsHor), P(r.LdwsVer), P(r.LdwsResult),
                P(r.TotalPan), P(r.Send), P(r.TestDate));
        }

        public void UpdateSend(string testNo, string send)
        {
            Execute("UPDATE ADAS_RESULT SET SEND=? WHERE TEST_NO=?",
                P(send), P(testNo));
        }

        #region Row Mapper

        private static AdasResult ReadRow(OleDbDataReader r)
        {
            return new AdasResult
            {
                TestNo = GetStr(r, "TEST_NO"),
                Vin = GetStr(r, "VIN"),
                Model = GetStr(r, "MODEL"),
                StartDateTime = GetStr(r, "START_DATE_TIME"),
                FinishDateTime = GetStr(r, "FINISH_DATE_TIME"),
                CamFoeX = GetStr(r, "CAM_FOEX"),
                CamFoeY = GetStr(r, "CAM_FOEY"),
                CamRoll = GetStr(r, "CAM_ROLL"),
                CamHeight = GetStr(r, "CAM_HEIGHT"),
                CamStatus = GetStr(r, "CAM_STATUS"),
                RadEolResult = GetStr(r, "RAD_EOL_RESULT"),
                RadCurElev = GetStr(r, "RAD_CUR_ELEV"),
                RadCurAzNear = GetStr(r, "RAD_CUR_AZ_NEAR"),
                RadCurAzFar = GetStr(r, "RAD_CUR_AZ_FAR"),
                RadEolElev = GetStr(r, "RAD_EOL_ELEV"),
                RadEolAzNear = GetStr(r, "RAD_EOL_AZ_NEAR"),
                RadEolAzFar = GetStr(r, "RAD_EOL_AZ_FAR"),
                AebsHor = GetStr(r, "AEBS_HOR"),
                AebsVer = GetStr(r, "AEBS_VER"),
                AebsResult = GetStr(r, "AEBS_RESULT"),
                LdwsHor = GetStr(r, "LDWS_HOR"),
                LdwsVer = GetStr(r, "LDWS_VER"),
                LdwsResult = GetStr(r, "LDWS_RESULT"),
                TotalPan = GetStr(r, "TOTAL_PAN"),
                Send = GetStr(r, "SEND"),
                TestDate = GetStr(r, "TEST_DATE")
            };
        }

        #endregion

        #region DDL (Jet 4.0)

        private const string SqlCreateTable = @"
CREATE TABLE ADAS_RESULT (
    TEST_NO          TEXT(50) PRIMARY KEY,
    VIN              TEXT(50),
    MODEL            TEXT(100),
    START_DATE_TIME  TEXT(50),
    FINISH_DATE_TIME TEXT(50),
    CAM_FOEX         TEXT(20),
    CAM_FOEY         TEXT(20),
    CAM_ROLL         TEXT(20),
    CAM_HEIGHT       TEXT(20),
    CAM_STATUS       TEXT(20),
    RAD_EOL_RESULT   TEXT(10),
    RAD_CUR_ELEV     TEXT(20),
    RAD_CUR_AZ_NEAR  TEXT(20),
    RAD_CUR_AZ_FAR   TEXT(20),
    RAD_EOL_ELEV     TEXT(20),
    RAD_EOL_AZ_NEAR  TEXT(20),
    RAD_EOL_AZ_FAR   TEXT(20),
    AEBS_HOR         TEXT(20),
    AEBS_VER         TEXT(20),
    AEBS_RESULT      TEXT(10),
    LDWS_HOR         TEXT(20),
    LDWS_VER         TEXT(20),
    LDWS_RESULT      TEXT(10),
    TOTAL_PAN        TEXT(10),
    SEND             TEXT(10),
    TEST_DATE        TEXT(50)
)";

        #endregion
    }
}
