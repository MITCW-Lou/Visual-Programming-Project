namespace VisualProgrammingProject.Modules.Module4.DTO;

// DTO chỉ chứa dữ liệu; không xử lý giao diện hoặc lưu trữ.
public sealed class LostFoundItemDTO
{
    public int Id { get; set; }
    public int PostedByUserId { get; set; }
    public int? TenantId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Location { get; set; } = "";
    public string Contact { get; set; } = "";
    public LostFoundType Type { get; set; }
    public LostFoundStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public LostFoundItemDTO() { }

    public LostFoundItemDTO(int id, int postedByUserId, int? tenantId, string title, string description, string location, string contact, LostFoundType type, LostFoundStatus status, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        Id = id;
        PostedByUserId = postedByUserId;
        TenantId = tenantId;
        Title = title;
        Description = description;
        Location = location;
        Contact = contact;
        Type = type;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public LostFoundItemDTO Copy()
    {
        return new LostFoundItemDTO(Id, PostedByUserId, TenantId, Title, Description, Location, Contact, Type, Status, CreatedAt, UpdatedAt);
    }
}
