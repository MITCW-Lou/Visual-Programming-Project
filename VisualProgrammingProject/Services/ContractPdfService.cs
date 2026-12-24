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
            QuestPDF.Settings.UseSystemFonts = true;

            string folderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Contracts");

            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, $"HopDong_{data.ContractID}.pdf");

            var blocks = ContractTemplate.Build(new ContractTextData
            {
                ContractDate = data.SignedAt,
                TenantName = data.TenantName,
                TenantBirth = data.DateOfBirth,
                TenantCitizenId = data.CitizenID,
                TenantPhone = data.Phone,
                RoomName = data.RoomName,
                StartDate = data.StartDate,
                EndDate = data.EndDate,
                RentPrice = data.RentPrice
            });

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(11));

                    page.Content().Column(column =>
                    {
                        column.Spacing(3);

                        foreach (var block in blocks)
                        {
                            switch (block.Kind)
                            {
                                case ContractBlockKind.National:
                                    column.Item().AlignCenter().Text(block.Text).Bold();
                                    break;

                                case ContractBlockKind.Title:
                                    column.Item().PaddingVertical(8).AlignCenter()
                                        .Text(block.Text).Bold().FontSize(15);
                                    break;

                                case ContractBlockKind.Heading:
                                    column.Item().PaddingTop(4).Text(block.Text).Bold();
                                    break;

                                case ContractBlockKind.Gap:
                                    column.Item().Height(4);
                                    break;

                                default:
                                    column.Item().Text(block.Text);
                                    break;
                            }
                        }

                        // ===== Khối chữ ký =====
                        column.Item().PaddingTop(24).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().AlignCenter().Text("ĐẠI DIỆN BÊN A").Bold();
                                c.Item().AlignCenter().Text("(Ký và ghi rõ họ tên)").Italic();
                                c.Item().Height(70);
                                c.Item().AlignCenter()
                                    .Text(ContractTemplate.OwnerName.ToUpperInvariant());
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item().AlignCenter().Text("ĐẠI DIỆN BÊN B").Bold();
                                c.Item().AlignCenter().Text("(Ký và ghi rõ họ tên)").Italic();
                                c.Item().Height(14);
                                c.Item().AlignCenter()
                                    .Text($"Đã xác nhận điện tử: {data.SignedBy}")
                                    .FontColor(Colors.Blue.Darken2);
                                c.Item().AlignCenter()
                                    .Text($"Lúc: {data.SignedAt:dd/MM/yyyy HH:mm:ss}")
                                    .FontColor(Colors.Blue.Darken2);
                                c.Item().Height(20);
                                c.Item().AlignCenter()
                                    .Text(data.TenantName.ToUpperInvariant());
                            });
                        });
                    });
                });
            }).GeneratePdf(filePath);

            return filePath;
        }
    }
}