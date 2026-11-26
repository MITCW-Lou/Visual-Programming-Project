using VisualProgrammingProject.Modules.Module3;
using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Services;

var passed = 0;
var failed = 0;

async Task Test(string name, Func<Task> body)
{
    try
    {
        await body();
        Console.WriteLine($"[PASS] {name}");
        passed++;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[FAIL] {name}: {ex.Message}");
        failed++;
    }
}

static void AssertTrue(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static async Task AssertThrows<T>(Func<Task> action, string message) where T : Exception
{
    try
    {
        await action();
    }
    catch (T)
    {
        return;
    }
    throw new InvalidOperationException($"Expected {typeof(T).Name}: {message}");
}

await Test("CalculateTotal computes room + electricity + water + service accurately", () =>
{
    var total = InvoiceService.CalculateTotal(
        roomPrice: 3_200_000m,
        electricityOld: 100, electricityNew: 150, electricityUnitPrice: 3_500m,
        waterOld: 20, waterNew: 25, waterUnitPrice: 15_000m,
        serviceFee: 150_000m);

    AssertTrue(total == 3_200_000m + 175_000m + 75_000m + 150_000m, $"Unexpected total: {total}");
    return Task.CompletedTask;
});

await Test("CalculateTotal rejects new utility index lower than old index", async () =>
{
    await AssertThrows<ArgumentException>(() =>
    {
        InvoiceService.CalculateTotal(3_000_000m, 200, 190, 3_500m, 10, 12, 15_000m, 100_000m);
        return Task.CompletedTask;
    }, "Electricity index validation");
});

await Test("Admin can create invoice and prevents duplicate period for same room", async () =>
{
    var ctx = new MockCurrentUserContext();
    var m3 = await Module3Composition.CreateMockAsync(ctx);
    var futureMonth = DateTime.Today.AddMonths(1);

    var created = await m3.Invoices.CreateAsync(
        101, futureMonth.Month, futureMonth.Year,
        3_200_000m, 1325, 1385, 3_500m, 91, 96, 15_000m, 150_000m,
        futureMonth.Date.AddDays(5), "Hóa đơn test");

    AssertTrue(created.TotalAmount == 3_635_000m, $"Total mismatch: {created.TotalAmount}");
    AssertTrue(created.Status == InvoiceStatus.Unpaid, "New future invoice should be Unpaid");

    await AssertThrows<ArgumentException>(() => m3.Invoices.CreateAsync(
        101, futureMonth.Month, futureMonth.Year,
        3_200_000m, 1325, 1385, 3_500m, 91, 96, 15_000m, 150_000m,
        futureMonth.Date.AddDays(5), null), "Duplicate period check");
});

await Test("Partial and full payments update invoice status and remaining debt", async () =>
{
    var ctx = new MockCurrentUserContext();
    var m3 = await Module3Composition.CreateMockAsync(ctx);
    var futureMonth = DateTime.Today.AddMonths(2);

    var inv = await m3.Invoices.CreateAsync(
        103, futureMonth.Month, futureMonth.Year,
        3_000_000m, 700, 720, 3_500m, 50, 52, 15_000m, 120_000m,
        futureMonth.Date.AddDays(10), null); // total = 3,220,000

    await m3.Payments.RecordPaymentAsync(inv.Id, 1_000_000m, PaymentMethod.Cash, "Đợt 1");
    var afterPartial = await m3.Invoices.GetByIdAsync(inv.Id);
    AssertTrue(afterPartial.Status == InvoiceStatus.Partial, $"Expected Partial, got {afterPartial.Status}");

    await AssertThrows<ArgumentException>(() =>
        m3.Payments.RecordPaymentAsync(inv.Id, 2_500_000m, PaymentMethod.Cash, "Vượt nợ"),
        "Overpayment check");

    await m3.Payments.RecordPaymentAsync(inv.Id, 2_220_000m, PaymentMethod.BankTransfer, "Đợt 2");
    var afterFull = await m3.Invoices.GetByIdAsync(inv.Id);
    AssertTrue(afterFull.Status == InvoiceStatus.Paid, $"Expected Paid, got {afterFull.Status}");

    await AssertThrows<ArgumentException>(() => m3.Invoices.DeleteAsync(inv.Id), "Delete paid invoice guard");
});

await Test("Tenant authorization isolates invoices, payments, debts, reminders and blocks revenue", async () =>
{
    var ctx = new MockCurrentUserContext();
    var m3 = await Module3Composition.CreateMockAsync(ctx);

    ctx.SwitchTo(2); // Nguyễn An - P101 (TenantId = 101)
    var myInvoices = await m3.Invoices.ListAsync();
    AssertTrue(myInvoices.Count > 0 && myInvoices.All(x => x.TenantId == 101), "Tenant should only see own invoices");

    var p102Invoices = await Task.Run(async () =>
    {
        ctx.SwitchTo(1);
        var list = await m3.Invoices.ListAsync();
        return list.First(x => x.TenantId == 102);
    });

    ctx.SwitchTo(2);
    await AssertThrows<UnauthorizedAccessException>(() => m3.Invoices.GetByIdAsync(p102Invoices.Id), "Tenant reading P102 invoice");
    await AssertThrows<UnauthorizedAccessException>(() => m3.Revenue.GetReportAsync(DateTime.Today.Year), "Tenant viewing revenue");

    var myReminders = await m3.Debt.ListRemindersAsync();
    AssertTrue(myReminders.Count > 0 && myReminders.All(x => x.TenantId == 101), "Tenant should only see own reminders");
});

await Test("Admin can send payment reminder and generate revenue report", async () =>
{
    var ctx = new MockCurrentUserContext();
    var m3 = await Module3Composition.CreateMockAsync(ctx);

    var debts = await m3.Debt.ListDebtsAsync();
    AssertTrue(debts.Count > 0, "Seed data should include unpaid/partial debts");

    var sent = await m3.Debt.SendReminderAsync(debts[0].InvoiceId, "Nhắc đóng tiền thử nghiệm");
    AssertTrue(sent.RemainingDebt == debts[0].RemainingAmount, "Reminder debt should match remaining debt");

    var report = await m3.Revenue.GetReportAsync(DateTime.Today.Year);
    AssertTrue(report.TotalBilled > 0 && report.TotalCollected > 0, "Revenue report totals should be populated");
    AssertTrue(report.TotalBilled >= report.TotalCollected, "Billed >= collected in seed data");
});

Console.WriteLine($"\nResult: {passed} passed, {failed} failed.");
return failed == 0 ? 0 : 1;
