
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Models;

namespace VisualProgrammingProject.Forms
{
    public class FrmLaundryHistory : Form
    {
        private DataGridView dgvHistory;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnRefresh;
        private Label lblTitle;

        private DataTable historyData;

        public FrmLaundryHistory()
        {
            InitializeUI();
            LoadHistory();
        }

        private void InitializeUI()
        {
            Text = "Lịch sử sử dụng máy giặt";
            Size = new Size(1100, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            lblTitle = new Label()
            {
                Text = "LỊCH SỬ SỬ DỤNG MÁY GIẶT",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 65, 100),
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label lblSubtitle = new Label()
            {
                Text = "Tra cứu thông tin các lượt sử dụng máy giặt đã hoàn thành",
                ForeColor = Color.Gray,
                Location = new Point(33, 70),
                AutoSize = true
            };

            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);

            GroupBox groupSearch = new GroupBox()
            {
                Text = "Tìm kiếm lịch sử",
                Location = new Point(30, 115),
                Size = new Size(1020, 100)
            };

            Label lblSearch = new Label()
            {
                Text = "Tên máy giặt:",
                Location = new Point(25, 42),
                AutoSize = true
            };

            txtSearch = new TextBox()
            {
                Location = new Point(140, 38),
                Size = new Size(300, 30),
                PlaceholderText = "Nhập tên máy giặt..."
            };

            btnSearch = new Button()
            {
                Text = "TÌM KIẾM",
                Location = new Point(465, 35),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(40, 120, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnSearch.Click += BtnSearch_Click;

            btnRefresh = new Button()
            {
                Text = "LÀM MỚI",
                Location = new Point(600, 35),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(90, 100, 115),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnRefresh.Click += (s, e) =>
            {
                txtSearch.Clear();
                LoadHistory();
            };

            groupSearch.Controls.AddRange(new Control[]
            {
                lblSearch,
                txtSearch,
                btnSearch,
                btnRefresh
            });

            Controls.Add(groupSearch);

            dgvHistory = new DataGridView()
            {
                Location = new Point(30, 240),
                Size = new Size(1020, 360),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            };

            Controls.Add(dgvHistory);

            Label lblFooter = new Label()
            {
                Text = "Lịch sử được lưu lại sau khi lượt giặt hoàn thành.",
                ForeColor = Color.Gray,
                Location = new Point(30, 615),
                AutoSize = true
            };

            Controls.Add(lblFooter);
        }

        // Tải lịch sử sử dụng máy giặt
        private void LoadHistory()
        {
            try
            {
                if (string.Equals(
                    Session.Role,
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
                {
                    historyData = LaundryHistoryDAL.GetAll();
                }
                else
                {
                    if (Session.TenantID == null)
                    {
                        MessageBox.Show(
                            "Tài khoản chưa được liên kết với hồ sơ người thuê!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        dgvHistory.DataSource = null;
                        historyData = null;
                        return;
                    }

                    historyData = LaundryHistoryDAL.GetByTenant(
                        Session.TenantID.Value
                    );
                }

                dgvHistory.DataSource = historyData;

                if (dgvHistory.Columns.Contains("HistoryID"))
                    dgvHistory.Columns["HistoryID"].HeaderText = "Mã lịch sử";

                if (dgvHistory.Columns.Contains("BookingID"))
                    dgvHistory.Columns["BookingID"].HeaderText = "Mã lịch đặt";

                if (dgvHistory.Columns.Contains("MachineName"))
                    dgvHistory.Columns["MachineName"].HeaderText = "Tên máy giặt";

                if (dgvHistory.Columns.Contains("TenantID"))
                    dgvHistory.Columns["TenantID"].HeaderText = "Mã người thuê";

                if (dgvHistory.Columns.Contains("StartTime"))
                    dgvHistory.Columns["StartTime"].HeaderText = "Bắt đầu";

                if (dgvHistory.Columns.Contains("EndTime"))
                    dgvHistory.Columns["EndTime"].HeaderText = "Kết thúc";

                if (dgvHistory.Columns.Contains("Note"))
                    dgvHistory.Columns["Note"].HeaderText = "Ghi chú";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không tải được lịch sử: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Tìm kiếm lịch sử theo tên máy giặt
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (historyData == null)
                    return;

                if (!historyData.Columns.Contains("MachineName"))
                {
                    MessageBox.Show(
                        "Dữ liệu lịch sử không có thông tin tên máy giặt.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                DataView view = historyData.DefaultView;

                string keyword = txtSearch.Text.Trim()
                    .Replace("'", "''")
                    .Replace("[", "[[]")
                    .Replace("%", "[%]")
                    .Replace("*", "[*]");

                if (string.IsNullOrWhiteSpace(keyword))
                {
                    view.RowFilter = "";
                }
                else
                {
                    view.RowFilter =
                        "Convert(MachineName, 'System.String') LIKE '%"
                        + keyword + "%'";
                }

                dgvHistory.DataSource = view;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
