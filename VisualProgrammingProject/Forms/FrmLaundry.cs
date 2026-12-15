
using System;
using System.Drawing;
using System.Windows.Forms;
using VisualProgrammingProject.DAL;

namespace VisualProgrammingProject.Forms
{
    public class FrmLaundry : Form
    {
        private TextBox txtName;
        private TextBox txtDescription;
        private TextBox txtSearch;
        private ComboBox cboStatus;
        private DataGridView dgvMachines;

        private int selectedID = -1;
        private string selectedMachineStatus = "";

        public FrmLaundry()
        {
            InitializeUI();
            LoadMachines();
        }

        private void InitializeUI()
        {
            Text = "Quản lý máy giặt";
            Size = new Size(1050, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label lblTitle = new Label
            {
                Text = "QUẢN LÝ MÁY GIẶT",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 70, 110),
                Location = new Point(25, 20),
                Size = new Size(500, 45)
            };

            Label lblSubtitle = new Label
            {
                Text = "Theo dõi và quản lý thông tin thiết bị giặt",
                ForeColor = Color.Gray,
                Location = new Point(28, 65),
                AutoSize = true
            };

            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);

            GroupBox grpInfo = new GroupBox
            {
                Text = "Thông tin máy giặt",
                Location = new Point(25, 110),
                Size = new Size(320, 390),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Label lblName = new Label
            {
                Text = "Tên máy giặt",
                Location = new Point(20, 35),
                AutoSize = true
            };

            txtName = new TextBox
            {
                Location = new Point(20, 60),
                Size = new Size(270, 32),
                Font = new Font("Segoe UI", 10)
            };

            Label lblStatus = new Label
            {
                Text = "Trạng thái",
                Location = new Point(20, 110),
                AutoSize = true
            };

            cboStatus = new ComboBox
            {
                Location = new Point(20, 135),
                Size = new Size(270, 32),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblDescription = new Label
            {
                Text = "Mô tả",
                Location = new Point(20, 185),
                AutoSize = true
            };

            txtDescription = new TextBox
            {
                Location = new Point(20, 210),
                Size = new Size(270, 65),
                Multiline = true
            };

            Button btnAdd = CreateButton(
                "Thêm máy", 20, 295,
                Color.FromArgb(39, 150, 100));

            Button btnUpdate = CreateButton(
                "Sửa máy", 160, 295,
                Color.FromArgb(45, 120, 190));

            Button btnDelete = CreateButton(
                "Xóa máy", 20, 340,
                Color.FromArgb(210, 75, 75));

            Button btnClear = CreateButton(
                "Làm mới", 160, 340,
                Color.FromArgb(110, 120, 135));

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            grpInfo.Controls.AddRange(new Control[]
            {
                lblName,
                txtName,
                lblStatus,
                cboStatus,
                lblDescription,
                txtDescription,
                btnAdd,
                btnUpdate,
                btnDelete,
                btnClear
            });

            Controls.Add(grpInfo);

            Label lblList = new Label
            {
                Text = "DANH SÁCH MÁY GIẶT",
                Location = new Point(375, 115),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 70, 110)
            };

            txtSearch = new TextBox
            {
                Location = new Point(375, 155),
                Size = new Size(360, 32),
                PlaceholderText = "Nhập tên máy cần tìm..."
            };

            Button btnSearch = CreateButton(
                "Tìm kiếm", 750, 153,
                Color.FromArgb(45, 120, 190));

            Button btnRefresh = CreateButton(
                "Tải lại", 875, 153,
                Color.FromArgb(110, 120, 135));

            btnSearch.Click += (s, e) =>
                LoadMachines(txtSearch.Text.Trim());

            btnRefresh.Click += (s, e) =>
            {
                txtSearch.Clear();
                LoadMachines();
            };

            Controls.AddRange(new Control[]
            {
                lblList,
                txtSearch,
                btnSearch,
                btnRefresh
            });

            dgvMachines = new DataGridView
            {
                Location = new Point(375, 205),
                Size = new Size(630, 295),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoGenerateColumns = true
            };

            dgvMachines.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 70, 110);

            dgvMachines.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvMachines.EnableHeadersVisualStyles = false;
            dgvMachines.RowTemplate.Height = 35;

            dgvMachines.CellClick += DgvMachines_CellClick;
            dgvMachines.CellFormatting += DgvMachines_CellFormatting;

            Controls.Add(dgvMachines);

            SetStatusOptions(false);
        }

        private Button CreateButton(
            string text,
            int x,
            int y,
            Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(130, 38),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        // Thiết lập các trạng thái được phép chọn
        private void SetStatusOptions(bool isInUse)
        {
            cboStatus.Items.Clear();

            cboStatus.Items.Add("Đang trống");
            cboStatus.Items.Add("Đang bảo trì");

            if (isInUse)
            {
                cboStatus.Items.Add("Đang sử dụng");
                cboStatus.SelectedItem = "Đang sử dụng";
                cboStatus.Enabled = false;
            }
            else
            {
                cboStatus.SelectedIndex = 0;
                cboStatus.Enabled = true;
            }
        }

        // Chuyển mã trạng thái trong cơ sở dữ liệu sang tiếng Việt
        private string GetStatusDisplay(string status)
        {
            switch (status)
            {
                case "Available":
                    return "Đang trống";

                case "InUse":
                    return "Đang sử dụng";

                case "Maintenance":
                    return "Đang bảo trì";

                default:
                    return status;
            }
        }

        // Chuyển trạng thái hiển thị sang mã lưu trong cơ sở dữ liệu
        private string GetStatusCode()
        {
            if (selectedMachineStatus == "InUse")
                return "InUse";

            if (cboStatus.SelectedItem?.ToString() == "Đang bảo trì")
                return "Maintenance";

            return "Available";
        }

        // Tải danh sách máy giặt
        private void LoadMachines(string keyword = "")
        {
            try
            {
                dgvMachines.DataSource =
                    WashingMachineDAL.GetAll(keyword);

                dgvMachines.ClearSelection();

                if (dgvMachines.Columns["MachineID"] != null)
                    dgvMachines.Columns["MachineID"].HeaderText = "Mã máy";

                if (dgvMachines.Columns["MachineName"] != null)
                    dgvMachines.Columns["MachineName"].HeaderText = "Tên máy";

                if (dgvMachines.Columns["Status"] != null)
                    dgvMachines.Columns["Status"].HeaderText = "Trạng thái";

                if (dgvMachines.Columns["Description"] != null)
                    dgvMachines.Columns["Description"].HeaderText = "Mô tả";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách máy giặt!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Hiển thị trạng thái bằng tiếng Việt
        private void DgvMachines_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (dgvMachines.Columns[e.ColumnIndex].Name == "Status" &&
                e.Value != null)
            {
                string status = e.Value.ToString();

                e.Value = GetStatusDisplay(status);
                e.FormattingApplied = true;
            }
        }

        // Kiểm tra dữ liệu nhập
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên máy giặt!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtName.Focus();
                return false;
            }

            if (txtName.Text.Trim().Length > 100)
            {
                MessageBox.Show(
                    "Tên máy không được vượt quá 100 ký tự!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtName.Focus();
                return false;
            }

            if (txtDescription.Text.Trim().Length > 255)
            {
                MessageBox.Show(
                    "Mô tả không được vượt quá 255 ký tự!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtDescription.Focus();
                return false;
            }

            return true;
        }

        // Thêm máy giặt
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                int result = WashingMachineDAL.Add(
                    txtName.Text.Trim(),
                    "Available",
                    txtDescription.Text.Trim()
                );

                if (result > 0)
                {
                    MessageBox.Show(
                        "Thêm máy giặt thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadMachines();
                    ClearInput();
                }
                else
                {
                    MessageBox.Show(
                        "Không thể thêm máy giặt. Vui lòng kiểm tra lại thông tin.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể thêm máy giặt!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Cập nhật thông tin máy giặt
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedID == -1)
            {
                MessageBox.Show(
                    "Vui lòng chọn máy giặt cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                string status = GetStatusCode();

                int result = WashingMachineDAL.Update(
                    selectedID,
                    txtName.Text.Trim(),
                    status,
                    txtDescription.Text.Trim()
                );

                if (result > 0)
                {
                    MessageBox.Show(
                        "Cập nhật máy giặt thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadMachines();
                    ClearInput();
                }
                else
                {
                    MessageBox.Show(
                        "Không thể cập nhật trạng thái máy giặt.\n\n" +
                        "Máy có thể đang được đặt, đang giặt hoặc đang được giữ cho người trong hàng chờ.",
                        "Không thể cập nhật",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể cập nhật máy giặt!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Xóa máy giặt
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedID == -1)
            {
                MessageBox.Show(
                    "Vui lòng chọn máy giặt cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa máy giặt này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                int result = WashingMachineDAL.Delete(selectedID);

                if (result > 0)
                {
                    MessageBox.Show(
                        "Xóa máy giặt thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadMachines();
                    ClearInput();
                }
                else
                {
                    MessageBox.Show(
                        "Không thể xóa máy giặt này.\n\n" +
                        "Máy có thể đang được đặt, đang giặt, đang có lời mời nhận máy hoặc đã phát sinh lịch sử.",
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa máy giặt!\n" +
                    "Máy có thể đã phát sinh lịch sử hoặc lịch đặt.\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Chọn máy trên bảng
        private void DgvMachines_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvMachines.Rows[e.RowIndex];

            selectedID = Convert.ToInt32(
                row.Cells["MachineID"].Value
            );

            txtName.Text =
                row.Cells["MachineName"].Value?.ToString();

            selectedMachineStatus =
                row.Cells["Status"].Value?.ToString() ?? "";

            txtDescription.Text =
                row.Cells["Description"].Value?.ToString();

            SetStatusOptions(selectedMachineStatus == "InUse");

            if (selectedMachineStatus == "Maintenance")
                cboStatus.SelectedItem = "Đang bảo trì";
            else if (selectedMachineStatus == "Available")
                cboStatus.SelectedItem = "Đang trống";
        }

        // Làm mới nội dung nhập
        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
        }

        private void ClearInput()
        {
            selectedID = -1;
            selectedMachineStatus = "";

            txtName.Clear();
            txtDescription.Clear();

            SetStatusOptions(false);

            dgvMachines.ClearSelection();
            txtName.Focus();
        }
    }
}
