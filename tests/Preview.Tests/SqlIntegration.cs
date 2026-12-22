using VisualProgrammingProject.Services;
using Microsoft.Data.SqlClient;
using VisualProgrammingProject.Preview;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module3.Models;
using System.Text.RegularExpressions;

internal static partial class Program
{
    private static void CheckFinanceGrids(PreviewApplication app)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var shell = new PreviewShell(app);
                shell.StartPosition = FormStartPosition.Manual;
                shell.Location = new Point(-20000, -20000);
                shell.Show();
                foreach (var route in new[] { "invoices", "payments" })
                {
                    shell.Navigate(route);
                    var timeout = System.Diagnostics.Stopwatch.StartNew();
                    while (timeout.ElapsedMilliseconds < 5000)
                    {
                        Application.DoEvents();
                        if (Descendants(shell).OfType<DataGridView>().Any(g => g.Visible && g.Rows.Count == 1)) break;
                        Thread.Sleep(20);
                    }
                    Check(Descendants(shell).OfType<DataGridView>().Any(g => g.Visible && g.Rows.Count == 1),
                        $"SQL {route} grid displays the seeded row on open");
                }
                shell.Navigate("contracts");
                Application.DoEvents();
                Check(Descendants(shell).Any(c => c.Visible && c.Text == "Xuất PDF") &&
                    !Descendants(shell).Any(c => c.Visible && c.Text == "Ký hợp đồng"), "Admin contract toolbar");
                shell.Close();
                Check(app.Store.Login("test","Tenant@123"), "Tenant session for contract screen");
                using var tenantShell = new PreviewShell(app);
                tenantShell.StartPosition = FormStartPosition.Manual;
                tenantShell.Location = new Point(-20000, -20000);
                tenantShell.Show();
                tenantShell.Navigate("contracts");
                Application.DoEvents();
                Check(new[] { "Xuất PDF", "Chi tiết", "Ký hợp đồng" }.All(label =>
                    Descendants(tenantShell).Any(c => c.Visible && c.Text == label)), "Tenant PDF and signing controls");
                tenantShell.Close();
            }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure != null) throw failure;
    }

    private static async Task SqlIntegration()
    {
        var live = PreviewApplication.CreateSql();
        Check(live.Store.UsesSql && live.Store.Accounts.Any(a => a.Active && a.Role=="Admin"),"SQL database readable with active admin");
        string name = "SmartStayTest_" + Guid.NewGuid().ToString("N");
        const string key = "SMARTSTAY_SQL_CONNECTION";
        string? previous = Environment.GetEnvironmentVariable(key);
        var builder = new SqlConnectionStringBuilder(@"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True");
        using var master = new SqlConnection(builder.ConnectionString);
        master.Open();
        new SqlCommand($"CREATE DATABASE [{name}]",master).ExecuteNonQuery();
        try
        {
            builder.InitialCatalog = name;
            Environment.SetEnvironmentVariable(key,builder.ConnectionString);
            using (var db = Database.GetConnection())
            {
                db.Open();
                foreach (string batch in Regex.Split(File.ReadAllText("UpgradeSmartStay.sql"),@"(?im)^GO\s*$"))
                    if (!string.IsNullOrWhiteSpace(batch)) new SqlCommand(batch,db).ExecuteNonQuery();
            }
            Database.EnsureAdmin();
            var app = PreviewApplication.CreateSql();
            var s = app.Store;
            Check(s.Login("admin","Admin@123"),"SQL admin login");
            var user = s.SaveTenant(null,"test","Nguyễn An","Tenant@123");
            int tenant = user.TenantId!.Value;
            var room = s.SaveRoom(null,"A101",2100000,2,false);
            var contract = s.AddContract(tenant,room.Id,DateTime.Today.AddDays(-1),DateTime.Today.AddMonths(6),room.Price);
            s.ExtendContract(contract.Id,DateTime.Today.AddMonths(7));
            s.SaveMachine(null,"Máy giặt 01",false);
            var invoice = await app.Finance.Invoices.CreateAsync(tenant,DateTime.Today.Month,DateTime.Today.Year,room.Price,0,20,3500,0,2,15000,150000,DateTime.Today.AddDays(5),"SQL");
            await app.Finance.Payments.RecordPaymentAsync(invoice.Id,1000000,PaymentMethod.Cash,"Partial");
            await app.Finance.Debt.SendReminderAsync(invoice.Id,"Nhắc thanh toán cá nhân");
            Check((await app.Finance.Invoices.ListAsync(search:"")).Count == 1 &&
                (await app.Finance.Payments.ListAsync(search:"  ")).Count == 1, "Blank searches show all authorized rows");
            Check((await app.Finance.Invoices.ListAsync(search:" A101 ")).Count == 1 &&
                (await app.Finance.Payments.ListAsync(search:"no-match")).Count == 0, "Nonempty searches still filter");
            await app.Community.Access.SetPermissionAsync(tenant,true);
            await app.Community.Notifications.SaveAsync(new NotificationDTO { Title="Thông báo",Content="Kiểm tra SQL" });
            CheckFinanceGrids(app);
            app = PreviewApplication.CreateSql();
            s = app.Store;
            Check(s.Login("test","Tenant@123") && s.Contracts.Single().End==DateTime.Today.AddMonths(7),"Tenant and contract persisted");
            Check((await app.Finance.Invoices.ListAsync()).Single().Id==invoice.Id && (await app.Finance.Debt.ListRemindersAsync()).Count==1,"SQL invoice, payment and reminder");
            Check(ContractDAL.GetDetail(contract.Id,tenant+1) == null,"Other tenant cannot read contract");
            var detail = ContractDAL.GetDetail(contract.Id,tenant)!;
            var pdf = new ContractPdfService();
            var output = Directory.CreateDirectory(Path.Combine("work","pdf-tests",name)).FullName;
            var draft = Path.Combine(output,"draft.pdf");
            pdf.Export(detail,draft);
            Check(File.ReadAllBytes(draft).AsSpan().StartsWith("%PDF-"u8),"Draft PDF");
            var signer = new ContractSignatureService(pdf,null);
            var path = await signer.SignContractAsync(contract.Id,tenant,detail.FullName);
            try
            {
                var signed = ContractDAL.GetDetail(contract.Id,tenant)!;
                var copy = Path.Combine(output,"signed.pdf");
                pdf.Export(signed,copy);
                Check(signed.SignatureStatus=="Signed" && signed.PdfLocalPath==path &&
                    File.ReadAllBytes(path).SequenceEqual(File.ReadAllBytes(copy)), "Signed PDF saved and re-exported unchanged");
                Console.WriteLine(output);
            }
            finally { File.Delete(path); }
            s.JoinQueue();
            s.StartWash(s.Washes.Single().Id,"Nhanh");
            Check(PreviewApplication.CreateSql().Store.Washes.Single().Status=="Đang giặt","Wash persisted");
            s.FinishWash(s.Washes.Single().Id,false);
            var request = await app.Community.Maintenance.CreateAsync(new MaintenanceRequestDTO { Room="A101",Title="Hỏng đèn",Description="Đèn không sáng" });
            var post = await app.Community.LostFound.CreateAsync(new LostFoundItemDTO { Title="Mất chìa khóa",Description="Chìa khóa phòng",Location="Sảnh",Contact="0123456789" });
            Check((await app.Community.Access.SimulateAsync(true)).DoorOpened,"Access granted");
            Check(!(await app.Community.Access.SimulateAsync(false)).DoorOpened,"Fingerprint failure");
            app = PreviewApplication.CreateSql();
            s = app.Store;
            Check(s.Login("admin","Admin@123") && s.Washes.Single().Status=="Hoàn thành","Wash completed");
            Check((await app.Community.Access.GetHistoryAsync()).Count==2,"Access logs persisted");
            await app.Community.Access.SetPermissionAsync(tenant,false);
            await app.Community.Maintenance.ProcessAsync(request.Id,MaintenanceStatus.InProgress,"Đã tiếp nhận");
            await app.Community.LostFound.UpdateStatusAsync(post.Id,LostFoundStatus.Resolved);
            var notice = (await app.Community.Notifications.SearchAsync()).Single();
            notice.Title="Thông báo mới";
            await app.Community.Notifications.SaveAsync(notice);
            Check((await app.Community.Notifications.GetAsync(notice.Id)).Title==notice.Title,"Notice updated");
            await app.Community.Notifications.DeleteAsync(notice.Id);
            Check((await app.Community.Notifications.SearchAsync()).Count==0,"Notice removed");
            Check((await app.Community.Maintenance.GetAsync(request.Id)).Status==MaintenanceStatus.InProgress &&
                (await app.Community.LostFound.GetAsync(post.Id)).Status==LostFoundStatus.Resolved,"Maintenance and lost/found updated");
            Check(s.Login("test","Tenant@123") && !(await app.Community.Access.SimulateAsync(true)).DoorOpened,"Revocation");
        }
        finally
        {
            Environment.SetEnvironmentVariable(key,previous);
            SqlConnection.ClearAllPools();
            new SqlCommand($"DROP DATABASE [{name}]",master).ExecuteNonQuery();
        }
    }
}
