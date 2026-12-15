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
    public partial class FrmContracts : Form
    {
        ComboBox cboRoom = new ComboBox();
        ComboBox cboTenant = new ComboBox();

        DateTimePicker dtpStart = new DateTimePicker();
        DateTimePicker dtpEnd = new DateTimePicker();

        TextBox txtRent = new TextBox();
        DataGridView dgvContracts = new DataGridView();

        int selectedContractID = 0;

        public FrmContracts()
        {
            Text = "Quản lý hợp đồng";
            Size = new Size(1050, 650);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label()
            {
                Text = "QUẢN LÝ HỢP ĐỒNG",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Location = new Point(25, 15),
                AutoSize = true
            };

            AddLabel("Phòng:", 25, 70);
            cboRoom.SetBounds(100, 65, 200, 25);
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;

            AddLabel("Người thuê:", 340, 70);
            cboTenant.SetBounds(440, 65, 220, 25);
            cboTenant.DropDownStyle = ComboBoxStyle.DropDownList;

            AddLabel("Ngày bắt đầu:", 25, 110);
            dtpStart.SetBounds(130, 105, 170, 25);
            dtpStart.Format = DateTimePickerFormat.Short;

            AddLabel("Ngày kết thúc:", 340, 110);
            dtpEnd.SetBounds(450, 105, 170, 25);
            dtpEnd.Format = DateTimePickerFormat.Short;

            AddLabel("Giá thuê:", 25, 150);
            txtRent.SetBounds(130, 145, 170, 25);

            Button btnCreate = CreateButton("Tạo hợp đồng", 25, 195, 120);
            Button btnExtend = CreateButton("Gia hạn", 160, 195, 100);
            Button btnRefresh = CreateButton("Làm mới", 275, 195, 100);

            btnCreate.Click += BtnCreate_Click;
            btnExtend.Click += BtnExtend_Click;
            btnRefresh.Click += (s, e) => LoadContracts();

            dgvContracts.SetBounds(25, 250, 960, 330);
            dgvContracts.ReadOnly = true;
            dgvContracts.AllowUserToAddRows = false;
            dgvContracts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvContracts.MultiSelect = false;
            dgvContracts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvContracts.CellClick += DgvContracts_CellClick;

            Controls.AddRange(new Control[]
            {
                title, cboRoom, cboTenant,
                dtpStart, dtpEnd, txtRent,
                btnCreate, btnExtend, btnRefresh,
                dgvContracts
            });

            LoadRooms();
            LoadTenants();
            LoadContracts();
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

        private Button CreateButton(string text, int x, int y, int width)
        {
            return new Button()
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 35)
            };
        }

        private void LoadRooms()
        {
            cboRoom.DataSource = Database.GetData(
                @"SELECT RoomID, RoomName
                  FROM Rooms
                  WHERE Status = 'Available'
                  ORDER BY RoomName"
            );

            cboRoom.DisplayMember = "RoomName";
            cboRoom.ValueMember = "RoomID";
            cboRoom.SelectedIndex = -1;
        }

        private void LoadTenants()
        {
            cboTenant.DataSource = Database.GetData(
                @"SELECT T.TenantID, T.FullName
                  FROM Tenants T
                  JOIN Users U ON T.UserID = U.UserID
                  WHERE U.IsActive = 1
                  ORDER BY T.FullName"
            );

            cboTenant.DisplayMember = "FullName";
            cboTenant.ValueMember = "TenantID";
            cboTenant.SelectedIndex = -1;
        }

        private void LoadContracts()
        {
            dgvContracts.DataSource = Database.GetData(
                @"SELECT C.ContractID, R.RoomName,
                         T.FullName, C.StartDate,
                         C.EndDate, C.RentPrice, C.Status
                  FROM Contracts C
                  JOIN Rooms R ON C.RoomID = R.RoomID
                  JOIN Tenants T ON C.TenantID = T.TenantID
                  ORDER BY C.ContractID DESC"
            );

            LoadRooms();
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            if (cboRoom.SelectedValue == null ||
                cboTenant.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn phòng và người thuê.");
                return;
            }

            if (dtpEnd.Value.Date <= dtpStart.Value.Date)
            {
                MessageBox.Show("Ngày kết thúc phải sau ngày bắt đầu.");
                return;
            }

            if (!decimal.TryParse(txtRent.Text, out decimal rent) || rent < 0)
            {
                MessageBox.Show("Giá thuê không hợp lệ.");
                return;
            }

            int roomID = Convert.ToInt32(cboRoom.SelectedValue);
            int tenantID = Convert.ToInt32(cboTenant.SelectedValue);

            using SqlConnection conn = Database.GetConnection();
            conn.Open();

            using SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                using (SqlCommand check = new SqlCommand(
                    @"SELECT COUNT(*) FROM Contracts
                      WHERE RoomID = @RoomID
                        AND Status = 'Active'
                        AND StartDate <= @EndDate
                        AND EndDate >= @StartDate",
                    conn, transaction))
                {
                    check.Parameters.AddWithValue("@RoomID", roomID);
                    check.Parameters.AddWithValue("@StartDate", dtpStart.Value.Date);
                    check.Parameters.AddWithValue("@EndDate", dtpEnd.Value.Date);

                    if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Phòng đã có hợp đồng trùng thời gian.");
                        transaction.Rollback();
                        return;
                    }
                }

                using (SqlCommand check = new SqlCommand(
                    @"SELECT COUNT(*) FROM Contracts
                      WHERE TenantID = @TenantID
                        AND Status = 'Active'
                        AND StartDate <= @EndDate
                        AND EndDate >= @StartDate",
                    conn, transaction))
                {
                    check.Parameters.AddWithValue("@TenantID", tenantID);
                    check.Parameters.AddWithValue("@StartDate", dtpStart.Value.Date);
                    check.Parameters.AddWithValue("@EndDate", dtpEnd.Value.Date);

                    if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Người thuê đã có hợp đồng trùng thời gian.");
                        transaction.Rollback();
                        return;
                    }
                }

                using (SqlCommand insert = new SqlCommand(
                    @"INSERT INTO Contracts
                      (RoomID, TenantID, StartDate, EndDate, RentPrice, Status)
                      VALUES
                      (@RoomID, @TenantID, @StartDate, @EndDate, @Rent, 'Active')",
                    conn, transaction))
                {
                    insert.Parameters.AddWithValue("@RoomID", roomID);
                    insert.Parameters.AddWithValue("@TenantID", tenantID);
                    insert.Parameters.AddWithValue("@StartDate", dtpStart.Value.Date);
                    insert.Parameters.AddWithValue("@EndDate", dtpEnd.Value.Date);
                    insert.Parameters.AddWithValue("@Rent", rent);
                    insert.ExecuteNonQuery();
                }

                using (SqlCommand update = new SqlCommand(
                    "UPDATE Rooms SET Status = 'Occupied' WHERE RoomID = @ID",
                    conn, transaction))
                {
                    update.Parameters.AddWithValue("@ID", roomID);
                    update.ExecuteNonQuery();
                }

                transaction.Commit();

                MessageBox.Show("Tạo hợp đồng thành công.");

                LoadContracts();
                cboRoom.SelectedIndex = -1;
                cboTenant.SelectedIndex = -1;
                txtRent.Clear();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show("Không thể tạo hợp đồng: " + ex.Message);
            }
        }

        private void BtnExtend_Click(object? sender, EventArgs e)
        {
            if (selectedContractID == 0)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần gia hạn.");
                return;
            }

            if (dtpEnd.Value.Date <= dtpStart.Value.Date)
            {
                MessageBox.Show("Ngày kết thúc mới phải sau ngày bắt đầu.");
                return;
            }

            try
            {
                int result = Database.Execute(
                    @"UPDATE Contracts
                      SET EndDate = @NewEndDate
                      WHERE ContractID = @ID
                        AND Status = 'Active'
                        AND @NewEndDate > EndDate",
                    new SqlParameter("@NewEndDate", dtpEnd.Value.Date),
                    new SqlParameter("@ID", selectedContractID)
                );

                if (result == 0)
                {
                    MessageBox.Show(
                        "Không thể gia hạn. Hợp đồng không còn hiệu lực hoặc ngày mới không lớn hơn ngày kết thúc hiện tại."
                    );
                    return;
                }

                MessageBox.Show("Gia hạn hợp đồng thành công.");
                selectedContractID = 0;
                LoadContracts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gia hạn: " + ex.Message);
            }
        }

        private void DgvContracts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvContracts.Rows[e.RowIndex];

            selectedContractID =
                Convert.ToInt32(row.Cells["ContractID"].Value);

            dtpStart.Value =
                Convert.ToDateTime(row.Cells["StartDate"].Value);

            dtpEnd.Value =
                Convert.ToDateTime(row.Cells["EndDate"].Value);

            txtRent.Text =
                row.Cells["RentPrice"].Value?.ToString();
        }
    }
}