using VisualProgrammingProject.Modules.Module4.Models;

namespace VisualProgrammingProject.Modules.Module4.Repositories.Interfaces;

// Detached records, generated IDs and async operations allow a SQL implementation later.
// Implementations must report missing updates/deletes and honor cancellation.
public interface INotificationRepository
{
    Task<IReadOnlyList<Notification>> ListAsync(CancellationToken ct = default);
    Task<Notification?> GetAsync(int id, CancellationToken ct = default);
    Task<Notification> AddAsync(Notification item, CancellationToken ct = default);
    Task UpdateAsync(Notification item, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
public interface IMaintenanceRepository
{
    Task<IReadOnlyList<MaintenanceRequest>> ListAsync(int? tenantId = null, CancellationToken ct = default);
    Task<MaintenanceRequest?> GetAsync(int id, CancellationToken ct = default);
    Task<MaintenanceRequest> AddAsync(MaintenanceRequest item, CancellationToken ct = default);
    Task UpdateAsync(MaintenanceRequest item, CancellationToken ct = default);
}
public interface ILostFoundRepository
{
    Task<IReadOnlyList<LostFoundItem>> ListAsync(CancellationToken ct = default);
    Task<LostFoundItem?> GetAsync(int id, CancellationToken ct = default);
    Task<LostFoundItem> AddAsync(LostFoundItem item, CancellationToken ct = default);
    Task UpdateAsync(LostFoundItem item, CancellationToken ct = default);
}
public interface IAccessLogRepository
{
    Task<IReadOnlyList<AccessLog>> ListAsync(CancellationToken ct = default);
    Task<AccessLog> AddAsync(AccessLog item, CancellationToken ct = default);
}
public interface IAccessPermissionRepository
{
    Task<AccessPermission?> GetAsync(int tenantId, CancellationToken ct = default);
    Task SetAsync(AccessPermission permission, CancellationToken ct = default);
}
