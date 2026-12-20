using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using VisualProgrammingProject.Modules.Module4;
using VisualProgrammingProject.Modules.Module4.GUI;
using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.DAO.Mock;

internal static class Program
{
    private static int assertions;
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            RunAsync().GetAwaiter().GetResult();
            if (args.Contains("--ui-smoke")) UiSmoke();
            Console.WriteLine($"PASS: {assertions} assertions."); return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("FAIL: " + message);
        assertions++; Console.WriteLine("PASS: " + message);
    }
    private static async Task Reject<T>(Func<Task> action, string message) where T : Exception
    {
        try { await action(); }
        catch (T) { Check(true, message); return; }
        throw new Exception("FAIL: expected " + typeof(T).Name + " — " + message);
    }
    private static async Task RunAsync()
    {
        var context = new MockCurrentUserContext();
        var module = await Module4Composition.CreateMockAsync(context);
        Check((await module.Notifications.SearchAsync()).Count == 2, "Seed notifications");
        await module.Notifications.SaveAsync(new NotificationDTO { Id = 0, Title = "  TEST NOTICE  ", Content = "  body  ", Category = NotificationCategory.Security });
        var notice = (await module.Notifications.SearchAsync("test notice", NotificationCategory.Security)).Single();
        Check(notice.Title == "TEST NOTICE" && notice.Content == "body", "NotificationDTO trims and case-insensitive search");
        Check((await module.Notifications.SearchAsync("TEST NOTICE", NotificationCategory.Payment)).Count == 0, "NotificationDTO category filter");
        await module.Notifications.SaveAsync(new NotificationDTO { Id = notice.Id, Title = "Updated", Content = "new body", Category = NotificationCategory.General });
        var updated = await module.Notifications.GetAsync(notice.Id);
        Check(updated.CreatedAt == notice.CreatedAt && updated.Content == "new body", "NotificationDTO edit preserves creation metadata");
        await Reject<ArgumentException>(() => module.Notifications.SaveAsync(new NotificationDTO { Id = 0, Title = " ", Content = "text", Category = NotificationCategory.General }), "Reject blank notification");
        await Reject<ArgumentException>(() => module.Notifications.SaveAsync(new NotificationDTO { Id = 0, Title = new string('x', 201), Content = "text", Category = NotificationCategory.General }), "Reject overlong title");
        await Reject<ArgumentException>(() => module.Notifications.SaveAsync(new NotificationDTO { Id = 0, Title = "title", Content = "text", Category = (NotificationCategory)999 }), "Reject unknown notification category");
        context.SwitchTo(2);
        Check((await module.Notifications.SearchAsync()).Count == 3, "Tenant can read notifications");
        await Reject<UnauthorizedAccessException>(() => module.Notifications.SaveAsync(new NotificationDTO { Id = 0, Title = "x", Content = "y", Category = NotificationCategory.General }), "Tenant cannot create notification");
        await Reject<UnauthorizedAccessException>(() => module.Notifications.SaveAsync(new NotificationDTO { Id = notice.Id, Title = "x", Content = "y", Category = NotificationCategory.General }), "Tenant cannot edit notification");
        await Reject<UnauthorizedAccessException>(() => module.Notifications.DeleteAsync(notice.Id), "Tenant cannot delete notification");
        Check((await module.Notifications.GetAsync(notice.Id)).Title == "Updated", "Denied writes leave notification intact");
        context.SwitchTo(1); await module.Notifications.DeleteAsync(notice.Id);
        await Reject<KeyNotFoundException>(() => module.Notifications.GetAsync(notice.Id), "Deleted notification absent");
        await Reject<KeyNotFoundException>(() => module.Notifications.DeleteAsync(notice.Id), "Deleting missing notification rejected");

        context.SwitchTo(2);
        var own = await module.Maintenance.CreateAsync(new MaintenanceRequestDTO { Room = " P101 ", Title = " Broken tap ", Description = " Leaking " });
        Check(own.TenantId == 101 && own.Status == MaintenanceStatus.Pending && own.Room == "P101", "Maintenance binds current tenant and initial state");
        Check((await module.Maintenance.SearchAsync()).All(x => x.TenantId == 101), "Tenant list scoped to self");
        await Reject<UnauthorizedAccessException>(() => module.Maintenance.GetAsync(2), "Tenant cannot fetch another tenant request by ID");
        await Reject<UnauthorizedAccessException>(() => module.Maintenance.ProcessAsync(own.Id, MaintenanceStatus.Completed, "done"), "Tenant cannot process maintenance");
        await Reject<ArgumentException>(() => module.Maintenance.CreateAsync(new MaintenanceRequestDTO { Room = "", Title = "title", Description = "body" }), "Reject empty room");
        context.SwitchTo(3);
        Check((await module.Maintenance.SearchAsync()).Count == 1, "Second tenant isolated");
        await Reject<UnauthorizedAccessException>(() => module.Maintenance.GetAsync(own.Id), "Second tenant cannot access first tenant request");
        context.SwitchTo(1);
        Check((await module.Maintenance.SearchAsync()).Count == 3, "Admin sees all requests");
        await Reject<ArgumentException>(() => module.Maintenance.ProcessAsync(own.Id, MaintenanceStatus.Completed, ""), "Completion requires processing notes");
        await Reject<ArgumentException>(() => module.Maintenance.ProcessAsync(own.Id, (MaintenanceStatus)99, "x"), "Reject invalid maintenance status");
        await module.Maintenance.ProcessAsync(own.Id, MaintenanceStatus.InProgress, "Đã tiếp nhận");
        await module.Maintenance.ProcessAsync(own.Id, MaintenanceStatus.Completed, "Đã sửa");
        Check((await module.Maintenance.GetAsync(own.Id)).ProcessingNotes == "Đã sửa", "Admin saves status and notes");
        Check((await module.Maintenance.SearchAsync(MaintenanceStatus.Completed)).Single().Id == own.Id, "Maintenance status filter");
        await module.Maintenance.ProcessAsync(2, MaintenanceStatus.Rejected, "Không thuộc phạm vi");
        Check((await module.Maintenance.GetAsync(2)).Status == MaintenanceStatus.Rejected, "Admin can reject with reason");

        context.SwitchTo(2);
        var lost = await module.LostFound.CreateAsync(new LostFoundItemDTO { Title = "Wallet", Description = "Brown leather", Location = "Courtyard", Contact = "P101", Type = LostFoundType.Lost });
        var found = await module.LostFound.CreateAsync(new LostFoundItemDTO { Title = "Umbrella", Description = "Blue", Location = "Lobby", Contact = "P101", Type = LostFoundType.Found });
        Check(lost.PostedByUserId == 2 && lost.TenantId == 101 && lost.Status == LostFoundStatus.Open, "Lost post ownership from current user");
        Check((await module.LostFound.SearchAsync("COURTYARD", LostFoundType.Lost)).Single().Id == lost.Id, "Lost and found search location");
        Check((await module.LostFound.SearchAsync("Blue", LostFoundType.Found)).Single().Id == found.Id, "Found type and description filter");
        Check((await module.LostFound.SearchAsync("Wallet", LostFoundType.Found)).Count == 0, "Lost type excluded from found filter");
        await Reject<ArgumentException>(() => module.LostFound.CreateAsync(new LostFoundItemDTO { Title = "x", Description = "y", Location = "z", Contact = "", Type = LostFoundType.Lost }), "Contact required");
        await Reject<UnauthorizedAccessException>(() => module.LostFound.UpdateStatusAsync(lost.Id, LostFoundStatus.Resolved), "Tenant cannot manage post status");
        context.SwitchTo(1);
        await module.LostFound.UpdateStatusAsync(lost.Id, LostFoundStatus.Resolved);
        Check((await module.LostFound.GetAsync(lost.Id)).Status == LostFoundStatus.Resolved, "Admin resolves post");
        await module.LostFound.UpdateStatusAsync(found.Id, LostFoundStatus.Closed);
        Check((await module.LostFound.GetAsync(found.Id)).Status == LostFoundStatus.Closed, "Admin closes post");
        await Reject<ArgumentException>(() => module.LostFound.UpdateStatusAsync(lost.Id, (LostFoundStatus)99), "Reject invalid lost status");

        Check(module.Access.GetTenants().Count == 2, "Admin gets tenant directory");
        Check((await module.Access.GetHistoryAsync()).Count == 0, "No fabricated initial access logs");
        await Reject<ArgumentException>(() => module.Access.SetPermissionAsync(999, true), "Unknown tenant cannot receive access");
        context.SwitchTo(2);
        var success = await module.Access.SimulateAsync(true);
        Check(success.DoorOpened && success.Result == AccessResult.Granted && success.UserId == 2, "Matched fingerprint plus permission opens simulated door");
        var failed = await module.Access.SimulateAsync(false);
        Check(!failed.DoorOpened && failed.Result == AccessResult.FingerprintFailed, "Wrong fingerprint keeps simulated door locked");
        await Reject<UnauthorizedAccessException>(() => module.Access.GetHistoryAsync(), "Tenant cannot read global access history");
        await Reject<UnauthorizedAccessException>(() => module.Access.SetPermissionAsync(101, true), "Tenant cannot grant access");
        await Reject<UnauthorizedAccessException>(() => module.Access.SetPermissionAsync(102, false), "Tenant cannot revoke access");
        await Reject<UnauthorizedAccessException>(() => module.Access.GetPermissionAsync(102), "Tenant cannot inspect another tenant permission");
        context.SwitchTo(1); await module.Access.SetPermissionAsync(101, false);
        context.SwitchTo(2); var denied = await module.Access.SimulateAsync(true);
        Check(!denied.DoorOpened && denied.Result == AccessResult.PermissionDenied, "Revocation blocks matching fingerprint immediately");
        context.SwitchTo(3); var secondDenied = await module.Access.SimulateAsync(true);
        Check(!secondDenied.DoorOpened && secondDenied.TenantId == 102, "Unprivileged second tenant denied");
        context.SwitchTo(1); await module.Access.SetPermissionAsync(102, true);
        context.SwitchTo(3); Check((await module.Access.SimulateAsync(true)).DoorOpened, "Grant enables second tenant access");
        context.SwitchTo(1);
        var history = await module.Access.GetHistoryAsync();
        Check(history.Count == 5 && history.Select(x => x.Id).Distinct().Count() == 5, "Every successful and failed attempt logged once");
        Check(history.First().TenantId == 102 && history.First().DoorOpened, "History newest first");
        await Reject<UnauthorizedAccessException>(() => module.Access.SimulateAsync(true), "Admin must switch to tenant for simulation");

        var repo = new MockNotificationRepository();
        var now = DateTimeOffset.UtcNow;
        var entity = await repo.AddAsync(new(1234, "one", "body", NotificationCategory.General, 1, now, now));
        Check(entity.Id == 1, "Repository generates identity");
        var detached = entity;
        detached.Title = "local mutation";
        Check((await repo.GetAsync(entity.Id))!.Title == "one", "Records detached from storage");
        detached.Id = 999;
        await Reject<KeyNotFoundException>(() => repo.UpdateAsync(detached), "Missing update rejected");
        await Reject<OperationCanceledException>(() => repo.ListAsync(new CancellationToken(true)), "Repository honors cancellation");
        var fetched = (await repo.GetAsync(1))!;
        fetched.Content = "changed without saving";
        Check((await repo.GetAsync(1))!.Content == "body", "Get returns a detached DTO");
        var listed = (await repo.ListAsync())[0];
        listed.Title = "changed list item";
        Check((await repo.GetAsync(1))!.Title == "one", "List returns detached DTOs");
        context.SwitchTo(2);
        var identity = context.Current;
        identity.Role = UserRole.Admin;
        Check(!module.Authorization.IsAdmin, "Changing identity DTO cannot elevate current role");
        var account = MockCurrentUserContext.Accounts.Single(x => x.UserId == 2);
        account.Role = UserRole.Admin;
        context.SwitchTo(2);
        Check(!module.Authorization.IsAdmin, "Changing account list DTO cannot elevate switched role");
        var permissionRepo = new MockAccessPermissionRepository();
        var permissionDto = new AccessPermissionDTO(101, false, 1, now);
        await permissionRepo.SetAsync(permissionDto);
        permissionDto.IsGranted = true;
        var permissionCopy = (await permissionRepo.GetAsync(101))!;
        permissionCopy.IsGranted = true;
        Check(!(await permissionRepo.GetAsync(101))!.IsGranted, "Permission DAO isolates input and output DTOs");
        var reset = await Module4Composition.CreateMockAsync(new MockCurrentUserContext());
        Check((await reset.Notifications.SearchAsync()).Count == 2 && (await reset.Access.GetHistoryAsync()).Count == 0, "New session resets mock storage");
    }
    private static IEnumerable<Control> Descendants(Control control)
    {
        foreach (Control child in control.Controls)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }
    private static void UiSmoke()
    {
        ApplicationConfiguration.Initialize();
        var context = new MockCurrentUserContext();
        var module = Module4Composition.CreateMockAsync(context).GetAwaiter().GetResult();
        string output = Path.GetFullPath("work/qa"); Directory.CreateDirectory(output);
        void Inspect(Form form, string name, int? expectedRows = null)
        {
            using (form)
            {
                form.StartPosition = FormStartPosition.Manual; form.Location = new Point(-20000, -20000);
                form.Show(); Application.DoEvents();
                Check(form.IsHandleCreated, name + " opens");
                var grid = Descendants(form).OfType<DataGridView>().SingleOrDefault();
                if (expectedRows is not null) Check(grid?.Rows.Count == expectedRows, name + " loads expected rows");
                if (context.Current.Role == UserRole.Tenant)
                {
                    var forbidden = new[] { "Thêm thông báo", "Sửa", "Xóa", "Xử lý yêu cầu", "Cập nhật trạng thái", "Cấp quyền", "Thu hồi quyền", "Chi tiết" };
                    Check(!Descendants(form).OfType<Button>().Any(b => forbidden.Contains(b.Text)), name + " hides admin actions");
                    if (form is FrmAccessHistory) Check(grid is { Visible: false }, "Tenant access history hidden");
                }
                using var bitmap = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
                bitmap.Save(Path.Combine(output, name + ".png"));
                form.Close();
            }
        }
        Inspect(new FrmModule4Demo(module, context), "demo");
        Inspect(new FrmNotifications(module.Notifications, module.Authorization), "notifications-admin", 2);
        Inspect(new FrmMaintenance(module.Maintenance, module.Authorization), "maintenance-admin", 2);
        Inspect(new FrmLostFound(module.LostFound, module.Authorization), "lostfound-admin", 2);
        Inspect(new FrmAccessHistory(module.Access, module.Authorization), "access-admin", 0);
        context.SwitchTo(2);
        Inspect(new FrmNotifications(module.Notifications, module.Authorization), "notifications-tenant", 2);
        Inspect(new FrmMaintenance(module.Maintenance, module.Authorization), "maintenance-tenant", 1);
        Inspect(new FrmLostFound(module.LostFound, module.Authorization), "lostfound-tenant", 2);
        Inspect(new FrmAccessHistory(module.Access, module.Authorization), "access-tenant");
        UiInteractions(module, context, output);
        Console.WriteLine("UI renders: " + output);
    }

    private static void UiInteractions(Module4Composition module, MockCurrentUserContext context, string output)
    {
        static Button Button(Control root, string text) => Descendants(root).OfType<Button>().Single(x => x.Text == text);
        static TextBox Field(Control root, string label) => Descendants(root).OfType<TextBox>().Single(x => x.AccessibleName == label);
        static void Open(Form form)
        {
            form.StartPosition = FormStartPosition.Manual; form.Location = new Point(-20000, -20000);
            form.Show(); Application.DoEvents();
        }
        void Modal(Form owner, string action, Action<Form> interact)
        {
            Exception? failure = null;
            using var timer = new System.Windows.Forms.Timer { Interval = 100 };
            timer.Tick += (_, _) =>
            {
                var dialog = Application.OpenForms.Cast<Form>().LastOrDefault(x => x != owner && x.Modal);
                if (dialog is null) return;
                timer.Stop();
                try { interact(dialog); }
                catch (Exception ex) { failure = ex; }
                finally { if (!dialog.IsDisposed) dialog.Close(); }
            };
            timer.Start(); Button(owner, action).PerformClick(); Application.DoEvents();
            if (failure is not null) throw failure;
        }
        context.SwitchTo(1);
        using (var form = new FrmNotifications(module.Notifications, module.Authorization))
        {
            Open(form);
            Modal(form, "Thêm thông báo", dialog =>
            {
                Button(dialog, "Lưu").PerformClick();
                Check(dialog.Visible && Descendants(dialog).OfType<Label>().Any(x => x.Text.Contains("Tiêu đề phải")), "Editor keeps invalid data open with validation message");
                Field(dialog, "Tiêu đề").Text = "UI notice";
                Field(dialog, "Nội dung").Text = "Created through the notification editor";
                using var bitmap = new Bitmap(dialog.Width, dialog.Height);
                dialog.DrawToBitmap(bitmap, new Rectangle(Point.Empty, dialog.Size)); bitmap.Save(Path.Combine(output, "notification-editor.png"));
                Button(dialog, "Lưu").PerformClick();
            });
            Check(module.Notifications.SearchAsync("UI notice").GetAwaiter().GetResult().Count == 1, "NotificationDTO editor saves through service");
            Field(form, "Tìm thông báo").Text = "UI notice"; Button(form, "Tìm / Làm mới").PerformClick();
            Check(Descendants(form).OfType<DataGridView>().Single().Rows.Count == 1, "Search button refreshes notification grid");
            Modal(form, "Sửa", dialog => { Field(dialog, "Tiêu đề").Text = "UI notice edited"; Button(dialog, "Lưu").PerformClick(); });
            Check(module.Notifications.SearchAsync("UI notice edited").GetAwaiter().GetResult().Count == 1, "NotificationDTO edit button saves selection");
            Modal(form, "Xem chi tiết", dialog => Check(Descendants(dialog).OfType<TextBox>().Single().Text.Contains("UI notice edited"), "Detail displays selected notification"));
            form.Close();
        }
        context.SwitchTo(2);
        using (var form = new FrmMaintenance(module.Maintenance, module.Authorization))
        {
            Open(form);
            Modal(form, "Gửi yêu cầu", dialog =>
            {
                Field(dialog, "Phòng").Text = "P101"; Field(dialog, "Tiêu đề").Text = "UI maintenance";
                Field(dialog, "Mô tả sự cố").Text = "Leaking tap"; Button(dialog, "Lưu").PerformClick();
            });
            Check(Descendants(form).OfType<DataGridView>().Single().Rows.Count == 2, "Maintenance editor refreshes own requests");
            form.Close();
        }
        context.SwitchTo(1);
        using (var form = new FrmMaintenance(module.Maintenance, module.Authorization))
        {
            Open(form);
            Modal(form, "Xử lý yêu cầu", dialog =>
            {
                Descendants(dialog).OfType<ComboBox>().Single().SelectedIndex = (int)MaintenanceStatus.Completed;
                Field(dialog, "Ghi chú xử lý").Text = "UI repaired"; Button(dialog, "Lưu").PerformClick();
            });
            Check(module.Maintenance.SearchAsync(MaintenanceStatus.Completed).GetAwaiter().GetResult().Any(x => x.ProcessingNotes == "UI repaired"), "Maintenance admin editor processes request");
            form.Close();
        }
        context.SwitchTo(2);
        using (var form = new FrmLostFound(module.LostFound, module.Authorization))
        {
            Open(form);
            Modal(form, "Đăng tin", dialog =>
            {
                Field(dialog, "Tiêu đề").Text = "UI umbrella";
                Descendants(dialog).OfType<ComboBox>().Single().SelectedIndex = (int)LostFoundType.Found;
                Field(dialog, "Mô tả").Text = "Blue umbrella"; Field(dialog, "Địa điểm").Text = "Lobby";
                Field(dialog, "Thông tin liên hệ").Text = "P101"; Button(dialog, "Lưu").PerformClick();
            });
            Check(module.LostFound.SearchAsync("UI umbrella", LostFoundType.Found).GetAwaiter().GetResult().Count == 1, "Lost and found editor saves selected post type");
            form.Close();
        }
        context.SwitchTo(1);
        using (var form = new FrmLostFound(module.LostFound, module.Authorization))
        {
            Open(form);
            Modal(form, "Cập nhật trạng thái", dialog =>
            {
                Descendants(dialog).OfType<ComboBox>().Single().SelectedIndex = (int)LostFoundStatus.Resolved;
                Button(dialog, "Lưu").PerformClick();
            });
            Check(module.LostFound.SearchAsync("UI umbrella").GetAwaiter().GetResult().Single().Status == LostFoundStatus.Resolved, "Lost and found admin editor updates status");
            form.Close();
        }
        context.SwitchTo(2);
        using (var form = new FrmAccessHistory(module.Access, module.Authorization))
        {
            Open(form);
            Button(form, "Vân tay khớp → thử mở cửa").PerformClick();
            Check(Descendants(form).OfType<Label>().Any(x => x.Text.Contains("cửa mô phỏng mở")), "Access button displays simulated success");
            Button(form, "Vân tay sai → thử mở cửa").PerformClick();
            Check(Descendants(form).OfType<Label>().Any(x => x.Text.Contains("cửa vẫn khóa")), "Wrong fingerprint replaces previous success display");
            form.Close();
        }
        context.SwitchTo(1);
        Check(module.Access.GetHistoryAsync().GetAwaiter().GetResult().Count == 2, "UI simulations recorded in shared admin history");
        using (var demo = new FrmModule4Demo(module, context))
        {
            Open(demo); Descendants(demo).OfType<ComboBox>().Single().SelectedIndex = 2;
            Check(context.Current.TenantId == 102, "Demo role switch changes shared user context"); demo.Close();
        }
    }
}
