using System.ComponentModel;
using System.Drawing.Drawing2D;
using FontAwesome.Sharp;
using VisualProgrammingProject.Presentation;
using M4 = VisualProgrammingProject.Modules.Module4.Models;
namespace VisualProgrammingProject.Preview;

public sealed class DashboardView : UserControl
{
    private PreviewApplication? app;
    private Action<string>? navigate;
    private readonly TableLayoutPanel layout = new() { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, Padding = new Padding(8) };
    public DashboardView() { AutoScaleMode=AutoScaleMode.None; Font=AppTheme.Body; AutoScroll = true; BackColor = AppTheme.Background; Controls.Add(layout); }
    public DashboardView(PreviewApplication app, Action<string> navigate) : this()
    {
        this.app = app; this.navigate = navigate; Load += async (_, _) => await RefreshDashboardAsync();
    }
    private void Row(Control control, int height)
    {
        int row = layout.RowCount++; layout.RowStyles.Add(new RowStyle(SizeType.Absolute,height)); control.Dock = DockStyle.Fill; layout.Controls.Add(control,0,row);
    }
    private async Task RefreshDashboardAsync()
    {
        if (app == null || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        var loading = AppTheme.Label("Đang tải tổng quan…",14); Row(loading,50);
        try
        {
            var invoices = await app.Finance.Invoices.ListAsync();
            var maintenance = await app.Community.Maintenance.SearchAsync();
            if (IsDisposed) return;
            layout.Controls.Clear(); layout.RowStyles.Clear(); layout.RowCount = 0; loading.Dispose();
            var s = app.Store;
            var title = AppTheme.Label($"Chào {s.Current?.Name}, một ngày tốt lành!",22,null,true); Row(title,48);
            Row(AppTheme.Label(DateTime.Today.ToString("dddd, dd 'tháng' MM 'năm' yyyy",System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + "   •   Tổng quan hoạt động nhà trọ",10,AppTheme.Muted),30);
            if (!s.IsAdmin)
            {
                var summary = await PortalBlocks.TenantSummary(app, route => navigate?.Invoke(route));
                if (IsDisposed) { summary.Dispose(); return; }
                Row(summary,242);
            }
            Row(AppTheme.Label("Bạn muốn làm gì hôm nay?",17,null,true),46);
            Row(PortalBlocks.Menu(s.IsAdmin, route => navigate?.Invoke(route)),358);
            if (!s.IsAdmin) return;
            var active = s.Contracts.Where(c => c.Active && c.Start <= DateTime.Today && c.End >= DateTime.Today).ToArray();
            int occupied = s.Rooms.Count(r => active.Any(c => c.RoomId == r.Id));
            int vacant = s.Rooms.Count(r => !r.Maintenance && !active.Any(c => c.RoomId == r.Id));
            var metrics = new TableLayoutPanel { ColumnCount = 3, RowCount = 2 };
            for (int i=0;i<3;i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.333F));
            for (int i=0;i<2;i++) metrics.RowStyles.Add(new RowStyle(SizeType.Percent,50));
            if (s.IsAdmin)
            {
                var report = await app.Finance.Revenue.GetReportAsync(DateTime.Today.Year,DateTime.Today.Month);
                if (IsDisposed) return;
                metrics.Controls.Add(Metric("Tổng số phòng",s.Rooms.Count.ToString(),"Toàn bộ khu trọ",IconChar.Building,"rooms"),0,0);
                metrics.Controls.Add(Metric("Phòng đang thuê",occupied.ToString(),"Có hợp đồng đang hiệu lực",IconChar.HouseUser,"rooms"),1,0);
                metrics.Controls.Add(Metric("Phòng còn trống",vacant.ToString(),"Sẵn sàng tiếp nhận người thuê",IconChar.DoorOpen,"rooms"),2,0);
                metrics.Controls.Add(Metric("Đã thu · kỳ " + DateTime.Today.ToString("MM/yyyy"),AppTheme.Money(report.TotalCollected),"Theo kỳ hóa đơn, không theo ngày thu",IconChar.Wallet,"revenue"),0,1);
                metrics.Controls.Add(Metric("Công nợ · kỳ này",AppTheme.Money(report.TotalOutstanding),"Số tiền còn phải thu",IconChar.FileInvoiceDollar,"debt"),1,1);
                metrics.Controls.Add(Metric("Bảo trì cần xử lý",maintenance.Count(x => x.Status is M4.MaintenanceStatus.Pending or M4.MaintenanceStatus.InProgress).ToString(),"Chờ tiếp nhận hoặc đang xử lý",IconChar.ScrewdriverWrench,"maintenance"),2,1);
            }
            else
            {
                metrics.RowCount = 1; metrics.RowStyles.Clear(); metrics.RowStyles.Add(new RowStyle(SizeType.Percent,100));
                metrics.Controls.Add(Metric("Hóa đơn của tôi",invoices.Count.ToString(),"Xem chi tiết và tình trạng thanh toán",IconChar.FileInvoiceDollar,"invoices"),0,0);
                metrics.Controls.Add(Metric("Yêu cầu bảo trì",maintenance.Count.ToString(),"Yêu cầu do bạn gửi",IconChar.ScrewdriverWrench,"maintenance"),1,0);
                metrics.Controls.Add(Metric("Hợp đồng của tôi",active.Count(c=>c.TenantId==s.Current?.TenantId).ToString(),"Hợp đồng đang hiệu lực",IconChar.FileContract,"contracts"),2,0);
            }
            Row(metrics,s.IsAdmin ? 252 : 126);
            if (s.IsAdmin)
            {
                var report = await app.Finance.Revenue.GetReportAsync(DateTime.Today.Year);
                if (IsDisposed) return;
                var charts = new TableLayoutPanel { ColumnCount = 2 };
                charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,65)); charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,35));
                var chart = AppTheme.Card(); var heading = AppTheme.Label("Thu tiền theo kỳ hóa đơn • " + DateTime.Today.Year,13,null,true); heading.Dock = DockStyle.Top; heading.Height = 35;
                var plot = new RevenuePlot { Dock = DockStyle.Fill };
                plot.SetValues(Enumerable.Range(1,12).Select(m=>report.MonthlyBreakdown.FirstOrDefault(x=>x.Month==m)?.TotalCollected ?? 0).ToArray());
                chart.Controls.Add(plot); chart.Controls.Add(heading); chart.Dock=DockStyle.Fill; charts.Controls.Add(chart,0,0);
                var occupancy = AppTheme.Card(); occupancy.Dock=DockStyle.Fill;
                var ring = new OccupancyPlot { Dock = DockStyle.Fill }; ring.SetValues(occupied,s.Rooms.Count);
                var legend = AppTheme.Label($"{occupied} đang thuê   ·   {vacant} trống\r\n{s.Rooms.Count(r=>r.Maintenance)} phòng bảo trì",10,AppTheme.Muted); legend.Dock=DockStyle.Bottom; legend.Height=48; legend.TextAlign=ContentAlignment.MiddleCenter;
                var oh = AppTheme.Label("Tỷ lệ phòng có người thuê",13,null,true); oh.Dock=DockStyle.Top; oh.Height=32;
                occupancy.Controls.Add(ring); occupancy.Controls.Add(legend); occupancy.Controls.Add(oh); charts.Controls.Add(occupancy,1,0); Row(charts,280);
            }
            var recent = invoices.OrderByDescending(x=>x.CreatedAt).Take(4).Select(x=> $"{x.RoomNumber}   ·   {x.BillingMonth:00}/{x.BillingYear}   ·   {AppTheme.Money(x.TotalAmount)}").ToArray();
            var tasks = maintenance.Take(4).Select(x=>$"{x.Room}   ·   {x.Title}").ToArray();
            var bottom = new TableLayoutPanel { ColumnCount = 2 }; bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
            bottom.Controls.Add(ListCard("Hóa đơn gần đây",recent,"invoices"),0,0); bottom.Controls.Add(ListCard("Yêu cầu bảo trì",tasks,"maintenance"),1,0); Row(bottom,210);
            if(s.IsAdmin)
            {
                var expiring = active.Where(x=>x.End<=DateTime.Today.AddDays(30)).Select(x=>$"{s.RoomName(x.RoomId)} · {s.TenantName(x.TenantId)} · hết hạn {x.End:dd/MM/yyyy}").ToArray();
                Row(ListCard("Hợp đồng hết hạn trong 30 ngày",expiring,"contracts"),180);
            }
        }
        catch(Exception ex)
        {
            System.Diagnostics.Trace.WriteLine(ex);
            if (IsDisposed) return;
            foreach(Control child in layout.Controls.Cast<Control>().ToArray()) child.Dispose();
            layout.RowStyles.Clear(); layout.RowCount=0;
            Row(AppTheme.Label("Không thể tải tổng quan. Vui lòng thử lại.",14,AppTheme.Danger),55);
            var retry=new AppButton { Text="Thử lại" };
            retry.Click+=async(_,_)=>{ retry.Enabled=false; await RefreshDashboardAsync(); };
            Row(retry,46);
        }
    }
    private Control Metric(string title,string value,string subtitle,IconChar icon,string route)
    {
        var card = AppTheme.Card(); card.Dock=DockStyle.Fill; card.Padding=new Padding(18,12,18,10);
        var button = new AppButton { Text="", Image=AppTheme.Icon(icon), MinimumSize=Size.Empty, Width=42, Height=42, Dock=DockStyle.Right, BorderThickness=0, FillColor=Color.FromArgb(255,239,243), AccessibleName="Mở " + title };
        button.Click+=(_,_)=>navigate?.Invoke(route);
        var labels = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, RowCount=3 };
        labels.RowStyles.Add(new RowStyle(SizeType.Absolute,26)); labels.RowStyles.Add(new RowStyle(SizeType.Percent,100)); labels.RowStyles.Add(new RowStyle(SizeType.Absolute,24));
        foreach(var l in new[]{AppTheme.Label(title,10,AppTheme.Muted),AppTheme.Label(value,23,null,true),AppTheme.Label(subtitle,9,AppTheme.Muted)}) { l.Dock=DockStyle.Fill; labels.Controls.Add(l); }
        card.Controls.Add(labels); card.Controls.Add(button); return card;
    }
    private Control ListCard(string title,string[] lines,string route)
    {
        var card=AppTheme.Card(); card.Dock=DockStyle.Fill;
        var heading=AppTheme.Label(title,13,null,true); heading.Dock=DockStyle.Top; heading.Height=30;
        var text=AppTheme.Label(lines.Length==0 ? "Chưa có dữ liệu phù hợp." : string.Join("\r\n\r\n",lines.Take(4)),10,AppTheme.Muted); text.Dock=DockStyle.Fill; text.TextAlign=ContentAlignment.TopLeft;
        var action=new AppButton { Text="Xem tất cả →", Dock=DockStyle.Bottom, Height=34, BorderThickness=0, ForeColor=AppTheme.Primary }; action.Click+=(_,_)=>navigate?.Invoke(route);
        card.Controls.Add(text); card.Controls.Add(action); card.Controls.Add(heading); return card;
    }
}

// Native double-buffered charts avoid adding a framework dependency to WinForms.
public sealed class RevenuePlot : Control
{
    private decimal[] values = new decimal[12];
    public RevenuePlot() { DoubleBuffered=true; BackColor=Color.White; Font=AppTheme.Body; AccessibleName="Biểu đồ số tiền đã thu theo 12 kỳ hóa đơn"; }
    public void SetValues(decimal[] data) { values=data; AccessibleDescription=string.Join("; ",data.Select((v,i)=>$"Tháng {i+1}: {AppTheme.Money(v)}")); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); var g=e.Graphics; g.SmoothingMode=SmoothingMode.AntiAlias;
        var rect=new RectangleF(60,18,Math.Max(1,Width-76),Math.Max(1,Height-52));
        decimal max=Math.Max(1000000,values.Max());
        using var line=new Pen(AppTheme.Border); using var blue=new SolidBrush(AppTheme.Primary); using var muted=new SolidBrush(AppTheme.Muted);
        for(int i=0;i<=3;i++) { float y=rect.Bottom-rect.Height*i/3; g.DrawLine(line,rect.Left,y,rect.Right,y); g.DrawString((max*i/3/1000000).ToString("0.#")+" tr",Font,muted,0,y-8); }
        float slot=rect.Width/12;
        for(int i=0;i<values.Length;i++) { float h=(float)(values[i]/max)*rect.Height; g.FillRectangle(blue,rect.Left+i*slot+slot*.25F,rect.Bottom-h,slot*.5F,h); g.DrawString((i+1).ToString("00"),Font,muted,rect.Left+i*slot+slot*.2F,rect.Bottom+8); }
    }
}
public sealed class OccupancyPlot : Control
{
    private int occupied,total;
    public OccupancyPlot() { DoubleBuffered=true; BackColor=Color.White; }
    public void SetValues(int occupied,int total) { this.occupied=occupied; this.total=total; AccessibleName=$"Có người thuê: {occupied}/{total} phòng"; Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); var g=e.Graphics; g.SmoothingMode=SmoothingMode.AntiAlias;
        int diameter=Math.Max(10,Math.Min(Width,Height)-34); var rect=new Rectangle((Width-diameter)/2,(Height-diameter)/2,diameter,diameter);
        using var track=new Pen(AppTheme.Border,15); using var blue=new Pen(AppTheme.Primary,15); g.DrawEllipse(track,rect);
        float ratio=total==0 ? 0 : (float)occupied/total; if(ratio>0) g.DrawArc(blue,rect,-90,ratio*360);
        using var font=AppTheme.Font("Segoe UI Semibold",25); using var brush=new SolidBrush(AppTheme.Text); using var format=new StringFormat { Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center, FormatFlags=StringFormatFlags.NoWrap };
        g.DrawString($"{ratio*100:0}%",font,brush,rect,format);
    }
}
