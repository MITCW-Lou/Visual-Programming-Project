
using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Models;

namespace VisualProgrammingProject.Services
{
    public class ContractSignatureService
    {
        private readonly ContractPdfService pdfService;
        private readonly GoogleDriveService driveService;

        public ContractSignatureService(
            ContractPdfService pdfService,
            GoogleDriveService driveService)
        {
            this.pdfService = pdfService;
            this.driveService = driveService;
        }

        public async Task<string> SignContractAsync(
            int contractID,
            int tenantID,
            string signedBy)
        {
            if (contractID <= 0)
                throw new ArgumentException("Ma hop dong khong hop le.");

            if (tenantID <= 0)
                throw new ArgumentException("Ma nguoi thue khong hop le.");

            if (string.IsNullOrWhiteSpace(signedBy))
                throw new ArgumentException("Vui long nhap ho ten nguoi ky.");

            signedBy = signedBy.Trim();

            ContractPdfData data;

            // 1. Lay thong tin hop dong
            using (SqlConnection conn = Database.GetConnection())
            {
                await conn.OpenAsync();

                string sql = @"
                    SELECT
                        C.ContractID,
                        R.RoomName,
                        T.FullName AS TenantName,
                        T.Phone,
                        T.Email,
                        T.CitizenID,
                        T.DateOfBirth,  
                        C.StartDate,
                        C.EndDate,
                        C.RentPrice,
                        C.SignatureStatus
                    FROM Contracts C
                    INNER JOIN Rooms R ON C.RoomID = R.RoomID
                    INNER JOIN Tenants T ON C.TenantID = T.TenantID
                    WHERE C.ContractID = @ContractID
                      AND C.TenantID = @TenantID";

                using SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.Add("@ContractID", SqlDbType.Int).Value = contractID;
                cmd.Parameters.Add("@TenantID", SqlDbType.Int).Value = tenantID;

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                    throw new Exception("Khong tim thay hop dong cua ban.");

                string status = Convert.ToString(reader["SignatureStatus"]) ?? "";

                if (!status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Hop dong khong o trang thai cho ky.");

                data = new ContractPdfData
                {
                    ContractID = Convert.ToInt32(reader["ContractID"]),
                    RoomName = Convert.ToString(reader["RoomName"]) ?? "",
                    TenantName = Convert.ToString(reader["TenantName"]) ?? "",
                    Phone = reader["Phone"] == DBNull.Value ? "" : Convert.ToString(reader["Phone"]) ?? "",
                    Email = reader["Email"] == DBNull.Value ? "" : Convert.ToString(reader["Email"]) ?? "",
                    CitizenID = reader["CitizenID"] == DBNull.Value ? "" : Convert.ToString(reader["CitizenID"]) ?? "",
                    StartDate = Convert.ToDateTime(reader["StartDate"]),
                    EndDate = Convert.ToDateTime(reader["EndDate"]),
                    RentPrice = Convert.ToDecimal(reader["RentPrice"]),
                    SignedBy = signedBy,
                    SignedAt = DateTime.Now,
                    DateOfBirth = reader["DateOfBirth"] == DBNull.Value ? null : Convert.ToDateTime(reader["DateOfBirth"]),
                };
            }

            // 2. Kiem tra ten nguoi ky
            if (!string.Equals(
                signedBy,
                data.TenantName,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "Ho ten xac nhan khong khop voi ten nguoi thue."
                );
            }

            // 3. Tao PDF
            string pdfLocalPath = pdfService.GenerateContractPdf(data);

            // 4. Upload PDF len Google Drive
            string pdfDriveUrl = await driveService.UploadPdfAsync(pdfLocalPath);

            if (string.IsNullOrWhiteSpace(pdfDriveUrl))
                throw new Exception("Khong nhan duoc duong dan PDF.");

            // 5. Cap nhat SQL Server trong transaction
            using (SqlConnection conn = Database.GetConnection())
            {
                await conn.OpenAsync();

                using SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string updateSql = @"
                        UPDATE Contracts
                        SET SignatureStatus = N'Signed',
                            SignedAt = @SignedAt,
                            SignedBy = @SignedBy,
                            PdfDriveUrl = @PdfDriveUrl,
                            PdfLocalPath = @PdfLocalPath
                        WHERE ContractID = @ContractID
                          AND TenantID = @TenantID
                          AND SignatureStatus = N'Pending'";

                    using (SqlCommand cmd = new SqlCommand(
                        updateSql, conn, transaction))
                    {
                        cmd.Parameters.Add("@SignedAt", SqlDbType.DateTime2).Value = data.SignedAt;
                        cmd.Parameters.Add("@SignedBy", SqlDbType.NVarChar, 150).Value = signedBy;
                        cmd.Parameters.Add("@PdfDriveUrl", SqlDbType.NVarChar, 1000).Value = pdfDriveUrl;
                        cmd.Parameters.Add("@PdfLocalPath", SqlDbType.NVarChar, 1000).Value = pdfLocalPath;
                        cmd.Parameters.Add("@ContractID", SqlDbType.Int).Value = contractID;
                        cmd.Parameters.Add("@TenantID", SqlDbType.Int).Value = tenantID;

                        int affected = await cmd.ExecuteNonQueryAsync();

                        if (affected != 1)
                            throw new Exception("Hop dong da duoc ky hoac khong con hop le.");
                    }

                    string insertSql = @"
                        INSERT INTO ContractSignatures
                        (ContractID, TenantID, SignedBy, SignedAt, ConfirmationText)
                        VALUES
                        (@ContractID, @TenantID, @SignedBy, @SignedAt, @ConfirmationText)";

                    using (SqlCommand cmd = new SqlCommand(
                        insertSql, conn, transaction))
                    {
                        cmd.Parameters.Add("@ContractID", SqlDbType.Int).Value = contractID;
                        cmd.Parameters.Add("@TenantID", SqlDbType.Int).Value = tenantID;
                        cmd.Parameters.Add("@SignedBy", SqlDbType.NVarChar, 150).Value = signedBy;
                        cmd.Parameters.Add("@SignedAt", SqlDbType.DateTime2).Value = data.SignedAt;
                        cmd.Parameters.Add("@ConfirmationText", SqlDbType.NVarChar, 500).Value =
                            "Nguoi thue xac nhan da doc va dong y voi noi dung hop dong.";

                        await cmd.ExecuteNonQueryAsync();
                    }

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }

            return pdfDriveUrl;
        }
    }
}
