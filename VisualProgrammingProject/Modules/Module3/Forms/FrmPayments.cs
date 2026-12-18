using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Services;

namespace VisualProgrammingProject.Modules.Module3.Forms;

public sealed class FrmPayments : ModuleListForm
{
    private sealed record PaymentRow(
        int Id,
        string PaymentCode,
        string InvoiceCode,
        string Period,
        string Room,
        string Tenant,
        string AmountPaid,
        string PaymentDate,
        string Method,
        string Note);

    private readonly PaymentService service;
    private readonly AuthorizationService auth;
    private readonly ComboBox methodBox = Ui.EnumBox<PaymentMethod>(all: true);
    private readonly TextBox searchBox = new() { Width = 240, PlaceholderText = "Tìm phòng, người thuê, ghi chú..." };

    public FrmPayments(PaymentService service, AuthorizationService auth) : base("Quản lý Thanh toán & Lịch sử giao dịch")
    {
        this.service = service;
        this.auth = auth;

        methodBox.Width = 175;
        Toolbar.Controls.Add(new Label { Text = "Phương thức:", AutoSize = true, Padding = new Padding(0, 8, 4, 0) });
        Toolbar.Controls.Add(methodBox);
        Toolbar.Controls.Add(searchBox);
        Toolbar.Controls.Add(Ui.Button("Lọc / Tải lại", LoadDataAsync));

        if (auth.IsAdmin)
        {
            Toolbar.Controls.Add(Ui.Button("Ghi nhận thanh toán", RecordPaymentAsync, Color.FromArgb(22, 163, 74)));
        }

        Column(nameof(PaymentRow.PaymentCode), "Mã GD", 70);
        Column(nameof(PaymentRow.InvoiceCode), "Mã HĐ", 70);
        Column(nameof(PaymentRow.Period), "Kỳ HĐ", 65);
        Column(nameof(PaymentRow.Room), "Phòng", 60);
        Column(nameof(PaymentRow.Tenant), "Người thuê", 110);
        Column(nameof(PaymentRow.AmountPaid), "Số tiền đóng", 115, DataGridViewContentAlignment.MiddleRight);
        Column(nameof(PaymentRow.PaymentDate), "Thời gian đóng", 125);
        Column(nameof(PaymentRow.Method), "Phương thức", 105);
        Column(nameof(PaymentRow.Note), "Ghi chú", 170);

        Shown += async (_, _) => await Ui.SafeRunAsync(this, LoadDataAsync);
    }

    private async Task LoadDataAsync()
    {
        var items = await service.ListAsync(
            method: Ui.Selected<PaymentMethod>(methodBox),
            search: searchBox.Text);

        var rows = items.Select(x => new PaymentRow(
            x.Id,
            $"GD{x.Id:D4}",
            $"HD{x.InvoiceId:D4}",
            $"{x.BillingMonth:D2}/{x.BillingYear}",
            x.RoomNumber,
            x.TenantName,
            DisplayText.Currency(x.AmountPaid),
            x.PaymentDate.ToString("dd/MM/yyyy HH:mm"),
            DisplayText.Label(x.Method),
            x.Note));

        var totalCollected = items.Sum(x => x.AmountPaid);
        Bind(rows, $"Tổng tiền đã thu (theo bộ lọc): {DisplayText.Currency(totalCollected)}");
    }

    private async Task RecordPaymentAsync()
    {
        auth.RequireAdmin();
        var payable = await service.ListPayableInvoicesAsync();
        if (payable.Count == 0)
        {
            Ui.Info(this, "Tất cả hóa đơn hiện tại đều đã thanh toán đủ.");
            return;
        }

        using var dialog = new RecordPaymentDialog(service, payable);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }
}

internal sealed class RecordPaymentDialog : ThemedForm
{
    private readonly PaymentService service;
    private readonly ComboBox invoiceBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly NumericUpDown amountInput = new() { Minimum = 1_000, Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true, Dock = DockStyle.Fill };
    private readonly ComboBox methodBox = Ui.EnumBox<PaymentMethod>();
    private readonly TextBox noteBox = new() { Multiline = true, Height = 70, MaxLength = 300, Dock = DockStyle.Fill };
    private readonly Label remainingLabel = new() { AutoSize = true, Font = AppTheme.Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(180, 83, 9) };
    private readonly Label errorLabel = new() { AutoSize = true, ForeColor = Color.Firebrick };

    public RecordPaymentDialog(PaymentService service, IReadOnlyList<Invoice> payableInvoices)
    {
        this.service = service;
        Text = "Ghi nhận thanh toán hóa đơn";
        Size = new Size(640, 440);
        MinimumSize = new Size(560, 400);
        StartPosition = FormStartPosition.CenterParent;
        Font = AppTheme.Font("Segoe UI", 10);

        foreach (var inv in payableInvoices)
        {
            invoiceBox.Items.Add(new Choice(inv.Id, $"HD{inv.Id:D4} | {inv.RoomNumber} ({inv.TenantName}) | Kỳ {inv.BillingMonth:D2}/{inv.BillingYear} | Tổng: {DisplayText.Currency(inv.TotalAmount)}"));
        }

        methodBox.Dock = DockStyle.Fill;

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16) };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        void AddRow(string label, Control control)
        {
            int r = grid.RowCount++;
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.Controls.Add(new Label { Text = label, AutoSize = true, Padding = new Padding(0, 6, 8, 0) }, 0, r);
            grid.Controls.Add(control, 1, r);
        }

        AddRow("Chọn hóa đơn:", invoiceBox);
        AddRow("Tình trạng nợ:", remainingLabel);
        AddRow("Số tiền đóng (đ):", amountInput);
        AddRow("Phương thức:", methodBox);
        AddRow("Ghi chú:", noteBox);

        int errRow = grid.RowCount++;
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.Controls.Add(errorLabel, 0, errRow);
        grid.SetColumnSpan(errorLabel, 2);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, Padding = new Padding(12), FlowDirection = FlowDirection.RightToLeft };
        var cancelBtn = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, AutoSize = true };
        var saveBtn = new Button { Text = "Xác nhận thu tiền", AutoSize = true, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, UseVisualStyleBackColor = false };
        actions.Controls.Add(cancelBtn);
        actions.Controls.Add(saveBtn);
        CancelButton = cancelBtn;

        Controls.Add(grid);
        Controls.Add(actions);

        var map = payableInvoices.ToDictionary(x => x.Id);
        invoiceBox.SelectedIndexChanged += async (_, _) =>
        {
            if (Ui.Selected<int>(invoiceBox) is not { } invId) return;
            var inv = map[invId];
            var paid = await service.GetPaidAmountAsync(invId);
            var remaining = Math.Max(0, inv.TotalAmount - paid);
            remainingLabel.Text = $"Đã đóng: {DisplayText.Currency(paid)}  |  Còn nợ: {DisplayText.Currency(remaining)}";
            amountInput.Maximum = Math.Max(1_000, remaining);
            amountInput.Value = Math.Clamp(remaining, amountInput.Minimum, amountInput.Maximum);
        };

        if (invoiceBox.Items.Count > 0) invoiceBox.SelectedIndex = 0;

        saveBtn.Click += async (_, _) =>
        {
            saveBtn.Enabled = false;
            cancelBtn.Enabled = false;
            errorLabel.Text = "";
            try
            {
                var invId = Ui.Selected<int>(invoiceBox) ?? throw new ArgumentException("Vui lòng chọn hóa đơn.");
                var method = Ui.Selected<PaymentMethod>(methodBox) ?? PaymentMethod.Cash;
                await service.RecordPaymentAsync(invId, amountInput.Value, method, noteBox.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) when (ex is ArgumentException or UnauthorizedAccessException or KeyNotFoundException)
            {
                errorLabel.Text = ex.Message;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex);
                errorLabel.Text = "Ghi nhận thanh toán thất bại.";
            }
            finally
            {
                if (!IsDisposed) { saveBtn.Enabled = true; cancelBtn.Enabled = true; }
            }
        };
    }
}
