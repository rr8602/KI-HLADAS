using System;
using System.Collections.Generic;
using System.Data.OleDb;
using KI_HLADAS.Models;

namespace KI_HLADAS.Repositories
{
    public class HltResultRepository : BaseRepository
    {
        public HltResultRepository(string mdbPath) : base(mdbPath)
        {
            EnsureTable("HLT_RESULT", SqlCreateTable);
        }

        public HltResult GetByTestNo(string testNo)
        {
            return QuerySingle(
                "SELECT * FROM HLT_RESULT WHERE TEST_NO=?",
                ReadRow, P(testNo));
        }

        public List<HltResult> GetByVin(string vin)
        {
            return Query(
                "SELECT * FROM HLT_RESULT WHERE VIN=? ORDER BY TEST_NO DESC",
                ReadRow, P(vin));
        }

        public List<HltResult> GetByDate(DateTime date)
        {
            string start = date.Date.ToString("yyyy-MM-dd HH:mm:ss");
            string end = date.Date.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss");
            return Query(
                "SELECT * FROM HLT_RESULT WHERE START_DATE_TIME>=? AND START_DATE_TIME<?",
                ReadRow, P(start), P(end));
        }

        public List<HltResult> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            string start = startDate.Date.ToString("yyyy-MM-dd HH:mm:ss");
            string end = endDate.Date.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss");
            return Query(
                "SELECT * FROM HLT_RESULT WHERE START_DATE_TIME>=? AND START_DATE_TIME<? ORDER BY TEST_NO DESC",
                ReadRow, P(start), P(end));
        }

        public string GetNextTestNo()
        {
            string today = DateTime.Now.ToString("yyyyMMdd");
            var rows = Query(
                "SELECT TEST_NO FROM HLT_RESULT WHERE TEST_NO LIKE ? ORDER BY TEST_NO DESC",
                r => GetStr(r, "TEST_NO"), P(today + "%"));

            if (rows.Count == 0)
                return today + "-0001";

            int max = 0;
            foreach (var no in rows)
            {
                string suffix = no.Replace(today + "-", "");
                if (int.TryParse(suffix, out int n) && n > max)
                    max = n;
            }
            return today + "-" + (max + 1).ToString("D4");
        }

        public List<HltResult> GetTodayResults()
        {
            return GetByDate(DateTime.Today);
        }

        public HltResult GetLatestByVin(string vin)
        {
            var rows = GetByVin(vin);
            return rows.Count > 0 ? rows[0] : null;
        }

        public HltResult GetLatest()
        {
            return QuerySingle(
                "SELECT TOP 1 * FROM HLT_RESULT ORDER BY TEST_NO DESC",
                ReadRow);
        }

        public void Insert(HltResult r)
        {
            Execute(@"INSERT INTO HLT_RESULT
                (TEST_NO, VIN, MODEL, START_DATE_TIME, FINISH_DATE_TIME,
                 HIGH_L_CD_BEFORE, HIGH_L_UD_BEFORE, HIGH_L_LR_BEFORE,
                 HIGH_R_CD_BEFORE, HIGH_R_UD_BEFORE, HIGH_R_LR_BEFORE,
                 HIGH_L_CD, HIGH_L_UD, HIGH_L_LR,
                 HIGH_R_CD, HIGH_R_UD, HIGH_R_LR,
                 HIGH_L_CD_PAN, HIGH_L_UD_PAN, HIGH_L_LR_PAN,
                 HIGH_R_CD_PAN, HIGH_R_UD_PAN, HIGH_R_LR_PAN,
                 LOW_L_CD_BEFORE, LOW_L_UD_BEFORE, LOW_L_LR_BEFORE,
                 LOW_R_CD_BEFORE, LOW_R_UD_BEFORE, LOW_R_LR_BEFORE,
                 LOW_L_CD, LOW_L_UD, LOW_L_LR,
                 LOW_R_CD, LOW_R_UD, LOW_R_LR,
                 LOW_L_CD_PAN, LOW_L_UD_PAN, LOW_L_LR_PAN,
                 LOW_R_CD_PAN, LOW_R_UD_PAN, LOW_R_LR_PAN,
                 HIGH_TOTAL_PAN, LOW_TOTAL_PAN,
                 TOTAL_PAN, HEIGHT_L, HEIGHT_R, SEND, TEST_DATE)
                VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,
                        ?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)",
                P(r.TestNo), P(r.Vin), P(r.Model),
                P(r.StartDateTime), P(r.FinishDateTime),
                P(r.HighLCdBefore), P(r.HighLUdBefore), P(r.HighLLrBefore),
                P(r.HighRCdBefore), P(r.HighRUdBefore), P(r.HighRLrBefore),
                P(r.HighLCd), P(r.HighLUd), P(r.HighLLr),
                P(r.HighRCd), P(r.HighRUd), P(r.HighRLr),
                P(r.HighLCdPan), P(r.HighLUdPan), P(r.HighLLrPan),
                P(r.HighRCdPan), P(r.HighRUdPan), P(r.HighRLrPan),
                P(r.LowLCdBefore), P(r.LowLUdBefore), P(r.LowLLrBefore),
                P(r.LowRCdBefore), P(r.LowRUdBefore), P(r.LowRLrBefore),
                P(r.LowLCd), P(r.LowLUd), P(r.LowLLr),
                P(r.LowRCd), P(r.LowRUd), P(r.LowRLr),
                P(r.LowLCdPan), P(r.LowLUdPan), P(r.LowLLrPan),
                P(r.LowRCdPan), P(r.LowRUdPan), P(r.LowRLrPan),
                P(r.HighTotalPan), P(r.LowTotalPan),
                P(r.TotalPan), P(r.HeightL), P(r.HeightR),
                P(r.Send), P(r.TestDate));
        }

        public void UpdateSend(string testNo, string send)
        {
            Execute("UPDATE HLT_RESULT SET SEND=? WHERE TEST_NO=?",
                P(send), P(testNo));
        }

        #region Row Mapper

        private static HltResult ReadRow(OleDbDataReader r)
        {
            return new HltResult
            {
                TestNo = GetStr(r, "TEST_NO"),
                Vin = GetStr(r, "VIN"),
                Model = GetStr(r, "MODEL"),
                StartDateTime = GetStr(r, "START_DATE_TIME"),
                FinishDateTime = GetStr(r, "FINISH_DATE_TIME"),
                HighLCdBefore = GetStr(r, "HIGH_L_CD_BEFORE"),
                HighLUdBefore = GetStr(r, "HIGH_L_UD_BEFORE"),
                HighLLrBefore = GetStr(r, "HIGH_L_LR_BEFORE"),
                HighRCdBefore = GetStr(r, "HIGH_R_CD_BEFORE"),
                HighRUdBefore = GetStr(r, "HIGH_R_UD_BEFORE"),
                HighRLrBefore = GetStr(r, "HIGH_R_LR_BEFORE"),
                HighLCd = GetStr(r, "HIGH_L_CD"),
                HighLUd = GetStr(r, "HIGH_L_UD"),
                HighLLr = GetStr(r, "HIGH_L_LR"),
                HighRCd = GetStr(r, "HIGH_R_CD"),
                HighRUd = GetStr(r, "HIGH_R_UD"),
                HighRLr = GetStr(r, "HIGH_R_LR"),
                HighLCdPan = GetStr(r, "HIGH_L_CD_PAN"),
                HighLUdPan = GetStr(r, "HIGH_L_UD_PAN"),
                HighLLrPan = GetStr(r, "HIGH_L_LR_PAN"),
                HighRCdPan = GetStr(r, "HIGH_R_CD_PAN"),
                HighRUdPan = GetStr(r, "HIGH_R_UD_PAN"),
                HighRLrPan = GetStr(r, "HIGH_R_LR_PAN"),
                LowLCdBefore = GetStr(r, "LOW_L_CD_BEFORE"),
                LowLUdBefore = GetStr(r, "LOW_L_UD_BEFORE"),
                LowLLrBefore = GetStr(r, "LOW_L_LR_BEFORE"),
                LowRCdBefore = GetStr(r, "LOW_R_CD_BEFORE"),
                LowRUdBefore = GetStr(r, "LOW_R_UD_BEFORE"),
                LowRLrBefore = GetStr(r, "LOW_R_LR_BEFORE"),
                LowLCd = GetStr(r, "LOW_L_CD"),
                LowLUd = GetStr(r, "LOW_L_UD"),
                LowLLr = GetStr(r, "LOW_L_LR"),
                LowRCd = GetStr(r, "LOW_R_CD"),
                LowRUd = GetStr(r, "LOW_R_UD"),
                LowRLr = GetStr(r, "LOW_R_LR"),
                LowLCdPan = GetStr(r, "LOW_L_CD_PAN"),
                LowLUdPan = GetStr(r, "LOW_L_UD_PAN"),
                LowLLrPan = GetStr(r, "LOW_L_LR_PAN"),
                LowRCdPan = GetStr(r, "LOW_R_CD_PAN"),
                LowRUdPan = GetStr(r, "LOW_R_UD_PAN"),
                LowRLrPan = GetStr(r, "LOW_R_LR_PAN"),
                HighTotalPan = GetStr(r, "HIGH_TOTAL_PAN"),
                LowTotalPan = GetStr(r, "LOW_TOTAL_PAN"),
                TotalPan = GetStr(r, "TOTAL_PAN"),
                HeightL = GetStr(r, "HEIGHT_L"),
                HeightR = GetStr(r, "HEIGHT_R"),
                Send = GetStr(r, "SEND"),
                TestDate = GetStr(r, "TEST_DATE")
            };
        }

        #endregion

        #region DDL (Jet 4.0)

        private const string SqlCreateTable = @"
CREATE TABLE HLT_RESULT (
    TEST_NO          TEXT(50) PRIMARY KEY,
    VIN              TEXT(50),
    MODEL            TEXT(100),
    START_DATE_TIME  TEXT(50),
    FINISH_DATE_TIME TEXT(50),
    HIGH_L_CD_BEFORE TEXT(20), HIGH_L_UD_BEFORE TEXT(20), HIGH_L_LR_BEFORE TEXT(20),
    HIGH_R_CD_BEFORE TEXT(20), HIGH_R_UD_BEFORE TEXT(20), HIGH_R_LR_BEFORE TEXT(20),
    HIGH_L_CD TEXT(20), HIGH_L_UD TEXT(20), HIGH_L_LR TEXT(20),
    HIGH_R_CD TEXT(20), HIGH_R_UD TEXT(20), HIGH_R_LR TEXT(20),
    HIGH_L_CD_PAN TEXT(10), HIGH_L_UD_PAN TEXT(10), HIGH_L_LR_PAN TEXT(10),
    HIGH_R_CD_PAN TEXT(10), HIGH_R_UD_PAN TEXT(10), HIGH_R_LR_PAN TEXT(10),
    LOW_L_CD_BEFORE TEXT(20), LOW_L_UD_BEFORE TEXT(20), LOW_L_LR_BEFORE TEXT(20),
    LOW_R_CD_BEFORE TEXT(20), LOW_R_UD_BEFORE TEXT(20), LOW_R_LR_BEFORE TEXT(20),
    LOW_L_CD TEXT(20), LOW_L_UD TEXT(20), LOW_L_LR TEXT(20),
    LOW_R_CD TEXT(20), LOW_R_UD TEXT(20), LOW_R_LR TEXT(20),
    LOW_L_CD_PAN TEXT(10), LOW_L_UD_PAN TEXT(10), LOW_L_LR_PAN TEXT(10),
    LOW_R_CD_PAN TEXT(10), LOW_R_UD_PAN TEXT(10), LOW_R_LR_PAN TEXT(10),
    HIGH_TOTAL_PAN TEXT(10),
    LOW_TOTAL_PAN  TEXT(10),
    TOTAL_PAN TEXT(10),
    HEIGHT_L  TEXT(20),
    HEIGHT_R  TEXT(20),
    SEND      TEXT(10),
    TEST_DATE TEXT(50)
)";

        #endregion
    }
}
