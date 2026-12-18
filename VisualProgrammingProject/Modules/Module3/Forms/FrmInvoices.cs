using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Repositories.Mock;
using VisualProgrammingProject.Modules.Module3.Services;

namespace VisualProgrammingProject.Modules.Module3.Forms;

public sealed class FrmInvoices : ModuleListForm
{
    private sealed record InvoiceRow(
        int Id,
        string Code,
        string Room,
        string Tenant,
        string Period,
        string RoomPrice,
        string Electricity,
        string Water,
        string ServiceFee,
        string TotalAmount,
        string DueDate,
        string Status, bool IsPaid);

    private readonly InvoiceService service;
    private readonly AuthorizationService auth;
    private readonly ComboBox monthBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };
    private readonly ComboBox yearBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 95 };
    private readonly ComboBox statusBox = Ui.EnumBox<InvoiceStatus>(all: true);
    private readonly TextBox searchBox = new() { Width = 200, PlaceholderText = "Tìm phòng, tên, mã HĐ..." };

    public FrmInvoices(InvoiceService service, AuthorizationService auth) : base("Quản lý Hóa đơn & Tiền điện nước")
    {
        this.service = service;
        this.auth = auth;

        monthBox.Items.Add(new Choice(null, "Tất cả tháng"));
        for (int m = 1; m <= 12; m++) monthBox.Items.Add(new Choice(m, $"Tháng {m:D2}"));
        monthBox.SelectedIndex = 0;

        yearBox.Items.Add(new Choice(null, "Tất cả năm"));
        var nowYear = DateTime.Today.Year;
        for (int y = nowYear - 1; y <= nowYear + 1; y++) yearBox.Items.Add(new Choice(y, y.ToString()));
        yearBox.SelectedIndex = 0;

        statusBox.Width = 175;

        Toolbar.Controls.Add(new Label { Text = "Kỳ:", AutoSize = true, Padding = new Padding(0, 8, 4, 0) });
        Toolbar.Controls.Add(monthBox);
        Toolbar.Controls.Add(yearBox);
        Toolbar.Controls.Add(new Label { Text = "Trạng thái:", AutoSize = true, Padding = new Padding(8, 8, 4, 0) });
        Toolbar.Controls.Add(statusBox);
        Toolbar.Controls.Add(searchBox);
        Toolbar.Controls.Add(Ui.Button("Lọc / Tải lại", LoadDataAsync));
        Toolbar.Controls.Add(Ui.Button("Xem chi tiết", ViewDetailAsync));

        if (auth.IsAdmin)
        {
            Toolbar.Controls.Add(Ui.Button("Tạo hóa đơn", CreateInvoiceAsync, Color.FromArgb(22, 163, 74)));
            Toolbar.Controls.Add(Ui.Button("Sửa hóa đơn", EditInvoiceAsync));
            Toolbar.Controls.Add(Ui.Button("Tài khoản nhận tiền", EditPaymentAccountAsync));
            Toolbar.Controls.Add(Ui.Button("Xóa hóa đơn", DeleteInvoiceAsync, Color.FromArgb(220, 38, 38)));
        }

        Column(nameof(InvoiceRow.Code), "Mã HĐ", 65);
        Column(nameof(InvoiceRow.Room), "Phòng", 55);
        Column(nameof(InvoiceRow.Tenant), "Người thuê", 105);
        Column(nameof(InvoiceRow.Period), "Kỳ", 65);
        Column(nameof(InvoiceRow.RoomPrice), "Tiền phòng", 95, DataGridViewContentAlignment.MiddleRight);
        Column(nameof(InvoiceRow.Electricity), "Tiền điện", 90, DataGridViewContentAlignment.MiddleRight);
        Column(nameof(InvoiceRow.Water), "Tiền nước", 85, DataGridViewContentAlignment.MiddleRight);
        Column(nameof(InvoiceRow.ServiceFee), "Dịch vụ", 80, DataGridViewContentAlignment.MiddleRight);
        Column(nameof(InvoiceRow.TotalAmount), "Tổng cộng", 105, DataGridViewContentAlignment.MiddleRight);
        Column(nameof(InvoiceRow.DueDate), "Hạn đóng", 85);
        Column(nameof(InvoiceRow.Status), "Trạng thái", 120);

        var qrColumn = new DataGridViewButtonColumn
        {
            Name = "PaymentQr",
            HeaderText = "Thanh toán QR",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            FillWeight = 115,
            MinimumWidth = 110,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        Grid.Columns.Add(qrColumn);
        Grid.ClientSizeChanged += (_, _) => FitInvoiceColumns();
        Grid.CellContentClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == qrColumn.Index &&
                Grid.Rows[e.RowIndex].DataBoundItem is InvoiceRow { IsPaid: false } row)
                await Ui.SafeRunAsync(this, () => ShowPaymentQrAsync(row.Id));
        };
        Grid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.ColumnIndex != qrColumn.Index)
                await Ui.SafeRunAsync(Grid, ViewDetailAsync);
        };
        Shown += async (_, _) => await Ui.SafeRunAsync(this, LoadDataAsync);
    }

    private async Task LoadDataAsync()
    {
        var list = await service.ListAsync(
            Ui.Selected<int>(monthBox),
            Ui.Selected<int>(yearBox),
            Ui.Selected<InvoiceStatus>(statusBox),
            searchBox.Text);

        var rows = list.Select(x => new InvoiceRow(
            x.Id,
            $"HD{x.Id:D4}",
            x.RoomNumber,
            x.TenantName,
            $"{x.BillingMonth:D2}/{x.BillingYear}",
            DisplayText.Currency(x.RoomPrice),
            DisplayText.Currency(x.ElectricityAmount),
            DisplayText.Currency(x.WaterAmount),
            DisplayText.Currency(x.ServiceFee),
            DisplayText.Currency(x.TotalAmount),
            x.DueDate.ToString("dd/MM/yyyy"),
            DisplayText.Label(x.Status), x.Status == InvoiceStatus.Paid));

        var totalAmount = list.Sum(x => x.TotalAmount);
        Bind(rows, $"Tổng giá trị hóa đơn đang hiển thị: {DisplayText.Currency(totalAmount)}");
        foreach (DataGridViewRow gridRow in Grid.Rows)
        {
            if (gridRow.DataBoundItem is not InvoiceRow row)
                continue;

            var cell = gridRow.Cells["PaymentQr"];
            if (row.IsPaid)
            {
                var paidCell = new DataGridViewTextBoxCell { Value = "Đã thanh toán" };
                paidCell.Style.ForeColor = Color.FromArgb(22, 128, 61);
                gridRow.Cells[cell.ColumnIndex] = paidCell;
            }
            else
            {
                cell.Value = "Hiện QR";
            }
        }
        Grid.Columns["PaymentQr"].MinimumWidth = Math.Max(110, Grid.Columns["PaymentQr"].MinimumWidth);
        FitInvoiceColumns();
    }

    private void FitInvoiceColumns()
    {
        if (Grid.ClientSize.Width <= 0)
            return;

        // Keep the invoice and its payment action visible. The detail dialog shows the full breakdown.
        string[] optionalProperties =
        [
            nameof(InvoiceRow.ServiceFee), nameof(InvoiceRow.Water), nameof(InvoiceRow.Electricity),
            nameof(InvoiceRow.RoomPrice), nameof(InvoiceRow.Tenant), nameof(InvoiceRow.DueDate),
            nameof(InvoiceRow.Period)
        ];
        var columns = Grid.Columns.Cast<DataGridViewColumn>().ToArray();
        var optionalColumns = optionalProperties
            .Select(property => columns.Single(column => column.DataPropertyName == property))
            .ToArray();
        var availableWidth = Grid.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
        var requiredWidth = columns.Sum(column => column.MinimumWidth);

        foreach (var column in optionalColumns)
        {
            var show = requiredWidth <= availableWidth;
            if (column.Visible != show)
                column.Visible = show;
            if (!show)
                requiredWidth -= column.MinimumWidth;
        }
    }

    private Task EditPaymentAccountAsync()
    {
        auth.RequireAdmin();
        using var dialog = new PaymentAccountDialog(PaymentQrAccount.Load());
        dialog.ShowDialog(this);
        return Task.CompletedTask;
    }

    private async Task ShowPaymentQrAsync(int invoiceId)
    {
        var (invoice, remaining) = await service.GetOutstandingInvoiceAsync(invoiceId);
        if (remaining <= 0)
        {
            await LoadDataAsync();
            Ui.Info(this, "Hóa đơn đã thanh toán.");
            return;
        }

        var account = PaymentQrAccount.Load();
        if (account is null)
        {
            Ui.Info(this, "Chủ trọ chưa cấu hình tài khoản nhận tiền.");
            return;
        }

        var invoiceCode = $"HD{invoice.Id:D4}";
        var memo = $"{invoiceCode} - {invoice.RoomNumber} - {invoice.TenantName} - {invoice.BillingMonth:D2}/{invoice.BillingYear}";
        using var imageStream = new MemoryStream(account.CreateQr(remaining, memo));
        using var image = Image.FromStream(imageStream);
        using var dialog = new ThemedForm
        {
            Text = "VietQR thanh toán",
            ClientSize = new Size(470, 455),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(12) };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Text = $"Hóa đơn {invoiceCode} · Phòng {invoice.RoomNumber}\n" +
                $"Người nhận: {account.AccountName}\nSTK: {account.AccountNumber} · BIN: {account.BankBin}\n" +
                $"Số tiền còn phải đóng: {DisplayText.Currency(remaining)}\nNội dung: {memo}"
        }, 0, 0);
        layout.Controls.Add(new PictureBox { Dock = DockStyle.Fill, Image = image, SizeMode = PictureBoxSizeMode.Zoom }, 0, 1);
        dialog.Controls.Add(layout);
        dialog.ShowDialog(this);
    }

    private async Task ViewDetailAsync()
    {
        var inv = await service.GetByIdAsync(SelectedId());
        var detail =
            $"Mã hóa đơn: HD{inv.Id:D4}\r\n" +
            $"Phòng / Người thuê: {inv.RoomNumber} - {inv.TenantName}\r\n" +
            $"Kỳ thanh toán: {inv.BillingMonth:D2}/{inv.BillingYear} (Hạn: {inv.DueDate:dd/MM/yyyy})\r\n" +
            $"Trạng thái: {DisplayText.Label(inv.Status)}\r\n\r\n" +
            $"Chi tiết các khoản:\r\n" +
            $"Tiền phòng: {DisplayText.Currency(inv.RoomPrice)}\r\n" +
            $"Tiền điện: {inv.ElectricityOld} -> {inv.ElectricityNew} ({inv.ElectricityUsage} kWh x {DisplayText.Currency(inv.ElectricityUnitPrice)}) = {DisplayText.Currency(inv.ElectricityAmount)}\r\n" +
            $"Tiền nước: {inv.WaterOld} -> {inv.WaterNew} ({inv.WaterUsage} m³ x {DisplayText.Currency(inv.WaterUnitPrice)}) = {DisplayText.Currency(inv.WaterAmount)}\r\n" +
            $"Phí dịch vụ (Wifi, rác, máy giặt...): {DisplayText.Currency(inv.ServiceFee)}\r\n\r\n" +
            $"TỔNG CỘNG: {DisplayText.Currency(inv.TotalAmount)}\r\n" +
            $"Ghi chú: {(string.IsNullOrWhiteSpace(inv.Notes) ? "(Không có)" : inv.Notes)}";

        Ui.Info(this, detail);
    }

    private async Task CreateInvoiceAsync()
    {
        auth.RequireAdmin();
        var contracts = await service.ListContractsAsync();
        if (contracts.Count == 0)
        {
            Ui.Info(this, "Chưa có hợp đồng thuê phòng nào đang hoạt động.");
            return;
        }

        using var dialog = new InvoiceEditorDialog(service, contracts, null);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }

    private async Task EditInvoiceAsync()
    {
        auth.RequireAdmin();
        var existing = await service.GetByIdAsync(SelectedId());
        var contracts = await service.ListContractsAsync();
        using var dialog = new InvoiceEditorDialog(service, contracts, existing);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }

    private async Task DeleteInvoiceAsync()
    {
        auth.RequireAdmin();
        var id = SelectedId();
        if (!Ui.Confirm(this, $"Bạn có chắc chắn muốn xóa hóa đơn HD{id:D4}?")) return;
        await service.DeleteAsync(id);
        await LoadDataAsync();
    }
}

internal sealed class InvoiceEditorDialog : ThemedForm
{
    private readonly InvoiceService service;
    private readonly Invoice? editing;
    private readonly ComboBox contractBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly NumericUpDown monthInput = new() { Minimum = 1, Maximum = 12, Value = DateTime.Today.Month, Dock = DockStyle.Fill };
    private readonly NumericUpDown yearInput = new() { Minimum = 2020, Maximum = 2100, Value = DateTime.Today.Year, Dock = DockStyle.Fill };
    private readonly NumericUpDown roomPriceInput = MoneyBox(0, 50_000_000, 100_000);
    private readonly NumericUpDown eOldInput = IndexBox();
    private readonly NumericUpDown eNewInput = IndexBox();
    private readonly NumericUpDown eUnitInput = MoneyBox(0, 50_000, 500, MockSeedData.DefaultElectricityUnitPrice);
    private readonly NumericUpDown wOldInput = IndexBox();
    private readonly NumericUpDown wNewInput = IndexBox();
    private readonly NumericUpDown wUnitInput = MoneyBox(0, 200_000, 1_000, MockSeedData.DefaultWaterUnitPrice);
    private readonly NumericUpDown serviceFeeInput = MoneyBox(0, 10_000_000, 10_000);
    private readonly DateTimePicker dueDatePicker = new() { Format = DateTimePickerFormat.Short, Dock = DockStyle.Fill };
    private readonly TextBox notesBox = new() { Multiline = true, Height = 64, MaxLength = 300, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };
    private readonly Label previewLabel = new() { AutoSize = true, Font = AppTheme.Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(29, 78, 216), Padding = new Padding(4) };
    private readonly Label errorLabel = new() { AutoSize = true, ForeColor = Color.Firebrick, Padding = new Padding(4) };

    public InvoiceEditorDialog(InvoiceService service, IReadOnlyList<TenantRoomInfo> contracts, Invoice? editing)
    {
        this.service = service;
        this.editing = editing;
        Text = editing is null ? "Tạo hóa đơn tiền phòng mới" : $"Cập nhật hóa đơn HD{editing.Id:D4}";
        Size = new Size(700, 690);
        MinimumSize = new Size(620, 620);
        StartPosition = FormStartPosition.CenterParent;
        Font = AppTheme.Font("Segoe UI", 10);

        foreach (var c in contracts)
            contractBox.Items.Add(new Choice(c.TenantId, $"{c.RoomNumber} - {c.TenantName} ({DisplayText.Currency(c.MonthlyRoomPrice)}/tháng)"));

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16), AutoScroll = true };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        void AddRow(string label, Control control)
        {
            int r = grid.RowCount++;
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.Controls.Add(new Label { Text = label, AutoSize = true, Padding = new Padding(0, 6, 8, 0) }, 0, r);
            grid.Controls.Add(control, 1, r);
        }

        AddRow("Phòng / Người thuê:", contractBox);
        AddRow("Tháng:", monthInput);
        AddRow("Năm:", yearInput);
        AddRow("Tiền phòng (đ):", roomPriceInput);
        AddRow("Chỉ số điện cũ:", eOldInput);
        AddRow("Chỉ số điện mới:", eNewInput);
        AddRow("Đơn giá điện (đ/kWh):", eUnitInput);
        AddRow("Chỉ số nước cũ:", wOldInput);
        AddRow("Chỉ số nước mới:", wNewInput);
        AddRow("Đơn giá nước (đ/m³):", wUnitInput);
        AddRow("Phí dịch vụ (đ):", serviceFeeInput);
        AddRow("Hạn thanh toán:", dueDatePicker);
        AddRow("Ghi chú:", notesBox);

        int previewRow = grid.RowCount++;
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.Controls.Add(previewLabel, 0, previewRow);
        grid.SetColumnSpan(previewLabel, 2);

        int errRow = grid.RowCount++;
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.Controls.Add(errorLabel, 0, errRow);
        grid.SetColumnSpan(errorLabel, 2);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, Padding = new Padding(12), FlowDirection = FlowDirection.RightToLeft };
        var cancelBtn = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, AutoSize = true };
        var saveBtn = new Button { Text = "Lưu hóa đơn", AutoSize = true, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, UseVisualStyleBackColor = false };
        actions.Controls.Add(cancelBtn);
        actions.Controls.Add(saveBtn);
        CancelButton = cancelBtn;

        Controls.Add(grid);
        Controls.Add(actions);

        foreach (var num in new[] { roomPriceInput, eOldInput, eNewInput, eUnitInput, wOldInput, wNewInput, serviceFeeInput })
            num.ValueChanged += (_, _) => UpdatePreview();

        if (editing is not null)
        {
            Ui.Select(contractBox, editing.TenantId);
            contractBox.Enabled = false;
            monthInput.Value = editing.BillingMonth;
            monthInput.Enabled = false;
            yearInput.Value = editing.BillingYear;
            yearInput.Enabled = false;
            roomPriceInput.Value = editing.RoomPrice;
            eOldInput.Value = editing.ElectricityOld;
            eNewInput.Value = editing.ElectricityNew;
            eUnitInput.Value = editing.ElectricityUnitPrice;
            wOldInput.Value = editing.WaterOld;
            wNewInput.Value = editing.WaterNew;
            wUnitInput.Value = editing.WaterUnitPrice;
            serviceFeeInput.Value = editing.ServiceFee;
            dueDatePicker.Value = editing.DueDate;
            notesBox.Text = editing.Notes;
            UpdatePreview();
        }
        else
        {
            contractBox.SelectedIndexChanged += async (_, _) => await LoadDefaultsForSelectedTenantAsync();
            if (contractBox.Items.Count > 0) contractBox.SelectedIndex = 0;
        }

        saveBtn.Click += async (_, _) => await SaveAsync(saveBtn, cancelBtn);
    }

    private async Task LoadDefaultsForSelectedTenantAsync()
    {
        if (Ui.Selected<int>(contractBox) is not { } tenantId) return;
        try
        {
            var defaults = await service.GetDraftDefaultsAsync(tenantId);
            monthInput.Value = defaults.BillingMonth;
            yearInput.Value = defaults.BillingYear;
            roomPriceInput.Value = defaults.Contract.MonthlyRoomPrice;
            serviceFeeInput.Value = defaults.Contract.DefaultServiceFee;
            eOldInput.Value = defaults.SuggestedElectricityOld;
            eNewInput.Value = defaults.SuggestedElectricityOld;
            wOldInput.Value = defaults.SuggestedWaterOld;
            wNewInput.Value = defaults.SuggestedWaterOld;
            dueDatePicker.Value = defaults.SuggestedDueDate;
            UpdatePreview();
        }
        catch (Exception ex)
        {
            errorLabel.Text = ex.Message;
        }
    }

    private void UpdatePreview()
    {
        try
        {
            var total = InvoiceService.CalculateTotal(
                roomPriceInput.Value,
                (int)eOldInput.Value, (int)eNewInput.Value, eUnitInput.Value,
                (int)wOldInput.Value, (int)wNewInput.Value, wUnitInput.Value,
                serviceFeeInput.Value);
            var eAmt = ((int)eNewInput.Value - (int)eOldInput.Value) * eUnitInput.Value;
            var wAmt = ((int)wNewInput.Value - (int)wOldInput.Value) * wUnitInput.Value;
            previewLabel.ForeColor = Color.FromArgb(29, 78, 216);
            previewLabel.Text = $"Tạm tính: Điện {DisplayText.Currency(eAmt)} + Nước {DisplayText.Currency(wAmt)} -> TỔNG CỘNG: {DisplayText.Currency(total)}";
        }
        catch (ArgumentException ex)
        {
            previewLabel.ForeColor = Color.Firebrick;
            previewLabel.Text = ex.Message;
        }
    }

    private async Task SaveAsync(Button saveBtn, Button cancelBtn)
    {
        saveBtn.Enabled = false;
        cancelBtn.Enabled = false;
        errorLabel.Text = "";
        try
        {
            if (editing is null)
            {
                var tenantId = Ui.Selected<int>(contractBox) ?? throw new ArgumentException("Vui lòng chọn phòng/người thuê.");
                await service.CreateAsync(
                    tenantId, (int)monthInput.Value, (int)yearInput.Value,
                    roomPriceInput.Value,
                    (int)eOldInput.Value, (int)eNewInput.Value, eUnitInput.Value,
                    (int)wOldInput.Value, (int)wNewInput.Value, wUnitInput.Value,
                    serviceFeeInput.Value, dueDatePicker.Value.Date, notesBox.Text);
            }
            else
            {
                await service.UpdateAsync(
                    editing.Id,
                    roomPriceInput.Value,
                    (int)eOldInput.Value, (int)eNewInput.Value, eUnitInput.Value,
                    (int)wOldInput.Value, (int)wNewInput.Value, wUnitInput.Value,
                    serviceFeeInput.Value, dueDatePicker.Value.Date, notesBox.Text);
            }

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
            errorLabel.Text = "Không thể lưu hóa đơn. Vui lòng thử lại.";
        }
        finally
        {
            if (!IsDisposed) { saveBtn.Enabled = true; cancelBtn.Enabled = true; }
        }
    }

    private static NumericUpDown MoneyBox(decimal min, decimal max, decimal increment, decimal initial = 0)
        => new() { Minimum = min, Maximum = max, Increment = increment, ThousandsSeparator = true, Value = initial, Dock = DockStyle.Fill };

    private static NumericUpDown IndexBox()
        => new() { Minimum = 0, Maximum = 999_999, Increment = 1, Dock = DockStyle.Fill };
}
