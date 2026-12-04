using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using VisualProgrammingProject.DAL;

namespace VisualProgrammingProject.Forms
{
    public partial class FrmRooms : Form
    {
        TextBox txtRoomName = new TextBox();
        TextBox txtFloor = new TextBox();
        TextBox txtArea = new TextBox();
        TextBox txtRent = new TextBox();
        ComboBox cboStatus = new ComboBox();
        DataGridView dgvRooms = new DataGridView();

        int selectedRoomID = 0;

        public FrmRooms()
        {
            Text = "Quản lý phòng";
            Size = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label()
            {
                Text = "QUẢN LÝ PHÒNG",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            AddLabel("Tên phòng:", 25, 75);
            txtRoomName.SetBounds(130, 70, 180, 25);

            AddLabel("Tầng:", 340, 75);
            txtFloor.SetBounds(400, 70, 100, 25);

            AddLabel("Diện tích:", 530, 75);
            txtArea.SetBounds(610, 70, 100, 25);

            AddLabel("Giá thuê:", 25, 120);
            txtRent.SetBounds(130, 115, 180, 25);

            AddLabel("Trạng thái:", 340, 120);
            cboStatus.SetBounds(420, 115, 160, 25);
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[]
            {
                "Available", "Occupied", "Maintenance"
            });
            cboStatus.SelectedIndex = 0;

            Button btnAdd = CreateButton("Thêm", 25, 165);
            Button btnUpdate = CreateButton("Sửa", 135, 165);
            Button btnDelete = CreateButton("Xóa", 245, 165);
            Button btnRefresh = CreateButton("Làm mới", 355, 165);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadRooms();

            dgvRooms.SetBounds(25, 220, 870, 300);
            dgvRooms.ReadOnly = true;
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.MultiSelect = false;
            dgvRooms.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.CellClick += DgvRooms_CellClick;

            Controls.AddRange(new Control[]
            {
                lblTitle, txtRoomName, txtFloor, txtArea,
                txtRent, cboStatus, dgvRooms,
                btnAdd, btnUpdate, btnDelete, btnRefresh
            });

            LoadRooms();
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label()
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true
            });
        }

        private Button CreateButton(string text, int x, int y)
        {
            return new Button()
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(95, 35)
            };
        }

        private void LoadRooms()
        {
            dgvRooms.DataSource = Database.GetData(
                @"SELECT RoomID, RoomName, Floor, Area,
                         MonthlyRent, Status
                  FROM Rooms ORDER BY RoomID"
            );
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtRoomName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phòng.");
                return false;
            }

            if (!int.TryParse(txtFloor.Text, out int floor) || floor < 0)
            {
                MessageBox.Show("Tầng phải là số nguyên không âm.");
                return false;
            }

            if (!decimal.TryParse(txtArea.Text, out decimal area) || area <= 0)
            {
                MessageBox.Show("Diện tích phải lớn hơn 0.");
                return false;
            }

            if (!decimal.TryParse(txtRent.Text, out decimal rent) || rent < 0)
            {
                MessageBox.Show("Giá thuê không hợp lệ.");
                return false;
            }

            return true;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                Database.Execute(
                    @"INSERT INTO Rooms
                      (RoomName, Floor, Area, MonthlyRent, Status)
                      VALUES
                      (@Name, @Floor, @Area, @Rent, @Status)",
                    new SqlParameter("@Name", txtRoomName.Text.Trim()),
                    new SqlParameter("@Floor", int.Parse(txtFloor.Text)),
                    new SqlParameter("@Area", decimal.Parse(txtArea.Text)),
                    new SqlParameter("@Rent", decimal.Parse(txtRent.Text)),
                    new SqlParameter("@Status", cboStatus.Text)
                );

                MessageBox.Show("Thêm phòng thành công.");
                LoadRooms();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm phòng: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedRoomID == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần sửa.");
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                object? activeContract = Database.Scalar(
                    @"SELECT COUNT(*) FROM Contracts
                      WHERE RoomID = @ID
                      AND Status = 'Active'
                      AND StartDate <= CAST(GETDATE() AS DATE)
                      AND EndDate >= CAST(GETDATE() AS DATE)",
                    new SqlParameter("@ID", selectedRoomID)
                );

                if (cboStatus.Text == "Available" &&
                    Convert.ToInt32(activeContract) > 0)
                {
                    MessageBox.Show(
                        "Phòng đang có hợp đồng hiệu lực, không thể chuyển thành Available."
                    );
                    return;
                }

                Database.Execute(
                    @"UPDATE Rooms
                      SET RoomName = @Name,
                          Floor = @Floor,
                          Area = @Area,
                          MonthlyRent = @Rent,
                          Status = @Status
                      WHERE RoomID = @ID",
                    new SqlParameter("@Name", txtRoomName.Text.Trim()),
                    new SqlParameter("@Floor", int.Parse(txtFloor.Text)),
                    new SqlParameter("@Area", decimal.Parse(txtArea.Text)),
                    new SqlParameter("@Rent", decimal.Parse(txtRent.Text)),
                    new SqlParameter("@Status", cboStatus.Text),
                    new SqlParameter("@ID", selectedRoomID)
                );

                MessageBox.Show("Cập nhật phòng thành công.");
                LoadRooms();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể cập nhật: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedRoomID == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa.");
                return;
            }

            object? count = Database.Scalar(
                "SELECT COUNT(*) FROM Contracts WHERE RoomID = @ID",
                new SqlParameter("@ID", selectedRoomID)
            );

            if (Convert.ToInt32(count) > 0)
            {
                MessageBox.Show(
                    "Phòng đã có lịch sử hợp đồng nên không thể xóa."
                );
                return;
            }

            if (MessageBox.Show(
                "Bạn có chắc muốn xóa phòng này?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            ) != DialogResult.Yes) return;

            try
            {
                Database.Execute(
                    "DELETE FROM Rooms WHERE RoomID = @ID",
                    new SqlParameter("@ID", selectedRoomID)
                );

                MessageBox.Show("Đã xóa phòng.");
                LoadRooms();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa phòng: " + ex.Message);
            }
        }

        private void DgvRooms_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvRooms.Rows[e.RowIndex];

            selectedRoomID = Convert.ToInt32(row.Cells["RoomID"].Value);
            txtRoomName.Text = row.Cells["RoomName"].Value?.ToString();
            txtFloor.Text = row.Cells["Floor"].Value?.ToString();
            txtArea.Text = row.Cells["Area"].Value?.ToString();
            txtRent.Text = row.Cells["MonthlyRent"].Value?.ToString();
            cboStatus.Text = row.Cells["Status"].Value?.ToString();
        }

        private void ClearInput()
        {
            selectedRoomID = 0;
            txtRoomName.Clear();
            txtFloor.Clear();
            txtArea.Clear();
            txtRent.Clear();
            cboStatus.SelectedIndex = 0;
            dgvRooms.ClearSelection();
        }
    }
}
