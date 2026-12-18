using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Services;

namespace VisualProgrammingProject.Modules.Module3.Forms;

public sealed class FrmRevenue : ThemedForm
{
    private sealed record RevenueRow(
        string Month,
        int InvoiceCount,
        int PaidCount,
        string RoomRevenue,
        string ElectricityRevenue,
        string WaterRevenue,
        string ServiceRevenue,
        string TotalBilled,
        string TotalCollected,
        string TotalOutstanding);

    private readonly RevenueService service;
    private readonly NumericUpDown yearInput = new() { Minimum = 2020, Maximum = 2100, Value = DateTime.Today.Year, Width = 85 };
    private readonly ComboBox monthBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly DataGridView grid = Ui.Grid();
    private readonly Panel chartPanel = new() { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.None };

    private Label lblTotalBilled = null!;
    private Label lblTotalBilledSub = null!;
    private Label lblCollected = null!;
    private Label lblCollectedSub = null!;
    private Label lblOutstanding = null!;
    private Label lblOutstandingSub = null!;
    private Label lblRate = null!;
    private Label lblRateSub = null!;

    private IReadOnlyList<MonthlyRevenueItem> currentBreakdown = [];

    public FrmRevenue(RevenueService service, AuthorizationService auth)
    {
        auth.RequireAdmin();
        this.service = service;

        Text = "Thống kê Doanh thu Nhà trọ";
        Size = new Size(1200, 760);
        MinimumSize = new Size(940, 620);
        StartPosition = FormStartPosition.CenterParent;
        Font = AppTheme.Font("Segoe UI", 10);

        monthBox.Items.Add(new Choice(null, "Cả năm"));
        for (int m = 1; m <= 12; m++) monthBox.Items.Add(new Choice(m, $"Tháng {m:D2}"));
        monthBox.SelectedIndex = 0;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1, Padding = new Padding(16) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 48));

        // Header + Filter
        var headerBar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        headerBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        headerBar.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        headerBar.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        headerBar.Controls.Add(new Label { Text = "Thống kê Doanh thu & Cơ cấu thu", Dock = DockStyle.Fill, Font = AppTheme.Font("Segoe UI", 18, FontStyle.Bold) }, 0, 0);

        var filterFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 6, 0, 0) };
        filterFlow.Controls.Add(Ui.Button("Xem thống kê", LoadReportAsync, Color.FromArgb(37, 99, 235)));
        filterFlow.Controls.Add(monthBox);
        filterFlow.Controls.Add(new Label { Text = "Tháng:", AutoSize = true, Padding = new Padding(6, 6, 2, 0) });
        filterFlow.Controls.Add(yearInput);
        filterFlow.Controls.Add(new Label { Text = "Năm:", AutoSize = true, Padding = new Padding(0, 6, 2, 0) });
        headerBar.Controls.Add(filterFlow, 0, 1);

        // KPI Cards
        var kpiRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
        for (int i = 0; i < 4; i++) kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        kpiRow.Controls.Add(Ui.KpiCard("TỔNG PHẢI THU", out lblTotalBilled, out lblTotalBilledSub, Color.FromArgb(37, 99, 235)), 0, 0);
        kpiRow.Controls.Add(Ui.KpiCard("ĐÃ THU THỰC TẾ", out lblCollected, out lblCollectedSub, Color.FromArgb(22, 163, 74)), 1, 0);
        kpiRow.Controls.Add(Ui.KpiCard("CÒN PHẢI THU (NỢ)", out lblOutstanding, out lblOutstandingSub, Color.FromArgb(220, 38, 38)), 2, 0);
        kpiRow.Controls.Add(Ui.KpiCard("TỶ LỆ THU HỒI", out lblRate, out lblRateSub, Color.FromArgb(124, 58, 237)), 3, 0);

        // Grid
        Ui.AddColumn(grid, nameof(RevenueRow.Month), "Kỳ", 65);
        Ui.AddColumn(grid, nameof(RevenueRow.InvoiceCount), "Số HĐ", 55, DataGridViewContentAlignment.MiddleCenter);
        Ui.AddColumn(grid, nameof(RevenueRow.PaidCount), "Đã đủ", 55, DataGridViewContentAlignment.MiddleCenter);
        Ui.AddColumn(grid, nameof(RevenueRow.RoomRevenue), "Tiền phòng", 95, DataGridViewContentAlignment.MiddleRight);
        Ui.AddColumn(grid, nameof(RevenueRow.ElectricityRevenue), "Tiền điện", 85, DataGridViewContentAlignment.MiddleRight);
        Ui.AddColumn(grid, nameof(RevenueRow.WaterRevenue), "Tiền nước", 85, DataGridViewContentAlignment.MiddleRight);
        Ui.AddColumn(grid, nameof(RevenueRow.ServiceRevenue), "Dịch vụ", 80, DataGridViewContentAlignment.MiddleRight);
        Ui.AddColumn(grid, nameof(RevenueRow.TotalBilled), "Tổng phải thu", 105, DataGridViewContentAlignment.MiddleRight);
        Ui.AddColumn(grid, nameof(RevenueRow.TotalCollected), "Đã thu", 105, DataGridViewContentAlignment.MiddleRight);
        Ui.AddColumn(grid, nameof(RevenueRow.TotalOutstanding), "Còn nợ", 100, DataGridViewContentAlignment.MiddleRight);

        chartPanel.Paint += DrawChart;
        chartPanel.Resize += (_, _) => chartPanel.Invalidate();

        root.Controls.Add(headerBar, 0, 0);
        root.Controls.Add(kpiRow, 0, 1);
        root.Controls.Add(grid, 0, 2);
        root.Controls.Add(chartPanel, 0, 3);
        Controls.Add(root);

        Shown += async (_, _) => await Ui.SafeRunAsync(this, LoadReportAsync);
    }

    private async Task LoadReportAsync()
    {
        var report = await service.GetReportAsync((int)yearInput.Value, Ui.Selected<int>(monthBox));

        lblTotalBilled.Text = DisplayText.Currency(report.TotalBilled);
        lblTotalBilledSub.Text = $"Tổng cộng {report.TotalInvoices} hóa đơn";

        lblCollected.Text = DisplayText.Currency(report.TotalCollected);
        lblCollectedSub.Text = $"{report.PaidInvoices} hóa đơn đã thu đủ";

        lblOutstanding.Text = DisplayText.Currency(report.TotalOutstanding);
        lblOutstandingSub.Text = $"{report.UnpaidOrPartialInvoices} hóa đơn còn thiếu";

        lblRate.Text = $"{report.CollectionRatePercent:0.0}%";
        lblRateSub.Text = report.Month is null ? $"Toàn năm {report.Year}" : $"Kỳ {report.Month:D2}/{report.Year}";

        currentBreakdown = report.MonthlyBreakdown;
        grid.DataSource = currentBreakdown.Select(x => new RevenueRow(
            $"T{x.Month:D2}/{x.Year}",
            x.InvoiceCount,
            x.PaidInvoiceCount,
            DisplayText.Currency(x.RoomRevenue),
            DisplayText.Currency(x.ElectricityRevenue),
            DisplayText.Currency(x.WaterRevenue),
            DisplayText.Currency(x.ServiceRevenue),
            DisplayText.Currency(x.TotalBilled),
            DisplayText.Currency(x.TotalCollected),
            DisplayText.Currency(x.TotalOutstanding))).ToList();

        chartPanel.Invalidate();
    }

    private void DrawChart(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(Color.White);

        var rect = chartPanel.ClientRectangle;
        using var titleFont = AppTheme.Font("Segoe UI", 10, FontStyle.Bold);
        using var labelFont = AppTheme.Font("Segoe UI", 8.5f);
        using var axisPen = new Pen(Color.FromArgb(203, 213, 225), 1);
        using var billedBrush = new SolidBrush(Color.FromArgb(59, 130, 246));
        using var collectedBrush = new SolidBrush(Color.FromArgb(34, 197, 94));
        using var textBrush = new SolidBrush(Color.FromArgb(51, 65, 85));

        g.DrawString("Biểu đồ so sánh Phải thu vs Đã thu theo tháng", titleFont, textBrush, 14, 10);

        // Chú thích
        g.FillRectangle(billedBrush, rect.Width - 230, 12, 14, 14);
        g.DrawString("Phải thu", labelFont, textBrush, rect.Width - 212, 11);
        g.FillRectangle(collectedBrush, rect.Width - 130, 12, 14, 14);
        g.DrawString("Đã thu", labelFont, textBrush, rect.Width - 112, 11);

        if (currentBreakdown.Count == 0)
        {
            g.DrawString("Chưa có dữ liệu hóa đơn trong kỳ đã chọn.", labelFont, Brushes.Gray, 16, 46);
            return;
        }

        const int left = 24, right = 24, top = 44, bottom = 36;
        var plotWidth = Math.Max(100, rect.Width - left - right);
        var plotHeight = Math.Max(60, rect.Height - top - bottom);
        var baseLineY = top + plotHeight;

        g.DrawLine(axisPen, left, baseLineY, left + plotWidth, baseLineY);

        var maxVal = Math.Max(1m, currentBreakdown.Max(x => Math.Max(x.TotalBilled, x.TotalCollected)));
        var slotWidth = plotWidth / Math.Max(1, currentBreakdown.Count);
        var barWidth = Math.Clamp(slotWidth / 4, 16, 44);

        for (int i = 0; i < currentBreakdown.Count; i++)
        {
            var item = currentBreakdown[i];
            var centerX = left + slotWidth * i + slotWidth / 2;

            var billedH = (int)Math.Round((double)(item.TotalBilled / maxVal) * (plotHeight - 24));
            var collectedH = (int)Math.Round((double)(item.TotalCollected / maxVal) * (plotHeight - 24));

            var billedRect = new Rectangle(centerX - barWidth - 3, baseLineY - billedH, barWidth, billedH);
            var collectedRect = new Rectangle(centerX + 3, baseLineY - collectedH, barWidth, collectedH);

            g.FillRectangle(billedBrush, billedRect);
            g.FillRectangle(collectedBrush, collectedRect);

            var periodStr = $"T{item.Month:D2}/{item.Year}";
            var periodSize = g.MeasureString(periodStr, labelFont);
            g.DrawString(periodStr, labelFont, textBrush, centerX - periodSize.Width / 2, baseLineY + 6);

            var collectedStr = $"{item.TotalCollected / 1_000_000m:0.##}tr";
            var valSize = g.MeasureString(collectedStr, labelFont);
            g.DrawString(collectedStr, labelFont, Brushes.DarkGreen, collectedRect.X + (barWidth - valSize.Width) / 2, Math.Max(top, collectedRect.Y - 18));
        }
    }
}
