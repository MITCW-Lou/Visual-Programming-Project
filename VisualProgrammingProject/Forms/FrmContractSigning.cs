
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Models;
using VisualProgrammingProject.Services;

namespace VisualProgrammingProject.Forms
{
    public partial class FrmContractSigning : Form
    {
        private readonly int contractID;

        private Label lblContractInfo = new Label();
        private TextBox txtSignedBy = new TextBox();
        private CheckBox chkConfirm = new CheckBox();
        private Button btnSign = new Button();
        private Button btnCancel = new Button();

        public FrmContractSigning(int contractID)
        {
            InitializeComponent();

            this.contractID = contractID;

            CreateInterface();
            LoadContractInfo();
        }

        private void CreateInterface()
        {
            Text = "Xác nhận ký hợp đồng";
            Size = new Size(650, 480);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = "XÁC NHẬN HỢP ĐỒNG THUÊ PHÒNG",
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(45, 25)
            };

            lblContractInfo.SetBounds(45, 85, 550, 120);
            lblContractInfo.Font = new Font("Arial", 11);
            lblContractInfo.Text = "Đang tải thông tin hợp đồng...";

            Label lblName = new Label
            {
                Text = "Nhập họ và tên người thuê:",
                Location = new Point(45, 225),
                AutoSize = true,
                Font = new Font("Arial", 10)
            };

            txtSignedBy.SetBounds(45, 255, 540, 32);
            txtSignedBy.Font = new Font("Arial", 11);

            chkConfirm.Text =
                "Tôi xác nhận đã đọc và đồng ý với thông tin hợp đồng.";

            chkConfirm.SetBounds(45, 310, 550, 30);
            chkConfirm.Font = new Font("Arial", 10);

            btnSign.Text = "XÁC NHẬN KÝ HỢP ĐỒNG";
            btnSign.SetBounds(45, 365, 250, 40);
            btnSign.BackColor = Color.LightGreen;
            btnSign.Click += BtnSign_Click;

            btnCancel.Text = "Hủy";
            btnCancel.SetBounds(315, 365, 120, 40);
            btnCancel.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblContractInfo,
                lblName,
                txtSignedBy,
                chkConfirm,
                btnSign,
                btnCancel
            });
        }

        private void LoadContractInfo()
        {
            try
            {
                if (Session.TenantID == null)
                {
                    MessageBox.Show(
                        "Không tìm thấy thông tin người thuê đang đăng nhập."
                    );

                    Close();
                    return;
                }

                string sql = @"
                    SELECT
                        C.ContractID,
                        R.RoomName,
                        T.FullName,
                        C.StartDate,
                        C.EndDate,
                        C.RentPrice,
                        C.SignatureStatus
                    FROM Contracts C
                    INNER JOIN Rooms R ON C.RoomID = R.RoomID
                    INNER JOIN Tenants T ON C.TenantID = T.TenantID
                    WHERE C.ContractID = @ContractID
                      AND C.TenantID = @TenantID";

                var table = Database.GetData(
                    sql,
                    new SqlParameter("@ContractID", contractID),
                    new SqlParameter("@TenantID", Session.TenantID.Value)
                );

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy hợp đồng hoặc bạn không có quyền xem hợp đồng này."
                    );

                    Close();
                    return;
                }

                var row = table.Rows[0];

                string status =
                    row["SignatureStatus"]?.ToString() ?? "";

                lblContractInfo.Text =
                    "Mã hợp đồng: " + row["ContractID"] + "\n" +
                    "Phòng: " + row["RoomName"] + "\n" +
                    "Người thuê: " + row["FullName"] + "\n" +
                    "Ngày bắt đầu: " +
                    Convert.ToDateTime(row["StartDate"]).ToString("dd/MM/yyyy") + "\n" +
                    "Ngày kết thúc: " +
                    Convert.ToDateTime(row["EndDate"]).ToString("dd/MM/yyyy") + "\n" +
                    "Giá thuê: " +
                    Convert.ToDecimal(row["RentPrice"]).ToString("N0") + " VNĐ/tháng\n" +
                    "Trạng thái xác nhận: " + status;

                if (status != "Pending")
                {
                    btnSign.Enabled = false;
                    chkConfirm.Enabled = false;
                    txtSignedBy.Enabled = false;

                    MessageBox.Show(
                        "Hợp đồng này không còn ở trạng thái chờ xác nhận."
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải thông tin hợp đồng: " + ex.Message
                );

                Close();
            }
        }

        private async void BtnSign_Click(object? sender, EventArgs e)
        {
            if (Session.TenantID == null)
            {
                MessageBox.Show("Phiên đăng nhập không hợp lệ.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSignedBy.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên.");
                txtSignedBy.Focus();
                return;
            }

            if (!chkConfirm.Checked)
            {
                MessageBox.Show(
                    "Bạn cần tích xác nhận đã đọc và đồng ý với hợp đồng."
                );

                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn chắc chắn muốn xác nhận hợp đồng này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                btnSign.Enabled = false;
                btnSign.Text = "ĐANG XỬ LÝ...";

                // Đường dẫn file credentials.json đặt cạnh file chạy chương trình.
                string credentialsPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "credentials.json"
                );

                // Thay chuỗi này bằng ID thư mục Google Drive thật của bạn.
                string folderId = "1H0yYtxxsF3MkzrDNbfXNSV8-qZDBhQpL";

                ContractPdfService pdfService =
                    new ContractPdfService();

                GoogleDriveService driveService =
                    new GoogleDriveService(
                        credentialsPath,
                        folderId
                    );

                ContractSignatureService signatureService =
                    new ContractSignatureService(
                        pdfService,
                        driveService
                    );

                string pdfUrl =
                    await signatureService.SignContractAsync(
                        contractID,
                        Session.TenantID.Value,
                        txtSignedBy.Text.Trim()
                    );

                MessageBox.Show(
                    "Xác nhận hợp đồng thành công!\n\n" +
                    "Đường dẫn PDF:\n" + pdfUrl,
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xác nhận hợp đồng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                btnSign.Enabled = true;
                btnSign.Text = "XÁC NHẬN KÝ HỢP ĐỒNG";
            }
        }
    }
}
