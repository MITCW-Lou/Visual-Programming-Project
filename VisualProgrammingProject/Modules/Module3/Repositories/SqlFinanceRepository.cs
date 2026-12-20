using Microsoft.Data.SqlClient;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module3.Repositories;

internal sealed class SqlFinanceRepository : ITenantBillingDirectory, IInvoiceRepository,
    IAtomicPaymentRepository, IPaymentReminderRepository
{
    private const string ContractSelect = """
        SELECT t.TenantID,t.UserID,c.ContractID,t.FullName,r.RoomName,c.RentPrice
        FROM dbo.Tenants t JOIN dbo.Contracts c ON c.TenantID=t.TenantID
        JOIN dbo.Rooms r ON r.RoomID=c.RoomID
        """;

    private const string InvoiceSelect = """
        SELECT i.InvoiceID,i.ContractID,i.TenantID,r.RoomName,t.FullName,
            i.BillingMonth,i.BillingYear,i.RoomPrice,i.ElectricityOld,i.ElectricityNew,
            i.ElectricityUnitPrice,i.WaterOld,i.WaterNew,i.WaterUnitPrice,i.ServiceFee,
            i.TotalAmount,i.DueDate,s.Status,COALESCE(i.Notes,N''),i.CreatedByUserID,i.CreatedAt,i.UpdatedAt
        FROM dbo.Invoices i JOIN dbo.Contracts c ON c.ContractID=i.ContractID
        JOIN dbo.Rooms r ON r.RoomID=c.RoomID JOIN dbo.Tenants t ON t.TenantID=i.TenantID
        OUTER APPLY (SELECT COALESCE(SUM(p.AmountPaid),0) AS Paid FROM dbo.Payments p WHERE p.InvoiceID=i.InvoiceID) p
        CROSS APPLY (VALUES (CASE WHEN p.Paid>=i.TotalAmount THEN N'Paid'
            WHEN i.DueDate<CONVERT(date,GETDATE()) THEN N'Overdue'
            WHEN p.Paid>0 THEN N'Partial' ELSE N'Unpaid' END)) s(Status)
        """;

    public Task<IReadOnlyList<TenantRoomInfo>> ListActiveContractsAsync(CancellationToken ct = default) =>
        ReadAsync(ContractSelect + """

            WHERE c.Status=N'Active' AND CONVERT(date,GETDATE()) BETWEEN c.StartDate AND c.EndDate
            ORDER BY r.RoomName
            """, ReadContract, ct);

    public async Task<TenantRoomInfo?> GetByTenantIdAsync(int tenantId, CancellationToken ct = default) =>
        (await ReadAsync(ContractSelect + """

            WHERE t.TenantID=@Tenant
            ORDER BY CASE WHEN c.Status=N'Active' AND CONVERT(date,GETDATE()) BETWEEN c.StartDate AND c.EndDate
                THEN 0 ELSE 1 END,c.StartDate DESC,c.ContractID DESC
            OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY
            """, ReadContract, ct, ("Tenant", tenantId))).FirstOrDefault();

    private static TenantRoomInfo ReadContract(SqlDataReader r) =>
        new(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetString(3), r.GetString(4), r.GetDecimal(5), 0, 0, 0);

    public Task<IReadOnlyList<Invoice>> ListAsync(int? tenantId = null, int? month = null, int? year = null,
        InvoiceStatus? status = null, string? search = null, CancellationToken ct = default) =>
        ReadAsync(InvoiceSelect + """

            WHERE (@Tenant IS NULL OR i.TenantID=@Tenant) AND (@Month IS NULL OR i.BillingMonth=@Month)
              AND (@Year IS NULL OR i.BillingYear=@Year) AND (@Status IS NULL OR s.Status=@Status)
              AND (@Search IS NULL OR CHARINDEX(@Search,r.RoomName)>0 OR CHARINDEX(@Search,t.FullName)>0
                OR CHARINDEX(@Search,CONCAT(N'HD',FORMAT(i.InvoiceID,'D4')))>0)
            ORDER BY i.BillingYear DESC,i.BillingMonth DESC,i.InvoiceID DESC
            """, ReadInvoice, ct, ("Tenant", tenantId), ("Month", month), ("Year", year),
            ("Status", status?.ToString()), ("Search", string.IsNullOrWhiteSpace(search) ? null : search.Trim()));

    public async Task<Invoice?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await ReadAsync(InvoiceSelect + " WHERE i.InvoiceID=@Id", ReadInvoice, ct, ("Id", id))).FirstOrDefault();

    public async Task<Invoice?> GetLatestForTenantAsync(int tenantId, CancellationToken ct = default) =>
        (await ReadAsync(InvoiceSelect + """

            WHERE i.TenantID=@Tenant ORDER BY i.BillingYear DESC,i.BillingMonth DESC,i.InvoiceID DESC
            OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY
            """, ReadInvoice, ct, ("Tenant", tenantId))).FirstOrDefault();

    public async Task<bool> ExistsForPeriodAsync(int tenantId, int month, int year, int? excludeInvoiceId = null,
        CancellationToken ct = default) =>
        (int)(await ScalarAsync("""
            SELECT COUNT(*) FROM dbo.Invoices WHERE TenantID=@Tenant AND BillingMonth=@Month
              AND BillingYear=@Year AND (@Exclude IS NULL OR InvoiceID<>@Exclude)
            """, ct, ("Tenant", tenantId), ("Month", month), ("Year", year), ("Exclude", excludeInvoiceId)))! > 0;

    private static Invoice ReadInvoice(SqlDataReader r) => new(
        r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetString(3), r.GetString(4),
        r.GetByte(5), r.GetInt16(6), r.GetDecimal(7), r.GetInt32(8), r.GetInt32(9),
        r.GetDecimal(10), r.GetInt32(11), r.GetInt32(12), r.GetDecimal(13), r.GetDecimal(14),
        r.GetDecimal(15), r.GetDateTime(16), Enum.Parse<InvoiceStatus>(r.GetString(17)), r.GetString(18),
        r.GetInt32(19), r.GetDateTimeOffset(20), r.GetDateTimeOffset(21));

    public async Task<Invoice> CreateAsync(Invoice invoice, CancellationToken ct = default)
    {
        var id = (int)(await ScalarAsync("""
            INSERT dbo.Invoices(ContractID,TenantID,BillingMonth,BillingYear,RoomPrice,
                ElectricityOld,ElectricityNew,ElectricityUnitPrice,WaterOld,WaterNew,WaterUnitPrice,
                ServiceFee,TotalAmount,DueDate,Status,Notes,CreatedByUserID,CreatedAt,UpdatedAt)
            OUTPUT INSERTED.InvoiceID
            SELECT @Contract,@Tenant,@Month,@Year,@Room,@EO,@EN,@EU,@WO,@WN,@WU,
                   @Fee,@Total,@Due,@Status,@Notes,@Creator,@Created,@Updated
            FROM dbo.Contracts WHERE ContractID=@Contract AND TenantID=@Tenant AND Status=N'Active'
                AND CONVERT(date,GETDATE()) BETWEEN StartDate AND EndDate;
            IF @@ROWCOUNT=0 THROW 51010,N'Hợp đồng không còn hiệu lực.',1;
            """, ct, InvoiceParameters(invoice)))!;
        return invoice with { Id = id };
    }

    public async Task<Invoice> UpdateAsync(Invoice invoice, CancellationToken ct = default)
    {
        await ScalarAsync("""
            SET XACT_ABORT ON;
            BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WITH (UPDLOCK,HOLDLOCK) WHERE InvoiceID=@Id)
                THROW 51011,N'Không tìm thấy hóa đơn.',1;
            DECLARE @Paid decimal(18,2)=(SELECT COALESCE(SUM(AmountPaid),0) FROM dbo.Payments WHERE InvoiceID=@Id);
            IF @Paid>@Total THROW 51012,N'Tổng hóa đơn nhỏ hơn số tiền đã đóng.',1;
            UPDATE dbo.Invoices SET RoomPrice=@Room,ElectricityOld=@EO,ElectricityNew=@EN,ElectricityUnitPrice=@EU,
                WaterOld=@WO,WaterNew=@WN,WaterUnitPrice=@WU,ServiceFee=@Fee,TotalAmount=@Total,DueDate=@Due,
                Status=CASE WHEN @Paid>=@Total THEN N'Paid' WHEN @Due<CONVERT(date,GETDATE()) THEN N'Overdue'
                    WHEN @Paid>0 THEN N'Partial' ELSE N'Unpaid' END,Notes=@Notes,UpdatedAt=@Updated
            WHERE InvoiceID=@Id;
            COMMIT;
            """, ct, InvoiceParameters(invoice));
        return (await GetByIdAsync(invoice.Id, ct))!;
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default) =>
        _ = await ScalarAsync("""
            SET XACT_ABORT ON;
            BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WITH (UPDLOCK,HOLDLOCK) WHERE InvoiceID=@Id)
                THROW 51011,N'Không tìm thấy hóa đơn.',1;
            IF EXISTS (SELECT 1 FROM dbo.Payments WHERE InvoiceID=@Id)
                THROW 51013,N'Không thể xóa hóa đơn đã có khoản thu.',1;
            DELETE dbo.PaymentReminders WHERE InvoiceID=@Id;
            DELETE dbo.Invoices WHERE InvoiceID=@Id;
            COMMIT;
            """, ct, ("Id", id));

    private static (string, object?)[] InvoiceParameters(Invoice i) =>
    [
        ("Id", i.Id), ("Contract", i.ContractId), ("Tenant", i.TenantId), ("Month", i.BillingMonth),
        ("Year", i.BillingYear), ("Room", i.RoomPrice), ("EO", i.ElectricityOld), ("EN", i.ElectricityNew),
        ("EU", i.ElectricityUnitPrice), ("WO", i.WaterOld), ("WN", i.WaterNew), ("WU", i.WaterUnitPrice),
        ("Fee", i.ServiceFee), ("Total", i.TotalAmount), ("Due", i.DueDate.Date), ("Status", i.Status.ToString()),
        ("Notes", i.Notes), ("Creator", i.CreatedByUserId), ("Created", i.CreatedAt), ("Updated", i.UpdatedAt)
    ];

    Task<IReadOnlyList<Payment>> IPaymentRepository.ListAsync(int? tenantId, int? invoiceId,
        PaymentMethod? method, string? search, CancellationToken ct) =>
        ReadAsync("""
            SELECT p.PaymentID,p.InvoiceID,p.TenantID,r.RoomName,t.FullName,i.BillingMonth,i.BillingYear,
                p.AmountPaid,p.PaymentDate,p.Method,COALESCE(p.Note,N''),p.RecordedByUserID
            FROM dbo.Payments p JOIN dbo.Invoices i ON i.InvoiceID=p.InvoiceID
            JOIN dbo.Contracts c ON c.ContractID=i.ContractID JOIN dbo.Rooms r ON r.RoomID=c.RoomID
            JOIN dbo.Tenants t ON t.TenantID=p.TenantID
            WHERE (@Tenant IS NULL OR p.TenantID=@Tenant) AND (@Invoice IS NULL OR p.InvoiceID=@Invoice)
              AND (@Method IS NULL OR p.Method=@Method OR (@Method=N'BankTransfer' AND p.Method=N'QR'))
              AND (@Search IS NULL OR CHARINDEX(@Search,r.RoomName)>0 OR CHARINDEX(@Search,t.FullName)>0
                OR CHARINDEX(@Search,CONCAT(N'HD',FORMAT(i.InvoiceID,'D4')))>0
                OR CHARINDEX(@Search,CONCAT(N'GD',FORMAT(p.PaymentID,'D4')))>0)
            ORDER BY p.PaymentDate DESC,p.PaymentID DESC
            """, r => new Payment(r.GetInt32(0),r.GetInt32(1),r.GetInt32(2),r.GetString(3),r.GetString(4),
                r.GetByte(5),r.GetInt16(6),r.GetDecimal(7),r.GetDateTimeOffset(8),
                r.GetString(9) == "Cash" ? PaymentMethod.Cash : PaymentMethod.BankTransfer,r.GetString(10),r.GetInt32(11)),
            ct, ("Tenant", tenantId), ("Invoice", invoiceId), ("Method", method?.ToString()), ("Search", string.IsNullOrWhiteSpace(search) ? null : search.Trim()));

    public async Task<decimal> GetTotalPaidForInvoiceAsync(int invoiceId, CancellationToken ct = default) =>
        (decimal)(await ScalarAsync("SELECT COALESCE(SUM(AmountPaid),0) FROM dbo.Payments WHERE InvoiceID=@Id",
            ct, ("Id", invoiceId)))!;

    public async Task<Payment> CreateAsync(Payment p, CancellationToken ct = default)
    {
        var id = (int)(await ScalarAsync("""
            SET XACT_ABORT ON;
            BEGIN TRAN;
            DECLARE @Total decimal(18,2), @Due date;
            SELECT @Total=TotalAmount,@Due=DueDate FROM dbo.Invoices WITH (UPDLOCK,HOLDLOCK)
            WHERE InvoiceID=@Invoice AND TenantID=@Tenant;
            IF @Total IS NULL THROW 51011,N'Không tìm thấy hóa đơn.',1;
            DECLARE @Paid decimal(18,2)=(SELECT COALESCE(SUM(AmountPaid),0) FROM dbo.Payments WHERE InvoiceID=@Invoice);
            IF @Amount<=0 OR @Paid+@Amount>@Total THROW 51014,N'Số tiền đóng vượt số dư hoặc không hợp lệ.',1;
            INSERT dbo.Payments(InvoiceID,TenantID,AmountPaid,PaymentDate,Method,Note,RecordedByUserID)
            VALUES (@Invoice,@Tenant,@Amount,@Date,@Method,@Note,@Recorder);
            DECLARE @Id int=CONVERT(int,SCOPE_IDENTITY());
            UPDATE dbo.Invoices SET Status=CASE WHEN @Paid+@Amount>=@Total THEN N'Paid'
                WHEN @Due<CONVERT(date,GETDATE()) THEN N'Overdue' ELSE N'Partial' END,
                UpdatedAt=SYSDATETIMEOFFSET() WHERE InvoiceID=@Invoice;
            COMMIT;
            SELECT @Id;
            """, ct, ("Invoice",p.InvoiceId), ("Tenant",p.TenantId), ("Amount",p.AmountPaid),
            ("Date",p.PaymentDate), ("Method",p.Method.ToString()), ("Note",p.Note), ("Recorder",p.RecordedByUserId)))!;
        return p with { Id = id };
    }

    Task<IReadOnlyList<PaymentReminder>> IPaymentReminderRepository.ListAsync(int? tenantId, CancellationToken ct) =>
        ReadAsync("""
            SELECT p.ReminderID,p.InvoiceID,p.TenantID,p.UserID,r.RoomName,t.FullName,
                p.Title,p.Message,p.RemainingDebt,p.DueDate,p.SentByUserID,p.SentAt,p.IsRead
            FROM dbo.PaymentReminders p JOIN dbo.Invoices i ON i.InvoiceID=p.InvoiceID
            JOIN dbo.Contracts c ON c.ContractID=i.ContractID JOIN dbo.Rooms r ON r.RoomID=c.RoomID
            JOIN dbo.Tenants t ON t.TenantID=p.TenantID
            WHERE (@Tenant IS NULL OR p.TenantID=@Tenant) ORDER BY p.SentAt DESC,p.ReminderID DESC
            """, r => new PaymentReminder(r.GetInt32(0),r.GetInt32(1),r.GetInt32(2),r.GetInt32(3),
                r.GetString(4),r.GetString(5),r.GetString(6),r.GetString(7),r.GetDecimal(8),
                r.GetDateTime(9),r.GetInt32(10),r.GetDateTimeOffset(11),r.GetBoolean(12)), ct, ("Tenant", tenantId));

    public async Task<PaymentReminder> CreateAsync(PaymentReminder p, CancellationToken ct = default)
    {
        var id = (int)(await ScalarAsync("""
            INSERT dbo.PaymentReminders(InvoiceID,TenantID,UserID,Title,Message,RemainingDebt,DueDate,SentByUserID,SentAt,IsRead)
            OUTPUT INSERTED.ReminderID VALUES (@Invoice,@Tenant,@User,@Title,@Message,@Debt,@Due,@Sender,@Sent,@Read)
            """, ct, ("Invoice",p.InvoiceId), ("Tenant",p.TenantId), ("User",p.UserId), ("Title",p.Title),
            ("Message",p.Message), ("Debt",p.RemainingDebt), ("Due",p.DueDate.Date), ("Sender",p.SentByUserId),
            ("Sent",p.SentAt), ("Read",p.IsRead)))!;
        return p with { Id = id };
    }

    public async Task MarkAsReadAsync(int reminderId, int tenantId, CancellationToken ct = default) =>
        _ = await ScalarAsync("""
            UPDATE dbo.PaymentReminders SET IsRead=1 WHERE ReminderID=@Id AND TenantID=@Tenant;
            IF @@ROWCOUNT=0 THROW 51015,N'Không tìm thấy thông báo của người thuê.',1;
            """, ct, ("Id", reminderId), ("Tenant", tenantId));

    private static async Task<IReadOnlyList<T>> ReadAsync<T>(string sql, Func<SqlDataReader,T> map,
        CancellationToken ct, params (string, object?)[] values)
    {
        await using var connection = Database.GetConnection();
        await connection.OpenAsync(ct);
        await using var command = CreateCommand(connection, sql, values);
        await using var reader = await command.ExecuteReaderAsync(ct);
        var rows = new List<T>();
        while (await reader.ReadAsync(ct))
            rows.Add(map(reader));
        return rows;
    }

    private static async Task<object?> ScalarAsync(string sql, CancellationToken ct, params (string, object?)[] values)
    {
        await using var connection = Database.GetConnection();
        await connection.OpenAsync(ct);
        await using var command = CreateCommand(connection, sql, values);
        return await command.ExecuteScalarAsync(ct);
    }

    private static SqlCommand CreateCommand(SqlConnection connection, string sql, (string, object?)[] values)
    {
        var command = new SqlCommand(sql, connection);
        foreach (var (name, value) in values)
            command.Parameters.AddWithValue("@" + name, value ?? DBNull.Value);
        return command;
    }
}
