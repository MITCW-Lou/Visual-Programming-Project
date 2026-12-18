using VisualProgrammingProject.Modules.Module4.Models;
using VisualProgrammingProject.Modules.Module4.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.Repositories.Mock;

// One instance per application session. Records are immutable; callers cannot mutate storage.
internal sealed class MemoryTable<T>(Func<T, int> getId, Func<T, int, T> withId) where T : class
{
    private readonly Dictionary<int, T> rows = [];
    private readonly object gate = new();
    private int nextId;
    public Task<IReadOnlyList<T>> List(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate) return Task.FromResult<IReadOnlyList<T>>(rows.Values.ToArray());
    }
    public Task<T?> Get(int id, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate) return Task.FromResult(rows.GetValueOrDefault(id));
    }
    public Task<T> Add(T item, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
        {
            var saved = withId(item, ++nextId);
            rows.Add(nextId, saved);
            return Task.FromResult(saved);
        }
    }
    public Task Update(T item, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
        {
            if (!rows.ContainsKey(getId(item))) throw new KeyNotFoundException("Dữ liệu không còn tồn tại.");
            rows[getId(item)] = item;
        }
        return Task.CompletedTask;
    }
    public Task Delete(int id, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
            if (!rows.Remove(id)) throw new KeyNotFoundException("Dữ liệu không còn tồn tại.");
        return Task.CompletedTask;
    }
}

public sealed class MockNotificationRepository : INotificationRepository
{
    private readonly MemoryTable<Notification> table = new(x => x.Id, (x, id) => x with { Id = id });
    public Task<IReadOnlyList<Notification>> ListAsync(CancellationToken ct = default) => table.List(ct);
    public Task<Notification?> GetAsync(int id, CancellationToken ct = default) => table.Get(id, ct);
    public Task<Notification> AddAsync(Notification item, CancellationToken ct = default) => table.Add(item, ct);
    public Task UpdateAsync(Notification item, CancellationToken ct = default) => table.Update(item, ct);
    public Task DeleteAsync(int id, CancellationToken ct = default) => table.Delete(id, ct);
}
public sealed class MockMaintenanceRepository : IMaintenanceRepository
{
    private readonly MemoryTable<MaintenanceRequest> table = new(x => x.Id, (x, id) => x with { Id = id });
    public async Task<IReadOnlyList<MaintenanceRequest>> ListAsync(int? tenantId = null, CancellationToken ct = default)
        => (await table.List(ct)).Where(x => tenantId == null || x.TenantId == tenantId).ToArray();
    public Task<MaintenanceRequest?> GetAsync(int id, CancellationToken ct = default) => table.Get(id, ct);
    public Task<MaintenanceRequest> AddAsync(MaintenanceRequest item, CancellationToken ct = default) => table.Add(item, ct);
    public Task UpdateAsync(MaintenanceRequest item, CancellationToken ct = default) => table.Update(item, ct);
}
public sealed class MockLostFoundRepository : ILostFoundRepository
{
    private readonly MemoryTable<LostFoundItem> table = new(x => x.Id, (x, id) => x with { Id = id });
    public Task<IReadOnlyList<LostFoundItem>> ListAsync(CancellationToken ct = default) => table.List(ct);
    public Task<LostFoundItem?> GetAsync(int id, CancellationToken ct = default) => table.Get(id, ct);
    public Task<LostFoundItem> AddAsync(LostFoundItem item, CancellationToken ct = default) => table.Add(item, ct);
    public Task UpdateAsync(LostFoundItem item, CancellationToken ct = default) => table.Update(item, ct);
}
public sealed class MockAccessLogRepository : IAccessLogRepository
{
    private readonly MemoryTable<AccessLog> table = new(x => x.Id, (x, id) => x with { Id = id });
    public Task<IReadOnlyList<AccessLog>> ListAsync(CancellationToken ct = default) => table.List(ct);
    public Task<AccessLog> AddAsync(AccessLog item, CancellationToken ct = default) => table.Add(item, ct);
}
public sealed class MockAccessPermissionRepository : IAccessPermissionRepository
{
    private readonly Dictionary<int, AccessPermission> rows = [];
    private readonly object gate = new();
    public Task<AccessPermission?> GetAsync(int tenantId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate) return Task.FromResult(rows.GetValueOrDefault(tenantId));
    }
    public Task SetAsync(AccessPermission permission, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate) rows[permission.TenantId] = permission;
        return Task.CompletedTask;
    }
}
