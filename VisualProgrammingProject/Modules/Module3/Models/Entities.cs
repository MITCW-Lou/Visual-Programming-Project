namespace VisualProgrammingProject.Modules.Module3.Models;

public enum UserRole
{
    Admin,
    Tenant
}

public enum InvoiceStatus
{
    Unpaid,
    Partial,
    Paid,
    Overdue
}

public enum PaymentMethod
{
    Cash,
    BankTransfer
}

// Khóa định danh tạm thời khớp với Module 4; sau này map trực tiếp với bảng Users/Tenants/Rooms/Contracts của Module 1.
public sealed record UserIdentity(int UserId, int? TenantId, string DisplayName, UserRole Role);

public sealed record TenantRoomInfo(
    int TenantId,
    int UserId,
    int ContractId,
    string TenantName,
    string RoomNumber,
    decimal MonthlyRoomPrice,
    decimal DefaultServiceFee,
    int InitialElectricityIndex,
    int InitialWaterIndex);

public sealed record Invoice(
    int Id,
    int ContractId,
    int TenantId,
    string RoomNumber,
    string TenantName,
    int BillingMonth,
    int BillingYear,
    decimal RoomPrice,
    int ElectricityOld,
    int ElectricityNew,
    decimal ElectricityUnitPrice,
    int WaterOld,
    int WaterNew,
    decimal WaterUnitPrice,
    decimal ServiceFee,
    decimal TotalAmount,
    DateTime DueDate,
    InvoiceStatus Status,
    string Notes,
    int CreatedByUserId,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public int ElectricityUsage => Math.Max(0, ElectricityNew - ElectricityOld);
    public decimal ElectricityAmount => ElectricityUsage * ElectricityUnitPrice;
    public int WaterUsage => Math.Max(0, WaterNew - WaterOld);
    public decimal WaterAmount => WaterUsage * WaterUnitPrice;
}

public sealed record Payment(
    int Id,
    int InvoiceId,
    int TenantId,
    string RoomNumber,
    string TenantName,
    int BillingMonth,
    int BillingYear,
    decimal AmountPaid,
    DateTimeOffset PaymentDate,
    PaymentMethod Method,
    string Note,
    int RecordedByUserId);

public sealed record PaymentReminder(
    int Id,
    int InvoiceId,
    int TenantId,
    int UserId,
    string RoomNumber,
    string TenantName,
    string Title,
    string Message,
    decimal RemainingDebt,
    DateTime DueDate,
    int SentByUserId,
    DateTimeOffset SentAt,
    bool IsRead);

public sealed record DebtItem(
    int InvoiceId,
    int TenantId,
    string RoomNumber,
    string TenantName,
    string PeriodText,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal RemainingAmount,
    DateTime DueDate,
    int DaysOverdue,
    InvoiceStatus Status);

public sealed record MonthlyRevenueItem(
    int Month,
    int Year,
    int InvoiceCount,
    int PaidInvoiceCount,
    decimal RoomRevenue,
    decimal ElectricityRevenue,
    decimal WaterRevenue,
    decimal ServiceRevenue,
    decimal TotalBilled,
    decimal TotalCollected,
    decimal TotalOutstanding);

public sealed record RevenueReport(
    int Year,
    int? Month,
    int TotalInvoices,
    int PaidInvoices,
    int UnpaidOrPartialInvoices,
    decimal TotalBilled,
    decimal TotalCollected,
    decimal TotalOutstanding,
    double CollectionRatePercent,
    IReadOnlyList<MonthlyRevenueItem> MonthlyBreakdown);
