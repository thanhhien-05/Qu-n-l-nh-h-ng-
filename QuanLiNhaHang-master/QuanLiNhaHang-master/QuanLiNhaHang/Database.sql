using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace QuanLiNhaHang
{
    public static class Database
    {
        // 🔹 Connection string (đổi nếu cần)
        public static string connectionString =
    "server=//your_server;port//your_port=;user//=;password//=;database=//;charset=utf8mb4";

        // ================== LẤY CONNECTION ==================
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // ================== EXECUTE READER ==================
        public static MySqlDataReader ExecuteReader(
            string query,
            Dictionary<string, object>? parameters = null)
        {
            var conn = GetConnection();
            conn.Open();

            var cmd = new MySqlCommand(query, conn);

            if (parameters != null)
            {
                foreach (var p in parameters)
                    cmd.Parameters.AddWithValue(p.Key, p.Value);
            }

            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }

        // ================== EXECUTE NON QUERY ==================
        public static int ExecuteNonQuery(
            string query,
            Dictionary<string, object>? parameters = null,
            MySqlConnection? conn = null,
            MySqlTransaction? tran = null)
        {
            bool shouldClose = false;

            if (conn == null)
            {
                conn = GetConnection();
                conn.Open();
                shouldClose = true;
            }

            using (var cmd = new MySqlCommand(query, conn, tran))
            {
                if (parameters != null)
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value);
                }

                int result = cmd.ExecuteNonQuery();

                if (shouldClose)
                    conn.Close();

                return result;
            }
        }

        // ================== EXECUTE SCALAR ==================
        public static object ExecuteScalar(
            string query,
            Dictionary<string, object>? parameters = null,
            MySqlConnection? conn = null,
            MySqlTransaction? tran = null)
        {
            bool shouldClose = false;

            if (conn == null)
            {
                conn = GetConnection();
                conn.Open();
                shouldClose = true;
            }

            using (var cmd = new MySqlCommand(query, conn, tran))
            {
                if (parameters != null)
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value);
                }

                object result = cmd.ExecuteScalar();

                if (shouldClose)
                    conn.Close();

                return result;
            }
        }
    }
}
