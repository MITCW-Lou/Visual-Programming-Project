namespace VisualProgrammingProject.Modules.Module4.Models;

public enum UserRole { Admin, Tenant }
public enum NotificationCategory { General, Payment, Maintenance, Security }
public enum MaintenanceStatus { Pending, InProgress, Completed, Rejected }
public enum LostFoundType { Lost, Found }
public enum LostFoundStatus { Open, Resolved, Closed }
public enum AccessResult { Granted, FingerprintFailed, PermissionDenied }

// IDs are provisional integration keys; align their SQL mapping with the shared schema later.
public sealed record UserIdentity(int UserId, int? TenantId, string DisplayName, UserRole Role);
public sealed record Notification(int Id, string Title, string Content,
    NotificationCategory Category, int CreatedByUserId, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
public sealed record MaintenanceRequest(int Id, int TenantId, string Room,
    string Title, string Description, MaintenanceStatus Status, string ProcessingNotes,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
public sealed record LostFoundItem(int Id, int PostedByUserId, int? TenantId,
    string Title, string Description, string Location, string Contact,
    LostFoundType Type, LostFoundStatus Status, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
public sealed record AccessLog(int Id, int UserId, int TenantId,
    DateTimeOffset OccurredAt, AccessResult Result, bool DoorOpened, string Reason);
public sealed record AccessPermission(int TenantId, bool IsGranted, int ChangedByUserId, DateTimeOffset UpdatedAt);
