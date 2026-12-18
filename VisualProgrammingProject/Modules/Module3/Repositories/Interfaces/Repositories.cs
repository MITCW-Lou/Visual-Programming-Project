using VisualProgrammingProject.Modules.Module3.Models;

namespace VisualProgrammingProject.Modules.Module3.Repositories.Interfaces;

public interface ITenantBillingDirectory
{
    Task<IReadOnlyList<TenantRoomInfo>> ListActiveContractsAsync(CancellationToken ct = default);
    Task<TenantRoomInfo?> GetByTenantIdAsync(int tenantId, CancellationToken ct = default);
}

public interface IInvoiceRepository
{
    Task<IReadOnlyList<Invoice>> ListAsync(int? tenantId = null, int? month = null, int? year = null, InvoiceStatus? status = null, string? search = null, CancellationToken ct = default);
    Task<Invoice?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Invoice?> GetLatestForTenantAsync(int tenantId, CancellationToken ct = default);
    Task<bool> ExistsForPeriodAsync(int tenantId, int month, int year, int? excludeInvoiceId = null, CancellationToken ct = default);
    Task<Invoice> CreateAsync(Invoice invoice, CancellationToken ct = default);
    Task<Invoice> UpdateAsync(Invoice invoice, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public interface IPaymentRepository
{
    Task<IReadOnlyList<Payment>> ListAsync(int? tenantId = null, int? invoiceId = null, PaymentMethod? method = null, string? search = null, CancellationToken ct = default);
    Task<decimal> GetTotalPaidForInvoiceAsync(int invoiceId, CancellationToken ct = default);
    Task<Payment> CreateAsync(Payment payment, CancellationToken ct = default);
}

// Lưu khoản thu và cập nhật trạng thái hóa đơn trong cùng giao dịch.
internal interface IAtomicPaymentRepository : IPaymentRepository { }

public interface IPaymentReminderRepository
{
    Task<IReadOnlyList<PaymentReminder>> ListAsync(int? tenantId = null, CancellationToken ct = default);
    Task<PaymentReminder> CreateAsync(PaymentReminder reminder, CancellationToken ct = default);
    Task MarkAsReadAsync(int reminderId, int tenantId, CancellationToken ct = default);
}
