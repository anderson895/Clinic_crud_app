using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace ClinicApp.Helpers
{
    /// <summary>
    ///  Thin data-access layer that wraps MySql.Data connections.
    ///  Edit <see cref="ConnectionString"/> to match your local MySQL install.
    /// </summary>
    public static class DatabaseHelper
    {
        // ------------------------------------------------------------------
        // EDIT THESE VALUES if your MySQL server uses a different user / port.
        // ------------------------------------------------------------------
        public static string ConnectionString { get; set; } =
            "Server=localhost;Port=3306;Database=clinicapp_db;Uid=root;Pwd=;SslMode=none;";

        /// <summary>Opens and returns a new MySqlConnection (caller disposes).</summary>
        public static MySqlConnection GetConnection()
        {
            var cn = new MySqlConnection(ConnectionString);
            cn.Open();
            return cn;
        }

        /// <summary>Runs a SELECT and returns a filled DataTable.</summary>
        public static DataTable ExecuteQuery(string sql, params MySqlParameter[] parameters)
        {
            using var cn = GetConnection();
            using var cmd = new MySqlCommand(sql, cn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            using var adapter = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        /// <summary>Runs an INSERT/UPDATE/DELETE and returns rows affected.</summary>
        public static int ExecuteNonQuery(string sql, params MySqlParameter[] parameters)
        {
            using var cn = GetConnection();
            using var cmd = new MySqlCommand(sql, cn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteNonQuery();
        }

        /// <summary>Runs a SELECT that returns a single scalar value.</summary>
        public static object? ExecuteScalar(string sql, params MySqlParameter[] parameters)
        {
            using var cn = GetConnection();
            using var cmd = new MySqlCommand(sql, cn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteScalar();
        }

        /// <summary>Tries to open the connection so callers can report a clean error.</summary>
        public static bool TestConnection(out string error)
        {
            try
            {
                using var cn = GetConnection();
                error = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }

    /// <summary>Session-wide info about the currently signed-in user.</summary>
    public static class Session
    {
        public static int    UserId   { get; set; }
        public static string Username { get; set; } = string.Empty;
        public static string FullName { get; set; } = string.Empty;
        public static string Role     { get; set; } = string.Empty;

        public static void Clear()
        {
            UserId = 0;
            Username = FullName = Role = string.Empty;
        }
    }
}
