using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using KI_HLADAS.HLT.Models;

namespace KI_HLADAS.HLT
{
    /// <summary>
    /// MDB(Access) DB 관리
    /// 테이블: tbl_HLTHigh, tbl_HLT_Low, tbl_CarInfo
    /// </summary>
    public class HLTDatabase : IDisposable
    {
        private string _dbPath;
        private string _connString;
        private bool _disposed = false;

        public HLTDatabase(string dbPath)
        {
            _dbPath = dbPath;
            _connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + _dbPath + ";";
        }

        #region 초기화

        /// <summary>
        /// DB 파일이 없으면 생성하고 테이블 구조를 만든다
        /// </summary>
        public void InitDB()
        {
            string dir = Path.GetDirectoryName(_dbPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            if (!File.Exists(_dbPath))
            {
                CreateMDB();
            }

            EnsureTables();
        }

        private void CreateMDB()
        {
            Type catType = Type.GetTypeFromProgID("ADOX.Catalog");
            if (catType == null)
                throw new InvalidOperationException("ADOX.Catalog을 찾을 수 없습니다.");

            object cat = Activator.CreateInstance(catType);
            try
            {
                catType.InvokeMember("Create",
                    System.Reflection.BindingFlags.InvokeMethod, null, cat,
                    new object[] { "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + _dbPath + ";" });
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(cat);
            }
        }

        private void EnsureTables()
        {
            // tbl_HLTHigh
            ExecuteNonQuerySafe(@"
                CREATE TABLE tbl_HLTHigh (
                    JSNO TEXT(50), C_NO TEXT(50), KIND TEXT(20), TYPE TEXT(20),
                    L_CD TEXT(20), L_UD TEXT(20), L_LR TEXT(20),
                    R_CD TEXT(20), R_UD TEXT(20), R_LR TEXT(20),
                    L_CD_PAN TEXT(5), L_UD_PAN TEXT(5), L_LR_PAN TEXT(5),
                    R_CD_PAN TEXT(5), R_UD_PAN TEXT(5), R_LR_PAN TEXT(5),
                    TOTALPAN TEXT(5),
                    HEIGHT_L TEXT(20), HEIGHT_R TEXT(20),
                    SEND TEXT(5), TEST_DATE TEXT(30)
                )");

            // tbl_HLT_Low
            ExecuteNonQuerySafe(@"
                CREATE TABLE tbl_HLT_Low (
                    JSNO TEXT(50), C_NO TEXT(50), KIND TEXT(20), TYPE TEXT(20),
                    L_CD TEXT(20), L_UD TEXT(20), L_LR TEXT(20),
                    R_CD TEXT(20), R_UD TEXT(20), R_LR TEXT(20),
                    L_CD_PAN TEXT(5), L_UD_PAN TEXT(5), L_LR_PAN TEXT(5),
                    R_CD_PAN TEXT(5), R_UD_PAN TEXT(5), R_LR_PAN TEXT(5),
                    TOTALPAN TEXT(5),
                    HEIGHT_L TEXT(20), HEIGHT_R TEXT(20),
                    SEND TEXT(5), TEST_DATE TEXT(30)
                )");

            // tbl_CarInfo
            ExecuteNonQuerySafe(@"
                CREATE TABLE tbl_CarInfo (
                    JSNO TEXT(50), C_NO TEXT(50), STEP TEXT(5),
                    TEST_DATE TEXT(30), PANJ TEXT(5)
                )");

            // tbl_StdData (판정 기준 — 모델별)
            ExecuteNonQuerySafe(@"
                CREATE TABLE tbl_StdData (
                    MODEL_NM TEXT(50),
                    H_CD_1DS TEXT(20), H_CD_2DS TEXT(20), H_CD_4DS TEXT(20),
                    H_AN_L_U TEXT(20), H_AN_L_D TEXT(20), H_AN_L_L TEXT(20), H_AN_L_R TEXT(20),
                    H_AN_R_U TEXT(20), H_AN_R_D TEXT(20), H_AN_R_L TEXT(20), H_AN_R_R TEXT(20),
                    L_CD_MAX TEXT(20), L_CD_MIN TEXT(20),
                    L_AN_L_U TEXT(20), L_AN_L_D TEXT(20),
                    L_AN_H_U TEXT(20), L_AN_H_D TEXT(20),
                    S_AN_L_U TEXT(20), S_AN_L_D TEXT(20), S_AN_L_L TEXT(20), S_AN_L_R TEXT(20),
                    S_AN_R_U TEXT(20), S_AN_R_D TEXT(20), S_AN_R_L TEXT(20), S_AN_R_R TEXT(20)
                )");

            // tbl_Model (모델 파라미터)
            ExecuteNonQuerySafe(@"
                CREATE TABLE tbl_Model (
                    MODEL_NM TEXT(50),
                    A_HP_CNT TEXT(20), A_HP_THE TEXT(20), A_BE_CNT TEXT(20), A_ALGORI TEXT(20),
                    M_HP_CNT TEXT(20), M_HP_THE TEXT(20), M_CL_CNT TEXT(20), M_CL_THE TEXT(20),
                    M_OFF_XL TEXT(20), M_OFF_YL TEXT(20), M_OFF_XR TEXT(20), M_OFF_YR TEXT(20),
                    M_BE_CNT TEXT(20), M_ALGORI TEXT(20), C_ALGORI TEXT(20),
                    M_EXPOSU TEXT(20), A_EXPOSU TEXT(20),
                    A_XMARJI TEXT(20), A_YMARJI TEXT(20), E_HDLPOS TEXT(20)
                )");
        }

        private void ExecuteNonQuerySafe(string sql)
        {
            try
            {
                using (var conn = new OleDbConnection(_connString))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(sql, conn))
                        cmd.ExecuteNonQuery();
                }
            }
            catch (OleDbException ex)
            {
                // 테이블이 이미 존재하면 무시
                if (!ex.Message.Contains("already exists"))
                    System.Diagnostics.Debug.WriteLine("[HLTDatabase] " + ex.Message);
            }
        }

        #endregion

        #region InsertResult

        /// <summary>
        /// 검사 결과 저장
        /// nHorL: 0=tbl_HLTHigh, 1=tbl_HLT_Low
        /// </summary>
        public void InsertResult(HLTInspectionResult data, int nHorL)
        {
            string table = (nHorL == 0) ? "tbl_HLTHigh" : "tbl_HLT_Low";

            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();

                // 기존 데이터 삭제
                using (var delCmd = new OleDbCommand(
                    string.Format("DELETE FROM [{0}] WHERE JSNO = ?", table), conn))
                {
                    delCmd.Parameters.AddWithValue("@JSNO", data.JSNO);
                    delCmd.ExecuteNonQuery();
                }

                // INSERT
                string sql = string.Format(
                    "INSERT INTO [{0}] (JSNO, C_NO, KIND, TYPE, " +
                    "L_CD, L_UD, L_LR, R_CD, R_UD, R_LR, " +
                    "L_CD_PAN, L_UD_PAN, L_LR_PAN, R_CD_PAN, R_UD_PAN, R_LR_PAN, " +
                    "TOTALPAN, HEIGHT_L, HEIGHT_R, SEND, TEST_DATE) " +
                    "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)",
                    table);

                using (var cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@JSNO", data.JSNO ?? "");
                    cmd.Parameters.AddWithValue("@C_NO", data.C_NO ?? "");
                    cmd.Parameters.AddWithValue("@KIND", data.KIND ?? "");
                    cmd.Parameters.AddWithValue("@TYPE", data.TYPE ?? "");
                    cmd.Parameters.AddWithValue("@L_CD", data.L_CD ?? "");
                    cmd.Parameters.AddWithValue("@L_UD", data.L_UD ?? "");
                    cmd.Parameters.AddWithValue("@L_LR", data.L_LR ?? "");
                    cmd.Parameters.AddWithValue("@R_CD", data.R_CD ?? "");
                    cmd.Parameters.AddWithValue("@R_UD", data.R_UD ?? "");
                    cmd.Parameters.AddWithValue("@R_LR", data.R_LR ?? "");
                    cmd.Parameters.AddWithValue("@L_CD_PAN", data.L_CD_PAN ?? "");
                    cmd.Parameters.AddWithValue("@L_UD_PAN", data.L_UD_PAN ?? "");
                    cmd.Parameters.AddWithValue("@L_LR_PAN", data.L_LR_PAN ?? "");
                    cmd.Parameters.AddWithValue("@R_CD_PAN", data.R_CD_PAN ?? "");
                    cmd.Parameters.AddWithValue("@R_UD_PAN", data.R_UD_PAN ?? "");
                    cmd.Parameters.AddWithValue("@R_LR_PAN", data.R_LR_PAN ?? "");
                    cmd.Parameters.AddWithValue("@TOTALPAN", data.TOTALPAN ?? "");
                    cmd.Parameters.AddWithValue("@HEIGHT_L", data.HEIGHT_L ?? "");
                    cmd.Parameters.AddWithValue("@HEIGHT_R", data.HEIGHT_R ?? "");
                    cmd.Parameters.AddWithValue("@SEND", data.SEND ?? "N");
                    cmd.Parameters.AddWithValue("@TEST_DATE", data.TEST_DATE ?? "");

                    cmd.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region InsertCarInfo

        public void InsertCarInfo(string jsno, string cno, string step, string testDate)
        {
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();

                using (var delCmd = new OleDbCommand(
                    "DELETE FROM [tbl_CarInfo] WHERE JSNO = ?", conn))
                {
                    delCmd.Parameters.AddWithValue("@JSNO", jsno);
                    delCmd.ExecuteNonQuery();
                }

                using (var cmd = new OleDbCommand(
                    "INSERT INTO [tbl_CarInfo] (JSNO, C_NO, STEP, TEST_DATE, PANJ) VALUES (?, ?, ?, ?, ?)", conn))
                {
                    cmd.Parameters.AddWithValue("@JSNO", jsno);
                    cmd.Parameters.AddWithValue("@C_NO", cno);
                    cmd.Parameters.AddWithValue("@STEP", step);
                    cmd.Parameters.AddWithValue("@TEST_DATE", testDate);
                    cmd.Parameters.AddWithValue("@PANJ", "N");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region 조회

        /// <summary>
        /// JSNO로 결과 조회
        /// </summary>
        public HLTInspectionResult FindResultByJSNO(string jsno, int nHorL)
        {
            string table = (nHorL == 0) ? "tbl_HLTHigh" : "tbl_HLT_Low";
            var result = new HLTInspectionResult();

            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(
                    string.Format("SELECT * FROM [{0}] WHERE JSNO = ?", table), conn))
                {
                    cmd.Parameters.AddWithValue("@JSNO", jsno);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result.JSNO = reader["JSNO"]?.ToString() ?? "";
                            result.C_NO = reader["C_NO"]?.ToString() ?? "";
                            result.KIND = reader["KIND"]?.ToString() ?? "";
                            result.TYPE = reader["TYPE"]?.ToString() ?? "";
                            result.L_CD = reader["L_CD"]?.ToString() ?? "";
                            result.L_UD = reader["L_UD"]?.ToString() ?? "";
                            result.L_LR = reader["L_LR"]?.ToString() ?? "";
                            result.R_CD = reader["R_CD"]?.ToString() ?? "";
                            result.R_UD = reader["R_UD"]?.ToString() ?? "";
                            result.R_LR = reader["R_LR"]?.ToString() ?? "";
                            result.L_CD_PAN = reader["L_CD_PAN"]?.ToString() ?? "";
                            result.L_UD_PAN = reader["L_UD_PAN"]?.ToString() ?? "";
                            result.L_LR_PAN = reader["L_LR_PAN"]?.ToString() ?? "";
                            result.R_CD_PAN = reader["R_CD_PAN"]?.ToString() ?? "";
                            result.R_UD_PAN = reader["R_UD_PAN"]?.ToString() ?? "";
                            result.R_LR_PAN = reader["R_LR_PAN"]?.ToString() ?? "";
                            result.TOTALPAN = reader["TOTALPAN"]?.ToString() ?? "";
                            result.HEIGHT_L = reader["HEIGHT_L"]?.ToString() ?? "";
                            result.HEIGHT_R = reader["HEIGHT_R"]?.ToString() ?? "";
                            result.SEND = reader["SEND"]?.ToString() ?? "";
                            result.TEST_DATE = reader["TEST_DATE"]?.ToString() ?? "";
                        }
                    }
                }
            }
            return result;
        }

        #endregion

        #region tbl_StdData (판정 기준)

        /// <summary>
        /// 모델명으로 판정 기준 조회
        /// </summary>
        public StandardData FindStdData(string modelNM)
        {
            var data = new StandardData();
            data.ModelName = modelNM;

            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT * FROM [tbl_StdData] WHERE MODEL_NM = ?", conn))
                {
                    cmd.Parameters.AddWithValue("@MODEL_NM", modelNM);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            data.HighCD1DS = ToInt(r, "H_CD_1DS");
                            data.HighCD2DS = ToInt(r, "H_CD_2DS");
                            data.HighCD4DS = ToInt(r, "H_CD_4DS");
                            data.HighLeftUp = ToInt(r, "H_AN_L_U");
                            data.HighLeftDown = ToInt(r, "H_AN_L_D");
                            data.HighLeftLeft = ToInt(r, "H_AN_L_L");
                            data.HighLeftRight = ToInt(r, "H_AN_L_R");
                            data.HighRightUp = ToInt(r, "H_AN_R_U");
                            data.HighRightDown = ToInt(r, "H_AN_R_D");
                            data.HighRightLeft = ToInt(r, "H_AN_R_L");
                            data.HighRightRight = ToInt(r, "H_AN_R_R");
                            data.LowCDMax = ToInt(r, "L_CD_MAX");
                            data.LowCDMin = ToInt(r, "L_CD_MIN");
                            data.LowAngleLU = ToInt(r, "L_AN_L_U");
                            data.LowAngleLD = ToInt(r, "L_AN_L_D");
                            data.LowAngleHU = ToInt(r, "L_AN_H_U");
                            data.LowAngleHD = ToInt(r, "L_AN_H_D");
                            data.ManualLeftUp = ToInt(r, "S_AN_L_U");
                            data.ManualLeftDown = ToInt(r, "S_AN_L_D");
                            data.ManualLeftLeft = ToInt(r, "S_AN_L_L");
                            data.ManualLeftRight = ToInt(r, "S_AN_L_R");
                            data.ManualRightUp = ToInt(r, "S_AN_R_U");
                            data.ManualRightDown = ToInt(r, "S_AN_R_D");
                            data.ManualRightLeft = ToInt(r, "S_AN_R_L");
                            data.ManualRightRight = ToInt(r, "S_AN_R_R");
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// 전체 모델 목록 조회
        /// </summary>
        public System.Collections.Generic.List<string> GetStdModelList()
        {
            var list = new System.Collections.Generic.List<string>();
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT MODEL_NM FROM [tbl_StdData]", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string nm = r["MODEL_NM"]?.ToString() ?? "";
                        if (!string.IsNullOrEmpty(nm)) list.Add(nm);
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 판정 기준 저장 (DELETE + INSERT)
        /// </summary>
        public void SaveStdData(StandardData d)
        {
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();
                using (var del = new OleDbCommand("DELETE FROM [tbl_StdData] WHERE MODEL_NM = ?", conn))
                {
                    del.Parameters.AddWithValue("@NM", d.ModelName);
                    del.ExecuteNonQuery();
                }

                string sql = "INSERT INTO [tbl_StdData] (MODEL_NM," +
                    "H_CD_1DS,H_CD_2DS,H_CD_4DS," +
                    "H_AN_L_U,H_AN_L_D,H_AN_L_L,H_AN_L_R," +
                    "H_AN_R_U,H_AN_R_D,H_AN_R_L,H_AN_R_R," +
                    "L_CD_MAX,L_CD_MIN,L_AN_L_U,L_AN_L_D,L_AN_H_U,L_AN_H_D," +
                    "S_AN_L_U,S_AN_L_D,S_AN_L_L,S_AN_L_R," +
                    "S_AN_R_U,S_AN_R_D,S_AN_R_L,S_AN_R_R" +
                    ") VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";

                using (var cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@1", d.ModelName);
                    cmd.Parameters.AddWithValue("@2", d.HighCD1DS.ToString());
                    cmd.Parameters.AddWithValue("@3", d.HighCD2DS.ToString());
                    cmd.Parameters.AddWithValue("@4", d.HighCD4DS.ToString());
                    cmd.Parameters.AddWithValue("@5", d.HighLeftUp.ToString());
                    cmd.Parameters.AddWithValue("@6", d.HighLeftDown.ToString());
                    cmd.Parameters.AddWithValue("@7", d.HighLeftLeft.ToString());
                    cmd.Parameters.AddWithValue("@8", d.HighLeftRight.ToString());
                    cmd.Parameters.AddWithValue("@9", d.HighRightUp.ToString());
                    cmd.Parameters.AddWithValue("@10", d.HighRightDown.ToString());
                    cmd.Parameters.AddWithValue("@11", d.HighRightLeft.ToString());
                    cmd.Parameters.AddWithValue("@12", d.HighRightRight.ToString());
                    cmd.Parameters.AddWithValue("@13", d.LowCDMax.ToString());
                    cmd.Parameters.AddWithValue("@14", d.LowCDMin.ToString());
                    cmd.Parameters.AddWithValue("@15", d.LowAngleLU.ToString());
                    cmd.Parameters.AddWithValue("@16", d.LowAngleLD.ToString());
                    cmd.Parameters.AddWithValue("@17", d.LowAngleHU.ToString());
                    cmd.Parameters.AddWithValue("@18", d.LowAngleHD.ToString());
                    cmd.Parameters.AddWithValue("@19", d.ManualLeftUp.ToString());
                    cmd.Parameters.AddWithValue("@20", d.ManualLeftDown.ToString());
                    cmd.Parameters.AddWithValue("@21", d.ManualLeftLeft.ToString());
                    cmd.Parameters.AddWithValue("@22", d.ManualLeftRight.ToString());
                    cmd.Parameters.AddWithValue("@23", d.ManualRightUp.ToString());
                    cmd.Parameters.AddWithValue("@24", d.ManualRightDown.ToString());
                    cmd.Parameters.AddWithValue("@25", d.ManualRightLeft.ToString());
                    cmd.Parameters.AddWithValue("@26", d.ManualRightRight.ToString());
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 판정 기준 삭제
        /// </summary>
        public void DeleteStdData(string modelNM)
        {
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("DELETE FROM [tbl_StdData] WHERE MODEL_NM = ?", conn))
                {
                    cmd.Parameters.AddWithValue("@NM", modelNM);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region tbl_Model (모델 파라미터)

        public ModelParamData FindModelParam(string modelNM)
        {
            var data = new ModelParamData();
            data.ModelNM = modelNM;

            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT * FROM [tbl_Model] WHERE MODEL_NM = ?", conn))
                {
                    cmd.Parameters.AddWithValue("@NM", modelNM);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            data.A_HP_CNT = ToStr(r, "A_HP_CNT");
                            data.A_HP_THE = ToStr(r, "A_HP_THE");
                            data.A_BE_CNT = ToStr(r, "A_BE_CNT");
                            data.A_ALGORI = ToStr(r, "A_ALGORI");
                            data.M_HP_CNT = ToStr(r, "M_HP_CNT");
                            data.M_HP_THE = ToStr(r, "M_HP_THE");
                            data.M_CL_CNT = ToStr(r, "M_CL_CNT");
                            data.M_CL_THE = ToStr(r, "M_CL_THE");
                            data.M_OFF_XL = ToStr(r, "M_OFF_XL");
                            data.M_OFF_YL = ToStr(r, "M_OFF_YL");
                            data.M_OFF_XR = ToStr(r, "M_OFF_XR");
                            data.M_OFF_YR = ToStr(r, "M_OFF_YR");
                            data.M_BE_CNT = ToStr(r, "M_BE_CNT");
                            data.M_ALGORI = ToStr(r, "M_ALGORI");
                            data.C_ALGORI = ToStr(r, "C_ALGORI");
                            data.M_EXPOSU = ToStr(r, "M_EXPOSU");
                            data.A_EXPOSU = ToStr(r, "A_EXPOSU");
                            data.A_XMARJI = ToStr(r, "A_XMARJI");
                            data.A_YMARJI = ToStr(r, "A_YMARJI");
                            data.E_HDLPOS = ToStr(r, "E_HDLPOS");
                        }
                    }
                }
            }
            return data;
        }

        public System.Collections.Generic.List<string> GetModelParamList()
        {
            var list = new System.Collections.Generic.List<string>();
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT MODEL_NM FROM [tbl_Model]", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string nm = r["MODEL_NM"]?.ToString() ?? "";
                        if (!string.IsNullOrEmpty(nm)) list.Add(nm);
                    }
                }
            }
            return list;
        }

        public void SaveModelParam(ModelParamData d)
        {
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();
                using (var del = new OleDbCommand("DELETE FROM [tbl_Model] WHERE MODEL_NM = ?", conn))
                {
                    del.Parameters.AddWithValue("@NM", d.ModelNM);
                    del.ExecuteNonQuery();
                }

                string sql = "INSERT INTO [tbl_Model] (MODEL_NM," +
                    "A_HP_CNT,A_HP_THE,A_BE_CNT,A_ALGORI," +
                    "M_HP_CNT,M_HP_THE,M_CL_CNT,M_CL_THE," +
                    "M_OFF_XL,M_OFF_YL,M_OFF_XR,M_OFF_YR," +
                    "M_BE_CNT,M_ALGORI,C_ALGORI," +
                    "M_EXPOSU,A_EXPOSU,A_XMARJI,A_YMARJI,E_HDLPOS" +
                    ") VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";

                using (var cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@1", d.ModelNM);
                    cmd.Parameters.AddWithValue("@2", d.A_HP_CNT);
                    cmd.Parameters.AddWithValue("@3", d.A_HP_THE);
                    cmd.Parameters.AddWithValue("@4", d.A_BE_CNT);
                    cmd.Parameters.AddWithValue("@5", d.A_ALGORI);
                    cmd.Parameters.AddWithValue("@6", d.M_HP_CNT);
                    cmd.Parameters.AddWithValue("@7", d.M_HP_THE);
                    cmd.Parameters.AddWithValue("@8", d.M_CL_CNT);
                    cmd.Parameters.AddWithValue("@9", d.M_CL_THE);
                    cmd.Parameters.AddWithValue("@10", d.M_OFF_XL);
                    cmd.Parameters.AddWithValue("@11", d.M_OFF_YL);
                    cmd.Parameters.AddWithValue("@12", d.M_OFF_XR);
                    cmd.Parameters.AddWithValue("@13", d.M_OFF_YR);
                    cmd.Parameters.AddWithValue("@14", d.M_BE_CNT);
                    cmd.Parameters.AddWithValue("@15", d.M_ALGORI);
                    cmd.Parameters.AddWithValue("@16", d.C_ALGORI);
                    cmd.Parameters.AddWithValue("@17", d.M_EXPOSU);
                    cmd.Parameters.AddWithValue("@18", d.A_EXPOSU);
                    cmd.Parameters.AddWithValue("@19", d.A_XMARJI);
                    cmd.Parameters.AddWithValue("@20", d.A_YMARJI);
                    cmd.Parameters.AddWithValue("@21", d.E_HDLPOS);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteModelParam(string modelNM)
        {
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("DELETE FROM [tbl_Model] WHERE MODEL_NM = ?", conn))
                {
                    cmd.Parameters.AddWithValue("@NM", modelNM);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region 유틸

        private int ToInt(OleDbDataReader r, string col)
        {
            string val = r[col]?.ToString() ?? "0";
            int result;
            return int.TryParse(val, out result) ? result : 0;
        }

        private string ToStr(OleDbDataReader r, string col)
        {
            return r[col]?.ToString() ?? "";
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }

        #endregion
    }

    /// <summary>
    /// tbl_Model 데이터 모델 (모델 파라미터)
    /// </summary>
    public class ModelParamData
    {
        public string ModelNM { get; set; } = "";
        public string A_HP_CNT { get; set; } = "50";
        public string A_HP_THE { get; set; } = "30";
        public string A_BE_CNT { get; set; } = "20";
        public string A_ALGORI { get; set; } = "0";
        public string M_HP_CNT { get; set; } = "50";
        public string M_HP_THE { get; set; } = "30";
        public string M_CL_CNT { get; set; } = "50";
        public string M_CL_THE { get; set; } = "30";
        public string M_OFF_XL { get; set; } = "0";
        public string M_OFF_YL { get; set; } = "0";
        public string M_OFF_XR { get; set; } = "0";
        public string M_OFF_YR { get; set; } = "0";
        public string M_BE_CNT { get; set; } = "20";
        public string M_ALGORI { get; set; } = "0";
        public string C_ALGORI { get; set; } = "0";
        public string M_EXPOSU { get; set; } = "10";
        public string A_EXPOSU { get; set; } = "10";
        public string A_XMARJI { get; set; } = "40";
        public string A_YMARJI { get; set; } = "40";
        public string E_HDLPOS { get; set; } = "0";
    }
}
