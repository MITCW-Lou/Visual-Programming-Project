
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
        public string GenerateContractPdf(ContractPdfData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            QuestPDF.Settings.License = LicenseType.Community;

            string folderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Contracts"
            );

            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(
                folderPath,
                $"HopDong_{data.ContractID}.pdf"
            );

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
                            .Text("HOP DONG THUE PHONG")
                            .Bold()
                            .FontSize(22);

                        column.Item().Text($"Ma hop dong: {data.ContractID}");
                        column.Item().Text($"Nguoi thue: {data.TenantName}");
                        column.Item().Text($"So dien thoai: {data.Phone}");
                        column.Item().Text($"Email: {data.Email}");
                        column.Item().Text($"CCCD: {data.CitizenID}");
                        column.Item().Text($"Phong: {data.RoomName}");

                        column.Item().Text(
                            $"Ngay bat dau: {data.StartDate:dd/MM/yyyy}"
                        );

                        column.Item().Text(
                            $"Ngay ket thuc: {data.EndDate:dd/MM/yyyy}"
                        );

                        column.Item().Text(
                            $"Gia thue: {data.RentPrice:N0} VND/thang"
                        );

                        column.Item().PaddingTop(20)
                            .Text("XAC NHAN KY HOP DONG")
                            .Bold();

                        column.Item().Text($"Nguoi xac nhan: {data.SignedBy}");

                        column.Item().Text(
                            $"Thoi gian xac nhan: {data.SignedAt:dd/MM/yyyy HH:mm:ss}"
                        );
                    });
                });
            }).GeneratePdf(filePath);

            return filePath;
        }
    }
}
