using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Services;

namespace VisualProgrammingProject.Modules.Module3.Forms;

public sealed class FrmDebt : ThemedForm
{
    private sealed record DebtRow(
        int Id,
        string InvoiceCode,
        string Room,
        string Tenant,
        string Period,
        string TotalAmount,
        string PaidAmount,
        string RemainingAmount,
        string DueDate,
        string OverdueText,
        string Status);

    private sealed record ReminderRow(
        int Id,
        string Room,
        string Tenant,
        string Title,
        string Message,
        string RemainingDebt,
        string DueDate,
        string SentAt,
        string ReadState);

    private readonly DebtService service;
    private readonly AuthorizationService auth;

    private readonly CheckBox overdueOnlyCheck = new() { Text = "Chỉ xem hóa đơn quá hạn", AutoSize = true, Padding = new Padding(4, 6, 4, 0) };
    private readonly TextBox searchBox = new() { Width = 220, PlaceholderText = "Tìm phòng, người thuê..." };
    private readonly DataGridView debtGrid = Ui.Grid();
    private readonly DataGridView reminderGrid = Ui.Grid();
    private readonly Label summaryLabel = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = AppTheme.Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(185, 28, 28) };

    public FrmDebt(DebtService service, AuthorizationService auth)
    {
        this.service = service;
        this.auth = auth;

        Text = "Theo dõi Công nợ & Nhắc thanh toán";
        Size = new Size(1160, 720);
        MinimumSize = new Size(900, 580);
        StartPosition = FormStartPosition.CenterParent;
        Font = AppTheme.Font("Segoe UI", 10);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(16) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

        root.Controls.Add(new Label { Text = Text, Dock = DockStyle.Fill, Font = AppTheme.Font("Segoe UI", 18, FontStyle.Bold) }, 0, 0);

        var tabs = new Guna.UI2.WinForms.Guna2TabControl
        {
            Dock = DockStyle.Fill, ItemSize = new Size(220,42), TabButtonSize = new Size(220,42),
            TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop,
            TabMenuBackColor = AppTheme.Background
        };
        tabs.TabButtonIdleState.FillColor = AppTheme.Background;
        tabs.TabButtonIdleState.ForeColor = AppTheme.Muted;
        tabs.TabButtonIdleState.Font = AppTheme.Body;
        tabs.TabButtonSelectedState.FillColor = Color.White;
        tabs.TabButtonSelectedState.ForeColor = AppTheme.Primary;
        tabs.TabButtonSelectedState.InnerColor = AppTheme.Primary;
        tabs.TabButtonSelectedState.Font = AppTheme.Body;
        tabs.TabButtonHoverState.FillColor = Color.FromArgb(239,246,255);
        tabs.TabButtonHoverState.ForeColor = AppTheme.Primary;
        tabs.TabButtonHoverState.Font = AppTheme.Body;

        // Tab 1: Công nợ
        var debtTab = new TabPage("Công nợ hiện tại") { BackColor = Color.White };
        var debtLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(8) };
        debtLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        debtLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var debtToolbar = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill, WrapContents = true, Padding = new Padding(2) };
        debtToolbar.Controls.Add(overdueOnlyCheck);
        debtToolbar.Controls.Add(searchBox);
        debtToolbar.Controls.Add(Ui.Button("Lọc / Tải lại", LoadDataAsync));
        if (auth.IsAdmin)
        {
            debtToolbar.Controls.Add(Ui.Button("Gửi nhắc thanh toán", SendSingleReminderAsync, Color.FromArgb(217, 119, 6)));
            debtToolbar.Controls.Add(Ui.Button("Nhắc hàng loạt sắp hạn/quá hạn", SendBatchRemindersAsync, Color.FromArgb(37, 99, 235)));
        }

        Ui.AddColumn(debtGrid, nameof(DebtRow.InvoiceCode), "Mã HĐ", 65);
        Ui.AddColumn(debtGrid, nameof(DebtRow.Room), "Phòng", 55);
        Ui.AddColumn(debtGrid, nameof(DebtRow.Tenant), "Người thuê", 110);
        Ui.AddColumn(debtGrid, nameof(DebtRow.Period), "Kỳ", 65);
        Ui.AddColumn(debtGrid, nameof(DebtRow.TotalAmount), "Tổng HĐ", 100, DataGridViewContentAlignment.MiddleRight);
        Ui.AddColumn(debtGrid, nameof(DebtRow.PaidAmount), "Đã đóng", 100, DataGridViewContentAlignment.MiddleRight);
        Ui.AddColumn(debtGrid, nameof(DebtRow.RemainingAmount), "Còn nợ", 105, DataGridViewContentAlignment.MiddleRight);
        Ui.AddColumn(debtGrid, nameof(DebtRow.DueDate), "Hạn đóng", 85);
        Ui.AddColumn(debtGrid, nameof(DebtRow.OverdueText), "Quá hạn", 85);
        Ui.AddColumn(debtGrid, nameof(DebtRow.Status), "Trạng thái", 115);

        debtLayout.Controls.Add(debtToolbar, 0, 0);
        debtLayout.Controls.Add(debtGrid, 0, 1);
        debtTab.Controls.Add(debtLayout);

        // Tab 2: Thông báo nhắc thanh toán
        var reminderTab = new TabPage("Thông báo nhắc thanh toán") { BackColor = Color.White };
        var reminderLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(8) };
        reminderLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        reminderLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var reminderToolbar = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill, Padding = new Padding(2) };
        reminderToolbar.Controls.Add(Ui.Button("Tải lại thông báo", LoadDataAsync));
        if (!auth.IsAdmin)
        {
            reminderToolbar.Controls.Add(Ui.Button("Đánh dấu đã đọc", MarkReadAsync, Color.FromArgb(22, 163, 74)));
        }

        Ui.AddColumn(reminderGrid, nameof(ReminderRow.Room), "Phòng", 55);
        Ui.AddColumn(reminderGrid, nameof(ReminderRow.Tenant), "Người thuê", 95);
        Ui.AddColumn(reminderGrid, nameof(ReminderRow.Title), "Tiêu đề", 150);
        Ui.AddColumn(reminderGrid, nameof(ReminderRow.Message), "Nội dung nhắc thanh toán", 240);
        Ui.AddColumn(reminderGrid, nameof(ReminderRow.RemainingDebt), "Số tiền còn nợ", 100, DataGridViewContentAlignment.MiddleRight);
        Ui.AddColumn(reminderGrid, nameof(ReminderRow.DueDate), "Hạn đóng", 80);
        Ui.AddColumn(reminderGrid, nameof(ReminderRow.SentAt), "Thời điểm gửi", 110);
        Ui.AddColumn(reminderGrid, nameof(ReminderRow.ReadState), "Trạng thái đọc", 90);

        reminderLayout.Controls.Add(reminderToolbar, 0, 0);
        reminderLayout.Controls.Add(reminderGrid, 0, 1);
        reminderTab.Controls.Add(reminderLayout);

        tabs.TabPages.Add(debtTab);
        tabs.TabPages.Add(reminderTab);

        root.Controls.Add(tabs, 0, 1);
        root.Controls.Add(summaryLabel, 0, 2);
        Controls.Add(root);

        overdueOnlyCheck.CheckedChanged += async (_, _) => await Ui.SafeRunAsync(this, LoadDataAsync);
        Shown += async (_, _) => await Ui.SafeRunAsync(this, LoadDataAsync);
    }

    private async Task LoadDataAsync()
    {
        var debts = await service.ListDebtsAsync(overdueOnlyCheck.Checked, searchBox.Text);
        debtGrid.DataSource = debts.Select(x => new DebtRow(
            x.InvoiceId,
            $"HD{x.InvoiceId:D4}",
            x.RoomNumber,
            x.TenantName,
            x.PeriodText,
            DisplayText.Currency(x.TotalAmount),
            DisplayText.Currency(x.PaidAmount),
            DisplayText.Currency(x.RemainingAmount),
            x.DueDate.ToString("dd/MM/yyyy"),
            x.DaysOverdue > 0 ? $"Quá {x.DaysOverdue} ngày" : "Trong hạn",
            DisplayText.Label(x.Status))).ToList();

        var reminders = await service.ListRemindersAsync();
        reminderGrid.DataSource = reminders.Select(x => new ReminderRow(
            x.Id,
            x.RoomNumber,
            x.TenantName,
            x.Title,
            x.Message,
            DisplayText.Currency(x.RemainingDebt),
            x.DueDate.ToString("dd/MM/yyyy"),
            x.SentAt.ToString("dd/MM/yyyy HH:mm"),
            x.IsRead ? "Đã đọc" : "Chưa đọc")).ToList();

        var totalDebt = debts.Sum(x => x.RemainingAmount);
        var unreadCount = reminders.Count(x => !x.IsRead);
        summaryLabel.Text = $"Tổng số hóa đơn còn nợ: {debts.Count}  |  Tổng dư nợ: {DisplayText.Currency(totalDebt)}  |  Thông báo chưa đọc: {unreadCount}";
    }

    private async Task SendSingleReminderAsync()
    {
        auth.RequireAdmin();
        if (debtGrid.CurrentRow?.DataBoundItem is not DebtRow selected)
            throw new ArgumentException("Vui lòng chọn một hóa đơn còn nợ để gửi nhắc thanh toán.");

        using var dialog = new ReminderMessageDialog(selected.Room, selected.Tenant, selected.RemainingAmount);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        await service.SendReminderAsync(selected.Id, dialog.CustomMessage);
        await LoadDataAsync();
        Ui.Info(this, $"Đã gửi thông báo nhắc thanh toán cho phòng {selected.Room} ({selected.Tenant}).");
    }

    private async Task SendBatchRemindersAsync()
    {
        auth.RequireAdmin();
        var count = await service.SendBatchRemindersAsync(dueWithinDays: 5);
        await LoadDataAsync();
        Ui.Info(this, count > 0
            ? $"Đã gửi {count} thông báo nhắc thanh toán cho các phòng sắp đến hạn hoặc quá hạn."
            : "Không có hóa đơn nào sắp đến hạn (trong 5 ngày tới) hoặc quá hạn.");
    }

    private async Task MarkReadAsync()
    {
        if (reminderGrid.CurrentRow?.DataBoundItem is not ReminderRow selected)
            throw new ArgumentException("Vui lòng chọn một thông báo để đánh dấu đã đọc.");

        await service.MarkReminderAsReadAsync(selected.Id);
        await LoadDataAsync();
    }
}

internal sealed class ReminderMessageDialog : ThemedForm
{
    private readonly TextBox messageBox = new()
    {
        Multiline = true,
        Height = 110,
        MaxLength = 400,
        Dock = DockStyle.Fill,
        PlaceholderText = "Để trống để dùng mẫu thông báo tự động kèm số tiền và hạn đóng..."
    };

    public string? CustomMessage => string.IsNullOrWhiteSpace(messageBox.Text) ? null : messageBox.Text.Trim();

    public ReminderMessageDialog(string room, string tenant, string remaining)
    {
        Text = $"Gửi nhắc thanh toán - {room} ({tenant})";
        Size = new Size(540, 290);
        StartPosition = FormStartPosition.CenterParent;
        Font = AppTheme.Font("Segoe UI", 10);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(16) };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(new Label
        {
            Text = $"Người nhận: {room} - {tenant} (Còn nợ: {remaining})",
            Dock = DockStyle.Fill,
            Font = AppTheme.Font("Segoe UI", 10, FontStyle.Bold)
        }, 0, 0);
        layout.Controls.Add(messageBox, 0, 1);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(12), FlowDirection = FlowDirection.RightToLeft };
        var cancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, AutoSize = true };
        var send = new Button { Text = "Gửi nhắc thanh toán", DialogResult = DialogResult.OK, AutoSize = true, BackColor = Color.FromArgb(217, 119, 6), ForeColor = Color.White, UseVisualStyleBackColor = false };
        actions.Controls.Add(cancel);
        actions.Controls.Add(send);
        CancelButton = cancel;

        Controls.Add(layout);
        Controls.Add(actions);
    }
}
