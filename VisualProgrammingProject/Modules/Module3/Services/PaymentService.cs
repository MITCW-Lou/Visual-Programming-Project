using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module3.Services;

public sealed class PaymentService(
    IPaymentRepository payments,
    IInvoiceRepository invoices,
    AuthorizationService auth)
{
    public async Task<IReadOnlyList<Payment>> ListAsync(
        int? invoiceId = null,
        PaymentMethod? method = null,
        string? search = null,
        CancellationToken ct = default)
    {
        int? tenantFilter = auth.IsAdmin ? null : auth.RequireTenant();
        return await payments.ListAsync(tenantFilter, invoiceId, method, search, ct);
    }

    public async Task<decimal> GetPaidAmountAsync(int invoiceId, CancellationToken ct = default)
    {
        var invoice = await invoices.GetByIdAsync(invoiceId, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy hóa đơn #{invoiceId}.");
        if (!auth.IsAdmin && invoice.TenantId != auth.RequireTenant())
            throw new UnauthorizedAccessException("Bạn không có quyền xem thông tin thanh toán của phòng khác.");
        return await payments.GetTotalPaidForInvoiceAsync(invoiceId, ct);
    }

    public async Task<IReadOnlyList<Invoice>> ListPayableInvoicesAsync(CancellationToken ct = default)
    {
        auth.RequireAdmin();
        var all = await invoices.ListAsync(ct: ct);
        return all.Where(x => x.Status != InvoiceStatus.Paid).ToArray();
    }

    public async Task<Payment> RecordPaymentAsync(
        int invoiceId,
        decimal amountPaid,
        PaymentMethod method,
        string? note,
        CancellationToken ct = default)
    {
        auth.RequireAdmin();
        InputRules.ValidEnum(method);
        InputRules.Positive(amountPaid, "Số tiền thanh toán");

        var invoice = await invoices.GetByIdAsync(invoiceId, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy hóa đơn #{invoiceId}.");

        var alreadyPaid = await payments.GetTotalPaidForInvoiceAsync(invoiceId, ct);
        var remaining = invoice.TotalAmount - alreadyPaid;
        if (remaining <= 0)
            throw new ArgumentException("Hóa đơn này đã được thanh toán đủ trước đó.");
        if (amountPaid > remaining)
            throw new ArgumentException($"Số tiền thanh toán vượt quá số tiền còn nợ ({DisplayText.Currency(remaining)}).");

        var cleanNote = InputRules.Optional(note, "Ghi chú thanh toán", 300);
        var now = DateTimeOffset.Now;

        var createdPayment = await payments.CreateAsync(new Payment(
            0, invoice.Id, invoice.TenantId, invoice.RoomNumber, invoice.TenantName,
            invoice.BillingMonth, invoice.BillingYear, amountPaid, now, method,
            cleanNote, auth.Current.UserId), ct);

        if (payments is IAtomicPaymentRepository)
            return createdPayment;

        var newPaidTotal = alreadyPaid + amountPaid;
        var nextStatus = InvoiceService.ResolveStatus(invoice.TotalAmount, newPaidTotal, invoice.DueDate);
        await invoices.UpdateAsync(invoice with { Status = nextStatus, UpdatedAt = now }, ct);

        return createdPayment;
    }
}
