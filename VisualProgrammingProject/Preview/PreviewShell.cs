using VisualProgrammingProject.Modules.Module4.Forms;
using F3 = VisualProgrammingProject.Modules.Module3.Forms;

namespace VisualProgrammingProject.Preview;

public sealed class PreviewShell : Form
{
    private readonly PreviewApplication app;
    private readonly Label account = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly FlowLayoutPanel menu = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12), BackColor = Color.White };
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    public PreviewShell(PreviewApplication app)
    {
        this.app = app;
        Text = "Smart Boarding House — unofficial_code • OFFLINE PREVIEW";
        Size = new Size(1120, 780); MinimumSize = new Size(940, 650); Font = new Font("Segoe UI", 10);
        StartPosition = FormStartPosition.CenterScreen;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 1, RowCount = 5 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.Controls.Add(new Label { Text = "QUẢN LÝ NHÀ TRỌ THÔNG MINH", Font = new Font("Segoe UI", 21, FontStyle.Bold), Dock = DockStyle.Fill }, 0, 0);
        layout.Controls.Add(new Label { Text = "BẢN GHÉP THỬ • 4 MODULE • KHÔNG KẾT NỐI SQL\r\nDữ liệu chung trong bộ nhớ; thoát ứng dụng sẽ khôi phục dữ liệu mẫu. Vân tay/cửa chỉ mô phỏng.", Dock = DockStyle.Fill, ForeColor = Color.DarkOrange }, 0, 1);
        var bar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185)); bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bar.Controls.Add(account); var login = Ui.Button("Đăng nhập / Đổi", LoginAsync); login.Dock = DockStyle.Fill; bar.Controls.Add(login);
        var logout = Ui.Button("Đăng xuất", () => { app.Store.Logout(); RenderMenu(); return Task.CompletedTask; }); logout.Dock = DockStyle.Fill; bar.Controls.Add(logout);
        layout.Controls.Add(bar, 0, 2); layout.Controls.Add(menu, 0, 3);
        layout.Controls.Add(new Label { Text = "Gợi ý: Admin tạo người thuê + hợp đồng → lập hóa đơn → đổi Tenant để xem, đặt máy và gửi bảo trì.", Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) }, 0, 4);
        Controls.Add(layout); RenderMenu();
        Shown += (_, _) => timer.Start(); timer.Tick += (_, _) => app.Store.Tick();
        FormClosed += (_, _) => { timer.Stop(); timer.Dispose(); app.Store.Logout(); };
    }
    private Task LoginAsync()
    {
        using var dialog = new PreviewLoginForm(app.Store);
        if (dialog.ShowDialog(this) == DialogResult.OK) RenderMenu(); return Task.CompletedTask;
    }
    private void RenderMenu()
    {
        foreach (Control control in menu.Controls.Cast<Control>().ToArray()) control.Dispose(); menu.Controls.Clear();
        var user = app.Store.Current;
        account.Text = user == null ? "Chưa đăng nhập — chọn tài khoản mẫu để bắt đầu." : $"{user.Name} • {user.Role} • UserID {user.UserId}";
        if (user == null)
        {
            menu.Controls.Add(new Label { Text = "Tài khoản mẫu:\r\nAdmin: admin / Admin@123\r\nTenant: tenant1, tenant2, tenant3 / Tenant@123\r\n\r\nCác tài khoản mới do Admin tạo cũng đăng nhập được trong phiên này.", AutoSize = true, Padding = new Padding(20), Font = new Font("Segoe UI", 14) }); return;
        }
        Add("Phòng trọ", "Giá, sức chứa, bảo trì", () => new PreviewRoomsForm(app.Store));
        if (app.Store.IsAdmin) Add("Người thuê / Tài khoản", "Thêm, sửa, khóa tài khoản", () => new PreviewTenantsForm(app.Store));
        Add("Hợp đồng", "Thuê, gia hạn, kết thúc", () => new PreviewContractsForm(app.Store));
        Add("Máy giặt", "Đặt máy, giặt, hàng chờ", () => new PreviewLaundryForm(app.Store));
        Add("Hóa đơn", "Phòng, điện, nước, dịch vụ", () => new F3.FrmInvoices(app.Finance.Invoices, app.Finance.Authorization));
        Add("Thanh toán", "Ghi nhận và lịch sử thu", () => new F3.FrmPayments(app.Finance.Payments, app.Finance.Authorization));
        Add("Công nợ / Nhắc tiền", "Khoản nợ và nhắc riêng", () => new F3.FrmDebt(app.Finance.Debt, app.Finance.Authorization));
        if (app.Store.IsAdmin) Add("Doanh thu", "Báo cáo theo kỳ hóa đơn", () => new F3.FrmRevenue(app.Finance.Revenue, app.Finance.Authorization));
        Add("Thông báo chung", "Tin tức của nhà trọ", () => new FrmNotifications(app.Community.Notifications, app.Community.Authorization));
        Add("Bảo trì", "Gửi yêu cầu, xem xử lý", () => new FrmMaintenance(app.Community.Maintenance, app.Community.Authorization));
        Add("Đồ thất lạc / Nhặt được", "Đăng tin, tìm đồ, trao trả", () => new FrmLostFound(app.Community.LostFound, app.Community.Authorization));
        Add("An ninh / Ra vào", "Cấp quyền, thử vân tay", () => new FrmAccessHistory(app.Community.Access, app.Community.Authorization));
    }
    private void Add(string title, string description, Func<Form> factory)
    {
        var button = Ui.Button(title + "\r\n" + description, () => { using var form = factory(); form.ShowDialog(this); return Task.CompletedTask; });
        button.AutoSize = false; button.Size = new Size(310, 86); button.Margin = new Padding(7); button.TextAlign = ContentAlignment.MiddleLeft;
        menu.Controls.Add(button);
    }
}

public sealed class PreviewLoginForm : Form
{
    public PreviewLoginForm(PreviewStore store)
    {
        Text = "Đăng nhập demo offline"; Size = new Size(570, 390); StartPosition = FormStartPosition.CenterParent; Font = new Font("Segoe UI", 11);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 1, RowCount = 7 };
        var username = new TextBox { Text = "admin", Dock = DockStyle.Fill, AccessibleName = "Tên đăng nhập" };
        var password = new TextBox { Text = "Admin@123", UseSystemPasswordChar = true, Dock = DockStyle.Fill, AccessibleName = "Mật khẩu" };
        var error = new Label { AutoSize = true, ForeColor = Color.Firebrick };
        layout.Controls.Add(new Label { Text = "Tên đăng nhập", AutoSize = true }); layout.Controls.Add(username);
        layout.Controls.Add(new Label { Text = "Mật khẩu", AutoSize = true }); layout.Controls.Add(password);
        layout.Controls.Add(new Label { Text = "admin / Admin@123\r\ntenant1, tenant2, tenant3 / Tenant@123", AutoSize = true, Padding = new Padding(0, 10, 0, 10) });
        layout.Controls.Add(error);
        var submit = new Button { Text = "Đăng nhập", Dock = DockStyle.Fill, Height = 40 };
        submit.Click += (_, _) =>
        {
            if (!store.Login(username.Text, password.Text)) { error.Text = "Sai tài khoản/mật khẩu hoặc tài khoản đã bị khóa."; return; }
            DialogResult = DialogResult.OK; Close();
        };
        layout.Controls.Add(submit); Controls.Add(layout); AcceptButton = submit;
    }
}
