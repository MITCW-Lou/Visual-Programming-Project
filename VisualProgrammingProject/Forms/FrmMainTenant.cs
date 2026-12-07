using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Models;

namespace VisualProgrammingProject.Forms
{
    public partial class FrmMainTenant : Form
    {
        DataGridView dgvContracts = new DataGridView();

        public FrmMainTenant()
        {
            Text = "Trang người thuê";
            Size = new Size(850, 500);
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
            dgvContracts.Size = new Size(780, 270);
            dgvContracts.ReadOnly = true;
            dgvContracts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvContracts.AllowUserToAddRows = false;

            Button btnLogout = new Button()
            {
                Text = "Đăng xuất",
                Location = new Point(25, 395),
                Size = new Size(120, 35)
            };

            btnLogout.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                lblTitle, lblUser, dgvContracts, btnLogout
            });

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
                         C.Status
                  FROM Contracts C
                  JOIN Rooms R ON C.RoomID = R.RoomID
                  WHERE C.TenantID = @TenantID
                  ORDER BY C.StartDate DESC",
                new SqlParameter("@TenantID", Session.TenantID)
            );
        }
    }
}

