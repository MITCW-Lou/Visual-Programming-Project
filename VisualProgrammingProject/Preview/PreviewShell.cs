using FontAwesome.Sharp;
using Guna.UI2.WinForms;
using VisualProgrammingProject.Presentation;
using VisualProgrammingProject.Modules.Module4.GUI;
using F3 = VisualProgrammingProject.Modules.Module3.Forms;

namespace VisualProgrammingProject.Preview;

public sealed partial class PreviewShell : Form
{
    private PreviewApplication? app;
    private readonly Dictionary<string, (string Title, Func<Control> Factory)> routes = [];
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 1000 };
    public PreviewShell() { InitializeComponent(); }
    public PreviewShell(PreviewApplication application) : this()
    {
        app = application;
        switchAccount.Click += (_, _) => Login();
        logout.Click += (_, _) => { ClearPage(); app.Store.Logout(); RenderMenu(); };
        if (app.Store.UsesSql) foot.Text = "SMARTSTAY\r\nSQL Server";
        clock.Tick += (_, _) =>
        {
            try { app.Store.Tick(); }
            catch (Exception ex) { clock.Stop(); MessageBox.Show(this, ex.Message, "Máy giặt"); }
        };
        Shown += (_, _) => clock.Start();
        FormClosed += (_, _) => { clock.Dispose(); app.Store.Logout(); };
        RenderMenu();
    }
    private void ClearPage() { foreach (Control c in content.Controls.Cast<Control>().ToArray()) c.Dispose(); }
    private void Login()
    {
        if (app == null) return;
        using var dialog = new PreviewLoginForm(app.Store);
        if (dialog.ShowDialog(this) == DialogResult.OK) { ClearPage(); RenderMenu(); }
    }
    private void RenderMenu()
    {
        if (app == null) return;
        foreach (Control c in navigation.Controls.Cast<Control>().ToArray()) c.Dispose();
        routes.Clear(); ClearPage();
        account.Text = app.Store.Current is { } u ? $"{u.Name}  ·  {(app.Store.IsAdmin ? "Quản trị viên" : "Người thuê")}" : "Chào mừng đến với SmartStay";
        logout.Visible = app.Store.Current != null;
        if (app.Store.Current == null)
        {
            pageTitle.Text = "Bắt đầu sử dụng";
            var welcome = AppTheme.Card(); welcome.Dock = DockStyle.Fill;
            var text = AppTheme.Label(app.Store.UsesSql ? "Không gian sống, quản lý dễ dàng.\r\n\r\nĐăng nhập để quản lý nhà trọ và sử dụng dịch vụ." : "Không gian sống, quản lý dễ dàng.\r\n\r\nĐăng nhập để quản lý nhà trọ và sử dụng dịch vụ.\r\n\r\nBản xem thử dùng dữ liệu mẫu; dữ liệu được đặt lại khi đóng ứng dụng.", 18);
            text.Dock = DockStyle.Fill; welcome.Controls.Add(text); content.Controls.Add(welcome); return;
        }
        AddRoute("dashboard", "Tổng quan", IconChar.ChartPie, () => new DashboardView(app, Navigate));
        AddRoute("rooms", "Phòng trọ", IconChar.Building, () => new RoomsView(app.Store));
        if (app.Store.IsAdmin) AddForm("tenants", "Người thuê", IconChar.Users, () => new PreviewTenantsForm(app.Store));
        AddForm("contracts", "Hợp đồng", IconChar.FileContract, () => new PreviewContractsForm(app.Store));
        AddForm("laundry", "Máy giặt", IconChar.Shirt, () => new PreviewLaundryForm(app.Store));
        AddForm("invoices", "Hóa đơn", IconChar.FileInvoiceDollar, () => new F3.FrmInvoices(app.Finance.Invoices, app.Finance.Authorization));
        AddForm("payments", "Thanh toán", IconChar.CreditCard, () => new F3.FrmPayments(app.Finance.Payments, app.Finance.Authorization));
        AddForm("debt", "Công nợ", IconChar.Wallet, () => new F3.FrmDebt(app.Finance.Debt, app.Finance.Authorization));
        if (app.Store.IsAdmin) AddForm("revenue", "Doanh thu", IconChar.ChartLine, () => new F3.FrmRevenue(app.Finance.Revenue, app.Finance.Authorization));
        AddForm("notifications", "Thông báo", IconChar.Bell, () => new FrmNotifications(app.Community.Notifications, app.Community.Authorization));
        AddForm("maintenance", "Bảo trì", IconChar.ScrewdriverWrench, () => new FrmMaintenance(app.Community.Maintenance, app.Community.Authorization));
        AddForm("lostfound", "Đồ thất lạc", IconChar.BoxOpen, () => new FrmLostFound(app.Community.LostFound, app.Community.Authorization));
        AddForm("access", "An ninh • mô phỏng", IconChar.ShieldHalved, () => new FrmAccessHistory(app.Community.Access, app.Community.Authorization));
        Navigate("dashboard");
    }
    private void AddForm(string key, string title, IconChar icon, Func<Form> factory) => AddRoute(key, title, icon, () => new ModuleHostView(factory()));
    private void AddRoute(string key, string title, IconChar icon, Func<Control> factory)
    {
        routes.Add(key, (title, factory));
        var button = new Guna2Button { Name = key, Text = title, Width = 206, Height = 39, Margin = new Padding(0,2,0,2), BorderRadius = 14,
            FillColor = AppTheme.Navy, ForeColor = Color.FromArgb(203,213,225), TextAlign = HorizontalAlignment.Left, ImageAlign = HorizontalAlignment.Left,
            Image = AppTheme.Icon(icon, Color.FromArgb(203,213,225)), ImageSize = new Size(19,19), ImageOffset = new Point(8,0), TextOffset = new Point(12,0),
            Font = AppTheme.Body, Cursor = Cursors.Hand, Animated = true };
        button.HoverState.FillColor = Color.FromArgb(30,41,59); button.HoverState.ForeColor = Color.White;
        button.Click += (_, _) => Navigate(key); navigation.Controls.Add(button);
    }
    public void Navigate(string key)
    {
        if (app == null || !routes.TryGetValue(key, out var route)) return;
        try
        {
            app.Store.Reload();
            if (app.Store.Current == null) { RenderMenu(); return; }
            var next = route.Factory(); ClearPage(); next.Dock = DockStyle.Fill; content.Controls.Add(next);
            pageTitle.Text = route.Title;
            foreach (Guna2Button b in navigation.Controls) { b.FillColor = b.Name == key ? AppTheme.Primary : AppTheme.Navy; b.ForeColor = b.Name == key ? Color.White : Color.FromArgb(203,213,225); }
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Không thể mở trang", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}

// Adapter lets existing validated forms live inside the shell without changing their services.
public sealed class ModuleHostView : UserControl
{
    public ModuleHostView() { AutoScaleMode=AutoScaleMode.None; Font=AppTheme.Body; BackColor = AppTheme.Background; }
    public ModuleHostView(Form form) : this()
    {
        form.TopLevel = false; form.FormBorderStyle = FormBorderStyle.None; form.MinimumSize = Size.Empty;
        form.Dock = DockStyle.Fill; Controls.Add(form); form.Show();
    }
}
