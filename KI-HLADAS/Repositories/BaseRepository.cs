using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace KI_HLADAS.Repositories
{
    public class BaseRepository
    {
        protected readonly string ConnectionString;

        public BaseRepository(string mdbPath)
        {
            if (!File.Exists(mdbPath))
                CreateMdbFile(mdbPath);
            ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + mdbPath;
        }

        protected int Execute(string sql, params OleDbParameter[] parameters)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    if (parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        protected List<T> Query<T>(string sql, Func<OleDbDataReader, T> map,
            params OleDbParameter[] parameters)
        {
            var list = new List<T>();
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    if (parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(map(r));
                }
            }
            return list;
        }

        protected T QuerySingle<T>(string sql, Func<OleDbDataReader, T> map,
            params OleDbParameter[] parameters)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    if (parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    using (var r = cmd.ExecuteReader())
                        return r.Read() ? map(r) : default;
                }
            }
        }

        protected bool TableExists(string tableName)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                var dt = conn.GetOleDbSchemaTable(
                    OleDbSchemaGuid.Tables,
                    new object[] { null, null, tableName, "TABLE" });
                return dt != null && dt.Rows.Count > 0;
            }
        }

        protected void EnsureTable(string tableName, string createSql)
        {
            if (!TableExists(tableName))
                Execute(createSql);
        }

        protected static OleDbParameter P(object value)
        {
            return new OleDbParameter { Value = value ?? DBNull.Value };
        }

        protected static string GetStr(OleDbDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? "" : r.GetString(i);
        }

        protected static int GetInt(OleDbDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? 0 : Convert.ToInt32(r.GetValue(i));
        }

        protected static double GetDbl(OleDbDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? 0.0 : Convert.ToDouble(r.GetValue(i));
        }

        private static void CreateMdbFile(string path)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            Type catType = Type.GetTypeFromProgID("ADOX.Catalog");
            if (catType == null)
                throw new InvalidOperationException("ADOX.Catalog not available");

            object catalog = Activator.CreateInstance(catType);
            try
            {
                catType.InvokeMember("Create",
                    BindingFlags.InvokeMethod, null, catalog,
                    new object[] { "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + path });
            }
            finally
            {
                Marshal.ReleaseComObject(catalog);
            }
        }
    }
}
