using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module3.Services;

public sealed class RevenueService(
    IInvoiceRepository invoices,
    IPaymentRepository payments,
    AuthorizationService auth)
{
    public async Task<RevenueReport> GetReportAsync(int year, int? month = null, CancellationToken ct = default)
    {
        auth.RequireAdmin();
        if (month is < 1 or > 12)
            throw new ArgumentException("Tháng thống kê phải từ 1 đến 12.");

        var yearInvoices = await invoices.ListAsync(year: year, month: month, ct: ct);
        var allPayments = await payments.ListAsync(ct: ct);
        var paymentsByInvoice = allPayments
            .GroupBy(p => p.InvoiceId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.AmountPaid));

        var targetMonths = month is not null
            ? new[] { month.Value }
            : yearInvoices.Select(x => x.BillingMonth).Distinct().OrderBy(x => x).ToArray();

        if (targetMonths.Length == 0 && month is not null)
            targetMonths = [month.Value];

        var breakdown = new List<MonthlyRevenueItem>();
        foreach (var m in targetMonths)
        {
            var monthInvoices = yearInvoices.Where(x => x.BillingMonth == m).ToArray();
            decimal collected = 0;
            var paidCount = 0;

            foreach (var inv in monthInvoices)
            {
                var paid = paymentsByInvoice.GetValueOrDefault(inv.Id, 0m);
                collected += paid;
                if (paid >= inv.TotalAmount) paidCount++;
            }

            var totalBilled = monthInvoices.Sum(x => x.TotalAmount);
            breakdown.Add(new MonthlyRevenueItem(
                m,
                year,
                monthInvoices.Length,
                paidCount,
                monthInvoices.Sum(x => x.RoomPrice),
                monthInvoices.Sum(x => x.ElectricityAmount),
                monthInvoices.Sum(x => x.WaterAmount),
                monthInvoices.Sum(x => x.ServiceFee),
                totalBilled,
                collected,
                Math.Max(0m, totalBilled - collected)));
        }

        var sumBilled = breakdown.Sum(x => x.TotalBilled);
        var sumCollected = breakdown.Sum(x => x.TotalCollected);
        var sumOutstanding = breakdown.Sum(x => x.TotalOutstanding);
        var sumInvoices = breakdown.Sum(x => x.InvoiceCount);
        var sumPaidInvoices = breakdown.Sum(x => x.PaidInvoiceCount);
        var rate = sumBilled > 0 ? Math.Round((double)(sumCollected / sumBilled) * 100, 1) : 0.0;

        return new RevenueReport(
            year,
            month,
            sumInvoices,
            sumPaidInvoices,
            sumInvoices - sumPaidInvoices,
            sumBilled,
            sumCollected,
            sumOutstanding,
            rate,
            breakdown);
    }
}
