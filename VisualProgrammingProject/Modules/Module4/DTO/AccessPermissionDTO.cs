namespace VisualProgrammingProject.Modules.Module4.DTO;

// DTO chỉ chứa dữ liệu; không xử lý giao diện hoặc lưu trữ.
public sealed class AccessPermissionDTO
{
    public int TenantId { get; set; }
    public bool IsGranted { get; set; }
    public int ChangedByUserId { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public AccessPermissionDTO() { }

    public AccessPermissionDTO(int tenantId, bool isGranted, int changedByUserId, DateTimeOffset updatedAt)
    {
        TenantId = tenantId;
        IsGranted = isGranted;
        ChangedByUserId = changedByUserId;
        UpdatedAt = updatedAt;
    }

    public AccessPermissionDTO Copy()
    {
        return new AccessPermissionDTO(TenantId, IsGranted, ChangedByUserId, UpdatedAt);
    }
}
