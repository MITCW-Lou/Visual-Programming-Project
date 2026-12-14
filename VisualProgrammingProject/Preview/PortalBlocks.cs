using FontAwesome.Sharp;
using Guna.UI2.WinForms;
using VisualProgrammingProject.Presentation;
namespace VisualProgrammingProject.Preview;

// Presentation-only blocks. All permissions and data still come from existing services.
internal static class PortalBlocks
{
    public static Control Menu(bool admin, Action<string> navigate)
    {
        var items = new List<(string Route, string Title, IconChar Icon)>
        {
            ("contracts", "Hợp đồng của bạn", IconChar.FileContract),
            ("invoices", "Hóa đơn tiền trọ", IconChar.FileInvoiceDollar),
            ("laundry", "Giặt & dịch vụ", IconChar.Shirt),
            ("notifications", "Thông báo", IconChar.Bell),
            ("maintenance", "Yêu cầu bảo trì", IconChar.ScrewdriverWrench),
            ("lostfound", "Đồ thất lạc", IconChar.BoxOpen),
            ("access", "Ra vào • mô phỏng", IconChar.ShieldHalved),
            ("rooms", "Phòng trọ", IconChar.Building),
            ("debt", "Công nợ & nhắc tiền", IconChar.Wallet),
            ("payments", "Lịch sử thanh toán", IconChar.CreditCard)
        };
        if (admin)
        {
            items[0] = ("contracts", "Quản lý hợp đồng", IconChar.FileContract);
            items.Add(("tenants", "Quản lý người thuê", IconChar.Users));
            items.Add(("revenue", "Báo cáo doanh thu", IconChar.ChartLine));
        }
        var grid = new TableLayoutPanel { ColumnCount=4, RowCount=3, Height=342, Margin=new Padding(0,10,0,16) };
        for(int i=0;i<4;i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
        for(int i=0;i<3;i++) grid.RowStyles.Add(new RowStyle(SizeType.Percent,33.333F));
        for(int i=0;i<items.Count;i++)
        {
            var item=items[i];
            var tile=new PortalTile(item.Icon)
            {
                Text=item.Title, AccessibleName=item.Title, Tag=item.Route, Dock=DockStyle.Fill,
                Margin=new Padding(8), BorderRadius=24, FillColor=Color.White,
                BorderColor=AppTheme.Border, BorderThickness=1, ForeColor=AppTheme.Text,
                Font=AppTheme.Font("Segoe UI Semibold",12),
                TextOffset=new Point(0,23), Animated=true, Cursor=Cursors.Hand
            };
            tile.HoverState.FillColor=Color.FromArgb(239,246,255);
            tile.HoverState.BorderColor=AppTheme.Primary;
            tile.Click+=(_,_)=>navigate(item.Route);
            grid.Controls.Add(tile,i%4,i/4);
        }
        return grid;
    }

    public static async Task<Control> TenantSummary(PreviewApplication app, Action<string> navigate)
    {
        int tenant=app.Store.RequireTenant();
        var contract=app.Store.Contracts.Where(c=>c.TenantId==tenant && c.Active && c.Start<=DateTime.Today && c.End>=DateTime.Today).OrderByDescending(c=>c.End).FirstOrDefault();
        var debts=await app.Finance.Debt.ListDebtsAsync();
        var grid=new TableLayoutPanel { ColumnCount=3,RowCount=1,Height=242 };
        for(int i=0;i<3;i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.333F));
        grid.Controls.Add(Info("Không gian của bạn", contract==null ? "Chưa có hợp đồng hiệu lực" : "Phòng "+app.Store.RoomName(contract.RoomId),
            contract==null ? "Liên hệ quản trị viên để được hỗ trợ." : $"Hợp đồng còn {(contract.End-DateTime.Today).Days} ngày\r\nTừ {contract.Start:dd/MM/yyyy} đến {contract.End:dd/MM/yyyy}",
            "Xem hợp đồng",()=>navigate("contracts")),0,0);
        grid.Controls.Add(Info("Thông tin hợp đồng",contract==null ? "Chưa có giá thuê" : AppTheme.Money(contract.Price)+" / tháng",
            "Giá thuê theo hợp đồng đang hiệu lực.\r\nCần gia hạn? Liên hệ quản trị viên.","Chi tiết hợp đồng",()=>navigate("contracts")),1,0);
        decimal remaining=debts.Sum(d=>d.RemainingAmount);
        var due=debts.OrderBy(d=>d.DueDate).FirstOrDefault();
        grid.Controls.Add(Info("Thanh toán tiền trọ",AppTheme.Money(remaining),
            due==null ? "Không có dư nợ từ các hóa đơn đã lập.\r\nChưa có hạn thanh toán tiếp theo." : $"Tổng tiền còn phải thanh toán\r\nHạn gần nhất: {due.DueDate:dd/MM/yyyy}",
            "Xem hóa đơn",()=>navigate("invoices")),2,0);
        return grid;
    }
    private static Control Info(string title,string value,string detail,string action,Action click)
    {
        var card=AppTheme.Card(); card.Dock=DockStyle.Fill; card.Padding=new Padding(22);
        var heading=AppTheme.Label(title,12,AppTheme.Muted); heading.Dock=DockStyle.Top; heading.Height=30;
        var amount=AppTheme.Label(value,18,AppTheme.Text,true); amount.Dock=DockStyle.Top; amount.Height=48;
        var description=AppTheme.Label(detail,11,AppTheme.Muted); description.Dock=DockStyle.Fill; description.TextAlign=ContentAlignment.TopLeft;
        var button=new AppButton { Text=action,Dock=DockStyle.Bottom,Height=42,FillColor=AppTheme.Primary,ForeColor=Color.White,BorderRadius=16 };
        button.Click+=(_,_)=>click(); card.Controls.Add(description);card.Controls.Add(amount);card.Controls.Add(heading);card.Controls.Add(button);
        return card;
    }
}

// Draw the icon independently of the label: Guna normally aligns the image/text as one group.
internal sealed class PortalTile : Guna2Button
{
    private readonly Bitmap glyph;
    public PortalTile(IconChar icon) { glyph = AppTheme.Icon(icon, AppTheme.Primary, 32); }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (glyph != null) e.Graphics.DrawImage(glyph, (ClientSize.Width-32)/2, Math.Max(8,ClientSize.Height/2-34), 32, 32);
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) glyph?.Dispose();
        base.Dispose(disposing);
    }
}
