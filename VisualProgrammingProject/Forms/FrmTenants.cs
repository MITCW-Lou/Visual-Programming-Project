using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Helpers;

namespace VisualProgrammingProject.Forms
{
    public partial class FrmTenants : Form
    {
        TextBox txtUsername = new TextBox();
        TextBox txtPassword = new TextBox();
        TextBox txtFullName = new TextBox();
        TextBox txtPhone = new TextBox();
        TextBox txtEmail = new TextBox();
        TextBox txtCitizenID = new TextBox();

        DataGridView dgvTenants = new DataGridView();

        int selectedTenantID = 0;
        int selectedUserID = 0;

        public FrmTenants()
        {
            Text = "Quản lý người thuê";
            Size = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label()
            {
                Text = "QUẢN LÝ NGƯỜI THUÊ",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Location = new Point(25, 15),
                AutoSize = true
            };

            AddLabel("Username:", 25, 70);
            txtUsername.SetBounds(120, 65, 180, 25);

            AddLabel("Mật khẩu:", 330, 70);
            txtPassword.SetBounds(420, 65, 180, 25);
            txtPassword.UseSystemPasswordChar = true;

            AddLabel("Họ tên:", 25, 110);
            txtFullName.SetBounds(120, 105, 180, 25);

            AddLabel("Điện thoại:", 330, 110);
            txtPhone.SetBounds(420, 105, 180, 25);

            AddLabel("Email:", 25, 150);
            txtEmail.SetBounds(120, 145, 180, 25);

            AddLabel("CCCD:", 330, 150);
            txtCitizenID.SetBounds(420, 145, 180, 25);

            Button btnAdd = CreateButton("Tạo tài khoản", 25, 195, 120);
            Button btnUpdate = CreateButton("Cập nhật", 160, 195, 100);
            Button btnLock = CreateButton("Khóa tài khoản", 275, 195, 130);
            Button btnRefresh = CreateButton("Làm mới", 420, 195, 100);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnLock.Click += BtnLock_Click;
            btnRefresh.Click += (s, e) => LoadTenants();

            dgvTenants.SetBounds(25, 250, 960, 350);
            dgvTenants.ReadOnly = true;
            dgvTenants.AllowUserToAddRows = false;
            dgvTenants.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvTenants.MultiSelect = false;
            dgvTenants.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvTenants.CellClick += DgvTenants_CellClick;

            Controls.AddRange(new Control[]
            {
                title, txtUsername, txtPassword,
                txtFullName, txtPhone, txtEmail, txtCitizenID,
                dgvTenants, btnAdd, btnUpdate, btnLock, btnRefresh
            });

            LoadTenants();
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

        private void LoadTenants()
        {
            dgvTenants.DataSource = Database.GetData(
                @"SELECT T.TenantID, U.UserID, U.Username,
                         T.FullName, T.Phone, T.Email,
                         T.CitizenID, U.IsActive
                  FROM Tenants T
                  JOIN Users U ON T.UserID = U.UserID
                  ORDER BY T.TenantID DESC"
            );
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập Username, mật khẩu và họ tên.");
                return;
            }

            using SqlConnection conn = Database.GetConnection();
            conn.Open();

            using SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                string passwordHash =
                    PasswordHelper.HashPassword(txtPassword.Text);

                int userID;

                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Users (Username, PasswordHash, Role)
                      VALUES (@Username, @PasswordHash, 'Tenant');
                      SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                    userID = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Tenants
                      (UserID, FullName, Phone, Email, CitizenID)
                      VALUES
                      (@UserID, @FullName, @Phone, @Email, @CitizenID)",
                    conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@CitizenID", txtCitizenID.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();

                MessageBox.Show("Tạo tài khoản người thuê thành công.");
                ClearInput();
                LoadTenants();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show("Không thể tạo tài khoản: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedTenantID == 0)
            {
                MessageBox.Show("Vui lòng chọn người thuê.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên.");
                return;
            }

            try
            {
                Database.Execute(
                    @"UPDATE Tenants
                      SET FullName = @FullName,
                          Phone = @Phone,
                          Email = @Email,
                          CitizenID = @CitizenID
                      WHERE TenantID = @TenantID",
                    new SqlParameter("@FullName", txtFullName.Text.Trim()),
                    new SqlParameter("@Phone", txtPhone.Text.Trim()),
                    new SqlParameter("@Email", txtEmail.Text.Trim()),
                    new SqlParameter("@CitizenID", txtCitizenID.Text.Trim()),
                    new SqlParameter("@TenantID", selectedTenantID)
                );

                Database.Execute(
                    @"UPDATE Users SET Username = @Username
                      WHERE UserID = @UserID",
                    new SqlParameter("@Username", txtUsername.Text.Trim()),
                    new SqlParameter("@UserID", selectedUserID)
                );

                if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    string hash = PasswordHelper.HashPassword(txtPassword.Text);

                    Database.Execute(
                        "UPDATE Users SET PasswordHash = @Hash WHERE UserID = @ID",
                        new SqlParameter("@Hash", hash),
                        new SqlParameter("@ID", selectedUserID)
                    );
                }

                MessageBox.Show("Cập nhật thành công.");
                ClearInput();
                LoadTenants();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        private void BtnLock_Click(object? sender, EventArgs e)
        {
            if (selectedUserID == 0)
            {
                MessageBox.Show("Vui lòng chọn người thuê.");
                return;
            }

            if (MessageBox.Show(
                "Bạn muốn khóa tài khoản này?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            ) != DialogResult.Yes) return;

            try
            {
                Database.Execute(
                    "UPDATE Users SET IsActive = 0 WHERE UserID = @ID",
                    new SqlParameter("@ID", selectedUserID)
                );

                MessageBox.Show("Đã khóa tài khoản.");
                ClearInput();
                LoadTenants();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void DgvTenants_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTenants.Rows[e.RowIndex];

            selectedTenantID = Convert.ToInt32(row.Cells["TenantID"].Value);
            selectedUserID = Convert.ToInt32(row.Cells["UserID"].Value);

            txtUsername.Text = row.Cells["Username"].Value?.ToString();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtPhone.Text = row.Cells["Phone"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtCitizenID.Text = row.Cells["CitizenID"].Value?.ToString();
            txtPassword.Clear();
        }

        private void ClearInput()
        {
            selectedTenantID = 0;
            selectedUserID = 0;

            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtCitizenID.Clear();

            dgvTenants.ClearSelection();
        }
    }
}