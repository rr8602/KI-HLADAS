using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using KI_HLADAS.Models;
using KI_HLADAS.Repositories;

namespace KI_HLADAS.Migration
{
    /// <summary>
    /// 기존 SQLite DB(.db)에서 새 MDB로 데이터를 자동 마이그레이션.
    /// 프로그램 첫 실행 시 1회만 동작 (MDB에 모델이 없을 때).
    /// </summary>
    internal static class SqliteMigrator
    {
        public static void MigrateIfNeeded(string sqlitePath,
            CarModelRepository modelRepo, HltResultRepository hltRepo, AdasResultRepository adasRepo,
            FileLog log)
        {
            if (!File.Exists(sqlitePath)) return;
            if (modelRepo.GetModelNames().Count > 0) return;

            log?.WriteLog("[Migration] SQLite → MDB 마이그레이션 시작: " + sqlitePath);
            try
            {
                MigrateModels(sqlitePath, modelRepo, log);
                MigrateHltResults(sqlitePath, hltRepo, log);
                MigrateAdasResults(sqlitePath, adasRepo, log);
                log?.WriteLog("[Migration] 마이그레이션 완료");
            }
            catch (Exception ex)
            {
                log?.WriteLog("[Migration] 마이그레이션 오류: " + ex.Message);
            }
        }

        #region Model 마이그레이션

        private static void MigrateModels(string dbPath, CarModelRepository repo, FileLog log)
        {
            var rows = ReadSqlite(dbPath, "SELECT * FROM CAR_MODEL WHERE IS_USE = 'Y'");
            int count = 0;

            foreach (var row in rows)
            {
                var data = MapModelRow(row);
                repo.SaveFull(data);
                count++;
            }

            log?.WriteLog($"[Migration] CAR_MODEL: {count}건 이관");
        }

        private static ModelData MapModelRow(Dictionary<string, string> row)
        {
            var data = new ModelData();
            MapMeta(data.Meta, row);
            MapServo(data.Servo, row);
            MapJudgments(data, row);
            MapAlgorithm(data.Algorithm, row);
            MapVehicle(data.Vehicle, row);
            return data;
        }

        private static void MapMeta(CarModel meta, Dictionary<string, string> row)
        {
            meta.ModelName = Get(row, "MODEL_NAME");
            meta.HandlePos = GetInt(row, "MODEL_HANDLE_POS");
            meta.AlignMethod = GetInt(row, "MODEL_ALIGN_METHOD");
            meta.MeasureType = GetInt(row, "MODEL_MEASURE_TYPE");
            meta.CreateDate = Get(row, "CREATE_DATE");
        }

        private static void MapServo(ServoPosition servo, Dictionary<string, string> row)
        {
            servo.HighHorDist = GetInt(row, "MODEL_HIGH_HOR_DISTANCE");
            servo.HighVerDist = GetInt(row, "MODEL_HIGH_VER_DISTANCE");
            servo.HighDepDist = GetInt(row, "MODEL_HIGH_DEP_DISTANCE");
            servo.LowHorDist = GetInt(row, "MODEL_LOW_HOR_DISTANCE");
            servo.LowVerDist = GetInt(row, "MODEL_LOW_VER_DISTANCE");
            servo.LowDepDist = GetInt(row, "MODEL_LOW_DEP_DISTANCE");
            servo.AebsHorDist = GetInt(row, "AEBS_HOR_DISTANCE");
            servo.AebsVerDist = GetInt(row, "AEBS_VER_DISTANCE");
            servo.AebsNearDist = GetInt(row, "AEBS_NEAR_DISTANCE");
            servo.AebsFarDist = GetInt(row, "AEBS_FAR_DISTANCE");
            servo.LdwsHorDist = GetInt(row, "LDWS_HOR_DISTANCE");
            servo.LdwsDepDist = GetInt(row, "LDWS_DEP_DISTANCE");
        }

        private static void MapJudgments(ModelData data, Dictionary<string, string> row)
        {
            MapOneJudgment(data.GetJudgment(true, true), row,
                "STD_HIGH_CD_HIGH", "STD_HIGH_CD_LOW",
                "STD_HIGH_LEFT_LAMP_HIGH_LIMIT", "STD_HIGH_LEFT_LAMP_LOW_LIMIT",
                "STD_HIGH_LEFT_LAMP_LEFT_LIMIT", "STD_HIGH_LEFT_LAMP_RIGHT_LIMIT");

            MapOneJudgment(data.GetJudgment(true, false), row,
                "STD_HIGH_CD_HIGH", "STD_HIGH_CD_LOW",
                "STD_HIGH_RIGHT_LAMP_HIGH_LIMIT", "STD_HIGH_RIGHT_LAMP_LOW_LIMIT",
                "STD_HIGH_RIGHT_LAMP_LEFT_LIMIT", "STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT");

            MapOneJudgment(data.GetJudgment(false, true), row,
                "STD_LOW_CD_HIGH", "STD_LOW_CD_LOW",
                "STD_LOW_LEFT_LAMP_HIGH_LIMIT", "STD_LOW_LEFT_LAMP_LOW_LIMIT",
                "STD_LOW_LEFT_LAMP_LEFT_LIMIT", "STD_LOW_LEFT_LAMP_RIGHT_LIMIT");

            MapOneJudgment(data.GetJudgment(false, false), row,
                "STD_LOW_CD_HIGH", "STD_LOW_CD_LOW",
                "STD_LOW_RIGHT_LAMP_HIGH_LIMIT", "STD_LOW_RIGHT_LAMP_LOW_LIMIT",
                "STD_LOW_RIGHT_LAMP_LEFT_LIMIT", "STD_LOW_RIGHT_LAMP_RIGHT_LIMIT");
        }

        private static void MapOneJudgment(JudgmentSpec spec, Dictionary<string, string> row,
            string cdHighCol, string cdLowCol,
            string highLimitCol, string lowLimitCol,
            string leftLimitCol, string rightLimitCol)
        {
            spec.CdHigh = GetInt(row, cdHighCol);
            spec.CdLow = GetInt(row, cdLowCol);
            spec.HighLimit = GetInt(row, highLimitCol);
            spec.LowLimit = GetInt(row, lowLimitCol);
            spec.LeftLimit = GetInt(row, leftLimitCol);
            spec.RightLimit = GetInt(row, rightLimitCol);
        }

        private static void MapAlgorithm(AlgorithmParam alg, Dictionary<string, string> row)
        {
            alg.CutoffType = GetInt(row, "ADM_CUTOFF_TYPE");
            alg.Exposure = GetDbl(row, "ADM_EXPOSURE");
            alg.AlignExposureLow = GetDbl(row, "ADM_ALIGN_EXPOSURE_L");
            alg.AlignExposureHigh = GetDbl(row, "ADM_ALIGN_EXPOSURE_R");

            // 기존은 오프셋이 빔 구분 없이 1세트 → HIGH/LOW 양쪽에 복사
            int ox = GetInt(row, "ADM_OFFSET_LX"), oy = GetInt(row, "ADM_OFFSET_LY");
            int rx = GetInt(row, "ADM_OFFSET_RX"), ry = GetInt(row, "ADM_OFFSET_RY");
            alg.OffsetHighLX = ox; alg.OffsetHighLY = oy;
            alg.OffsetHighRX = rx; alg.OffsetHighRY = ry;
            alg.OffsetLowLX = ox;  alg.OffsetLowLY = oy;
            alg.OffsetLowRX = rx;  alg.OffsetLowRY = ry;

            // 기존은 마진이 빔 구분 없이 1세트 → HIGH/LOW 양쪽에 복사
            int mx = GetInt(row, "ADM_ALIGN_MARGIN_X"), my = GetInt(row, "ADM_ALIGN_MARGIN_Y");
            alg.AlignMarginHighX = mx; alg.AlignMarginHighY = my;
            alg.AlignMarginLowX = mx;  alg.AlignMarginLowY = my;

            alg.HpFilterCnt = GetInt(row, "ADM_HP_FILTER_CNT");
            alg.HpThreshold = GetInt(row, "ADM_HP_THRESHOLD");
            alg.ClFilterCnt = GetInt(row, "ADM_CL_FILTER_CNT");
            alg.ClThreshold = GetInt(row, "ADM_CL_THRESHOLD");
        }

        private static void MapVehicle(VehicleData vd, Dictionary<string, string> row)
        {
            vd.LeftWheel = Get(row, "VD_LEFT_WHEEL");
            vd.RightWheel = Get(row, "VD_RIGHT_WHEEL");
            vd.DistHead = Get(row, "VD_DIST_HEAD");
            vd.Lateral = Get(row, "VD_LATERAL");
            vd.CountryCode = Get(row, "VD_COUNTRY_CODE");
        }

        #endregion

        #region HLT 결과 마이그레이션

        private static void MigrateHltResults(string dbPath, HltResultRepository repo, FileLog log)
        {
            var highRows = ReadSqlite(dbPath,
                "SELECT * FROM APP_RESULT WHERE BEAM_TYPE = 'HIGH' ORDER BY N_ID");
            var lowRows = ReadSqlite(dbPath,
                "SELECT * FROM APP_RESULT WHERE BEAM_TYPE = 'LOW' ORDER BY N_ID");

            var lowQueue = BuildLowQueue(lowRows);
            int count = 0;

            foreach (var high in highRows)
            {
                string vin = Get(high, "VIN");
                var low = DequeueLow(lowQueue, vin);
                var result = CombineHltResult(high, low);
                repo.Insert(result);
                count++;
            }

            log?.WriteLog($"[Migration] APP_RESULT → HLT_RESULT: {count}건 이관");
        }

        private static Dictionary<string, Queue<Dictionary<string, string>>> BuildLowQueue(
            List<Dictionary<string, string>> lowRows)
        {
            var map = new Dictionary<string, Queue<Dictionary<string, string>>>();
            foreach (var row in lowRows)
            {
                string vin = Get(row, "VIN");
                if (!map.ContainsKey(vin))
                    map[vin] = new Queue<Dictionary<string, string>>();
                map[vin].Enqueue(row);
            }
            return map;
        }

        private static Dictionary<string, string> DequeueLow(
            Dictionary<string, Queue<Dictionary<string, string>>> queue, string vin)
        {
            if (queue.ContainsKey(vin) && queue[vin].Count > 0)
                return queue[vin].Dequeue();
            return null;
        }

        private static HltResult CombineHltResult(
            Dictionary<string, string> high, Dictionary<string, string> low)
        {
            var r = new HltResult();
            r.TestNo = Get(high, "TEST_NO");
            r.Vin = Get(high, "VIN");
            r.Model = Get(high, "MODEL");
            r.StartDateTime = Get(high, "START_DATE_TIME");
            r.HeightL = Get(high, "HEIGHT_L");
            r.HeightR = Get(high, "HEIGHT_R");
            r.Send = Get(high, "SEND");
            r.TestDate = Get(high, "TEST_DATE");

            MapHighBeam(r, high);

            if (low != null)
            {
                MapLowBeam(r, low);
                r.FinishDateTime = Get(low, "FINISH_DATE_TIME");
            }
            else
            {
                r.FinishDateTime = Get(high, "FINISH_DATE_TIME");
            }

            CalcTotalPan(r);
            return r;
        }

        private static void MapHighBeam(HltResult r, Dictionary<string, string> high)
        {
            r.HighLCd = Get(high, "L_CD"); r.HighLUd = Get(high, "L_UD"); r.HighLLr = Get(high, "L_LR");
            r.HighRCd = Get(high, "R_CD"); r.HighRUd = Get(high, "R_UD"); r.HighRLr = Get(high, "R_LR");
            r.HighLCdPan = Get(high, "L_CD_PAN"); r.HighLUdPan = Get(high, "L_UD_PAN"); r.HighLLrPan = Get(high, "L_LR_PAN");
            r.HighRCdPan = Get(high, "R_CD_PAN"); r.HighRUdPan = Get(high, "R_UD_PAN"); r.HighRLrPan = Get(high, "R_LR_PAN");
            r.HighLCdBefore = Get(high, "L_CD_BEFORE"); r.HighLUdBefore = Get(high, "L_UD_BEFORE"); r.HighLLrBefore = Get(high, "L_LR_BEFORE");
            r.HighRCdBefore = Get(high, "R_CD_BEFORE"); r.HighRUdBefore = Get(high, "R_UD_BEFORE"); r.HighRLrBefore = Get(high, "R_LR_BEFORE");
            r.HighTotalPan = Get(high, "TOTALPAN");
        }

        private static void MapLowBeam(HltResult r, Dictionary<string, string> low)
        {
            r.LowLCd = Get(low, "L_CD"); r.LowLUd = Get(low, "L_UD"); r.LowLLr = Get(low, "L_LR");
            r.LowRCd = Get(low, "R_CD"); r.LowRUd = Get(low, "R_UD"); r.LowRLr = Get(low, "R_LR");
            r.LowLCdPan = Get(low, "L_CD_PAN"); r.LowLUdPan = Get(low, "L_UD_PAN"); r.LowLLrPan = Get(low, "L_LR_PAN");
            r.LowRCdPan = Get(low, "R_CD_PAN"); r.LowRUdPan = Get(low, "R_UD_PAN"); r.LowRLrPan = Get(low, "R_LR_PAN");
            r.LowLCdBefore = Get(low, "L_CD_BEFORE"); r.LowLUdBefore = Get(low, "L_UD_BEFORE"); r.LowLLrBefore = Get(low, "L_LR_BEFORE");
            r.LowRCdBefore = Get(low, "R_CD_BEFORE"); r.LowRUdBefore = Get(low, "R_UD_BEFORE"); r.LowRLrBefore = Get(low, "R_LR_BEFORE");
            r.LowTotalPan = Get(low, "TOTALPAN");
        }

        private static void CalcTotalPan(HltResult r)
        {
            if (string.IsNullOrEmpty(r.HighTotalPan) && string.IsNullOrEmpty(r.LowTotalPan))
                return;
            r.TotalPan = (r.HighTotalPan == "OK" && r.LowTotalPan == "OK") ? "OK" : "NG";
        }

        #endregion

        #region ADAS 결과 마이그레이션

        private static void MigrateAdasResults(string dbPath, AdasResultRepository repo, FileLog log)
        {
            var rows = ReadSqlite(dbPath,
                "SELECT * FROM APP_ADAS_RESULT WHERE IS_USE = 'Y' ORDER BY N_ID");
            int count = 0;

            foreach (var row in rows)
            {
                count++;
                var r = new AdasResult();
                r.TestNo = GenerateAdasTestNo(row, count);
                r.Vin = Get(row, "VIN");
                r.Model = Get(row, "MODEL");
                r.StartDateTime = Get(row, "TEST_DATE");
                r.FinishDateTime = Get(row, "TEST_DATE");
                r.CamFoeX = Get(row, "CAM_FOEX");
                r.CamFoeY = Get(row, "CAM_FOEY");
                r.CamRoll = Get(row, "CAM_ROLL");
                r.CamHeight = Get(row, "CAM_HEIGHT");
                r.CamStatus = Get(row, "CAM_STATUS");
                r.RadEolResult = Get(row, "RAD_EOL_RESULT");
                r.RadCurElev = Get(row, "RAD_CUR_ELEV");
                r.RadCurAzNear = Get(row, "RAD_CUR_AZ_NEAR");
                r.RadCurAzFar = Get(row, "RAD_CUR_AZ_FAR");
                r.RadEolElev = Get(row, "RAD_EOL_ELEV");
                r.RadEolAzNear = Get(row, "RAD_EOL_AZ_NEAR");
                r.RadEolAzFar = Get(row, "RAD_EOL_AZ_FAR");
                r.TestDate = Get(row, "TEST_DATE");

                repo.Insert(r);
            }

            log?.WriteLog($"[Migration] APP_ADAS_RESULT → ADAS_RESULT: {count}건 이관");
        }

        private static string GenerateAdasTestNo(Dictionary<string, string> row, int seq)
        {
            string date = Get(row, "TEST_DATE");
            if (date.Length >= 10)
                date = date.Substring(0, 10).Replace("-", "");
            else
                date = DateTime.Now.ToString("yyyyMMdd");
            return "ADAS-" + date + "-" + seq.ToString("D4");
        }

        #endregion

        #region SQLite P/Invoke 읽기

        private const int SQLITE_ROW = 100;

        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_open16(
            [MarshalAs(UnmanagedType.LPWStr)] string file, out IntPtr db);

        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_close(IntPtr db);

        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_prepare_v2(
            IntPtr db, string sql, int nByte, out IntPtr stmt, IntPtr tail);

        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_step(IntPtr stmt);

        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_column_count(IntPtr stmt);

        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr sqlite3_column_name(IntPtr stmt, int col);

        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr sqlite3_column_text(IntPtr stmt, int col);

        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_finalize(IntPtr stmt);

        private static List<Dictionary<string, string>> ReadSqlite(string dbPath, string sql)
        {
            var rows = new List<Dictionary<string, string>>();
            IntPtr db;
            if (sqlite3_open16(dbPath, out db) != 0) return rows;

            try
            {
                IntPtr stmt;
                if (sqlite3_prepare_v2(db, sql, -1, out stmt, IntPtr.Zero) != 0) return rows;
                try
                {
                    ReadRows(stmt, rows);
                }
                finally { sqlite3_finalize(stmt); }
            }
            finally { sqlite3_close(db); }

            return rows;
        }

        private static void ReadRows(IntPtr stmt, List<Dictionary<string, string>> rows)
        {
            int colCount = sqlite3_column_count(stmt);
            while (sqlite3_step(stmt) == SQLITE_ROW)
            {
                var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < colCount; i++)
                {
                    string name = Marshal.PtrToStringAnsi(sqlite3_column_name(stmt, i)) ?? "";
                    IntPtr ptr = sqlite3_column_text(stmt, i);
                    row[name] = ptr != IntPtr.Zero ? Marshal.PtrToStringAnsi(ptr) ?? "" : "";
                }
                rows.Add(row);
            }
        }

        #endregion

        #region 헬퍼

        private static string Get(Dictionary<string, string> row, string key)
        {
            string val;
            return row.TryGetValue(key, out val) ? val ?? "" : "";
        }

        private static int GetInt(Dictionary<string, string> row, string key)
        {
            int result;
            return int.TryParse(Get(row, key), out result) ? result : 0;
        }

        private static double GetDbl(Dictionary<string, string> row, string key)
        {
            double result;
            return double.TryParse(Get(row, key), out result) ? result : 0;
        }

        #endregion
    }
}
