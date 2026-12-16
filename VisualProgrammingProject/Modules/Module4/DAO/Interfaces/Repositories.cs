using VisualProgrammingProject.Modules.Module4.DTO;

namespace VisualProgrammingProject.Modules.Module4.DAO.Interfaces;

// DAO trả DTO độc lập, tự cấp ID; có thể thay bằng SQL Repository sau này.
// Implementations must report missing updates/deletes and honor cancellation.
public interface INotificationRepository
{
    Task<IReadOnlyList<NotificationDTO>> ListAsync(CancellationToken ct = default);
    Task<NotificationDTO?> GetAsync(int id, CancellationToken ct = default);
    Task<NotificationDTO> AddAsync(NotificationDTO item, CancellationToken ct = default);
    Task UpdateAsync(NotificationDTO item, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
public interface IMaintenanceRepository
{
    Task<IReadOnlyList<MaintenanceRequestDTO>> ListAsync(int? tenantId = null, CancellationToken ct = default);
    Task<MaintenanceRequestDTO?> GetAsync(int id, CancellationToken ct = default);
    Task<MaintenanceRequestDTO> AddAsync(MaintenanceRequestDTO item, CancellationToken ct = default);
    Task UpdateAsync(MaintenanceRequestDTO item, CancellationToken ct = default);
}
public interface ILostFoundRepository
{
    Task<IReadOnlyList<LostFoundItemDTO>> ListAsync(CancellationToken ct = default);
    Task<LostFoundItemDTO?> GetAsync(int id, CancellationToken ct = default);
    Task<LostFoundItemDTO> AddAsync(LostFoundItemDTO item, CancellationToken ct = default);
    Task UpdateAsync(LostFoundItemDTO item, CancellationToken ct = default);
}
public interface IAccessLogRepository
{
    Task<IReadOnlyList<AccessLogDTO>> ListAsync(CancellationToken ct = default);
    Task<AccessLogDTO> AddAsync(AccessLogDTO item, CancellationToken ct = default);
}
public interface IAccessPermissionRepository
{
    Task<AccessPermissionDTO?> GetAsync(int tenantId, CancellationToken ct = default);
    Task SetAsync(AccessPermissionDTO permission, CancellationToken ct = default);
}
