using VisualProgrammingProject.Modules.Module4.Models;
using VisualProgrammingProject.Modules.Module4.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.Repositories.Mock;

public static class MockSeedData
{
    // Invoke once when creating a new mock session, never in a button handler.
    public static async Task PopulateAsync(INotificationRepository notifications,
        IMaintenanceRepository maintenance, ILostFoundRepository lostFound, IAccessPermissionRepository permissions)
    {
        var now = DateTimeOffset.UtcNow;
        await notifications.AddAsync(new(0, "Chào mừng cư dân", "Vui lòng giữ vệ sinh khu vực sinh hoạt chung.", NotificationCategory.General, 1, now, now));
        await notifications.AddAsync(new(0, "Bảo trì hệ thống điện", "Kiểm tra điện khu vực chung vào sáng thứ Bảy. Đây là dữ liệu mẫu.", NotificationCategory.Maintenance, 1, now, now));
        await maintenance.AddAsync(new(0, 101, "P101", "Vòi nước bị rò", "Vòi nước nhà vệ sinh bị rò ở đầu nối.", MaintenanceStatus.Pending, "", now, now));
        await maintenance.AddAsync(new(0, 102, "P102", "Đèn hành lang hỏng", "Đèn trước cửa phòng không sáng.", MaintenanceStatus.InProgress, "Đã tiếp nhận, chờ thay bóng.", now, now));
        await lostFound.AddAsync(new(0, 2, 101, "Thất lạc chùm chìa khóa", "Móc khóa màu xanh.", "Sân để xe", "Liên hệ phòng P101", LostFoundType.Lost, LostFoundStatus.Open, now, now));
        await lostFound.AddAsync(new(0, 3, 102, "Nhặt được bình nước", "Bình giữ nhiệt màu trắng.", "Phòng sinh hoạt chung", "Liên hệ phòng P102", LostFoundType.Found, LostFoundStatus.Open, now, now));
        await permissions.SetAsync(new(101, true, 1, now));
        await permissions.SetAsync(new(102, false, 1, now));
    }
}
