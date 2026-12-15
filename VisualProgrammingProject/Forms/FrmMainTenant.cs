
using Microsoft.Data.SqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Forms;
using VisualProgrammingProject.Models;
using VisualProgrammingProject.Modules;

namespace VisualProgrammingProject.Forms
{
    public partial class FrmMainTenant : Form
    {
        private int selectedContractID;
        private string selectedSignatureStatus = "";
        DataGridView dgvContracts = new DataGridView();

        public FrmMainTenant()
        {
            Text = "Trang người thuê";
            Size = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label()
            {
                Text = "THÔNG TIN THUÊ PHÒNG",
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, 20)
            };

            Label lblUser = new Label()
            {
                Text = "Xin chào: " + Session.Username,
                AutoSize = true,
                Location = new Point(25, 65)
            };

            dgvContracts.Location = new Point(25, 105);
            dgvContracts.Size = new Size(830, 270);
            dgvContracts.ReadOnly = true;
            dgvContracts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvContracts.AllowUserToAddRows = false;
            dgvContracts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvContracts.MultiSelect = false;

            Button btnBooking = new Button()
            {
                Text = "Đặt máy giặt",
                Location = new Point(25, 395),
                Size = new Size(180, 40)
            };

            Button btnQueue = new Button()
            {
                Text = "Hàng chờ giặt",
                Location = new Point(220, 395),
                Size = new Size(180, 40)
            };

            Button btnHistory = new Button()
            {
                Text = "Lịch sử giặt",
                Location = new Point(415, 395),
                Size = new Size(180, 40)
            };

            dgvContracts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContracts.MultiSelect = false;
            dgvContracts.CellClick += DgvContracts_CellClick;

            Button btnSign = new Button
            {
                Text = "Ký hợp đồng",
                Location = new Point(610, 395),
                Size = new Size(180, 40)
            };
            btnSign.Click += BtnSign_Click;

            Button btnFinance = new Button()
            {
                Name = "btnFinance",
                Text = "Tài chính (Demo)",
                Location = new Point(25, 450),
                Size = new Size(180, 40)
            };

            Button btnCommunity = new Button()
            {
                Name = "btnCommunity",
                Text = "Thông báo / Bảo trì / An ninh (Demo)",
                Location = new Point(220, 450),
                Size = new Size(300, 40)
            };

            btnFinance.Click += async (s, e) =>
                await ModuleDemoNavigation.OpenFinanceAsync(this);

            btnCommunity.Click += async (s, e) =>
                await ModuleDemoNavigation.OpenCommunityAsync(this);

            Button btnLogout = new Button()
            {
                Text = "Đăng xuất",
                Location = new Point(25, 510),
                Size = new Size(120, 35)
            };

            btnBooking.Click += (s, e) =>
            {
                using (FrmBooking frm = new FrmBooking())
                {
                    frm.ShowDialog();
                }
            };

            btnQueue.Click += (s, e) =>
            {
                using (FrmLaundryQueue frm = new FrmLaundryQueue())
                {
                    frm.ShowDialog();
                }
            };

            btnHistory.Click += (s, e) =>
            {
                using (FrmLaundryHistory frm = new FrmLaundryHistory())
                {
                    frm.ShowDialog();
                }
            };

            btnLogout.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblUser,
                dgvContracts,
                btnBooking,
                btnQueue,
                btnHistory,
                btnSign,
                btnFinance,
                btnCommunity,
                btnLogout
            });

            LoadContracts();
        }

        private void DgvContracts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvContracts.Rows[e.RowIndex];
            selectedContractID = Convert.ToInt32(row.Cells["ContractID"].Value);
            selectedSignatureStatus =
                row.Cells["SignatureStatus"].Value?.ToString() ?? "";
        }

        private void BtnSign_Click(object? sender, EventArgs e)
        {
            if (selectedContractID <= 0)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng.");
                return;
            }

            if (!selectedSignatureStatus.Equals(
                    "Pending", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Hợp đồng này không ở trạng thái chờ ký.");
                return;
            }

            using var form = new FrmContractSigning(selectedContractID);
            form.ShowDialog();

            LoadContracts();
        }

        private void LoadContracts()
        {
            dgvContracts.DataSource = Database.GetData(
                @"SELECT C.ContractID,
                         R.RoomName,
                         C.StartDate,
                         C.EndDate,
                         C.RentPrice,
                         C.Status,
                         C.SignatureStatus
                  FROM Contracts C
                  JOIN Rooms R ON C.RoomID = R.RoomID
                  WHERE C.TenantID = @TenantID
                  ORDER BY C.StartDate DESC",
                new SqlParameter("@TenantID", Session.TenantID)
            );
        }
    }
}
