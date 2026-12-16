namespace VisualProgrammingProject.Modules.Module4.DTO;

// DTO chỉ chứa dữ liệu; không xử lý giao diện hoặc lưu trữ.
public sealed class UserIdentityDTO
{
    public int UserId { get; set; }
    public int? TenantId { get; set; }
    public string DisplayName { get; set; } = "";
    public UserRole Role { get; set; }

    public UserIdentityDTO() { }

    public UserIdentityDTO(int userId, int? tenantId, string displayName, UserRole role)
    {
        UserId = userId;
        TenantId = tenantId;
        DisplayName = displayName;
        Role = role;
    }

    public UserIdentityDTO Copy()
    {
        return new UserIdentityDTO(UserId, TenantId, DisplayName, Role);
    }
}
