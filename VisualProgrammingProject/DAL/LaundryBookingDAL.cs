
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VisualProgrammingProject.DAL
{
    public class LaundryBookingDAL
    {
        private const int ReservationMinutes = 15;
        private const int DefaultWashMinutes = 90;

        // Lấy toàn bộ lịch đặt
        public static DataTable GetAll()
        {
            string sql = @"
                SELECT
                    b.BookingID,
                    b.MachineID,
                    m.MachineName,
                    b.TenantID,
                    b.StartTime,
                    b.EndTime,
                    b.BookingStatus,
                    b.ReservationExpiresAt,
                    b.ArrivalConfirmedAt,
                    b.ArrivalCondition,
                    b.CreatedAt
                FROM LaundryBookings b
                INNER JOIN WashingMachines m
                    ON b.MachineID = m.MachineID
                ORDER BY b.CreatedAt DESC";

            return Database.GetData(sql);
        }

        // Lấy lịch đặt của một người thuê
        public static DataTable GetByTenant(int tenantID)
        {
            string sql = @"
                SELECT
                    b.BookingID,
                    b.MachineID,
                    m.MachineName,
                    b.TenantID,
                    b.StartTime,
                    b.EndTime,
                    b.BookingStatus,
                    b.ReservationExpiresAt,
                    b.ArrivalConfirmedAt,
                    b.ArrivalCondition
                FROM LaundryBookings b
                INNER JOIN WashingMachines m
                    ON b.MachineID = m.MachineID
                WHERE b.TenantID = @TenantID
                ORDER BY b.CreatedAt DESC";

            return Database.GetData(
                sql,
                new SqlParameter("@TenantID", tenantID)
            );
        }

        // Đặt máy trực tiếp và giữ máy trong 15 phút
        public static string ReserveMachine(int machineID, int tenantID)
        {
            if (machineID <= 0 || tenantID <= 0)
                return "Thông tin máy giặt hoặc người thuê không hợp lệ!";

            using SqlConnection conn = Database.GetConnection();
            conn.Open();

            using SqlTransaction transaction =
                conn.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                string checkMachine = @"
                    SELECT COUNT(*)
                    FROM WashingMachines WITH (UPDLOCK, HOLDLOCK)
                    WHERE MachineID = @MachineID
                    AND Status = 'Available'";

                using SqlCommand cmdMachine =
                    new SqlCommand(checkMachine, conn, transaction);

                cmdMachine.Parameters.AddWithValue("@MachineID", machineID);

                int machineExists =
                    Convert.ToInt32(cmdMachine.ExecuteScalar());

                if (machineExists == 0)
                {
                    transaction.Rollback();
                    return "Máy không tồn tại, đang được sử dụng hoặc đang bảo trì!";
                }

                // Kiểm tra người thuê có lượt giặt đang hoạt động không
                string checkTenantBooking = @"
                    SELECT COUNT(*)
                    FROM LaundryBookings WITH (UPDLOCK, HOLDLOCK)
                    WHERE TenantID = @TenantID
                    AND BookingStatus IN
                        ('Pending', 'Confirmed', 'InProgress')";

                using SqlCommand cmdTenantBooking =
                    new SqlCommand(checkTenantBooking, conn, transaction);

                cmdTenantBooking.Parameters.AddWithValue("@TenantID", tenantID);

                int activeBooking =
                    Convert.ToInt32(cmdTenantBooking.ExecuteScalar());

                // Kiểm tra người thuê có đang trong hàng chờ không
                string checkTenantQueue = @"
                    SELECT COUNT(*)
                    FROM LaundryQueue WITH (UPDLOCK, HOLDLOCK)
                    WHERE TenantID = @TenantID
                    AND QueueStatus IN ('Waiting', 'Offered')";

                using SqlCommand cmdTenantQueue =
                    new SqlCommand(checkTenantQueue, conn, transaction);

                cmdTenantQueue.Parameters.AddWithValue("@TenantID", tenantID);

                int activeQueue =
                    Convert.ToInt32(cmdTenantQueue.ExecuteScalar());

                if (activeBooking > 0 || activeQueue > 0)
                {
                    transaction.Rollback();
                    return "Bạn đang có một lượt giặt hoạt động hoặc đang xếp hàng. Hãy hoàn tất lượt hiện tại trước!";
                }

                // Kiểm tra máy có lượt đặt khác không
                string checkConflict = @"
                    SELECT COUNT(*)
                    FROM LaundryBookings WITH (UPDLOCK, HOLDLOCK)
                    WHERE MachineID = @MachineID
                    AND BookingStatus IN
                        ('Pending', 'Confirmed', 'InProgress')";

                using SqlCommand cmdConflict =
                    new SqlCommand(checkConflict, conn, transaction);

                cmdConflict.Parameters.AddWithValue("@MachineID", machineID);

                int conflict =
                    Convert.ToInt32(cmdConflict.ExecuteScalar());

                if (conflict > 0)
                {
                    transaction.Rollback();
                    return "Máy giặt vừa được người khác đặt!";
                }

                // Kiểm tra máy có đang được ưu tiên cho người trong hàng chờ không
                string checkOffered = @"
                    SELECT COUNT(*)
                    FROM LaundryQueue WITH (UPDLOCK, HOLDLOCK)
                    WHERE MachineID = @MachineID
                    AND QueueStatus = 'Offered'
                    AND OfferExpiresAt > SYSDATETIME()";

                using SqlCommand cmdOffered =
                    new SqlCommand(checkOffered, conn, transaction);

                cmdOffered.Parameters.AddWithValue("@MachineID", machineID);

                if (Convert.ToInt32(cmdOffered.ExecuteScalar()) > 0)
                {
                    transaction.Rollback();
                    return "Máy này đang được ưu tiên cho người trong hàng chờ!";
                }

                // Không cho đặt trực tiếp chen ngang hàng chờ
                string checkWaiting = @"
                    SELECT COUNT(*)
                    FROM LaundryQueue WITH (UPDLOCK, HOLDLOCK)
                    WHERE QueueStatus = 'Waiting'";

                using SqlCommand cmdWaiting =
                    new SqlCommand(checkWaiting, conn, transaction);

                int waitingCount =
                    Convert.ToInt32(cmdWaiting.ExecuteScalar());

                if (waitingCount > 0)
                {
                    transaction.Rollback();

                    ProcessQueue();

                    return "Hiện có người đang xếp hàng. Vui lòng đăng ký hàng chờ để được sắp xếp theo thứ tự!";
                }

                // Tạo lượt đặt và giữ máy trong 15 phút
                string insert = @"
                    INSERT INTO LaundryBookings
                    (
                        MachineID,
                        TenantID,
                        StartTime,
                        EndTime,
                        BookingStatus,
                        ReservationExpiresAt
                    )
                    VALUES
                    (
                        @MachineID,
                        @TenantID,
                        SYSDATETIME(),
                        DATEADD(MINUTE, @WashMinutes, SYSDATETIME()),
                        'Pending',
                        DATEADD(MINUTE, @ReserveMinutes, SYSDATETIME())
                    )";

                using SqlCommand cmdInsert =
                    new SqlCommand(insert, conn, transaction);

                cmdInsert.Parameters.AddWithValue("@MachineID", machineID);
                cmdInsert.Parameters.AddWithValue("@TenantID", tenantID);
                cmdInsert.Parameters.AddWithValue("@WashMinutes", DefaultWashMinutes);
                cmdInsert.Parameters.AddWithValue("@ReserveMinutes", ReservationMinutes);

                cmdInsert.ExecuteNonQuery();

                transaction.Commit();

                return "Đặt máy thành công! Bạn có 15 phút để đến máy và xác nhận.";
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

                return "Lỗi đặt máy: " + ex.Message;
            }
        }

        // Giữ hàm cũ để tương thích với Form đang sử dụng
        public static string Book(
            int machineID,
            int tenantID,
            DateTime startTime,
            DateTime endTime)
        {
            return ReserveMachine(machineID, tenantID);
        }

        // Xác nhận người thuê đã đến máy
        public static string ConfirmArrival(
            int bookingID,
            int tenantID,
            string arrivalCondition)
        {
            if (bookingID <= 0 || tenantID <= 0)
                return "Thông tin lượt đặt không hợp lệ!";

            if (arrivalCondition != "READY" &&
                arrivalCondition != "PREVIOUS_WASH_RUNNING")
            {
                return "Tình trạng máy giặt không hợp lệ!";
            }

            string sql = @"
                UPDATE LaundryBookings
                SET
                    ArrivalConfirmedAt = SYSDATETIME(),
                    ArrivalCondition = @ArrivalCondition,
                    BookingStatus = 'Confirmed'
                WHERE BookingID = @BookingID
                    AND TenantID = @TenantID
                    AND BookingStatus = 'Pending'
                    AND ArrivalConfirmedAt IS NULL
                    AND ReservationExpiresAt > SYSDATETIME()";

            int result = Database.Execute(
                sql,
                new SqlParameter("@ArrivalCondition", arrivalCondition),
                new SqlParameter("@BookingID", bookingID),
                new SqlParameter("@TenantID", tenantID)
            );

            if (result > 0)
                return "Xác nhận đến máy thành công!";

            return "Lượt giữ máy đã hết hạn hoặc không tồn tại!";
        }

        // Tự động hủy các lượt đặt hết 15 phút
        public static int ExpireReservations()
        {
            string sql = @"
                UPDATE LaundryBookings
                SET BookingStatus = 'Cancelled'
                WHERE BookingStatus = 'Pending'
                    AND ArrivalConfirmedAt IS NULL
                    AND ReservationExpiresAt IS NOT NULL
                    AND ReservationExpiresAt <= SYSDATETIME()";

            int result = Database.Execute(sql);

            // Sau khi hủy lượt đặt, xử lý người tiếp theo trong hàng chờ
            if (result > 0)
                ProcessQueue();

            return result;
        }

        // Hủy lượt đặt theo yêu cầu người thuê
        public static int Cancel(int bookingID, int tenantID)
        {
            string sql = @"
                UPDATE LaundryBookings
                SET BookingStatus = 'Cancelled'
                WHERE BookingID = @BookingID
                    AND TenantID = @TenantID
                    AND BookingStatus = 'Pending'
                    AND ArrivalConfirmedAt IS NULL";

            int result = Database.Execute(
                sql,
                new SqlParameter("@BookingID", bookingID),
                new SqlParameter("@TenantID", tenantID)
            );

            // Sau khi hủy, xử lý hàng chờ
            if (result > 0)
                ProcessQueue();

            return result;
        }

        // Xử lý cấp máy cho người đang chờ
        private static void ProcessQueue()
        {
            LaundryQueueDAL.ProcessQueue();
        }
    }
}
