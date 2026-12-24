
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

        private TextBox txtContract = new TextBox();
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
            Size = new Size(700, 720);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = "XÁC NHẬN HỢP ĐỒNG THUÊ PHÒNG",
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(45, 20)
            };

            txtContract.SetBounds(45, 70, 595, 360);
            txtContract.Multiline = true;
            txtContract.ReadOnly = true;
            txtContract.ScrollBars = ScrollBars.Vertical;
            txtContract.BackColor = Color.White;
            txtContract.Font = new Font("Arial", 10.5f);
            txtContract.Text = "Đang tải nội dung hợp đồng...";

            Label lblName = new Label
            {
                Text = "Nhập họ và tên người thuê (đúng như trong hợp đồng):",
                Location = new Point(45, 445),
                AutoSize = true,
                Font = new Font("Arial", 10)
            };

            txtSignedBy.SetBounds(45, 472, 595, 32);
            txtSignedBy.Font = new Font("Arial", 11);

            chkConfirm.Text = "Tôi xác nhận đã đọc và đồng ý với nội dung hợp đồng.";
            chkConfirm.SetBounds(45, 520, 595, 30);
            chkConfirm.Font = new Font("Arial", 10);

            btnSign.Text = "XÁC NHẬN KÝ HỢP ĐỒNG";
            btnSign.SetBounds(45, 575, 250, 40);
            btnSign.BackColor = Color.LightGreen;
            btnSign.Click += BtnSign_Click;

            btnCancel.Text = "Hủy";
            btnCancel.SetBounds(315, 575, 120, 40);
            btnCancel.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            { lblTitle, txtContract, lblName, txtSignedBy, chkConfirm, btnSign, btnCancel });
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

                var c = ContractDAL.GetSigningInfo(contractID, Session.TenantID.Value);

                if (c == null)
                {
                    MessageBox.Show(
                        "Không tìm thấy hợp đồng hoặc bạn không có quyền xem hợp đồng này."
                    );

                    Close();
                    return;
                }

                string status = c.SignatureStatus;

                txtContract.Text = ContractTemplate.ToPlainText(ContractTemplate.Build(new ContractTextData
                {
                    ContractDate = DateTime.Today,
                    TenantName = c.FullName,
                    TenantBirth = c.DateOfBirth,
                    TenantCitizenId = c.CitizenID,
                    TenantPhone = c.Phone,
                    RoomName = c.RoomName,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    RentPrice = c.RentPrice
                }));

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

                var settings = DriveSettings.Load();

                ContractPdfService pdfService = new ContractPdfService();
                GoogleDriveService driveService =
                    new GoogleDriveService(settings.CredentialsPath, settings.FolderId);
                ContractSignatureService signatureService =
                    new ContractSignatureService(pdfService, driveService);

                string pdfUrl = await signatureService.SignContractAsync(
                    contractID, Session.TenantID.Value, txtSignedBy.Text.Trim());

                MessageBox.Show(
                    "Xác nhận hợp đồng thành công!\nBản PDF đã được gửi lên Google Drive.\n\n" + pdfUrl,
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();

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
