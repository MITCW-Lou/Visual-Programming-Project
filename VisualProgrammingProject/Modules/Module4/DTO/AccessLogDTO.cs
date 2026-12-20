namespace VisualProgrammingProject.Modules.Module4.DTO;

// DTO chỉ chứa dữ liệu; không xử lý giao diện hoặc lưu trữ.
public sealed class AccessLogDTO
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TenantId { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public AccessResult Result { get; set; }
    public bool DoorOpened { get; set; }
    public string Reason { get; set; } = "";

    public AccessLogDTO() { }

    public AccessLogDTO(int id, int userId, int tenantId, DateTimeOffset occurredAt, AccessResult result, bool doorOpened, string reason)
    {
        Id = id;
        UserId = userId;
        TenantId = tenantId;
        OccurredAt = occurredAt;
        Result = result;
        DoorOpened = doorOpened;
        Reason = reason;
    }

    public AccessLogDTO Copy()
    {
        return new AccessLogDTO(Id, UserId, TenantId, OccurredAt, Result, DoorOpened, Reason);
    }
}
