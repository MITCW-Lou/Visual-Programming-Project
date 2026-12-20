using System.Data;
using VisualProgrammingProject.DTO;

namespace VisualProgrammingProject.DAL
{
    public static class TenantDAL
    {
        public static List<TenantDTO> GetAll()
        {
            DataTable table = Database.GetData(@"
                SELECT T.TenantID, U.UserID, U.Username, T.FullName, T.Phone,
                       T.Email, T.CitizenID, U.IsActive
                FROM Tenants T
                JOIN Users U ON T.UserID = U.UserID
                ORDER BY T.TenantID DESC");

            return table.AsEnumerable().Select(DtoMapper.ToTenant).ToList();
        }

        public static List<TenantDTO> GetActive()
        {
            DataTable table = Database.GetData(@"
                SELECT T.TenantID, T.FullName
                FROM Tenants T
                JOIN Users U ON T.UserID = U.UserID
                WHERE U.IsActive = 1
                ORDER BY T.FullName");

            return table.AsEnumerable().Select(DtoMapper.ToTenant).ToList();
        }
    }
}