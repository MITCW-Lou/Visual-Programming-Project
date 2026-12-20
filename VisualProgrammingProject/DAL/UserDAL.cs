using Microsoft.Data.SqlClient;
using VisualProgrammingProject.DTO;

namespace VisualProgrammingProject.DAL
{
    public static class UserDAL
    {
        public static LoginUserDTO? GetByUsername(string username)
        {
            var table = Database.GetData(@"
                SELECT U.UserID, U.Username, U.PasswordHash, U.Role, T.TenantID
                FROM Users U
                LEFT JOIN Tenants T ON U.UserID = T.UserID
                WHERE U.Username = @Username AND U.IsActive = 1",
                new SqlParameter("@Username", username));

            return table.Rows.Count == 0 ? null : DtoMapper.ToLoginUser(table.Rows[0]);
        }
    }
}