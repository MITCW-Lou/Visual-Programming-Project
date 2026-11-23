using VisualProgrammingProject.Modules.Module4.Models;

namespace VisualProgrammingProject.Modules.Module4.Helpers;

public static class DisplayText
{
    public static string Label(object value) => value switch
    {
        NotificationCategory.General => "Chung", NotificationCategory.Payment => "Thanh toán",
        NotificationCategory.Maintenance => "Bảo trì", NotificationCategory.Security => "An ninh",
        MaintenanceStatus.Pending => "Chờ tiếp nhận", MaintenanceStatus.InProgress => "Đang xử lý",
        MaintenanceStatus.Completed => "Hoàn thành", MaintenanceStatus.Rejected => "Từ chối",
        LostFoundType.Lost => "Đồ thất lạc", LostFoundType.Found => "Đồ nhặt được",
        LostFoundStatus.Open => "Đang tìm / chờ nhận", LostFoundStatus.Resolved => "Đã tìm thấy / trao trả",
        LostFoundStatus.Closed => "Đã đóng", AccessResult.Granted => "Thành công",
        AccessResult.FingerprintFailed => "Sai vân tay (mô phỏng)", AccessResult.PermissionDenied => "Không có quyền",
        _ => value.ToString() ?? ""
    };
    public static string Date(DateTimeOffset value) => value.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
}
