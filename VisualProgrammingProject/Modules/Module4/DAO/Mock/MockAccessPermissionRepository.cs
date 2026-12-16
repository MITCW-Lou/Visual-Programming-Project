using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.DAO.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.DAO.Mock;

public sealed class MockAccessPermissionRepository : IAccessPermissionRepository
{
    private readonly Dictionary<int, AccessPermissionDTO> rows = new Dictionary<int, AccessPermissionDTO>();
    private readonly object gate = new object();
    public Task<AccessPermissionDTO?> GetAsync(int tenantId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
        {
            if (rows.TryGetValue(tenantId, out var row)) return Task.FromResult<AccessPermissionDTO?>(row.Copy());
            return Task.FromResult<AccessPermissionDTO?>(null);
        }
    }
    public Task SetAsync(AccessPermissionDTO permission, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate) rows[permission.TenantId] = permission.Copy();
        return Task.CompletedTask;
    }
}
