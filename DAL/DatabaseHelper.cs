using System;
using System.Data;
using MySqlConnector;

namespace QuanLySanBong.DAL
{
    /// <summary>
    /// Lớp tiện ích quản lý kết nối cơ sở dữ liệu MySQL
    /// </summary>
    public static class DatabaseHelper
    {
        // Chuỗi kết nối mặc định (Có thể cập nhật lại khi chạy nếu mật khẩu MySQL khác)
        public static string Server { get; set; } = "localhost";
        public static uint Port { get; set; } = 3306;
        public static string Database { get; set; } = "QuanLySanBong";
        public static string UserId { get; set; } = "root";
        public static string Password { get; set; } = "";

        public static string ConnectionString
        {
            get
            {
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = Server,
                    Port = Port,
                    Database = Database,
                    UserID = UserId,
                    Password = Password,
                    CharacterSet = "utf8mb4",
                    AllowUserVariables = true,
                    ConnectionTimeout = 10
                };
                return builder.ConnectionString;
            }
        }

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static int ExecuteNonQuery(string sql, MySqlParameter[]? parameters = null, MySqlTransaction? trans = null)
        {
            if (trans != null)
            {
                using var cmd = new MySqlCommand(sql, trans.Connection, trans);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
            else
            {
                using var conn = GetConnection();
                conn.Open();
                using var cmd = new MySqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object? ExecuteScalar(string sql, MySqlParameter[]? parameters = null, MySqlTransaction? trans = null)
        {
            if (trans != null)
            {
                using var cmd = new MySqlCommand(sql, trans.Connection, trans);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
            else
            {
                using var conn = GetConnection();
                conn.Open();
                using var cmd = new MySqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }

        public static DataTable ExecuteDataTable(string sql, MySqlParameter[]? parameters = null, MySqlTransaction? trans = null)
        {
            var dt = new DataTable();
            if (trans != null)
            {
                using var cmd = new MySqlCommand(sql, trans.Connection, trans);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using var adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            else
            {
                using var conn = GetConnection();
                conn.Open();
                using var cmd = new MySqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using var adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }
    }
}
