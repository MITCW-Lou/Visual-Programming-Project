
using System;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using VisualProgrammingProject.Models;

namespace VisualProgrammingProject.Services
{
    public class ContractPdfService
    {
        public static string Folder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SmartStay", "Contracts");

        public string GenerateContractPdf(ContractPdfData data)
        {
            Directory.CreateDirectory(Folder);
            string path = Path.Combine(Folder, $"HopDong_{data.ContractID}_{Guid.NewGuid():N}.pdf");
            Render(data, path, true);
            return path;
        }

        public void Export(DTO.ContractDetailDTO contract, string path)
        {
            if (!Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Hãy chọn tệp có đuôi .pdf.");
            if (contract.SignatureStatus == "Signed")
            {
                // Never recreate a signed document from subsequently edited contract data.
                string source = contract.PdfLocalPath;
                if (!Path.GetExtension(source).Equals(".pdf", StringComparison.OrdinalIgnoreCase) || !File.Exists(source))
                    throw new FileNotFoundException("Máy này thiếu bản đã ký. Hãy mở Chi tiết để kiểm tra bản lưu trên Drive.");
                if (!Path.GetFullPath(source).Equals(Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase))
                    File.Copy(source, path, true);
                return;
            }
            Render(new ContractPdfData
            {
                ContractID = contract.ContractID, RoomName = contract.RoomName, TenantName = contract.FullName,
                Phone = contract.Phone, Email = contract.Email, CitizenID = contract.CitizenID,
                StartDate = contract.StartDate, EndDate = contract.EndDate, RentPrice = contract.RentPrice
            }, path, false);
        }

        private static void Render(ContractPdfData data, string filePath, bool signed)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Content().Column(column =>
                    {
                        column.Spacing(12);

                        column.Item()
                            .AlignCenter()
                            .Text("HỢP ĐỒNG THUÊ PHÒNG")
                            .Bold()
                            .FontSize(22);

                        column.Item().Text($"Mã hợp đồng: {data.ContractID}");
                        column.Item().Text($"Người thuê: {data.TenantName}");
                        column.Item().Text($"Số điện thoại: {data.Phone}");
                        column.Item().Text($"Email: {data.Email}");
                        column.Item().Text($"CCCD: {data.CitizenID}");
                        column.Item().Text($"Phòng: {data.RoomName}");

                        column.Item().Text(
                            $"Ngày bắt đầu: {data.StartDate:dd/MM/yyyy}"
                        );

                        column.Item().Text(
                            $"Ngày kết thúc: {data.EndDate:dd/MM/yyyy}"
                        );

                        column.Item().Text(
                            $"Giá thuê: {data.RentPrice:N0} VNĐ/tháng"
                        );

                        if (!signed)
                        {
                            column.Item().PaddingTop(20).Text("BẢN CHƯA KÝ").Bold();
                            return;
                        }
                        column.Item().PaddingTop(20)
                            .Text("XÁC NHẬN KÝ HỢP ĐỒNG")
                            .Bold();

                        column.Item().Text($"Người xác nhận: {data.SignedBy}");

                        column.Item().Text(
                            $"Thời gian xác nhận: {data.SignedAt:dd/MM/yyyy HH:mm:ss}"
                        );
                    });
                });
            }).GeneratePdf(filePath);


        }
    }
}
