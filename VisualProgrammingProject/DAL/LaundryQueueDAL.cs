
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VisualProgrammingProject.DAL
{
    public class LaundryQueueDAL
    {
        // Lấy toàn bộ danh sách chờ
        public static DataTable GetAll()
        {
            string sql = @"
                SELECT
                    q.QueueID,
                    q.MachineID,
                    m.MachineName,
                    q.TenantID,
                    q.StartTime,
                    q.EndTime,
                    q.QueueStatus,
                    q.CreatedAt,
                    q.OfferedAt,
                    q.OfferExpiresAt
                FROM LaundryQueue q
                LEFT JOIN WashingMachines m
                    ON q.MachineID = m.MachineID
                WHERE q.QueueStatus IN ('Waiting', 'Offered')
                ORDER BY
                    CASE WHEN q.QueueStatus = 'Offered' THEN 0 ELSE 1 END,
                    q.CreatedAt ASC,
                    q.QueueID ASC";

            return Database.GetData(sql);
        }

        // Lấy danh sách chờ của người thuê
        public static DataTable GetByTenant(int tenantID)
        {
            string sql = @"
                SELECT
                    q.QueueID,
                    q.MachineID,
                    m.MachineName,
                    q.TenantID,
                    q.StartTime,
                    q.EndTime,
                    q.QueueStatus,
                    q.CreatedAt,
                    q.OfferedAt,
                    q.OfferExpiresAt
                FROM LaundryQueue q
                LEFT JOIN WashingMachines m
                    ON q.MachineID = m.MachineID
                WHERE q.TenantID = @TenantID
                    AND q.QueueStatus IN ('Waiting', 'Offered')
                ORDER BY q.CreatedAt ASC, q.QueueID ASC";

            return Database.GetData(
                sql,
                new SqlParameter("@TenantID", tenantID)
            );
        }

        // Đăng ký vào hàng chờ
        public static string JoinQueue(int tenantID)
        {
            if (tenantID <= 0)
                return "Thông tin người thuê không hợp lệ!";

            using SqlConnection conn = Database.GetConnection();
            conn.Open();

            using SqlTransaction transaction =
                conn.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                // Kiểm tra người thuê đã có lượt đặt đang hoạt động chưa
                string checkBooking = @"
                    SELECT COUNT(*)
                    FROM LaundryBookings WITH (UPDLOCK, HOLDLOCK)
                    WHERE TenantID = @TenantID
                        AND BookingStatus IN
                            ('Pending', 'Confirmed', 'InProgress')";

                using SqlCommand cmdBooking =
                    new SqlCommand(checkBooking, conn, transaction);

                cmdBooking.Parameters.AddWithValue("@TenantID", tenantID);

                int activeBooking =
                    Convert.ToInt32(cmdBooking.ExecuteScalar());

                if (activeBooking > 0)
                {
                    transaction.Rollback();
                    return "Bạn đang có một lượt giặt hoạt động!";
                }

                // Kiểm tra người thuê đã có trong hàng chờ chưa
                string checkQueue = @"
                    SELECT COUNT(*)
                    FROM LaundryQueue WITH (UPDLOCK, HOLDLOCK)
                    WHERE TenantID = @TenantID
                        AND QueueStatus IN ('Waiting', 'Offered')";

                using SqlCommand cmdQueue =
                    new SqlCommand(checkQueue, conn, transaction);

                cmdQueue.Parameters.AddWithValue("@TenantID", tenantID);

                int activeQueue =
                    Convert.ToInt32(cmdQueue.ExecuteScalar());

                if (activeQueue > 0)
                {
                    transaction.Rollback();
                    return "Bạn đã có tên trong danh sách chờ!";
                }

                // Thêm người thuê vào cuối hàng chờ
                string insert = @"
                    INSERT INTO LaundryQueue
                    (
                        MachineID,
                        TenantID,
                        StartTime,
                        EndTime,
                        QueueStatus,
                        CreatedAt
                    )
                    VALUES
                    (
                        NULL,
                        @TenantID,
                        SYSDATETIME(),
                        DATEADD(MINUTE, 90, SYSDATETIME()),
                        'Waiting',
                        SYSDATETIME()
                    )";

                using SqlCommand cmdInsert =
                    new SqlCommand(insert, conn, transaction);

                cmdInsert.Parameters.AddWithValue("@TenantID", tenantID);
                cmdInsert.ExecuteNonQuery();

                transaction.Commit();

                // Sau khi đăng ký, thử cấp máy nếu đang có máy trống
                try
                {
                    ProcessQueue();
                }
                catch
                {
                    // Lượt chờ đã được lưu, có thể xử lý lại ở lần tiếp theo
                }

                return "Đăng ký hàng chờ thành công! Hệ thống sẽ thông báo khi đến lượt bạn.";
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                }

                return "Lỗi đăng ký hàng chờ: " + ex.Message;
            }
        }

        // Giữ hàm cũ để tương thích với Form đang sử dụng
        public static string JoinQueue(
            int machineID,
            int tenantID,
            DateTime startTime,
            DateTime endTime)
        {
            return JoinQueue(tenantID);
        }

        // Cấp máy cho người đang chờ theo thứ tự FIFO
        public static int ProcessQueue()
        {
            int offeredCount = 0;

            using SqlConnection conn = Database.GetConnection();
            conn.Open();

            using SqlTransaction transaction =
                conn.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                // Hủy những lượt được mời nhận máy nhưng đã hết hạn
                string expireOffers = @"
                    UPDATE LaundryQueue
                    SET
                        QueueStatus = 'Cancelled',
                        MachineID = NULL
                    WHERE QueueStatus = 'Offered'
                        AND OfferExpiresAt IS NOT NULL
                        AND OfferExpiresAt <= SYSDATETIME()";

                using SqlCommand cmdExpire =
                    new SqlCommand(expireOffers, conn, transaction);

                cmdExpire.ExecuteNonQuery();

                // Loại khỏi hàng chờ những người đã có lượt đặt hoạt động
                string removeInvalid = @"
                    UPDATE q
                    SET
                        q.QueueStatus = 'Cancelled',
                        q.MachineID = NULL
                    FROM LaundryQueue q
                    WHERE q.QueueStatus = 'Waiting'
                        AND EXISTS
                        (
                            SELECT 1
                            FROM LaundryBookings b
                            WHERE b.TenantID = q.TenantID
                                AND b.BookingStatus IN
                                    ('Pending', 'Confirmed', 'InProgress')
                        )";

                using SqlCommand cmdRemove =
                    new SqlCommand(removeInvalid, conn, transaction);

                cmdRemove.ExecuteNonQuery();

                // Tiếp tục cấp máy khi còn người chờ và máy trống
                while (true)
                {
                    int queueID = 0;
                    int tenantID = 0;
                    int machineID = 0;

                    // Lấy người chờ lâu nhất
                    string getNext = @"
                        SELECT TOP 1
                            QueueID,
                            TenantID
                        FROM LaundryQueue WITH (UPDLOCK, HOLDLOCK)
                        WHERE QueueStatus = 'Waiting'
                        ORDER BY CreatedAt ASC, QueueID ASC";

                    using SqlCommand cmdNext =
                        new SqlCommand(getNext, conn, transaction);

                    using SqlDataReader reader = cmdNext.ExecuteReader();

                    if (reader.Read())
                    {
                        queueID = Convert.ToInt32(reader["QueueID"]);
                        tenantID = Convert.ToInt32(reader["TenantID"]);
                    }

                    reader.Close();

                    if (queueID == 0)
                        break;

                    // Tìm máy trống chưa được đặt hoặc cấp cho người khác
                    string getMachine = @"
                        SELECT TOP 1 m.MachineID
                        FROM WashingMachines m WITH (UPDLOCK, HOLDLOCK)
                        WHERE m.Status = 'Available'
                            AND NOT EXISTS
                            (
                                SELECT 1
                                FROM LaundryBookings b
                                WHERE b.MachineID = m.MachineID
                                    AND b.BookingStatus IN
                                        ('Pending', 'Confirmed', 'InProgress')
                            )
                            AND NOT EXISTS
                            (
                                SELECT 1
                                FROM LaundryQueue q
                                WHERE q.MachineID = m.MachineID
                                    AND q.QueueStatus = 'Offered'
                                    AND q.OfferExpiresAt > SYSDATETIME()
                            )
                        ORDER BY m.MachineID ASC";

                    using SqlCommand cmdMachine =
                        new SqlCommand(getMachine, conn, transaction);

                    object machineResult = cmdMachine.ExecuteScalar();

                    if (machineResult == null ||
                        machineResult == DBNull.Value)
                    {
                        break;
                    }

                    machineID = Convert.ToInt32(machineResult);

                    // Cấp máy và cho người thuê 15 phút để đến xác nhận
                    string updateQueue = @"
                        UPDATE LaundryQueue
                        SET
                            MachineID = @MachineID,
                            QueueStatus = 'Offered',
                            OfferedAt = SYSDATETIME(),
                            OfferExpiresAt = DATEADD(MINUTE, 15, SYSDATETIME())
                        WHERE QueueID = @QueueID
                            AND TenantID = @TenantID
                            AND QueueStatus = 'Waiting'";

                    using SqlCommand cmdUpdate =
                        new SqlCommand(updateQueue, conn, transaction);

                    cmdUpdate.Parameters.AddWithValue("@MachineID", machineID);
                    cmdUpdate.Parameters.AddWithValue("@QueueID", queueID);
                    cmdUpdate.Parameters.AddWithValue("@TenantID", tenantID);

                    int updated = cmdUpdate.ExecuteNonQuery();

                    if (updated == 0)
                        continue;

                    // Tạo thông báo khi đến lượt
                    string insertNotification = @"
                        INSERT INTO LaundryNotifications
                        (
                            TenantID,
                            BookingID,
                            SessionID,
                            NotificationType,
                            Message,
                            IsRead,
                            IsPlayed,
                            CreatedAt
                        )
                        VALUES
                        (
                            @TenantID,
                            NULL,
                            NULL,
                            'TURN_AVAILABLE',
                            @Message,
                            0,
                            0,
                            SYSDATETIME()
                        )";

                    using SqlCommand cmdNotification =
                        new SqlCommand(insertNotification, conn, transaction);

                    cmdNotification.Parameters.AddWithValue("@TenantID", tenantID);
                    cmdNotification.Parameters.AddWithValue(
                        "@Message",
                        "Đã đến lượt bạn! Vui lòng đến nhận máy giặt trong vòng 15 phút."
                    );

                    cmdNotification.ExecuteNonQuery();

                    offeredCount++;
                }

                transaction.Commit();

                return offeredCount;
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                }

                throw;
            }
        }

        // Xác nhận người thuê nhận máy được cấp từ hàng chờ
        public static string ConfirmOffer(
            int queueID,
            int tenantID,
            string arrivalCondition)
        {
            if (queueID <= 0 || tenantID <= 0)
                return "Thông tin hàng chờ không hợp lệ!";

            if (arrivalCondition != "READY" &&
                arrivalCondition != "PREVIOUS_WASH_RUNNING")
            {
                return "Tình trạng máy giặt không hợp lệ!";
            }

            using SqlConnection conn = Database.GetConnection();
            conn.Open();

            using SqlTransaction transaction =
                conn.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                int machineID = 0;

                // Kiểm tra lượt được cấp còn hiệu lực không
                string checkOffer = @"
                    SELECT MachineID
                    FROM LaundryQueue WITH (UPDLOCK, HOLDLOCK)
                    WHERE QueueID = @QueueID
                        AND TenantID = @TenantID
                        AND QueueStatus = 'Offered'
                        AND OfferExpiresAt > SYSDATETIME()";

                using SqlCommand cmdCheck =
                    new SqlCommand(checkOffer, conn, transaction);

                cmdCheck.Parameters.AddWithValue("@QueueID", queueID);
                cmdCheck.Parameters.AddWithValue("@TenantID", tenantID);

                object result = cmdCheck.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    transaction.Rollback();
                    return "Lượt nhận máy đã hết hạn hoặc không còn hợp lệ!";
                }

                machineID = Convert.ToInt32(result);

                // Kiểm tra máy vẫn còn sẵn sàng
                string checkMachine = @"
                    SELECT COUNT(*)
                    FROM WashingMachines WITH (UPDLOCK, HOLDLOCK)
                    WHERE MachineID = @MachineID
                        AND Status = 'Available'";

                using SqlCommand cmdMachine =
                    new SqlCommand(checkMachine, conn, transaction);

                cmdMachine.Parameters.AddWithValue("@MachineID", machineID);

                if (Convert.ToInt32(cmdMachine.ExecuteScalar()) == 0)
                {
                    transaction.Rollback();
                    return "Máy giặt hiện không còn sẵn sàng!";
                }

                // Kiểm tra người thuê chưa có lượt đặt khác
                string checkBooking = @"
                    SELECT COUNT(*)
                    FROM LaundryBookings WITH (UPDLOCK, HOLDLOCK)
                    WHERE TenantID = @TenantID
                        AND BookingStatus IN
                            ('Pending', 'Confirmed', 'InProgress')";

                using SqlCommand cmdBooking =
                    new SqlCommand(checkBooking, conn, transaction);

                cmdBooking.Parameters.AddWithValue("@TenantID", tenantID);

                if (Convert.ToInt32(cmdBooking.ExecuteScalar()) > 0)
                {
                    transaction.Rollback();
                    return "Bạn đang có một lượt giặt hoạt động!";
                }

                // Tạo lượt đặt cho người thuê
                string insertBooking = @"
                    INSERT INTO LaundryBookings
                    (
                        MachineID,
                        TenantID,
                        StartTime,
                        EndTime,
                        BookingStatus,
                        ArrivalConfirmedAt,
                        ArrivalCondition
                    )
                    VALUES
                    (
                        @MachineID,
                        @TenantID,
                        SYSDATETIME(),
                        DATEADD(MINUTE, 90, SYSDATETIME()),
                        'Confirmed',
                        SYSDATETIME(),
                        @ArrivalCondition
                    )";

                using SqlCommand cmdInsert =
                    new SqlCommand(insertBooking, conn, transaction);

                cmdInsert.Parameters.AddWithValue("@MachineID", machineID);
                cmdInsert.Parameters.AddWithValue("@TenantID", tenantID);
                cmdInsert.Parameters.AddWithValue(
                    "@ArrivalCondition",
                    arrivalCondition
                );

                cmdInsert.ExecuteNonQuery();

                // Đánh dấu lượt chờ đã được xử lý
                string updateQueue = @"
                    UPDATE LaundryQueue
                    SET QueueStatus = 'Completed'
                    WHERE QueueID = @QueueID
                        AND TenantID = @TenantID
                        AND QueueStatus = 'Offered'";

                using SqlCommand cmdUpdate =
                    new SqlCommand(updateQueue, conn, transaction);

                cmdUpdate.Parameters.AddWithValue("@QueueID", queueID);
                cmdUpdate.Parameters.AddWithValue("@TenantID", tenantID);

                cmdUpdate.ExecuteNonQuery();

                transaction.Commit();

                // Tiếp tục cấp máy cho những người tiếp theo nếu còn máy trống
                try
                {
                    ProcessQueue();
                }
                catch
                {
                    // Có thể xử lý lại hàng chờ ở lần cập nhật tiếp theo
                }

                return "Xác nhận nhận máy thành công!";
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                }

                return "Lỗi xác nhận nhận máy: " + ex.Message;
            }
        }

        // Hủy những lượt được cấp máy đã quá thời hạn
        public static int ExpireOffers()
        {
            string sql = @"
                UPDATE LaundryQueue
                SET
                    QueueStatus = 'Cancelled',
                    MachineID = NULL
                WHERE QueueStatus = 'Offered'
                    AND OfferExpiresAt IS NOT NULL
                    AND OfferExpiresAt <= SYSDATETIME()";

            int result = Database.Execute(sql);

            if (result > 0)
                ProcessQueue();

            return result;
        }

        // Người thuê hủy lượt đang chờ
        public static int Cancel(int queueID, int tenantID)
        {
            string sql = @"
                UPDATE LaundryQueue
                SET
                    QueueStatus = 'Cancelled',
                    MachineID = NULL
                WHERE QueueID = @QueueID
                    AND TenantID = @TenantID
                    AND QueueStatus IN ('Waiting', 'Offered')";

            int result = Database.Execute(
                sql,
                new SqlParameter("@QueueID", queueID),
                new SqlParameter("@TenantID", tenantID)
            );

            if (result > 0)
                ProcessQueue();

            return result;
        }
    }
}
