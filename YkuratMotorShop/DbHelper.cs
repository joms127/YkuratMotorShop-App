using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace YkuratMotorShop
{
    /// <summary>
    /// All database access goes through this class so the connection
    /// string lives in ONE place. Install NuGet: Microsoft.Data.SqlClient
    /// </summary>
    public static class DbHelper
    {
        // CHANGE the Server part to match what you use in SSMS:
        //   LocalDB      -> (localdb)\MSSQLLocalDB
        //   SQL Express  -> .\SQLEXPRESS
        //   Default inst -> localhost
        public const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=YkuratMotorShopDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>SELECT -> DataTable (use for grids and lookups).</summary>
        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                var table = new DataTable();
                new SqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }

        /// <summary>INSERT / UPDATE / DELETE -> rows affected.</summary>
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Returns the first column of the first row (COUNT, SUM, new ID...).</summary>
        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Quick check used on startup / by the installer test.</summary>
        public static bool CanConnect(out string error)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    error = null;
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }

    /// <summary>SHA-256 hex (UPPERCASE) - matches the hashes in the SQL script.</summary>
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes); // uppercase hex
        }
    }

    /// <summary>Who is logged in right now.</summary>
    public static class Session
    {
        public static int UserId { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static bool IsAdmin => Role == "Admin";
    }
}
