using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using VisualProgrammingProject.Preview;
using M3 = VisualProgrammingProject.Modules.Module3.Models;
using M4 = VisualProgrammingProject.Modules.Module4.DTO;
using F3 = VisualProgrammingProject.Modules.Module3.Forms;
using F4 = VisualProgrammingProject.Modules.Module4.GUI;

internal static partial class Program
{
    private static int checks;
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            if (args.Contains("--ui") || args.Contains("--modern")) ApplicationConfiguration.Initialize();
            if (args.Contains("--sql"))
            {
                ApplicationConfiguration.Initialize();
                SqlIntegration().GetAwaiter().GetResult();
                using var shell = new PreviewShell(PreviewApplication.CreateSql());
                shell.StartPosition = FormStartPosition.Manual;
                shell.Location = new Point(-20000, -20000);
                shell.Show();
                Application.DoEvents();
                Check(Descendants(shell).Any(c => c.Text.Contains("SQL Server")), "Guna shell in SQL mode");
                shell.Close();
                return 0;
            }
            RunAsync().GetAwaiter().GetResult();
            if (args.Contains("--ui")) InspectUi();
            if (args.Contains("--modern")) InspectModernUi();
            Console.WriteLine($"PASS: {checks} preview checks."); return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
    private static void Check(bool ok, string description)
    {
        if (!ok) throw new Exception("FAIL: " + description);
        checks++; Console.WriteLine("PASS: " + description);
    }
    private static async Task Reject<T>(Func<Task> action, string description) where T : Exception
    {
        try { await action(); }
        catch (T) { Check(true, description); return; }
        throw new Exception("FAIL: expected " + typeof(T).Name + " " + description);
    }
    private static Task Run(Action action) { action(); return Task.CompletedTask; }
    private static async Task RunAsync()
    {
        var app = await PreviewApplication.CreateAsync(); var s = app.Store;
        Check(s.Current == null, "Starts logged out");
        await Reject<UnauthorizedAccessException>(() => app.Finance.Invoices.ListAsync(), "Anonymous finance blocked");
        Check(!s.Login("admin", "incorrect"), "Wrong password rejected");
        Check(s.Login("admin", "Admin@123"), "Admin login");
        Check(app.Finance.Authorization.IsAdmin && app.Community.Authorization.IsAdmin, "Both modules share admin identity");
        Check((await app.Finance.Invoices.ListContractsAsync()).Count == 3, "Finance reads shared active contracts");
        var user = s.SaveTenant(null, "newtenant", "Người thuê thử", "Demo@123");
        var room = s.SaveRoom(null, "P105", 2000000m, 1, false);
        var contract = s.AddContract(user.TenantId!.Value, room.Id, DateTime.Today, DateTime.Today.AddMonths(6), 2100000m);
        Check((await app.Finance.Invoices.ListContractsAsync()).Any(x => x.TenantId == user.TenantId && x.MonthlyRoomPrice == 2100000m), "New tenant and contract available immediately in finance");
        Check(app.Community.Access.GetTenants().Any(x => x.TenantId == user.TenantId), "New tenant available immediately in access management");
        await Reject<ArgumentException>(() => Run(() => s.AddContract(user.TenantId.Value, 4, DateTime.Today, DateTime.Today.AddMonths(1), 100)), "Duplicate tenant contract blocked");
        await Reject<ArgumentException>(() => Run(() => s.DeleteRoom(room.Id)), "Contract room deletion blocked");
        var other = s.SaveTenant(null, "other", "Other", "Demo@123");
        await Reject<ArgumentException>(() => Run(() => s.AddContract(other.TenantId!.Value, room.Id, DateTime.Today, DateTime.Today.AddMonths(1), 100)), "Room capacity enforced");
        s.ExtendContract(contract.Id, contract.End.AddMonths(2));
        Check(s.Contracts.Single(x => x.Id == contract.Id).End == contract.End.AddMonths(2), "Extend contract");
        var invoice = await app.Finance.Invoices.CreateAsync(user.TenantId.Value, DateTime.Today.Month, DateTime.Today.Year, 2100000m, 0, 20, 3500m, 0, 2, 15000m, 150000m, DateTime.Today.AddDays(5), "Integration test");
        Check(invoice.TotalAmount == 2350000m, "Invoice total for newly created contract");
        await app.Finance.Payments.RecordPaymentAsync(invoice.Id, 1000000m, M3.PaymentMethod.Cash, "Partial");
        await app.Finance.Debt.SendReminderAsync(invoice.Id, "Nhắc thanh toán cá nhân");
        await app.Community.Access.SetPermissionAsync(user.TenantId.Value, true);
        Check(s.Login("newtenant", "Demo@123"), "Created tenant can log in");
        Check(!app.Finance.Authorization.IsAdmin && !app.Community.Authorization.IsAdmin, "Shared tenant role in both modules");
        Check((await app.Finance.Invoices.ListAsync()).Single().Id == invoice.Id, "New tenant sees only own invoice");
        Check((await app.Finance.Debt.ListRemindersAsync()).Single().TenantId == user.TenantId, "New tenant receives own reminder");
        var request = await app.Community.Maintenance.CreateAsync(new M4.MaintenanceRequestDTO { Room = "P105", Title = "Bóng đèn hỏng", Description = "Cần thay bóng" });
        Check(request.TenantId == user.TenantId, "Maintenance uses shared tenant identity");
        Check((await app.Community.Access.SimulateAsync(true)).DoorOpened, "New tenant access grant works across modules");
        await Reject<UnauthorizedAccessException>(() => Run(() => s.SaveMachine(null, "Forbidden", false)), "Tenant cannot manage machines");
        await Reject<UnauthorizedAccessException>(() => Run(() => s.SaveRoom(null, "Forbidden", 1, 1, false)), "Tenant cannot manage rooms");
        Check(s.Login("admin", "Admin@123"), "Return to admin");
        s.ToggleTenant(user.UserId); Check(!s.Login("newtenant", "Demo@123"), "Locked account cannot log in");
        Check(!app.Community.Access.GetTenants().Any(x => x.TenantId == user.TenantId), "Locked tenant removed from access directory");
        s.ToggleTenant(user.UserId); Check(s.Login("newtenant", "Demo@123"), "Unlocked account can log in");

        s.Login("tenant1", "Tenant@123"); var first = s.Reserve(1);
        await Reject<ArgumentException>(() => Run(() => s.Reserve(2)), "Duplicate live booking blocked");
        await Reject<ArgumentException>(() => Run(() => s.StartWash(first.Id, "unknown")), "Invalid wash mode rejected");
        s.StartWash(first.Id, "Nhanh"); Check(s.MachineStatus(1) == "Đang giặt", "Starting reserved machine");
        s.Login("tenant2", "Tenant@123"); var second = s.Reserve(2); s.StartWash(second.Id, "Thường");
        s.Login("tenant3", "Tenant@123"); s.JoinQueue(); Check(s.Queue.Single().TenantId == 103, "Third tenant queued when machines full");
        await Reject<ArgumentException>(() => Run(s.JoinQueue), "Duplicate queue blocked");
        s.Login("tenant1", "Tenant@123"); s.FinishWash(first.Id, false);
        Check(s.Queue.Count == 0 && s.Washes.Any(x => x.TenantId == 103 && x.Status == "Đã giữ chỗ" && x.MachineId == 1), "Return machine automatically assigns FIFO queue");
        Check(s.Messages.Any(x => x.TenantId == 103), "Queue assignment creates tenant notification");
        s.Login("tenant3", "Tenant@123"); var queued = s.Washes.Single(x => x.TenantId == 103); s.FinishWash(queued.Id, true);
        Check(s.MachineStatus(1) == "Sẵn sàng", "Cancel frees reserved machine");
        var expiring = s.Reserve(1); s.Washes[s.Washes.IndexOf(expiring)] = expiring with { Due = DateTime.Now.AddSeconds(-1) }; s.Tick();
        Check(s.Washes.Single(x => x.Id == expiring.Id).Status == "Hết hạn giữ chỗ", "Reservation expires");
        s.Login("tenant2", "Tenant@123"); var running = s.Washes.Single(x => x.Id == second.Id);
        s.Washes[s.Washes.IndexOf(running)] = running with { Due = DateTime.Now.AddSeconds(-1) }; s.Tick();
        Check(s.Washes.Single(x => x.Id == second.Id).Status == "Hoàn thành", "Wash completes on timer");
        s.ContinueWash(second.Id, "Kỹ");
        Check(s.Washes.Any(x => x.TenantId == 102 && x.Status == "Đang giặt" && x.Mode == "Giặt chuyên sâu"), "Continue wash uses original mode catalog");
        await Reject<ArgumentException>(() => Run(() => s.Reserve(3)), "Maintenance machine cannot be booked");
        s.Login("admin", "Admin@123"); s.EndContract(contract.Id);
        Check(!(await app.Finance.Invoices.ListContractsAsync()).Any(x => x.TenantId == user.TenantId), "Ended contract removed from billing directory");
        s.Login("newtenant", "Demo@123"); await Reject<ArgumentException>(() => Run(() => s.Reserve(1)), "Tenant without active contract cannot book");
        Check(!s.UsesSql, "Explicit mock preview remains isolated from the SQL store");
        s.Logout(); Check(s.Current == null && VisualProgrammingProject.Models.Session.UserID == 0, "Logout clears common session");
    }
    private static IEnumerable<Control> Descendants(Control control)
    {
        foreach (Control child in control.Controls) { yield return child; foreach (var nested in Descendants(child)) yield return nested; }
    }
    private static void InspectUi()
    {
        var app = PreviewApplication.CreateAsync().GetAwaiter().GetResult();
        Directory.CreateDirectory("work/preview-qa");
        void Open(Form form, string name)
        {
            using (form)
            {
                form.StartPosition = FormStartPosition.Manual; form.Location = new Point(-20000, -20000); form.Show(); Application.DoEvents();
                Check(form.IsHandleCreated, "UI opens: " + name);
                using var bitmap = new Bitmap(form.Width, form.Height); form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size)); bitmap.Save("work/preview-qa/" + name + ".png"); form.Close();
            }
        }
        Open(new PreviewLoginForm(app.Store), "login");
        app.Store.Login("admin", "Admin@123");
        // The shell logs out on close, so show it before the remaining admin screens.
        Open(new PreviewShell(app), "shell-admin"); app.Store.Login("admin", "Admin@123");
        Open(new PreviewRoomsForm(app.Store), "rooms-admin"); Open(new PreviewTenantsForm(app.Store), "tenants-admin");
        Open(new PreviewContractsForm(app.Store), "contracts-admin"); Open(new PreviewLaundryForm(app.Store), "laundry-admin");
        Open(new F3.FrmInvoices(app.Finance.Invoices, app.Finance.Authorization), "invoices-admin");
        Open(new F3.FrmPayments(app.Finance.Payments, app.Finance.Authorization), "payments-admin");
        Open(new F3.FrmDebt(app.Finance.Debt, app.Finance.Authorization), "debt-admin");
        Open(new F3.FrmRevenue(app.Finance.Revenue, app.Finance.Authorization), "revenue-admin");
        Open(new F4.FrmNotifications(app.Community.Notifications, app.Community.Authorization), "notifications-admin");
        Open(new F4.FrmMaintenance(app.Community.Maintenance, app.Community.Authorization), "maintenance-admin");
        Open(new F4.FrmLostFound(app.Community.LostFound, app.Community.Authorization), "lostfound-admin");
        Open(new F4.FrmAccessHistory(app.Community.Access, app.Community.Authorization), "access-admin");
        app.Store.Login("tenant1", "Tenant@123");
        Open(new PreviewShell(app), "shell-tenant"); app.Store.Login("tenant1", "Tenant@123");
        Open(new PreviewContractsForm(app.Store), "contracts-tenant"); Open(new PreviewLaundryForm(app.Store), "laundry-tenant");
        Open(new F3.FrmInvoices(app.Finance.Invoices, app.Finance.Authorization), "invoices-tenant");
        Open(new F3.FrmDebt(app.Finance.Debt, app.Finance.Authorization), "debt-tenant");
        Open(new F4.FrmAccessHistory(app.Community.Access, app.Community.Authorization), "access-tenant");
        TestInteractions(app);
    }
    private static void TestInteractions(PreviewApplication app)
    {
        static void Show(Form form) { form.StartPosition = FormStartPosition.Manual; form.Location = new Point(-20000, -20000); form.Show(); Application.DoEvents(); }
        static Button Button(Control root, string text) => Descendants(root).OfType<Button>().Single(x => x.Text == text);
        static Control Input(Control root, string label) => Descendants(root).Single(x => x.AccessibleName == label);
        app.Store.Logout();
        using (var login = new PreviewLoginForm(app.Store))
        {
            Show(login); Input(login, "Mật khẩu").Text = "wrong"; Button(login, "Đăng nhập").PerformClick();
            Check(app.Store.Current == null && login.Visible, "UI invalid login stays open");
            Input(login, "Mật khẩu").Text = "Admin@123"; Button(login, "Đăng nhập").PerformClick();
            Check(app.Store.IsAdmin, "UI login establishes shared admin context");
        }
        using (var room = new PreviewRoomsForm(app.Store))
        {
            Show(room); Exception? failure = null;
            using var timer = new System.Windows.Forms.Timer { Interval = 100 };
            timer.Tick += (_, _) =>
            {
                var editor = Application.OpenForms.Cast<Form>().LastOrDefault(x => x.Modal);
                if (editor == null) return; timer.Stop();
                try
                {
                    Input(editor, "Tên phòng").Text = "UI-P200";
                    ((NumericUpDown)Input(editor, "Giá / tháng")).Value = 4200000;
                    ((NumericUpDown)Input(editor, "Tầng")).Value = 2;
                    ((NumericUpDown)Input(editor, "Diện tích (m²)")).Value = 25;
                    Button(editor, "Lưu").PerformClick();
                }
                catch (Exception ex) { failure = ex; }
                finally { if (!editor.IsDisposed) editor.Close(); }
            };
            timer.Start(); Button(room, "Thêm phòng").PerformClick();
            if (failure != null) throw failure;
            Check(app.Store.Rooms.Any(x => x.Name == "UI-P200" && x.Price == 4200000 && x.Floor == 2 && x.Area == 25), "Room editor saves offline data"); room.Close();
        }
        app.Store.Login("tenant1", "Tenant@123");
        using (var laundry = new PreviewLaundryForm(app.Store))
        {
            Show(laundry); Button(laundry, "Giữ máy (15 phút)").PerformClick();
            Check(app.Store.Washes.Any(x => x.TenantId == 101 && x.Status == "Đã giữ chỗ"), "UI booking reserves selected machine");
            Button(laundry, "Bắt đầu giặt").PerformClick();
            Check(app.Store.Washes.Any(x => x.TenantId == 101 && x.Status == "Đang giặt"), "UI starts wash from reservation view"); laundry.Close();
        }
        using (var shell = new PreviewShell(app))
        {
            Show(shell); Check(!Descendants(shell).OfType<Button>().Any(x => x.Text.StartsWith("Người thuê / Tài khoản") || x.Text.StartsWith("Doanh thu")), "Tenant menu hides admin-only sections");
            Button(shell, "Đăng xuất").PerformClick(); Check(app.Store.Current == null, "UI logout clears session"); shell.Close();
        }
    }
}
