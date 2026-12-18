using Guna.UI2.WinForms;
using VisualProgrammingProject.Presentation;
using VisualProgrammingProject.Preview;
internal static partial class Program
{
    private static void InspectModernUi()
    {
        Directory.CreateDirectory("work/ui-redesign/screens");
        using (var shellDesigner = new PreviewShell()) Check(shellDesigner.Controls.Count > 0, "Shell parameterless constructor does not require data/services");
        using (var loginDesigner = new PreviewLoginForm()) Check(loginDesigner.Controls.Count > 0, "Login parameterless constructor does not require data/services");
        using (var dashboardDesigner = new DashboardView()) Check(dashboardDesigner.Controls.Count > 0, "Dashboard designer constructor");
        using (var roomsDesigner = new RoomsView()) Check(roomsDesigner.Controls.Count > 0, "Rooms designer constructor");
        var app = PreviewApplication.CreateAsync().GetAwaiter().GetResult();
        string[] routes = ["dashboard", "rooms", "tenants", "contracts", "laundry", "invoices", "payments", "debt", "revenue", "notifications", "maintenance", "lostfound", "access"];
        foreach (var size in new[] { new Size(1366,768), new Size(1440,900), new Size(1920,1080) })
        {
            app.Store.Login("admin","Admin@123");
            using var shell = new PreviewShell(app) { StartPosition=FormStartPosition.Manual, Location=new Point(-20000,-20000), MinimumSize=size, MaximumSize=size, Size=size };
            shell.Show(); Application.DoEvents();
            Check(shell.Size == size, $"Viewport {size.Width}x{size.Height}");
            foreach(var route in routes)
            {
                shell.Navigate(route); Application.DoEvents();
                var descendants=Descendants(shell).ToArray();
                var active=descendants.OfType<Guna2Button>().Single(b=>b.Name==route);
                Check(active.FillColor==AppTheme.Primary,"Active navigation " + route + " " + size.Width);
                Check(Application.OpenForms.Cast<Form>().All(f=>!f.Modal),"Embedded page, no unexpected modal: "+route);
                foreach(var flow in descendants.OfType<FlowLayoutPanel>().Where(f=>f.Visible && f.Parent is TableLayoutPanel && f.Dock==DockStyle.Fill))
                {
                    var visible=flow.Controls.Cast<Control>().Where(c=>c.Visible).ToArray();
                    Check(visible.All(c=>c.Bottom<=flow.ClientSize.Height),"Toolbar fits: "+route+" "+size.Width);
                }
                SaveFrame(shell,route+"-"+size.Width);
            }
            shell.Navigate("dashboard"); Application.DoEvents();
            var dash=Descendants(shell).OfType<DashboardView>().Single(); dash.AutoScrollPosition=new Point(0,1500); Application.DoEvents(); SaveFrame(shell,"dashboard-bottom-"+size.Width);
            shell.Navigate("rooms"); Application.DoEvents();
            var search=Descendants(shell).OfType<AppTextBox>().Single(t=>t.AccessibleName=="Tìm phòng");
            search.Text="nonexistent-room"; Application.DoEvents();
            Check(Descendants(shell).OfType<Label>().Any(l=>l.Text.Contains("Không tìm thấy phòng phù hợp")),"Room empty state "+size.Width); SaveFrame(shell,"rooms-empty-"+size.Width);
            search.Text="";
            Descendants(shell).OfType<AppButton>().Single(b=>b.Text=="Dạng bảng").PerformClick(); Application.DoEvents();
            Check(Descendants(shell).OfType<DataGridView>().Any(),"Room table toggle "+size.Width); SaveFrame(shell,"rooms-table-"+size.Width);
            shell.Close();
        }
        app.Store.Login("tenant1","Tenant@123");
        using(var shell=new PreviewShell(app) { StartPosition=FormStartPosition.Manual,Location=new Point(-20000,-20000),Size=new Size(1366,768) })
        {
            shell.Show(); Application.DoEvents();
            Check(!Descendants(shell).OfType<Guna2Button>().Any(b=>b.Name is "tenants" or "revenue"),"Tenant navigation hides admin routes");
            foreach(var route in new[]{"dashboard","rooms","access","maintenance","invoices","laundry"}) { shell.Navigate(route); Application.DoEvents(); SaveFrame(shell,"tenant-"+route); }
            shell.Navigate("invoices");
            shell.Size = new Size(1100, 700);
            Application.DoEvents();
            var invoiceGrid = Descendants(shell).OfType<DataGridView>().Single();
            var qrColumn = invoiceGrid.Columns["PaymentQr"] ?? throw new InvalidOperationException("Missing payment QR column.");
            var qrBounds = invoiceGrid.GetColumnDisplayRectangle(qrColumn.Index, false);
            Check(qrBounds.Width == qrColumn.Width && qrBounds.Right <= invoiceGrid.ClientSize.Width,
                "Invoice QR column fits the minimum-size window");
            shell.Size = new Size(1920, 1080);
            Application.DoEvents();
            Check(invoiceGrid.Columns.Cast<DataGridViewColumn>().All(column => column.Visible),
                "Invoice breakdown returns when the window widens");
            shell.Close();
        }
        using(var login=new PreviewLoginForm(app.Store) {StartPosition=FormStartPosition.Manual,Location=new Point(-20000,-20000)})
        {
            login.Show(); Application.DoEvents(); SaveFrame(login,"login");
            var password=Descendants(login).OfType<AppTextBox>().Single(t=>t.AccessibleName=="Mật khẩu");
            var reveal=Descendants(login).OfType<AppButton>().Single(b=>b.Text=="Hiện"); reveal.PerformClick(); Check(!password.UseSystemPasswordChar,"Show password toggle"); reveal.PerformClick(); Check(password.UseSystemPasswordChar,"Hide password toggle"); login.Close();
        }
    }
    private static void SaveFrame(Form form,string name)
    {
        using var bitmap=new Bitmap(form.Width,form.Height); form.DrawToBitmap(bitmap,new Rectangle(Point.Empty,form.Size)); bitmap.Save("work/ui-redesign/screens/"+name+".png");
    }
}
