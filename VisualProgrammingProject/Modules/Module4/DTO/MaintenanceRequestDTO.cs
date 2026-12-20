namespace VisualProgrammingProject.Modules.Module4.DTO;

// DTO chỉ chứa dữ liệu; không xử lý giao diện hoặc lưu trữ.
public sealed class MaintenanceRequestDTO
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Room { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public MaintenanceStatus Status { get; set; }
    public string ProcessingNotes { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public MaintenanceRequestDTO() { }

    public MaintenanceRequestDTO(int id, int tenantId, string room, string title, string description, MaintenanceStatus status, string processingNotes, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        Id = id;
        TenantId = tenantId;
        Room = room;
        Title = title;
        Description = description;
        Status = status;
        ProcessingNotes = processingNotes;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public MaintenanceRequestDTO Copy()
    {
        return new MaintenanceRequestDTO(Id, TenantId, Room, Title, Description, Status, ProcessingNotes, CreatedAt, UpdatedAt);
    }
}
