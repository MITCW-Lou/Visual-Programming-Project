using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.DAO.Interfaces;
using VisualProgrammingProject.Modules.Module4.DAO.Mock;
using VisualProgrammingProject.Modules.Module4.BUS;

namespace VisualProgrammingProject.Modules.Module4;

// Composition root: substitute repository/context implementations here, not inside Forms/Services.
public sealed class Module4Composition
{
    public AuthorizationBUS Authorization { get; }
    public NotificationBUS Notifications { get; }
    public MaintenanceBUS Maintenance { get; }
    public LostFoundBUS LostFound { get; }
    public AccessBUS Access { get; }
    public Module4Composition(ICurrentUserContext context, INotificationRepository notifications,
        IMaintenanceRepository maintenance, ILostFoundRepository lostFound, IAccessLogRepository logs,
        IAccessPermissionRepository permissions, IReadOnlyList<UserIdentityDTO> tenantDirectory)
    {
        Authorization = new(context);
        Notifications = new(notifications, Authorization);
        Maintenance = new(maintenance, Authorization);
        LostFound = new(lostFound, Authorization);
        Access = new(logs, permissions, Authorization, tenantDirectory);
    }
    public static async Task<Module4Composition> CreateMockAsync(MockCurrentUserContext context)
    {
        var notifications = new MockNotificationRepository();
        var maintenance = new MockMaintenanceRepository();
        var lostFound = new MockLostFoundRepository();
        var permissions = new MockAccessPermissionRepository();
        await MockSeedData.PopulateAsync(notifications, maintenance, lostFound, permissions);
        return new(context, notifications, maintenance, lostFound, new MockAccessLogRepository(), permissions,
            MockCurrentUserContext.Accounts.Where(x => x.Role == UserRole.Tenant).ToArray());
    }
}
