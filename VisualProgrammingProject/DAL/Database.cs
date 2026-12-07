
using Microsoft.Data.SqlClient;
using System.Data;
using VisualProgrammingProject.Helpers;

namespace VisualProgrammingProject.DAL
{
    public static class Database
    {
        public static SqlConnection GetConnection()
        {
            // unofficial_code is an offline preview. Original DAL source is retained,
            // but accidental navigation must never connect to a real database.
            throw new InvalidOperationException("Bản unofficial_code chạy offline. Hãy dùng màn hình demo tích hợp.");
        }

        public static DataTable GetData(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);

            return table;
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static object? Scalar(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteScalar();
        }

        public static bool TestConnection()
        {
            try
            {
                using SqlConnection conn = GetConnection();
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void EnsureAdmin()
        {
            object? result = Scalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @Username",
                new SqlParameter("@Username", "admin")
            );

            if (Convert.ToInt32(result) == 0)
            {
                string passwordHash = PasswordHelper.HashPassword("Admin@123");

                Execute(
                    @"INSERT INTO Users (Username, PasswordHash, Role)
              VALUES (@Username, @PasswordHash, 'Admin')",
                    new SqlParameter("@Username", "admin"),
                    new SqlParameter("@PasswordHash", passwordHash)
                );
            }
        }

    }
}
