using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.Models;
using VisualProgrammingProject.Modules.Module4.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.Services;

// Simulation only: no biometric data, device SDK, network call or physical door operation.
public sealed class AccessService(IAccessLogRepository logs, IAccessPermissionRepository permissions,
    AuthorizationService auth, IReadOnlyList<UserIdentity> tenantDirectory)
{
    private readonly SemaphoreSlim gate = new(1, 1);
    public IReadOnlyList<UserIdentity> GetTenants()
    {
        auth.RequireAdmin(); return tenantDirectory.ToArray();
    }
    public async Task<IReadOnlyList<AccessLog>> GetHistoryAsync()
    {
        auth.RequireAdmin();
        return (await logs.ListAsync()).OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.Id).ToArray();
    }
    public Task<AccessPermission?> GetPermissionAsync(int tenantId)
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
    public async Task<AccessLog> SimulateAsync(bool fingerprintMatches)
    {
        int tenantId = auth.RequireTenant();
        int userId = auth.Current.UserId;
        EnsureTenant(tenantId);
        await gate.WaitAsync();
        try
        {
            var permission = await permissions.GetAsync(tenantId);
            var result = !fingerprintMatches ? AccessResult.FingerprintFailed :
                permission?.IsGranted == true ? AccessResult.Granted : AccessResult.PermissionDenied;
            string reason = result switch
            {
                AccessResult.Granted => "Vân tay mô phỏng khớp, có quyền: cửa mô phỏng mở.",
                AccessResult.FingerprintFailed => "Vân tay mô phỏng không khớp: cửa vẫn khóa.",
                _ => "Chưa được cấp hoặc đã bị thu hồi quyền: cửa vẫn khóa."
            };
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
