using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module3.Repositories.Mock;

public sealed class MockTenantBillingDirectory : ITenantBillingDirectory
{
    private readonly List<TenantRoomInfo> items =
    [
        new(101, 2, 1001, "Nguyễn An", "P101", 3_200_000m, 150_000m, 1240, 85),
        new(102, 3, 1002, "Trần Bình", "P102", 3_500_000m, 150_000m, 980, 62),
        new(103, 4, 1003, "Lê Cường", "P103", 3_000_000m, 120_000m, 610, 44)
    ];

    public Task<IReadOnlyList<TenantRoomInfo>> ListActiveContractsAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<TenantRoomInfo>>(items.OrderBy(x => x.RoomNumber).ToArray());

    public Task<TenantRoomInfo?> GetByTenantIdAsync(int tenantId, CancellationToken ct = default)
        => Task.FromResult(items.FirstOrDefault(x => x.TenantId == tenantId));
}

public sealed class MockInvoiceRepository : IInvoiceRepository
{
    private readonly List<Invoice> items = [];
    private int nextId = 1;

    public Task<IReadOnlyList<Invoice>> ListAsync(int? tenantId = null, int? month = null, int? year = null, InvoiceStatus? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = items.AsEnumerable();
        if (tenantId is not null) query = query.Where(x => x.TenantId == tenantId.Value);
        if (month is not null) query = query.Where(x => x.BillingMonth == month.Value);
        if (year is not null) query = query.Where(x => x.BillingYear == year.Value);
        if (status is not null) query = query.Where(x => x.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.RoomNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.TenantName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Notes.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                $"HD{x.Id:D4}".Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        IReadOnlyList<Invoice> result = query
            .OrderByDescending(x => x.BillingYear)
            .ThenByDescending(x => x.BillingMonth)
            .ThenBy(x => x.RoomNumber)
            .ToArray();
        return Task.FromResult(result);
    }

    public Task<Invoice?> GetByIdAsync(int id, CancellationToken ct = default)
        => Task.FromResult(items.FirstOrDefault(x => x.Id == id));

    public Task<Invoice?> GetLatestForTenantAsync(int tenantId, CancellationToken ct = default)
    {
        var latest = items
            .Where(x => x.TenantId == tenantId)
            .OrderByDescending(x => x.BillingYear)
            .ThenByDescending(x => x.BillingMonth)
            .FirstOrDefault();
        return Task.FromResult(latest);
    }

    public Task<bool> ExistsForPeriodAsync(int tenantId, int month, int year, int? excludeInvoiceId = null, CancellationToken ct = default)
        => Task.FromResult(items.Any(x =>
            x.TenantId == tenantId &&
            x.BillingMonth == month &&
            x.BillingYear == year &&
            x.Id != excludeInvoiceId));

    public Task<Invoice> CreateAsync(Invoice invoice, CancellationToken ct = default)
    {
        var created = invoice with { Id = nextId++ };
        items.Add(created);
        return Task.FromResult(created);
    }

    public Task<Invoice> UpdateAsync(Invoice invoice, CancellationToken ct = default)
    {
        var idx = items.FindIndex(x => x.Id == invoice.Id);
        if (idx < 0) throw new KeyNotFoundException($"Không tìm thấy hóa đơn #{invoice.Id}.");
        items[idx] = invoice;
        return Task.FromResult(invoice);
    }

    public Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var removed = items.RemoveAll(x => x.Id == id);
        if (removed == 0) throw new KeyNotFoundException($"Không tìm thấy hóa đơn #{id}.");
        return Task.CompletedTask;
    }
}

public sealed class MockPaymentRepository : IPaymentRepository
{
    private readonly List<Payment> items = [];
    private int nextId = 1;

    public Task<IReadOnlyList<Payment>> ListAsync(int? tenantId = null, int? invoiceId = null, PaymentMethod? method = null, string? search = null, CancellationToken ct = default)
    {
        var query = items.AsEnumerable();
        if (tenantId is not null) query = query.Where(x => x.TenantId == tenantId.Value);
        if (invoiceId is not null) query = query.Where(x => x.InvoiceId == invoiceId.Value);
        if (method is not null) query = query.Where(x => x.Method == method.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.RoomNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.TenantName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Note.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        IReadOnlyList<Payment> result = query
            .OrderByDescending(x => x.PaymentDate)
            .ThenByDescending(x => x.Id)
            .ToArray();
        return Task.FromResult(result);
    }

    public Task<decimal> GetTotalPaidForInvoiceAsync(int invoiceId, CancellationToken ct = default)
        => Task.FromResult(items.Where(x => x.InvoiceId == invoiceId).Sum(x => x.AmountPaid));

    public Task<Payment> CreateAsync(Payment payment, CancellationToken ct = default)
    {
        var created = payment with { Id = nextId++ };
        items.Add(created);
        return Task.FromResult(created);
    }
}

public sealed class MockPaymentReminderRepository : IPaymentReminderRepository
{
    private readonly List<PaymentReminder> items = [];
    private int nextId = 1;

    public Task<IReadOnlyList<PaymentReminder>> ListAsync(int? tenantId = null, CancellationToken ct = default)
    {
        var query = items.AsEnumerable();
        if (tenantId is not null) query = query.Where(x => x.TenantId == tenantId.Value);
        IReadOnlyList<PaymentReminder> result = query.OrderByDescending(x => x.SentAt).ThenByDescending(x => x.Id).ToArray();
        return Task.FromResult(result);
    }

    public Task<PaymentReminder> CreateAsync(PaymentReminder reminder, CancellationToken ct = default)
    {
        var created = reminder with { Id = nextId++ };
        items.Add(created);
        return Task.FromResult(created);
    }

    public Task MarkAsReadAsync(int reminderId, int tenantId, CancellationToken ct = default)
    {
        var idx = items.FindIndex(x => x.Id == reminderId && x.TenantId == tenantId);
        if (idx < 0) throw new KeyNotFoundException("Không tìm thấy thông báo nhắc thanh toán.");
        items[idx] = items[idx] with { IsRead = true };
        return Task.CompletedTask;
    }
}
