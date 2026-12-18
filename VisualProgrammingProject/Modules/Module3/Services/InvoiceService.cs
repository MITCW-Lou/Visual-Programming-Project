using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module3.Services;

public sealed record InvoiceDraftDefaults(
    TenantRoomInfo Contract,
    int BillingMonth,
    int BillingYear,
    int SuggestedElectricityOld,
    int SuggestedWaterOld,
    DateTime SuggestedDueDate);

public sealed class InvoiceService(
    IInvoiceRepository invoices,
    IPaymentRepository payments,
    ITenantBillingDirectory directory,
    AuthorizationService auth)
{
    public async Task<IReadOnlyList<TenantRoomInfo>> ListContractsAsync(CancellationToken ct = default)
    {
        auth.RequireAdmin();
        return await directory.ListActiveContractsAsync(ct);
    }

    public async Task<InvoiceDraftDefaults> GetDraftDefaultsAsync(int tenantId, CancellationToken ct = default)
    {
        auth.RequireAdmin();
        var contract = await directory.GetByTenantIdAsync(tenantId, ct)
            ?? throw new KeyNotFoundException("Không tìm thấy hợp đồng người thuê.");

        var latest = await invoices.GetLatestForTenantAsync(tenantId, ct);
        var now = DateTime.Today;
        var eOld = latest?.ElectricityNew ?? contract.InitialElectricityIndex;
        var wOld = latest?.WaterNew ?? contract.InitialWaterIndex;
        var dueDate = new DateTime(now.Year, now.Month, Math.Min(10, DateTime.DaysInMonth(now.Year, now.Month)));
        if (dueDate < now) dueDate = now.AddDays(5);

        return new InvoiceDraftDefaults(contract, now.Month, now.Year, eOld, wOld, dueDate);
    }

    public static decimal CalculateTotal(
        decimal roomPrice,
        int electricityOld,
        int electricityNew,
        decimal electricityUnitPrice,
        int waterOld,
        int waterNew,
        decimal waterUnitPrice,
        decimal serviceFee)
    {
        InputRules.NonNegative(roomPrice, "Tiền phòng");
        InputRules.NonNegative(electricityUnitPrice, "Đơn giá điện");
        InputRules.NonNegative(waterUnitPrice, "Đơn giá nước");
        InputRules.NonNegative(serviceFee, "Phí dịch vụ");
        if (electricityOld < 0 || waterOld < 0)
            throw new ArgumentException("Chỉ số điện/nước cũ không được âm.");
        if (electricityNew < electricityOld)
            throw new ArgumentException("Chỉ số điện mới phải lớn hơn hoặc bằng chỉ số điện cũ.");
        if (waterNew < waterOld)
            throw new ArgumentException("Chỉ số nước mới phải lớn hơn hoặc bằng chỉ số nước cũ.");

        var electricityAmount = (electricityNew - electricityOld) * electricityUnitPrice;
        var waterAmount = (waterNew - waterOld) * waterUnitPrice;
        return roomPrice + electricityAmount + waterAmount + serviceFee;
    }

    public async Task<IReadOnlyList<Invoice>> ListAsync(
        int? month = null,
        int? year = null,
        InvoiceStatus? status = null,
        string? search = null,
        CancellationToken ct = default)
    {
        int? tenantFilter = auth.IsAdmin ? null : auth.RequireTenant();
        return await invoices.ListAsync(tenantFilter, month, year, status, search, ct);
    }

    public async Task<Invoice> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await invoices.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy hóa đơn #{id}.");
        if (!auth.IsAdmin && item.TenantId != auth.RequireTenant())
            throw new UnauthorizedAccessException("Bạn không có quyền xem hóa đơn của phòng khác.");
        return item;
    }

    public async Task<(Invoice Invoice, decimal Remaining)> GetOutstandingInvoiceAsync(
        int id, CancellationToken ct = default)
    {
        var invoice = await GetByIdAsync(id, ct);
        var paid = await payments.GetTotalPaidForInvoiceAsync(id, ct);
        return (invoice, Math.Max(0m, invoice.TotalAmount - paid));
    }

    public async Task<Invoice> CreateAsync(
        int tenantId,
        int month,
        int year,
        decimal roomPrice,
        int electricityOld,
        int electricityNew,
        decimal electricityUnitPrice,
        int waterOld,
        int waterNew,
        decimal waterUnitPrice,
        decimal serviceFee,
        DateTime dueDate,
        string? notes,
        CancellationToken ct = default)
    {
        auth.RequireAdmin();
        if (month < 1 || month > 12) throw new ArgumentException("Tháng lập hóa đơn phải từ 1 đến 12.");
        if (year < 2020 || year > 2100) throw new ArgumentException("Năm lập hóa đơn không hợp lệ.");

        var contract = await directory.GetByTenantIdAsync(tenantId, ct)
            ?? throw new KeyNotFoundException("Không tìm thấy thông tin phòng/người thuê.");

        if (await invoices.ExistsForPeriodAsync(tenantId, month, year, null, ct))
            throw new ArgumentException($"Phòng {contract.RoomNumber} đã có hóa đơn cho kỳ {month:D2}/{year}.");

        var total = CalculateTotal(
            roomPrice, electricityOld, electricityNew, electricityUnitPrice,
            waterOld, waterNew, waterUnitPrice, serviceFee);
        var cleanNotes = InputRules.Optional(notes, "Ghi chú", 300);
        var status = dueDate.Date < DateTime.Today ? InvoiceStatus.Overdue : InvoiceStatus.Unpaid;
        var now = DateTimeOffset.Now;

        return await invoices.CreateAsync(new Invoice(
            0, contract.ContractId, contract.TenantId, contract.RoomNumber, contract.TenantName,
            month, year, roomPrice, electricityOld, electricityNew, electricityUnitPrice,
            waterOld, waterNew, waterUnitPrice, serviceFee, total, dueDate.Date,
            status, cleanNotes, auth.Current.UserId, now, now), ct);
    }

    public async Task<Invoice> UpdateAsync(
        int invoiceId,
        decimal roomPrice,
        int electricityOld,
        int electricityNew,
        decimal electricityUnitPrice,
        int waterOld,
        int waterNew,
        decimal waterUnitPrice,
        decimal serviceFee,
        DateTime dueDate,
        string? notes,
        CancellationToken ct = default)
    {
        auth.RequireAdmin();
        var existing = await invoices.GetByIdAsync(invoiceId, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy hóa đơn #{invoiceId}.");

        var newTotal = CalculateTotal(
            roomPrice, electricityOld, electricityNew, electricityUnitPrice,
            waterOld, waterNew, waterUnitPrice, serviceFee);
        var paid = await payments.GetTotalPaidForInvoiceAsync(invoiceId, ct);
        if (newTotal < paid)
            throw new ArgumentException($"Tổng tiền mới ({DisplayText.Currency(newTotal)}) không được nhỏ hơn số tiền khách đã đóng ({DisplayText.Currency(paid)}).");

        var status = ResolveStatus(newTotal, paid, dueDate.Date);
        var cleanNotes = InputRules.Optional(notes, "Ghi chú", 300);

        var updated = existing with
        {
            RoomPrice = roomPrice,
            ElectricityOld = electricityOld,
            ElectricityNew = electricityNew,
            ElectricityUnitPrice = electricityUnitPrice,
            WaterOld = waterOld,
            WaterNew = waterNew,
            WaterUnitPrice = waterUnitPrice,
            ServiceFee = serviceFee,
            TotalAmount = newTotal,
            DueDate = dueDate.Date,
            Status = status,
            Notes = cleanNotes,
            UpdatedAt = DateTimeOffset.Now
        };
        return await invoices.UpdateAsync(updated, ct);
    }

    public async Task DeleteAsync(int invoiceId, CancellationToken ct = default)
    {
        auth.RequireAdmin();
        _ = await invoices.GetByIdAsync(invoiceId, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy hóa đơn #{invoiceId}.");

        var paid = await payments.GetTotalPaidForInvoiceAsync(invoiceId, ct);
        if (paid > 0)
            throw new ArgumentException("Không thể xóa hóa đơn đã phát sinh giao dịch thanh toán.");

        await invoices.DeleteAsync(invoiceId, ct);
    }

    public static InvoiceStatus ResolveStatus(decimal totalAmount, decimal paidAmount, DateTime dueDate)
    {
        if (paidAmount >= totalAmount) return InvoiceStatus.Paid;
        if (dueDate.Date < DateTime.Today) return InvoiceStatus.Overdue;
        if (paidAmount > 0) return InvoiceStatus.Partial;
        return InvoiceStatus.Unpaid;
    }
}
