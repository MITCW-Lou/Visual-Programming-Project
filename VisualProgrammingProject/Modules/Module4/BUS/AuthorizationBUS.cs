using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.Helpers;

namespace VisualProgrammingProject.Modules.Module4.BUS;

public sealed class AuthorizationBUS
{
    private readonly ICurrentUserContext context;
    public AuthorizationBUS(ICurrentUserContext context)
    {
        this.context = context;
    }
    public UserIdentityDTO Current => context.Current;
    public bool IsAdmin => Current.Role == UserRole.Admin;
    public void RequireAdmin()
    {
        if (!IsAdmin) throw new UnauthorizedAccessException("Chức năng này chỉ dành cho Admin.");
    }
    public int RequireTenant()
    {
        if (Current.Role != UserRole.Tenant || Current.TenantId is not > 0)
            throw new UnauthorizedAccessException("Hãy chọn tài khoản Tenant để thực hiện chức năng này.");
        return Current.TenantId.Value;
    }
}

