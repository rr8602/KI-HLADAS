using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace KI_HLADAS
{
    public class DB_DATA
    {
        public string[] ColName;
        public string[] ColValue;

        public int ColCount => ColName.Length;

        public DB_DATA(int colCount)
        {
            ColName = new string[colCount];
            ColValue = new string[colCount];
        }

        public string Get(string name)
        {
            for (int i = 0; i < ColName.Length; i++)
            {
                if (ColName[i] == name)
                    return ColValue[i];
            }
            return null;
        }

        public int GetInt(string name)
        {
            for (int i = 0; i < ColName.Length; i++)
            {
                if (ColName[i] == name)
                {
                    int result;
                    return int.TryParse(ColValue[i], out result) ? result : 0;
                }
            }
            return 0;
        }

        public double GetDouble(string name)
        {
            for (int i = 0; i < ColName.Length; i++)
            {
                if (ColName[i] == name)
                {
                    double result;
                    return double.TryParse(ColValue[i], out result) ? result : 0;
                }
            }
            return 0;
        }

        public void Set(string name, string value)
        {
            for (int i = 0; i < ColName.Length; i++)
            {
                if (ColName[i] == name)
                {
                    ColValue[i] = value;
                    return;
                }
            }
        }
    }
    public class _SQLiteController
    {


        private const int SQLITE_INTEGER = 1;
        private const int SQLITE_FLOAT = 2;
        private const int SQLITE_TEXT = 3;
        private const int SQLITE_BLOB = 4;
        private const int SQLITE_NULL = 5;


        //static IntPtr _db = IntPtr.Zero;
        private IntPtr _db = IntPtr.Zero;
        /////////////////////////////////////////////////////////////////////////////////////////////////////
        const string DLL = "sqlite3.dll";
        protected String DBFileName = "";
        public void SetDBFile(String filename) { DBFileName = filename; }



        private const int SQLITE_ROW = 100;
        private const int SQLITE_DONE = 101;

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_open(string file, out IntPtr db);



        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_open16(
            [MarshalAs(UnmanagedType.LPWStr)] string file,
            out IntPtr db
        );

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_close(IntPtr db);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_prepare_v2(
            IntPtr db, string sql, int nByte, out IntPtr stmt, IntPtr tail);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_step(IntPtr stmt);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern IntPtr sqlite3_column_text(IntPtr stmt, int col);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_column_int(IntPtr stmt, int col);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_column_count(IntPtr stmt);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern IntPtr sqlite3_column_name(IntPtr stmt, int col);


        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern IntPtr sqlite3_column_blob(IntPtr stmt, int col);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_column_bytes(IntPtr stmt, int col);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_column_type(IntPtr stmt, int col);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_bind_blob(
            IntPtr stmt,
            int index,
            byte[] value,
            int n,
            IntPtr destructor
        );



        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_bind_text(
                                                    IntPtr stmt,
                                                    int index,
                                                    IntPtr val,
                                                    int n,
                                                    IntPtr free
                                                );

        [DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_bind_null(IntPtr stmt, int index);



        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_exec(
                                                IntPtr db,
                                                string sql,
                                                IntPtr callback,
                                                IntPtr arg,
                                                IntPtr errMsg);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_finalize(IntPtr stmt);

        /////////////////////////////////////////////////////////////////////////////////////////////////////



        protected int Open(String strFile)
        {
            if (_db != IntPtr.Zero)
            {
                sqlite3_close(_db);
                _db = IntPtr.Zero;
            }

            GWA.STM(strFile);

            int nRet = sqlite3_open16(strFile, out _db);
            if (nRet != 0)
            {
                sqlite3_close(_db);
                _db = IntPtr.Zero;
                return nRet;
            }

            return 0;
        }

        protected string PtrToStringUTF8(IntPtr ptr)
        {
            if (ptr == IntPtr.Zero) return null;

            int len = 0;
            while (Marshal.ReadByte(ptr, len) != 0) len++;

            byte[] buffer = new byte[len];
            Marshal.Copy(ptr, buffer, 0, len);

            return System.Text.Encoding.UTF8.GetString(buffer);
        }
        protected string[] GetColumnNames(IntPtr stmt)
        {

            int count = sqlite3_column_count(stmt);
            var names = new string[count];

            for (int i = 0; i < count; i++)
            {
                IntPtr ptr = sqlite3_column_name(stmt, i);
                names[i] = PtrToStringUTF8(ptr);
            }
            return names;
        }
        protected int Exec(string strSQL)
        {

            if (String.IsNullOrWhiteSpace(DBFileName) == true)
            {
                GWA.STM("DB 파일을 확인하세요");
                return -1;
            }

            Open(DBFileName);


            if (_db == IntPtr.Zero) return 0;
            int rc = sqlite3_exec(_db, strSQL, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

            Close();
            return rc;
        }

        protected List<DB_DATA> LoadData(string strSQL)
        {
            if (String.IsNullOrWhiteSpace(DBFileName) == true)
            {
                GWA.STM("DB 파일을 확인하세요");
                return null;
            }

            Open(DBFileName);

            List<DB_DATA> dbRows = new List<DB_DATA>();

            if (_db == IntPtr.Zero)
            {
                GWA.STM("_db == IntPtr.Zero");
                return dbRows;
            }

            int rc = sqlite3_prepare_v2(_db, strSQL, -1, out var stmt, IntPtr.Zero);
            if (rc != 0)
                return dbRows;

            int colCount = sqlite3_column_count(stmt);
            var colNames = GetColumnNames(stmt);

            while (sqlite3_step(stmt) == SQLITE_ROW)
            {
                DB_DATA dbData = new DB_DATA(colCount);


                for (int i = 0; i < colCount; i++)
                {
                    dbData.ColName[i] = colNames[i];

                    int type = sqlite3_column_type(stmt, i);

                    switch (type)
                    {
                        case SQLITE_NULL:
                            dbData.ColValue[i] = null;
                            break;

                        case SQLITE_BLOB:
                            {

                                //GWA.STM("BLOB DATA");
                                //IntPtr ptr = sqlite3_column_blob(stmt, i);
                                //int len = sqlite3_column_bytes(stmt, i);

                                //if (ptr == IntPtr.Zero || len <= 0)
                                //{
                                //	dbData.ColValue[i] = null;
                                //	GWA.STM("NULL DATA");
                                //}
                                //else
                                //{
                                //	byte[] blob = new byte[len];
                                //	Marshal.Copy(ptr, blob, 0, len);

                                //	// ✔ 디버그용 HEX 문자열
                                //	dbData.ColValue[i] = BitConverter
                                //							.ToString(blob)
                                //							.Replace("-", " ");

                                //	dbData.ColValue[i] = Convert.ToBase64String(blob);
                                //	dbData.ColValue[i] = Encoding.UTF8.GetString(blob);
                                //}
                                break;
                            }

                        case SQLITE_TEXT:
                            {
                                IntPtr ptr = sqlite3_column_text(stmt, i);
                                int len = sqlite3_column_bytes(stmt, i);
                                dbData.ColValue[i] = ptr == IntPtr.Zero
                                    ? null
                                    : PtrToStringUTF8(ptr);


                                //byte[] blob = new byte[len];
                                //Marshal.Copy(ptr, blob, 0, len);

                                //if(len > 0)
                                //{
                                //	//if(blob[0] > 128)
                                //	{
                                //		dbData.ColValue[i] = Convert.ToBase64String(blob);
                                //		//dbData.ColValue[i] = Encoding.UTF8.GetString(blob);

                                //		dbData.ColValue[i] = BitConverter
                                //									.ToString(blob)
                                //									.Replace("-", " ");

                                //		dbData.ColValue[i] = Encoding.GetEncoding("euc-kr").GetString(blob);

                                //	}

                                //}


                                break;
                            }

                        case SQLITE_INTEGER:
                        case SQLITE_FLOAT:
                        default:
                            {
                                // 숫자도 TEXT로 안전 변환
                                IntPtr ptr = sqlite3_column_text(stmt, i);
                                dbData.ColValue[i] = ptr == IntPtr.Zero
                                    ? null
                                    : PtrToStringUTF8(ptr);
                                break;
                            }
                    }
                }

                dbRows.Add(dbData);
            }

            sqlite3_finalize(stmt);
            Close();
            return dbRows;
        }
        protected List<DB_DATA> LoadDataWithParam(string sql, params string[] paramValues)
        {
            if (String.IsNullOrWhiteSpace(DBFileName) == true)
            {
                GWA.STM("DB 파일을 확인하세요");
                return null;
            }

            Open(DBFileName);

            List<DB_DATA> dbRows = new List<DB_DATA>();

            if (_db == IntPtr.Zero)
            {
                GWA.STM("_db == IntPtr.Zero");
                return dbRows;
            }

            int rc = sqlite3_prepare_v2(_db, sql, -1, out var stmt, IntPtr.Zero);
            if (rc != 0)
                return dbRows;

            // bind params
            if (paramValues != null)
            {
                for (int i = 0; i < paramValues.Length; i++)
                {
                    if (paramValues[i] == null)
                    {
                        sqlite3_bind_null(stmt, i + 1);
                    }
                    else
                    {
                        byte[] utf8 = Encoding.UTF8.GetBytes(paramValues[i]);
                        IntPtr ptr = Marshal.AllocHGlobal(utf8.Length);
                        Marshal.Copy(utf8, 0, ptr, utf8.Length);
                        sqlite3_bind_text(stmt, i + 1, ptr, utf8.Length, new IntPtr(-1));
                    }
                }
            }

            int colCount = sqlite3_column_count(stmt);
            var colNames = GetColumnNames(stmt);

            while (sqlite3_step(stmt) == SQLITE_ROW)
            {
                DB_DATA dbData = new DB_DATA(colCount);

                for (int i = 0; i < colCount; i++)
                {
                    dbData.ColName[i] = colNames[i];

                    int type = sqlite3_column_type(stmt, i);

                    switch (type)
                    {
                        case SQLITE_NULL:
                            dbData.ColValue[i] = null;
                            break;

                        case SQLITE_BLOB:
                            break;

                        case SQLITE_TEXT:
                            {
                                IntPtr ptr = sqlite3_column_text(stmt, i);
                                dbData.ColValue[i] = ptr == IntPtr.Zero
                                    ? null
                                    : PtrToStringUTF8(ptr);
                                break;
                            }

                        case SQLITE_INTEGER:
                        case SQLITE_FLOAT:
                        default:
                            {
                                IntPtr ptr = sqlite3_column_text(stmt, i);
                                dbData.ColValue[i] = ptr == IntPtr.Zero
                                    ? null
                                    : PtrToStringUTF8(ptr);
                                break;
                            }
                    }
                }

                dbRows.Add(dbData);
            }

            sqlite3_finalize(stmt);
            Close();
            return dbRows;
        }

        protected int ExecWithParam(string sql, params string[] paramValues)
        {
            if (String.IsNullOrWhiteSpace(DBFileName) == true)
            {
                GWA.STM("DB 파일을 확인하세요");
                return -1;
            }

            Open(DBFileName);

            if (_db == IntPtr.Zero) return -2;

            IntPtr stmt = IntPtr.Zero;

            try
            {
                int rc = sqlite3_prepare_v2(_db, sql, -1, out stmt, IntPtr.Zero);
                if (rc != 0) return rc;

                // bind params
                if (paramValues != null)
                {
                    for (int i = 0; i < paramValues.Length; i++)
                    {
                        if (paramValues[i] == null)
                        {
                            sqlite3_bind_null(stmt, i + 1);
                        }
                        else
                        {
                            byte[] utf8 = Encoding.UTF8.GetBytes(paramValues[i]);
                            IntPtr ptr = Marshal.AllocHGlobal(utf8.Length);
                            Marshal.Copy(utf8, 0, ptr, utf8.Length);
                            sqlite3_bind_text(stmt, i + 1, ptr, utf8.Length, new IntPtr(-1));
                        }
                    }
                }

                rc = sqlite3_step(stmt);
                if (rc != SQLITE_DONE)
                    return rc;

                return 0;
            }
            finally
            {
                if (stmt != IntPtr.Zero)
                    sqlite3_finalize(stmt);

                Close();
            }
        }

        protected string EscapeSql(string value)
        {
            return value.Replace("'", "''");
        }

        //     public int UpdateSendFlag(string strKey)
        //     {
        //         if (_db == IntPtr.Zero) return 0;
        //         if (string.IsNullOrEmpty(strKey)) return 0;
        //int nTemp = Int32.Parse(strKey);
        //         string sql = $@"
        //	UPDATE {TableName}
        //	SET cNotUsed = 'Y'
        //	WHERE cKey = {nTemp} ;
        //";
        //GWA.STM(sql);
        //         int rc = sqlite3_exec(_db, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        //         return rc;
        //     }
        protected int GetNextCKey()
        {
            if (_db == IntPtr.Zero) return 1;

            int nextKey = 1;
            IntPtr stmt;

            string sql = "SELECT IFNULL(MAX(cKey), 0) FROM tMeasurement;";

            if (sqlite3_prepare_v2(_db, sql, -1, out stmt, IntPtr.Zero) == 0)
            {
                if (sqlite3_step(stmt) == SQLITE_ROW)
                {
                    int maxKey = sqlite3_column_int(stmt, 0);
                    nextKey = maxKey + 1;
                }
            }

            sqlite3_finalize(stmt);
            return nextKey;
        }
        protected String GetSeqNo(String strVehicleNum)
        {
            if (_db == IntPtr.Zero) return "";

            String strSeqNo = "";
            IntPtr stmt;

            string sql = "SELECT cSeqNo FROM Mes219Data WHERE cVehicleNum = '" + strVehicleNum + "';";

            GWA.STM(sql);

            if (sqlite3_prepare_v2(_db, sql, -1, out stmt, IntPtr.Zero) == 0)
            {
                if (sqlite3_step(stmt) == SQLITE_ROW)
                {
                    IntPtr ptr = sqlite3_column_text(stmt, 0);
                    int len = sqlite3_column_bytes(stmt, 0);
                    strSeqNo = ptr == IntPtr.Zero
                        ? null
                        : PtrToStringUTF8(ptr);


                    byte[] blob = new byte[len];
                    Marshal.Copy(ptr, blob, 0, len);

                    if (len > 0)
                    {

                        strSeqNo = Encoding.GetEncoding("euc-kr").GetString(blob);

                    }


                }
            }

            sqlite3_finalize(stmt);
            return strSeqNo;
        }

        protected int InsertRow(DB_DATA row, string tableName)
        {
            if (string.IsNullOrWhiteSpace(DBFileName))
            {
                GWA.STM("DB 파일을 확인하세요");
                return -1;
            }

            Open(DBFileName);

            if (_db == IntPtr.Zero) return -2;
            if (row == null) return -3;

            IntPtr stmt = IntPtr.Zero;

            try
            {
                // 1️⃣ 컬럼 / ? 구성
                StringBuilder colBuilder = new StringBuilder();
                StringBuilder valBuilder = new StringBuilder();

                int bindIndex = 1;
                List<string> values = new List<string>();

                for (int i = 0; i < row.ColCount; i++)
                {
                    if (string.IsNullOrEmpty(row.ColName[i]))
                        continue;

                    if (colBuilder.Length > 0)
                    {
                        colBuilder.Append(", ");
                        valBuilder.Append(", ");
                    }

                    colBuilder.Append(row.ColName[i]);

                    if (row.ColValue[i] == null)
                    {
                        valBuilder.Append("NULL");
                    }
                    else
                    {
                        valBuilder.Append("?");
                        values.Add(row.ColValue[i]);
                    }
                }

                string sql = $"INSERT INTO {tableName} ({colBuilder}) VALUES ({valBuilder});";


                string debugSql = MakeDebugSQL(sql, values);

                // 로그 출력
                GWA.STM(debugSql);


                // 2️⃣ prepare
                int rc = sqlite3_prepare_v2(_db, sql, -1, out stmt, IntPtr.Zero);
                if (rc != 0) return rc;

                // 3️⃣ bind (🔥 핵심: UTF-8)
                for (int i = 0; i < values.Count; i++)
                {
                    if (values[i] == null)
                    {
                        sqlite3_bind_null(stmt, i + 1);
                    }
                    else
                    {
                        byte[] utf8 = Encoding.UTF8.GetBytes(values[i]);

                        IntPtr ptr = Marshal.AllocHGlobal(utf8.Length);
                        Marshal.Copy(utf8, 0, ptr, utf8.Length);

                        sqlite3_bind_text(stmt, i + 1, ptr, utf8.Length, new IntPtr(-1));
                    }
                }

                // 4️⃣ 실행
                rc = sqlite3_step(stmt);
                if (rc != SQLITE_DONE)
                {
                    // 에러 처리
                    return rc;
                }

                return 0;
            }
            finally
            {
                if (stmt != IntPtr.Zero)
                    sqlite3_finalize(stmt);

                Close();
            }
        }

        private string MakeDebugSQL(string sql, List<string> values)
        {
            StringBuilder sb = new StringBuilder();
            int valueIndex = 0;

            foreach (char c in sql)
            {
                if (c == '?' && valueIndex < values.Count)
                {
                    string val = values[valueIndex++];

                    if (val == null)
                    {
                        sb.Append("NULL");
                    }
                    else
                    {
                        // 작은따옴표 escape 처리
                        val = val.Replace("'", "''");
                        sb.Append($"'{val}'");
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        protected int InsertRowAnsi(DB_DATA row, String TableName)
        {

            if (String.IsNullOrWhiteSpace(DBFileName) == true)
            {
                GWA.STM("DB 파일을 확인하세요");
                return -1;
            }

            Open(DBFileName);

            if (_db == IntPtr.Zero) return 0;
            if (row == null) return 0;


            StringBuilder colBuilder = new StringBuilder();
            StringBuilder valBuilder = new StringBuilder();

            for (int i = 0; i < row.ColCount; i++)
            {
                if (string.IsNullOrEmpty(row.ColName[i]))
                    continue;

                if (colBuilder.Length > 0)
                {
                    colBuilder.Append(", ");
                    valBuilder.Append(", ");
                }

                colBuilder.Append(row.ColName[i]);

                if (row.ColValue[i] == null)
                {
                    valBuilder.Append("NULL");
                }
                else
                {
                    valBuilder.Append("'");
                    valBuilder.Append(EscapeSql(row.ColValue[i]));
                    valBuilder.Append("'");
                }
            }

            string sql =
                $"INSERT INTO {TableName} ({colBuilder}) VALUES ({valBuilder});";

            int rc = sqlite3_exec(_db, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
            GWA.STM(sql);
            Close();
            return rc;
        }

        protected int DeleteRows(List<DB_DATA> dbRows, String TableName)
        {
            if (String.IsNullOrWhiteSpace(DBFileName) == true)
            {
                GWA.STM("DB 파일을 확인하세요");
                return -1;
            }

            Open(DBFileName);
            if (_db == IntPtr.Zero) return 0;
            if (dbRows == null || dbRows.Count == 0)
                return 0;

            // 트랜잭션 시작
            sqlite3_exec(_db, "BEGIN TRANSACTION;", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

            foreach (var row in dbRows)
            {

                string sql = $"Delete from {TableName} where N_ID = {row.ColValue[0]}";
                int rc = sqlite3_exec(_db, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                Console.WriteLine(sql);

            }

            // 트랜잭션 커밋
            sqlite3_exec(_db, "COMMIT;", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

            Close();
            return 0;
        }



        protected int InsertRows(List<DB_DATA> dbRows, String TableName)
        {
            if (String.IsNullOrWhiteSpace(DBFileName) == true)
            {
                GWA.STM("DB 파일을 확인하세요");
                return -1;
            }

            Open(DBFileName);

            if (_db == IntPtr.Zero) return 0;
            if (dbRows == null || dbRows.Count == 0)
                return 0;

            // 트랜잭션 시작
            sqlite3_exec(_db, "BEGIN TRANSACTION;", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

            foreach (var row in dbRows)
            {
                StringBuilder colBuilder = new StringBuilder();
                StringBuilder valBuilder = new StringBuilder();

                for (int i = 0; i < row.ColCount; i++)
                {
                    if (string.IsNullOrEmpty(row.ColName[i]))
                        continue;

                    if (colBuilder.Length > 0)
                    {
                        colBuilder.Append(", ");
                        valBuilder.Append(", ");
                    }

                    colBuilder.Append(row.ColName[i]);

                    if (row.ColValue[i] == null)
                    {
                        valBuilder.Append("NULL");
                    }
                    else
                    {
                        valBuilder.Append("'");
                        valBuilder.Append(EscapeSql(row.ColValue[i]));
                        valBuilder.Append("'");
                    }
                }

                string sql =
                    $"INSERT INTO {TableName} ({colBuilder}) VALUES ({valBuilder});";
                Console.WriteLine(sql);
                int rc = sqlite3_exec(_db, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                if (rc != 0)
                {
                    sqlite3_exec(_db, "ROLLBACK;", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                    return rc;
                }
            }

            // 트랜잭션 커밋
            sqlite3_exec(_db, "COMMIT;", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

            Close();
            return 0;
        }


        protected String IsTable(String strTableName)
        {
            if (String.IsNullOrWhiteSpace(DBFileName) == true)
            {
                GWA.STM("DB 파일을 확인하세요");
                return "";
            }

            Open(DBFileName);

            if (_db == IntPtr.Zero) return "";

            String strIsTable = "N";
            IntPtr stmt;

            String strSQL = "SELECT name FROM sqlite_master WHERE type = 'table'  AND name = '" + strTableName + "'";

            GWA.STM(strSQL);

            if (sqlite3_prepare_v2(_db, strSQL, -1, out stmt, IntPtr.Zero) == 0)
            {
                if (sqlite3_step(stmt) == SQLITE_ROW)
                {
                    strIsTable = "Y";
                }
            }

            sqlite3_finalize(stmt);

            Close();
            return strIsTable;
        }
        protected List<string> GetColumnNames(string tableName)
        {

            if (String.IsNullOrWhiteSpace(DBFileName) == true)
            {
                GWA.STM("DB 파일을 확인하세요");
                return null;
            }

            Open(DBFileName);

            List<string> cols = new List<string>();

            string sql = $"PRAGMA table_info({tableName})";

            var rows = LoadData(sql);

            foreach (var r in rows)
            {
                cols.Add(r.Get("name"));
            }

            Close();
            return cols;
        }

        protected void Close()
        {
            if (_db != IntPtr.Zero)
            {
                sqlite3_close(_db);
                _db = IntPtr.Zero;
            }
        }


    }
}
