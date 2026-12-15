
using System;
using System.Drawing;
using System.Windows.Forms;
using VisualProgrammingProject.Forms;
using VisualProgrammingProject.Modules;
using VisualProgrammingProject.Models;

namespace VisualProgrammingProject.Forms
{
    public partial class FrmMainAdmin : Form
    {
        public FrmMainAdmin()
        {
            Text = "Trang quản trị - Smart Boarding House";
            Size = new Size(650, 520);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label()
            {
                Text = "QUẢN LÝ NHÀ TRỌ THÔNG MINH",
                Font = new Font("Arial", 17, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(105, 35)
            };

            Label lblUser = new Label()
            {
                Text = "Xin chào Admin: " + Session.Username,
                AutoSize = true,
                Location = new Point(40, 100)
            };

            Button btnRooms = new Button()
            {
                Text = "Quản lý phòng",
                Location = new Point(180, 145),
                Size = new Size(280, 40)
            };

            Button btnTenants = new Button()
            {
                Text = "Quản lý người thuê",
                Location = new Point(180, 200),
                Size = new Size(280, 40)
            };

            Button btnContracts = new Button()
            {
                Text = "Quản lý hợp đồng",
                Location = new Point(180, 255),
                Size = new Size(280, 40)
            };

            Button btnLaundry = new Button()
            {
                Text = "Quản lý máy giặt",
                Location = new Point(180, 310),
                Size = new Size(280, 40)
            };

            Button btnFinance = new Button()
            {
                Name = "btnFinance",
                Text = "Tài chính (Demo)",
                Location = new Point(180, 365),
                Size = new Size(280, 40)
            };

            Button btnCommunity = new Button()
            {
                Name = "btnCommunity",
                Text = "Thông báo / Bảo trì / An ninh (Demo)",
                Location = new Point(180, 420),
                Size = new Size(280, 40)
            };

            btnFinance.Click += async (s, e) =>
                await ModuleDemoNavigation.OpenFinanceAsync(this);

            btnCommunity.Click += async (s, e) =>
                await ModuleDemoNavigation.OpenCommunityAsync(this);

            Button btnLogout = new Button()
            {
                Text = "Đăng xuất",
                Location = new Point(180, 530),
                Size = new Size(280, 35)
            };

            btnRooms.Click += (s, e) => new FrmRooms().ShowDialog();
            btnTenants.Click += (s, e) => new FrmTenants().ShowDialog();
            btnContracts.Click += (s, e) => new FrmContracts().ShowDialog();
            btnLaundry.Click += (s, e) => new FrmLaundry().ShowDialog();

            btnLogout.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblUser,
                btnRooms,
                btnTenants,
                btnContracts,
                btnLaundry,
                btnFinance,
                btnCommunity,
                btnLogout
            });
        }
    }
}
