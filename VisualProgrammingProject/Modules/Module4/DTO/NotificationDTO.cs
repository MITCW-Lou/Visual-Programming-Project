namespace VisualProgrammingProject.Modules.Module4.DTO;

// DTO chỉ chứa dữ liệu; không xử lý giao diện hoặc lưu trữ.
public sealed class NotificationDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public NotificationCategory Category { get; set; }
    public int CreatedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public NotificationDTO() { }

    public NotificationDTO(int id, string title, string content, NotificationCategory category, int createdByUserId, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        Id = id;
        Title = title;
        Content = content;
        Category = category;
        CreatedByUserId = createdByUserId;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public NotificationDTO Copy()
    {
        return new NotificationDTO(Id, Title, Content, Category, CreatedByUserId, CreatedAt, UpdatedAt);
    }
}
