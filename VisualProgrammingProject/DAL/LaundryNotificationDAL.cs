
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VisualProgrammingProject.DAL
{
    public class LaundryNotificationDAL
    {
        // 1. Lấy tất cả thông báo của người thuê
        public static DataTable GetByTenant(int tenantID)
        {
            string sql = @"
                SELECT
                    NotificationID,
                    TenantID,
                    BookingID,
                    SessionID,
                    NotificationType,
                    Message,
                    IsRead,
                    IsPlayed,
                    CreatedAt
                FROM LaundryNotifications
                WHERE TenantID = @TenantID
                ORDER BY CreatedAt DESC";

            return Database.GetData(
                sql,
                new SqlParameter("@TenantID", tenantID)
            );
        }

        // 2. Lấy các thông báo chưa đọc
        public static DataTable GetUnread(int tenantID)
        {
            string sql = @"
                SELECT
                    NotificationID,
                    NotificationType,
                    Message,
                    CreatedAt
                FROM LaundryNotifications
                WHERE TenantID = @TenantID
                AND IsRead = 0
                ORDER BY CreatedAt ASC";

            return Database.GetData(
                sql,
                new SqlParameter("@TenantID", tenantID)
            );
        }

        // 3. Lấy các thông báo chưa phát âm thanh
        public static DataTable GetUnplayed(int tenantID)
        {
            string sql = @"
                SELECT
                    NotificationID,
                    NotificationType,
                    Message,
                    CreatedAt
                FROM LaundryNotifications
                WHERE TenantID = @TenantID
                AND IsPlayed = 0
                ORDER BY CreatedAt ASC";

            return Database.GetData(
                sql,
                new SqlParameter("@TenantID", tenantID)
            );
        }

        // 4. Tạo thông báo đến lượt nhận máy
        public static int AddTurnAvailable(
            int tenantID,
            int queueID,
            int machineID)
        {
            string sql = @"
                INSERT INTO LaundryNotifications
                (
                    TenantID,
                    NotificationType,
                    Message
                )
                VALUES
                (
                    @TenantID,
                    'TURN_AVAILABLE',
                    @Message
                )";

            return Database.Execute(
                sql,
                new SqlParameter("@TenantID", tenantID),
                new SqlParameter(
                    "@Message",
                    "Đã đến lượt của bạn! Máy giặt số " +
                    machineID +
                    " đang được giữ cho bạn trong 15 phút."
                )
            );
        }

        // 5. Đánh dấu thông báo đã đọc
        public static int MarkAsRead(int notificationID, int tenantID)
        {
            string sql = @"
                UPDATE LaundryNotifications
                SET IsRead = 1
                WHERE NotificationID = @NotificationID
                AND TenantID = @TenantID";

            return Database.Execute(
                sql,
                new SqlParameter("@NotificationID", notificationID),
                new SqlParameter("@TenantID", tenantID)
            );
        }

        // 6. Đánh dấu âm thanh đã phát
        public static int MarkAsPlayed(int notificationID, int tenantID)
        {
            string sql = @"
                UPDATE LaundryNotifications
                SET IsPlayed = 1
                WHERE NotificationID = @NotificationID
                AND TenantID = @TenantID";

            return Database.Execute(
                sql,
                new SqlParameter("@NotificationID", notificationID),
                new SqlParameter("@TenantID", tenantID)
            );
        }

        // 7. Đánh dấu tất cả thông báo đã đọc
        public static int MarkAllAsRead(int tenantID)
        {
            string sql = @"
                UPDATE LaundryNotifications
                SET IsRead = 1
                WHERE TenantID = @TenantID
                AND IsRead = 0";

            return Database.Execute(
                sql,
                new SqlParameter("@TenantID", tenantID)
            );
        }
    }
}
