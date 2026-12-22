using System.Data;
using Microsoft.Data.SqlClient;
using VisualProgrammingProject.DTO;

namespace VisualProgrammingProject.DAL
{
    public static class ContractDAL
    {
        public static List<ContractListDTO> GetAll()
        {
            DataTable table = Database.GetData(@"
                SELECT C.ContractID, R.RoomName, T.FullName, C.StartDate,
                       C.EndDate, C.RentPrice, C.Status
                FROM Contracts C
                JOIN Rooms R ON C.RoomID = R.RoomID
                JOIN Tenants T ON C.TenantID = T.TenantID
                ORDER BY C.ContractID DESC");

            return table.AsEnumerable().Select(DtoMapper.ToContractList).ToList();
        }

        public static List<TenantContractDTO> GetByTenant(int tenantID)
        {
            DataTable table = Database.GetData(@"
                SELECT C.ContractID, R.RoomName, C.StartDate, C.EndDate,
                       C.RentPrice, C.Status
                FROM Contracts C
                JOIN Rooms R ON C.RoomID = R.RoomID
                WHERE C.TenantID = @TenantID
                ORDER BY C.StartDate DESC",
                new SqlParameter("@TenantID", tenantID));

            return table.AsEnumerable().Select(DtoMapper.ToTenantContract).ToList();
        }

        public static ContractDetailDTO? GetDetail(int contractID, int? tenantId = null)
        {
            DataTable table = Database.GetData(@"
                SELECT C.ContractID, R.RoomName, T.FullName, T.Phone, T.Email, T.CitizenID,
                       C.StartDate, C.EndDate, C.RentPrice, C.Status, C.SignatureStatus,
                       C.SignedBy, C.SignedAt, C.PdfDriveUrl, C.PdfLocalPath
                FROM Contracts C
                INNER JOIN Rooms R ON C.RoomID = R.RoomID
                INNER JOIN Tenants T ON C.TenantID = T.TenantID
                WHERE C.ContractID = @ContractID AND (@tenant IS NULL OR C.TenantID=@tenant)",
                new SqlParameter("@tenant", SqlDbType.Int) { Value = (object?)tenantId ?? DBNull.Value },
                new SqlParameter("@ContractID", contractID));

            return table.Rows.Count == 0 ? null : DtoMapper.ToContractDetail(table.Rows[0]);
        }

        public static ContractSigningDTO? GetSigningInfo(int contractID, int tenantID)
        {
            DataTable table = Database.GetData(@"
                SELECT C.ContractID, R.RoomName, T.FullName, C.StartDate, C.EndDate,
                       C.RentPrice, C.SignatureStatus
                FROM Contracts C
                INNER JOIN Rooms R ON C.RoomID = R.RoomID
                INNER JOIN Tenants T ON C.TenantID = T.TenantID
                WHERE C.ContractID = @ContractID AND C.TenantID = @TenantID",
                new SqlParameter("@ContractID", contractID),
                new SqlParameter("@TenantID", tenantID));

            return table.Rows.Count == 0 ? null : DtoMapper.ToContractSigning(table.Rows[0]);
        }
    }
}