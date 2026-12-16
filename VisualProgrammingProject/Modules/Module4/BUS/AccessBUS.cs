using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.DAO.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.BUS;

// Simulation only: no biometric data, device SDK, network call or physical door operation.
public sealed class AccessBUS
{
    private readonly IAccessLogRepository logs;
    private readonly IAccessPermissionRepository permissions;
    private readonly AuthorizationBUS auth;
    private readonly IReadOnlyList<UserIdentityDTO> tenantDirectory;

    public AccessBUS(IAccessLogRepository logs, IAccessPermissionRepository permissions,
    AuthorizationBUS auth, IReadOnlyList<UserIdentityDTO> tenantDirectory)
    {
        this.logs = logs;
        this.permissions = permissions;
        this.auth = auth;
        this.tenantDirectory = tenantDirectory;
    }

    private readonly SemaphoreSlim gate = new(1, 1);
    public IReadOnlyList<UserIdentityDTO> GetTenants()
    {
        auth.RequireAdmin(); return tenantDirectory.Select(x => x.Copy()).ToArray();
    }
    public async Task<IReadOnlyList<AccessLogDTO>> GetHistoryAsync()
    {
        auth.RequireAdmin();
        return (await logs.ListAsync()).OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.Id).ToArray();
    }
    public Task<AccessPermissionDTO?> GetPermissionAsync(int tenantId)
    {
        if (!auth.IsAdmin && tenantId != auth.RequireTenant()) throw new UnauthorizedAccessException("Bạn chỉ được xem quyền của mình.");
        EnsureTenant(tenantId); return permissions.GetAsync(tenantId);
    }
    public async Task SetPermissionAsync(int tenantId, bool granted)
    {
        auth.RequireAdmin(); EnsureTenant(tenantId);
        int actor = auth.Current.UserId;
        await gate.WaitAsync();
        try { await permissions.SetAsync(new(tenantId, granted, actor, DateTimeOffset.UtcNow)); }
        finally { gate.Release(); }
    }
    public async Task<AccessLogDTO> SimulateAsync(bool fingerprintMatches)
    {
        int tenantId = auth.RequireTenant();
        int userId = auth.Current.UserId;
        EnsureTenant(tenantId);
        await gate.WaitAsync();
        try
        {
            var permission = await permissions.GetAsync(tenantId);
            AccessResult result;
            string reason;
            if (!fingerprintMatches)
            {
                result = AccessResult.FingerprintFailed;
                reason = "Vân tay mô phỏng không khớp: cửa vẫn khóa.";
            }
            else if (permission != null && permission.IsGranted)
            {
                result = AccessResult.Granted;
                reason = "Vân tay mô phỏng khớp, có quyền: cửa mô phỏng mở.";
            }
            else
            {
                result = AccessResult.PermissionDenied;
                reason = "Chưa được cấp hoặc đã bị thu hồi quyền: cửa vẫn khóa.";
            }
            return await logs.AddAsync(new(0, userId, tenantId, DateTimeOffset.UtcNow, result, result == AccessResult.Granted, reason));
        }
        finally { gate.Release(); }
    }
    private void EnsureTenant(int id)
    {
        if (!tenantDirectory.Any(x => x.Role == UserRole.Tenant && x.TenantId == id))
            throw new ArgumentException("Tenant không tồn tại trong danh sách cư dân.");
    }
}
