using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using VisualProgrammingProject.DAL;

namespace VisualProgrammingProject.Forms
{
    public partial class FrmContractDetail : Form
    {
        private readonly DTO.ContractDetailDTO contract;

        private Label lblContractID = new Label();
        private Label lblRoom = new Label();
        private Label lblTenant = new Label();
        private Label lblPhone = new Label();
        private Label lblEmail = new Label();
        private Label lblCitizenID = new Label();
        private Label lblStartDate = new Label();
        private Label lblEndDate = new Label();
        private Label lblRent = new Label();
        private Label lblStatus = new Label();
        private Label lblSignatureStatus = new Label();
        private Label lblSignedBy = new Label();
        private Label lblSignedAt = new Label();

        private Button btnOpenPdf = new Button();
        private Button btnClose = new Button();

        private string pdfDriveUrl = "";
        private string pdfLocalPath = "";

        public FrmContractDetail(DTO.ContractDetailDTO contract)
        {
            InitializeComponent();

            this.contract = contract;

            CreateInterface();
            LoadContractDetail();
        }

        private void CreateInterface()
        {
            Text = "Chi tiết hợp đồng";
            Size = new Size(700, 650);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label title = new Label
            {
                Text = "CHI TIẾT HỢP ĐỒNG THUÊ PHÒNG",
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(35, 25)
            };

            int labelX = 40;
            int valueX = 220;
            int y = 90;
            int spacing = 35;

            AddDetailRow("Mã hợp đồng:", lblContractID, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Phòng:", lblRoom, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Người thuê:", lblTenant, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Số điện thoại:", lblPhone, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Email:", lblEmail, labelX, valueX, y);
            y += spacing;

            AddDetailRow("CCCD:", lblCitizenID, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Ngày bắt đầu:", lblStartDate, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Ngày kết thúc:", lblEndDate, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Giá thuê:", lblRent, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Trạng thái hợp đồng:", lblStatus, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Trạng thái ký:", lblSignatureStatus, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Người xác nhận:", lblSignedBy, labelX, valueX, y);
            y += spacing;

            AddDetailRow("Thời gian xác nhận:", lblSignedAt, labelX, valueX, y);

            btnOpenPdf.Text = "Mở hợp đồng PDF";
            btnOpenPdf.SetBounds(40, 560, 190, 40);
            btnOpenPdf.Click += BtnOpenPdf_Click;

            btnClose.Text = "Đóng";
            btnClose.SetBounds(250, 560, 120, 40);
            btnClose.Click += (s, e) => Close();

            Controls.Add(title);
            Controls.Add(btnOpenPdf);
            Controls.Add(btnClose);
        }

        private void AddDetailRow(
            string title,
            Label valueLabel,
            int labelX,
            int valueX,
            int y)
        {
            Label nameLabel = new Label
            {
                Text = title,
                Location = new Point(labelX, y),
                Size = new Size(175, 25),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            valueLabel.Location = new Point(valueX, y);
            valueLabel.Size = new Size(420, 25);
            valueLabel.Font = new Font("Arial", 10);

            Controls.Add(nameLabel);
            Controls.Add(valueLabel);
        }

        private void LoadContractDetail()
        {
            try
            {
                var c = contract;

                if (c == null)
                {
                    MessageBox.Show("Không tìm thấy hợp đồng.");
                    Close();
                    return;
                }

                lblContractID.Text = c.ContractID.ToString();
                lblRoom.Text = c.RoomName;
                lblTenant.Text = c.FullName;
                lblPhone.Text = c.Phone;
                lblEmail.Text = c.Email;
                lblCitizenID.Text = c.CitizenID;

                lblStartDate.Text = c.StartDate.ToString("dd/MM/yyyy");
                lblEndDate.Text = c.EndDate.ToString("dd/MM/yyyy");
                lblRent.Text = c.RentPrice.ToString("N0") + " VNĐ/tháng";
                lblStatus.Text = c.Status;

                lblSignatureStatus.Text = string.IsNullOrEmpty(c.SignatureStatus)
                    ? "Chưa có trạng thái"
                    : c.SignatureStatus;

                lblSignedBy.Text = string.IsNullOrEmpty(c.SignedBy)
                    ? "Chưa xác nhận"
                    : c.SignedBy;

                lblSignedAt.Text = c.SignedAt?.ToString("dd/MM/yyyy HH:mm:ss")
                    ?? "Chưa xác nhận";

                pdfDriveUrl = c.PdfDriveUrl;
                pdfLocalPath = c.PdfLocalPath;

                btnOpenPdf.Enabled =
                    !string.IsNullOrWhiteSpace(pdfDriveUrl) ||
                    !string.IsNullOrWhiteSpace(pdfLocalPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải chi tiết hợp đồng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Close();
            }
        }

        private void BtnOpenPdf_Click(object? sender, EventArgs e)
        {
            try
            {
                // Ưu tiên mở PDF trên máy nếu file còn tồn tại.
                if (!string.IsNullOrWhiteSpace(pdfLocalPath) &&
                    System.IO.Path.IsPathFullyQualified(pdfLocalPath) &&
                    System.IO.Path.GetExtension(pdfLocalPath).Equals(".pdf", StringComparison.OrdinalIgnoreCase) &&
                    System.IO.File.Exists(pdfLocalPath))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = pdfLocalPath,
                        UseShellExecute = true
                    });

                    return;
                }

                // Nếu không có file trên máy thì mở đường dẫn Google Drive.
                if (Uri.TryCreate(pdfDriveUrl, UriKind.Absolute, out var url) && url.Scheme == "https" && url.Host == "drive.google.com")
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = pdfDriveUrl,
                        UseShellExecute = true
                    });

                    return;
                }

                MessageBox.Show("Không tìm thấy file PDF hợp đồng.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể mở PDF: " + ex.Message
                );
            }
        }
    }
}
