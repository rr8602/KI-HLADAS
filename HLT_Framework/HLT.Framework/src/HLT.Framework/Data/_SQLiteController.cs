using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace HLT.Framework.Data
{
    /// <summary>DB 조회 결과 행 하나를 컬럼명-값 쌍으로 보유</summary>
    public class DB_DATA
    {
        public string[] ColName;
        public string[] ColValue;

        public int ColCount { get { return ColName.Length; } }

        public DB_DATA(int colCount)
        {
            ColName = new string[colCount];
            ColValue = new string[colCount];
        }

        /// <summary>컬럼명으로 값 조회</summary>
        public string Get(string name)
        {
            for (int i = 0; i < ColName.Length; i++)
            {
                if (ColName[i] == name)
                    return ColValue[i];
            }
            return null;
        }

        /// <summary>컬럼명으로 값 설정</summary>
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

        /// <summary>컬럼 값을 int로 반환 (파싱 실패 시 defaultValue)</summary>
        public int GetInt(string name, int defaultValue = 0)
        {
            string val = Get(name);
            if (string.IsNullOrEmpty(val)) return defaultValue;
            int result;
            if (int.TryParse(val, out result)) return result;
            return defaultValue;
        }

        /// <summary>컬럼 값을 double로 반환 (파싱 실패 시 defaultValue)</summary>
        public double GetDouble(string name, double defaultValue = 0.0)
        {
            string val = Get(name);
            if (string.IsNullOrEmpty(val)) return defaultValue;
            double result;
            if (double.TryParse(val, out result)) return result;
            return defaultValue;
        }
    }

    /// <summary>sqlite3.dll P/Invoke 기반 SQLite 래퍼</summary>
    public class _SQLiteController
    {
        private const int SQLITE_INTEGER = 1;
        private const int SQLITE_FLOAT = 2;
        private const int SQLITE_TEXT = 3;
        private const int SQLITE_BLOB = 4;
        private const int SQLITE_NULL = 5;

        private IntPtr _db = IntPtr.Zero;

        const string DLL = "sqlite3.dll";
        protected string DBFileName = "";
        public void SetDBFile(string filename) { DBFileName = filename; }

        private const int SQLITE_ROW = 100;
        private const int SQLITE_DONE = 101;

        #region P/Invoke

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_open(string file, out IntPtr db);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_open16(
            [MarshalAs(UnmanagedType.LPWStr)] string file,
            out IntPtr db);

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
        public static extern int sqlite3_bind_text(
            IntPtr stmt, int index, IntPtr val, int n, IntPtr free);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int sqlite3_bind_null(IntPtr stmt, int index);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_exec(
            IntPtr db, string sql, IntPtr callback, IntPtr arg, IntPtr errMsg);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        protected static extern int sqlite3_finalize(IntPtr stmt);

        #endregion

        protected int Open(string strFile)
        {
            if (_db != IntPtr.Zero)
            {
                sqlite3_close(_db);
                _db = IntPtr.Zero;
            }

            System.Diagnostics.Debug.WriteLine("[SQLite] Open: " + strFile);

            int nRet = sqlite3_open16(strFile, out _db);
            if (nRet != 0)
            {
                sqlite3_close(_db);
                _db = IntPtr.Zero;
                return nRet;
            }

            return 0;
        }

        protected void Close()
        {
            if (_db != IntPtr.Zero)
            {
                sqlite3_close(_db);
                _db = IntPtr.Zero;
            }
        }

        protected string PtrToStringUTF8(IntPtr ptr)
        {
            if (ptr == IntPtr.Zero) return null;

            int len = 0;
            while (Marshal.ReadByte(ptr, len) != 0) len++;

            byte[] buffer = new byte[len];
            Marshal.Copy(ptr, buffer, 0, len);

            return Encoding.UTF8.GetString(buffer);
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
            if (string.IsNullOrWhiteSpace(DBFileName))
            {
                System.Diagnostics.Debug.WriteLine("[SQLite] DB 파일을 확인하세요");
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
            if (string.IsNullOrWhiteSpace(DBFileName))
            {
                System.Diagnostics.Debug.WriteLine("[SQLite] DB 파일을 확인하세요");
                return null;
            }

            Open(DBFileName);

            List<DB_DATA> dbRows = new List<DB_DATA>();

            if (_db == IntPtr.Zero)
            {
                System.Diagnostics.Debug.WriteLine("[SQLite] _db == IntPtr.Zero");
                return dbRows;
            }

            IntPtr stmt;
            int rc = sqlite3_prepare_v2(_db, strSQL, -1, out stmt, IntPtr.Zero);
            if (rc != 0)
            {
                Close();
                return dbRows;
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

        protected string EscapeSql(string value)
        {
            if (value == null) return "";
            return value.Replace("'", "''");
        }

        protected int InsertRow(DB_DATA row, string tableName)
        {
            if (string.IsNullOrWhiteSpace(DBFileName))
            {
                System.Diagnostics.Debug.WriteLine("[SQLite] DB 파일을 확인하세요");
                return -1;
            }

            Open(DBFileName);

            if (_db == IntPtr.Zero) return -2;
            if (row == null) return -3;

            IntPtr stmt = IntPtr.Zero;

            try
            {
                StringBuilder colBuilder = new StringBuilder();
                StringBuilder valBuilder = new StringBuilder();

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

                string sql = string.Format("INSERT INTO {0} ({1}) VALUES ({2});",
                    tableName, colBuilder, valBuilder);

                int rc = sqlite3_prepare_v2(_db, sql, -1, out stmt, IntPtr.Zero);
                if (rc != 0) return rc;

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

                rc = sqlite3_step(stmt);
                if (rc != SQLITE_DONE)
                {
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
    }
}
