using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Forms;
using VisualProgrammingProject.Helpers;
using VisualProgrammingProject.Models;

namespace VisualProgrammingProject.Forms
{
    public partial class FrmLogin : Form
    {
        TextBox txtUsername = new TextBox();
        TextBox txtPassword = new TextBox();
        Button btnLogin = new Button();

        public FrmLogin()
        {
            Text = "Đăng nhập - Smart Boarding House";
            Size = new Size(420, 300);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label()
            {
                Text = "SMART BOARDING HOUSE",
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(75, 30)
            };

            Label lblUsername = new Label()
            {
                Text = "Tên đăng nhập:",
                Location = new Point(40, 95),
                AutoSize = true
            };

            txtUsername.Location = new Point(155, 90);
            txtUsername.Width = 200;

            Label lblPassword = new Label()
            {
                Text = "Mật khẩu:",
                Location = new Point(40, 140),
                AutoSize = true
            };

            txtPassword.Location = new Point(155, 135);
            txtPassword.Width = 200;
            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Text = "Đăng nhập";
            btnLogin.Location = new Point(155, 190);
            btnLogin.Width = 200;
            btnLogin.Height = 35;
            btnLogin.Click += BtnLogin_Click;

            Controls.AddRange(new Control[]
            {
                lblTitle, lblUsername, txtUsername,
                lblPassword, txtPassword, btnLogin
            });

            AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu.");
                return;
            }

            try
            {
                var table = Database.GetData(
                    @"SELECT U.UserID, U.Username, U.PasswordHash,
                             U.Role, T.TenantID
                      FROM Users U
                      LEFT JOIN Tenants T ON U.UserID = T.UserID
                      WHERE U.Username = @Username
                        AND U.IsActive = 1",
                    new SqlParameter("@Username", username)
                );

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("Tài khoản không tồn tại hoặc đã bị khóa.");
                    return;
                }

                var row = table.Rows[0];

                string passwordHash = row["PasswordHash"].ToString() ?? "";

                if (!PasswordHelper.VerifyPassword(password, passwordHash))
                {
                    MessageBox.Show("Mật khẩu không chính xác.");
                    return;
                }

                Session.UserID = Convert.ToInt32(row["UserID"]);
                Session.Username = row["Username"].ToString() ?? "";
                Session.Role = row["Role"].ToString() ?? "";

                Session.TenantID = row["TenantID"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(row["TenantID"]);

                Form mainForm;

                if (Session.Role == "Admin")
                {
                    mainForm = new FrmMainAdmin();
                }
                else if (Session.Role == "Tenant")
                {
                    if (Session.TenantID == null)
                    {
                        MessageBox.Show("Tài khoản chưa được liên kết với thông tin người thuê.");
                        Session.Clear();
                        return;
                    }

                    mainForm = new FrmMainTenant();
                }
                else
                {
                    MessageBox.Show("Vai trò tài khoản không hợp lệ.");
                    Session.Clear();
                    return;
                }

                Hide();

                mainForm.FormClosed += (s, args) =>
                {
                    Session.Clear();
                    txtPassword.Clear();
                    txtUsername.Clear();
                    Show();
                };

                mainForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi đăng nhập: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
