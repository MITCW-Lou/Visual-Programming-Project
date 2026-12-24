using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using VisualProgrammingProject.DAL;

namespace VisualProgrammingProject.Services
{
    public static class ContractViewService
    {
        /// <summary>
        /// Mở PDF của hợp đồng đã ký. Nếu hợp đồng chưa có link Drive
        /// (ví dụ lần upload trước bị lỗi) thì gửi PDF lên Drive rồi lưu link.
        /// Trả về cảnh báo (nếu có) để form hiển thị; null nghĩa là mọi thứ ổn.
        /// </summary>
        /// <param name="tenantId">null khi Admin xem; có giá trị khi người thuê xem.</param>
        public static async Task<string?> OpenAsync(int contractId, int? tenantId)
        {
            string sql = "SELECT PdfLocalPath, PdfDriveUrl FROM Contracts WHERE ContractID=@id"
                         + (tenantId.HasValue ? " AND TenantID=@t" : "");

            DataTable table = tenantId.HasValue
                ? Database.GetData(sql,
                    new SqlParameter("@id", contractId),
                    new SqlParameter("@t", tenantId.Value))
                : Database.GetData(sql, new SqlParameter("@id", contractId));

            if (table.Rows.Count == 0)
                throw new ArgumentException("Không tìm thấy hợp đồng hoặc bạn không có quyền xem.");

            string local = Convert.ToString(table.Rows[0]["PdfLocalPath"]) ?? "";
            string url = Convert.ToString(table.Rows[0]["PdfDriveUrl"]) ?? "";
            string? warning = null;

            // Có file trên máy nhưng chưa có link Drive -> gửi lên Drive ngay
            if (string.IsNullOrWhiteSpace(url) && File.Exists(local))
            {
                try
                {
                    var settings = DriveSettings.Load();
                    var drive = new GoogleDriveService(settings.CredentialsPath, settings.FolderId);
                    url = await drive.UploadPdfAsync(local);

                    Database.Execute(
                        "UPDATE Contracts SET PdfDriveUrl=@u WHERE ContractID=@id",
                        new SqlParameter("@u", url),
                        new SqlParameter("@id", contractId));
                }
                catch (Exception ex)
                {
                    warning = "Chưa gửi được bản PDF lên Google Drive: " + ex.Message;
                }
            }

            string target = File.Exists(local) ? local : url;
            if (string.IsNullOrWhiteSpace(target))
                throw new ArgumentException("Hợp đồng này chưa có file PDF.");

            Process.Start(new ProcessStartInfo { FileName = target, UseShellExecute = true });
            return warning;
        }
    }
}