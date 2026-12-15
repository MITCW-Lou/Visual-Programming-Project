using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module3.Services;

public sealed class DebtService(
    IInvoiceRepository invoices,
    IPaymentRepository payments,
    IPaymentReminderRepository reminders,
    ITenantBillingDirectory directory,
    AuthorizationService auth)
{
    public async Task<IReadOnlyList<DebtItem>> ListDebtsAsync(
        bool onlyOverdue = false,
        string? search = null,
        CancellationToken ct = default)
    {
        int? tenantFilter = auth.IsAdmin ? null : auth.RequireTenant();
        var list = await invoices.ListAsync(tenantFilter, search: search, ct: ct);
        var today = DateTime.Today;
        var result = new List<DebtItem>();

        foreach (var inv in list)
        {
            var paid = await payments.GetTotalPaidForInvoiceAsync(inv.Id, ct);
            var remaining = inv.TotalAmount - paid;
            if (remaining <= 0) continue;

            var daysOverdue = today > inv.DueDate.Date ? (today - inv.DueDate.Date).Days : 0;
            if (onlyOverdue && daysOverdue == 0) continue;

            var effectiveStatus = daysOverdue > 0 ? InvoiceStatus.Overdue : inv.Status;
            result.Add(new DebtItem(
                inv.Id,
                inv.TenantId,
                inv.RoomNumber,
                inv.TenantName,
                $"{inv.BillingMonth:D2}/{inv.BillingYear}",
                inv.TotalAmount,
                paid,
                remaining,
                inv.DueDate,
                daysOverdue,
                effectiveStatus));
        }

        return result
            .OrderByDescending(x => x.DaysOverdue)
            .ThenBy(x => x.DueDate)
            .ToArray();
    }

    public async Task<IReadOnlyList<PaymentReminder>> ListRemindersAsync(CancellationToken ct = default)
    {
        int? tenantFilter = auth.IsAdmin ? null : auth.RequireTenant();
        return await reminders.ListAsync(tenantFilter, ct);
    }

    public async Task<PaymentReminder> SendReminderAsync(
        int invoiceId,
        string? customMessage = null,
        CancellationToken ct = default)
    {
        auth.RequireAdmin();
        var inv = await invoices.GetByIdAsync(invoiceId, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy hóa đơn #{invoiceId}.");

        var paid = await payments.GetTotalPaidForInvoiceAsync(invoiceId, ct);
        var remaining = inv.TotalAmount - paid;
        if (remaining <= 0)
            throw new ArgumentException("Hóa đơn này đã thanh toán đủ, không cần gửi nhắc nợ.");

        var tenant = await directory.GetByTenantIdAsync(inv.TenantId, ct);
        var targetUserId = tenant?.UserId ?? inv.TenantId;
        var overdueDays = (DateTime.Today - inv.DueDate.Date).Days;

        var title = overdueDays > 0
            ? $"Cảnh báo quá hạn thanh toán kỳ {inv.BillingMonth:D2}/{inv.BillingYear}"
            : $"Nhắc đóng tiền phòng kỳ {inv.BillingMonth:D2}/{inv.BillingYear}";

        var defaultMessage = overdueDays > 0
            ? $"Phòng {inv.RoomNumber} còn thiếu {DisplayText.Currency(remaining)} (đã quá hạn {overdueDays} ngày kể từ {inv.DueDate:dd/MM/yyyy}). Vui lòng thanh toán sớm."
            : $"Phòng {inv.RoomNumber} còn {DisplayText.Currency(remaining)} cho kỳ {inv.BillingMonth:D2}/{inv.BillingYear} (hạn {inv.DueDate:dd/MM/yyyy}). Vui lòng nộp đúng hạn.";

        var message = string.IsNullOrWhiteSpace(customMessage)
            ? defaultMessage
            : InputRules.Required(customMessage, "Nội dung nhắc nhở", 400);

        return await reminders.CreateAsync(new PaymentReminder(
            0, inv.Id, inv.TenantId, targetUserId, inv.RoomNumber, inv.TenantName,
            title, message, remaining, inv.DueDate, auth.Current.UserId, DateTimeOffset.Now, false), ct);
    }

    public async Task<int> SendBatchRemindersAsync(int dueWithinDays = 5, CancellationToken ct = default)
    {
        auth.RequireAdmin();
        var debts = await ListDebtsAsync(onlyOverdue: false, ct: ct);
        var cutoff = DateTime.Today.AddDays(dueWithinDays);
        var sentCount = 0;

        foreach (var debt in debts)
        {
            if (debt.DueDate.Date <= cutoff)
            {
                await SendReminderAsync(debt.InvoiceId, null, ct);
                sentCount++;
            }
        }

        return sentCount;
    }

    public async Task MarkReminderAsReadAsync(int reminderId, CancellationToken ct = default)
    {
        var tenantId = auth.RequireTenant();
        await reminders.MarkAsReadAsync(reminderId, tenantId, ct);
    }
}
