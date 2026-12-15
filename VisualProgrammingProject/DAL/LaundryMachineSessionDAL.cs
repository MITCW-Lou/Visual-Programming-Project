
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace VisualProgrammingProject.DAL
{
    public class LaundryMachineSessionDAL
    {
        // Lấy danh sách phiên giặt đang hoạt động hoặc đang chờ
        public static DataTable GetActiveSessions()
        {
            string sql = @"
                SELECT
                    s.SessionID,
                    s.BookingID,
                    s.MachineID,
                    m.MachineName,
                    s.TenantID,
                    s.ArrivalTime,
                    s.WashStartTime,
                    s.ExpectedEndTime,
                    s.WashDuration,
                    s.WashMode,
                    s.DoorStatus,
                    s.PowerStatus,
                    s.SessionStatus,
                    s.Note
                FROM LaundryMachineSessions s
                INNER JOIN WashingMachines m
                    ON s.MachineID = m.MachineID
                WHERE s.SessionStatus IN
                    ('InProgress', 'WaitingForPreviousWash')
                ORDER BY s.ArrivalTime ASC";

            return Database.GetData(sql);
        }

        // Lấy danh sách phiên giặt của một người thuê
        public static DataTable GetByTenant(int tenantID)
        {
            string sql = @"
                SELECT
                    s.SessionID,
                    s.BookingID,
                    s.MachineID,
                    m.MachineName,
                    s.ArrivalTime,
                    s.WashStartTime,
                    s.ExpectedEndTime,
                    s.ActualEndTime,
                    s.WashDuration,
                    s.WashMode,
                    s.DoorStatus,
                    s.PowerStatus,
                    s.SessionStatus,
                    s.Note
                FROM LaundryMachineSessions s
                INNER JOIN WashingMachines m
                    ON s.MachineID = m.MachineID
                WHERE s.TenantID = @TenantID
                ORDER BY s.ArrivalTime DESC";

            return Database.GetData(
                sql,
                new SqlParameter("@TenantID", tenantID)
            );
        }

        // Bắt đầu xử lý lượt giặt sau khi xác nhận đã đến máy
        public static string StartWash(
            int bookingID,
            int tenantID,
            string? washMode = null)
        {
            if (bookingID <= 0 || tenantID <= 0)
                return "Thông tin lượt giặt không hợp lệ!";

            using SqlConnection conn = Database.GetConnection();
            conn.Open();

            using SqlTransaction transaction =
                conn.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                string checkBooking = @"
                    SELECT
                        MachineID,
                        ArrivalConfirmedAt,
                        ArrivalCondition
                    FROM LaundryBookings WITH (UPDLOCK, HOLDLOCK)
                    WHERE BookingID = @BookingID
                    AND TenantID = @TenantID
                    AND BookingStatus = 'Confirmed'";

                int machineID = 0;
                string arrivalCondition = "";

                using (SqlCommand cmd = new SqlCommand(
                    checkBooking, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    cmd.Parameters.AddWithValue("@TenantID", tenantID);

                    using SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        machineID = Convert.ToInt32(reader["MachineID"]);

                        if (reader["ArrivalConfirmedAt"] == DBNull.Value)
                            machineID = 0;

                        arrivalCondition =
                            reader["ArrivalCondition"] == DBNull.Value
                            ? ""
                            : Convert.ToString(reader["ArrivalCondition"]) ?? "";
                    }
                }

                if (machineID == 0)
                {
                    transaction.Rollback();
                    return "Lượt đặt chưa xác nhận đến máy hoặc không tồn tại!";
                }

                if (arrivalCondition != "READY" &&
                    arrivalCondition != "PREVIOUS_WASH_RUNNING")
                {
                    transaction.Rollback();
                    return "Chưa xác định được tình trạng máy giặt!";
                }

                bool previousWashRunning =
                    arrivalCondition == "PREVIOUS_WASH_RUNNING";

                WashModeOption? selectedMode = null;

                if (!previousWashRunning)
                {
                    if (string.IsNullOrWhiteSpace(washMode))
                    {
                        transaction.Rollback();
                        return "Vui lòng chọn chế độ giặt trên máy!";
                    }

                    selectedMode =
                        LaundryWashModeDAL.GetMode(machineID, washMode);

                    if (selectedMode == null)
                    {
                        transaction.Rollback();
                        return "Chế độ giặt không được máy hỗ trợ!";
                    }

                    if (selectedMode.DurationMinutes <= 0)
                    {
                        transaction.Rollback();
                        return "Thời lượng chế độ giặt không hợp lệ!";
                    }
                }

                string checkBookingSession = @"
                    SELECT COUNT(*)
                    FROM LaundryMachineSessions WITH (UPDLOCK, HOLDLOCK)
                    WHERE BookingID = @BookingID
                    AND SessionStatus IN
                        ('InProgress', 'WaitingForPreviousWash')";

                using (SqlCommand cmd = new SqlCommand(
                    checkBookingSession, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);

                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        transaction.Rollback();
                        return "Lượt đặt này đã có phiên giặt!";
                    }
                }

                string checkMachine = @"
                    SELECT COUNT(*)
                    FROM WashingMachines WITH (UPDLOCK, HOLDLOCK)
                    WHERE MachineID = @MachineID
                    AND Status <> 'Maintenance'";

                using (SqlCommand cmd = new SqlCommand(
                    checkMachine, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineID);

                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        transaction.Rollback();
                        return "Máy giặt đang bảo trì!";
                    }
                }

                string checkMachineSessions = @"
                    SELECT
                        SUM(CASE
                            WHEN SessionStatus = 'InProgress'
                            THEN 1 ELSE 0
                        END) AS RunningCount,
                        SUM(CASE
                            WHEN SessionStatus = 'WaitingForPreviousWash'
                            THEN 1 ELSE 0
                        END) AS WaitingCount
                    FROM LaundryMachineSessions WITH (UPDLOCK, HOLDLOCK)
                    WHERE MachineID = @MachineID
                    AND SessionStatus IN
                        ('InProgress', 'WaitingForPreviousWash')";

                int runningCount = 0;
                int waitingCount = 0;

                using (SqlCommand cmd = new SqlCommand(
                    checkMachineSessions, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineID);

                    using SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        runningCount = reader["RunningCount"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["RunningCount"]);

                        waitingCount = reader["WaitingCount"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["WaitingCount"]);
                    }
                }

                if (previousWashRunning)
                {
                    if (runningCount != 1 || waitingCount > 0)
                    {
                        transaction.Rollback();
                        return "Không xác nhận được chu trình giặt trước hoặc máy đã có người chờ!";
                    }
                }
                else
                {
                    if (runningCount > 0 || waitingCount > 0)
                    {
                        transaction.Rollback();
                        return "Máy đang có một phiên giặt khác!";
                    }
                }

                int? duration = previousWashRunning
                    ? null
                    : selectedMode!.DurationMinutes;

                string? mode = previousWashRunning
                    ? null
                    : selectedMode!.ModeCode;

                string insertSession = @"
                    INSERT INTO LaundryMachineSessions
                    (
                        BookingID,
                        MachineID,
                        TenantID,
                        ArrivalTime,
                        WashStartTime,
                        ExpectedEndTime,
                        WashDuration,
                        WashMode,
                        DoorStatus,
                        PowerStatus,
                        SessionStatus,
                        Note
                    )
                    VALUES
                    (
                        @BookingID,
                        @MachineID,
                        @TenantID,
                        SYSDATETIME(),
                        CASE
                            WHEN @Waiting = 1 THEN NULL
                            ELSE SYSDATETIME()
                        END,
                        CASE
                            WHEN @Waiting = 1 THEN NULL
                            ELSE DATEADD(MINUTE, @Duration, SYSDATETIME())
                        END,
                        @Duration,
                        @WashMode,
                        'Closed',
                        'On',
                        CASE
                            WHEN @Waiting = 1
                                THEN 'WaitingForPreviousWash'
                            ELSE 'InProgress'
                        END,
                        CASE
                            WHEN @Waiting = 1
                                THEN N'Đang chờ chu trình giặt trước hoàn tất'
                            ELSE N'Phiên giặt đang hoạt động'
                        END
                    )";

                using (SqlCommand cmd = new SqlCommand(
                    insertSession, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    cmd.Parameters.AddWithValue("@MachineID", machineID);
                    cmd.Parameters.AddWithValue("@TenantID", tenantID);
                    cmd.Parameters.AddWithValue("@Waiting", previousWashRunning);

                    cmd.Parameters.Add(
                        new SqlParameter("@Duration", SqlDbType.Int)
                        {
                            Value = (object?)duration ?? DBNull.Value
                        });

                    cmd.Parameters.Add(
                        new SqlParameter("@WashMode", SqlDbType.NVarChar, 100)
                        {
                            Value = (object?)mode ?? DBNull.Value
                        });

                    cmd.ExecuteNonQuery();
                }

                if (!previousWashRunning)
                {
                    string updateBooking = @"
                        UPDATE LaundryBookings
                        SET
                            BookingStatus = 'InProgress',
                            StartTime = SYSDATETIME(),
                            EndTime = DATEADD(MINUTE, @Duration, SYSDATETIME())
                        WHERE BookingID = @BookingID
                        AND TenantID = @TenantID
                        AND BookingStatus = 'Confirmed'";

                    using (SqlCommand cmd = new SqlCommand(
                        updateBooking, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@Duration", duration!.Value);

                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        cmd.Parameters.AddWithValue("@TenantID", tenantID);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            transaction.Rollback();
                            return "Không thể cập nhật lượt đặt!";
                        }
                    }
                }

                string updateMachine = @"
                    UPDATE WashingMachines
                    SET Status = 'InUse'
                    WHERE MachineID = @MachineID
                    AND Status <> 'Maintenance'";

                using (SqlCommand cmd = new SqlCommand(
                    updateMachine, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineID);

                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        transaction.Rollback();
                        return "Không thể cập nhật trạng thái máy giặt!";
                    }
                }

                transaction.Commit();

                if (previousWashRunning)
                {
                    return "Đã xác nhận đến máy. Hệ thống tiếp tục duy trì điện cho chu trình trước. Vui lòng chờ chu trình cũ hoàn tất rồi mới chọn chế độ giặt!";
                }

                return "Đã bắt đầu giặt theo chế độ " +
                       selectedMode!.DisplayName +
                       ". Thời gian mô phỏng theo chế độ máy: " +
                       selectedMode.DurationMinutes +
                       " phút.";
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); }
                catch { }

                return "Lỗi bắt đầu phiên giặt: " + ex.Message;
            }
        }

        // Tiếp tục sau khi chu trình trước kết thúc
        public static string ContinueAfterPreviousWash(
            int sessionID,
            int tenantID,
            string washMode)
        {
            if (sessionID <= 0 || tenantID <= 0)
                return "Thông tin phiên giặt không hợp lệ!";

            if (string.IsNullOrWhiteSpace(washMode))
                return "Vui lòng chọn chế độ giặt!";

            using SqlConnection conn = Database.GetConnection();
            conn.Open();

            using SqlTransaction transaction =
                conn.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                string getSession = @"
                    SELECT
                        BookingID,
                        MachineID
                    FROM LaundryMachineSessions WITH (UPDLOCK, HOLDLOCK)
                    WHERE SessionID = @SessionID
                    AND TenantID = @TenantID
                    AND SessionStatus = 'WaitingForPreviousWash'";

                int bookingID = 0;
                int machineID = 0;

                using (SqlCommand cmd = new SqlCommand(
                    getSession, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@SessionID", sessionID);
                    cmd.Parameters.AddWithValue("@TenantID", tenantID);

                    using SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        bookingID = Convert.ToInt32(reader["BookingID"]);
                        machineID = Convert.ToInt32(reader["MachineID"]);
                    }
                }

                if (bookingID == 0)
                {
                    transaction.Rollback();
                    return "Không tìm thấy phiên đang chờ chu trình trước!";
                }

                string checkBooking = @"
                    SELECT COUNT(*)
                    FROM LaundryBookings WITH (UPDLOCK, HOLDLOCK)
                    WHERE BookingID = @BookingID
                    AND TenantID = @TenantID
                    AND BookingStatus = 'Confirmed'
                    AND ArrivalConfirmedAt IS NOT NULL
                    AND ArrivalCondition = 'PREVIOUS_WASH_RUNNING'";

                using (SqlCommand cmd = new SqlCommand(
                    checkBooking, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    cmd.Parameters.AddWithValue("@TenantID", tenantID);

                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        transaction.Rollback();
                        return "Lượt đặt không còn hợp lệ!";
                    }
                }

                WashModeOption? selectedMode =
                    LaundryWashModeDAL.GetMode(machineID, washMode);

                if (selectedMode == null ||
                    selectedMode.DurationMinutes <= 0)
                {
                    transaction.Rollback();
                    return "Chế độ giặt không được máy hỗ trợ hoặc có thời lượng không hợp lệ!";
                }

                string checkMachine = @"
                    SELECT COUNT(*)
                    FROM WashingMachines WITH (UPDLOCK, HOLDLOCK)
                    WHERE MachineID = @MachineID
                    AND Status <> 'Maintenance'";

                using (SqlCommand cmd = new SqlCommand(
                    checkMachine, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineID);

                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        transaction.Rollback();
                        return "Máy giặt đang bảo trì!";
                    }
                }

                string checkOtherSessions = @"
                    SELECT COUNT(*)
                    FROM LaundryMachineSessions WITH (UPDLOCK, HOLDLOCK)
                    WHERE MachineID = @MachineID
                    AND SessionID <> @SessionID
                    AND SessionStatus IN
                        ('InProgress', 'WaitingForPreviousWash')";

                using (SqlCommand cmd = new SqlCommand(
                    checkOtherSessions, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineID);
                    cmd.Parameters.AddWithValue("@SessionID", sessionID);

                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        transaction.Rollback();
                        return "Chu trình giặt trước chưa hoàn tất hoặc máy vẫn đang có phiên giặt khác. Vui lòng chờ!";
                    }
                }

                string updateSession = @"
                    UPDATE LaundryMachineSessions
                    SET
                        WashMode = @WashMode,
                        WashDuration = @Duration,
                        WashStartTime = SYSDATETIME(),
                        ExpectedEndTime =
                            DATEADD(MINUTE, @Duration, SYSDATETIME()),
                        SessionStatus = 'InProgress',
                        DoorStatus = 'Closed',
                        PowerStatus = 'On',
                        Note = @Note
                    WHERE SessionID = @SessionID
                    AND TenantID = @TenantID
                    AND SessionStatus = 'WaitingForPreviousWash'";

                using (SqlCommand cmd = new SqlCommand(
                    updateSession, conn, transaction))
                {
                    cmd.Parameters.AddWithValue(
                        "@WashMode", selectedMode.ModeCode);

                    cmd.Parameters.AddWithValue(
                        "@Duration", selectedMode.DurationMinutes);

                    cmd.Parameters.AddWithValue(
                        "@Note",
                        "Bắt đầu chế độ " + selectedMode.DisplayName);

                    cmd.Parameters.AddWithValue("@SessionID", sessionID);
                    cmd.Parameters.AddWithValue("@TenantID", tenantID);

                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        transaction.Rollback();
                        return "Không thể bắt đầu chu trình giặt mới!";
                    }
                }

                string updateBooking = @"
                    UPDATE LaundryBookings
                    SET
                        BookingStatus = 'InProgress',
                        StartTime = SYSDATETIME(),
                        EndTime = DATEADD(MINUTE, @Duration, SYSDATETIME())
                    WHERE BookingID = @BookingID
                    AND TenantID = @TenantID
                    AND BookingStatus = 'Confirmed'";

                using (SqlCommand cmd = new SqlCommand(
                    updateBooking, conn, transaction))
                {
                    cmd.Parameters.AddWithValue(
                        "@Duration", selectedMode.DurationMinutes);

                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    cmd.Parameters.AddWithValue("@TenantID", tenantID);

                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        transaction.Rollback();
                        return "Không thể cập nhật lượt đặt!";
                    }
                }

                string updateMachine = @"
                    UPDATE WashingMachines
                    SET Status = 'InUse'
                    WHERE MachineID = @MachineID
                    AND Status <> 'Maintenance'";

                using (SqlCommand cmd = new SqlCommand(
                    updateMachine, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineID);

                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        transaction.Rollback();
                        return "Không thể cập nhật trạng thái máy giặt!";
                    }
                }

                transaction.Commit();

                return "Đã bắt đầu chế độ " +
                       selectedMode.DisplayName +
                       ". Thời gian mô phỏng theo chế độ máy: " +
                       selectedMode.DurationMinutes +
                       " phút.";
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); }
                catch { }

                return "Lỗi tiếp tục phiên giặt: " + ex.Message;
            }
        }

        // Hoàn tất phiên giặt khi đã đến thời gian dự kiến
        public static string CompleteWash(int sessionID, int tenantID)
        {
            return FinishWash(sessionID, tenantID, false);
        }

        // Người thuê xác nhận trả máy sớm
        public static string ReturnMachineEarly(int sessionID, int tenantID)
        {
            return FinishWash(sessionID, tenantID, true);
        }

        // Xử lý kết thúc phiên giặt
        private static string FinishWash(
            int sessionID,
            int tenantID,
            bool earlyReturn)
        {
            if (sessionID <= 0 || tenantID <= 0)
                return "Thông tin phiên giặt không hợp lệ!";

            int machineID = 0;
            int bookingID = 0;

            using SqlConnection conn = Database.GetConnection();
            conn.Open();

            using SqlTransaction transaction =
                conn.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                string checkSession = @"
                    SELECT
                        BookingID,
                        MachineID
                    FROM LaundryMachineSessions WITH (UPDLOCK, HOLDLOCK)
                    WHERE SessionID = @SessionID
                    AND TenantID = @TenantID
                    AND SessionStatus = 'InProgress'
                    AND
                    (
                        @EarlyReturn = 1
                        OR ExpectedEndTime <= SYSDATETIME()
                    )";

                using (SqlCommand cmd = new SqlCommand(
                    checkSession, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@SessionID", sessionID);
                    cmd.Parameters.AddWithValue("@TenantID", tenantID);
                    cmd.Parameters.AddWithValue("@EarlyReturn", earlyReturn);

                    using SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        bookingID = Convert.ToInt32(reader["BookingID"]);
                        machineID = Convert.ToInt32(reader["MachineID"]);
                    }
                }

                if (machineID == 0)
                {
                    transaction.Rollback();

                    if (earlyReturn)
                        return "Phiên giặt không tồn tại hoặc đã kết thúc!";

                    return "Chưa đến thời gian kết thúc giặt!";
                }

                string note = earlyReturn
                    ? "Người thuê xác nhận trả máy sớm"
                    : "Đã hoàn thành chu trình giặt";

                string updateSession = @"
                    UPDATE LaundryMachineSessions
                    SET
                        ActualEndTime = SYSDATETIME(),
                        DoorStatus = 'Open',
                        PowerStatus = 'Off',
                        SessionStatus = 'Completed',
                        Note = @Note
                    WHERE SessionID = @SessionID
                    AND TenantID = @TenantID
                    AND SessionStatus = 'InProgress'";

                using (SqlCommand cmd = new SqlCommand(
                    updateSession, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@Note", note);
                    cmd.Parameters.AddWithValue("@SessionID", sessionID);
                    cmd.Parameters.AddWithValue("@TenantID", tenantID);

                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        transaction.Rollback();
                        return "Không thể cập nhật phiên giặt!";
                    }
                }

                string updateBooking = @"
                    UPDATE LaundryBookings
                    SET
                        BookingStatus = 'Completed',
                        EndTime = SYSDATETIME()
                    WHERE BookingID = @BookingID
                    AND TenantID = @TenantID
                    AND BookingStatus = 'InProgress'";

                using (SqlCommand cmd = new SqlCommand(
                    updateBooking, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    cmd.Parameters.AddWithValue("@TenantID", tenantID);

                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        transaction.Rollback();
                        return "Không thể hoàn tất lượt đặt!";
                    }
                }

                string insertHistory = @"
                    INSERT INTO LaundryHistory
                    (
                        BookingID,
                        MachineID,
                        TenantID,
                        StartTime,
                        EndTime,
                        Note
                    )
                    SELECT
                        b.BookingID,
                        b.MachineID,
                        b.TenantID,
                        s.WashStartTime,
                        s.ActualEndTime,
                        @Note
                    FROM LaundryBookings b
                    INNER JOIN LaundryMachineSessions s
                        ON b.BookingID = s.BookingID
                    WHERE b.BookingID = @BookingID
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM LaundryHistory h
                        WHERE h.BookingID = b.BookingID
                    )";

                using (SqlCommand cmd = new SqlCommand(
                    insertHistory, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@Note", note);
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    cmd.ExecuteNonQuery();
                }

                string insertNotification = @"
                    INSERT INTO LaundryNotifications
                    (
                        TenantID,
                        BookingID,
                        SessionID,
                        NotificationType,
                        Message
                    )
                    VALUES
                    (
                        @TenantID,
                        @BookingID,
                        @SessionID,
                        'WASH_COMPLETED',
                        N'Giặt xong! Bạn có thể đến lấy đồ.'
                    )";

                using (SqlCommand cmd = new SqlCommand(
                    insertNotification, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@TenantID", tenantID);
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                    cmd.Parameters.AddWithValue("@SessionID", sessionID);
                    cmd.ExecuteNonQuery();
                }

                // Kiểm tra xem còn phiên giặt nào trên máy hay không
                string updateMachine = @"
                    UPDATE WashingMachines
                    SET Status =
                        CASE
                            WHEN EXISTS
                            (
                                SELECT 1
                                FROM LaundryMachineSessions s
                                WHERE s.MachineID = @MachineID
                                AND s.SessionStatus IN
                                    ('InProgress', 'WaitingForPreviousWash')
                            )
                            THEN 'InUse'
                            ELSE 'Available'
                        END
                    WHERE MachineID = @MachineID
                    AND Status <> 'Maintenance'";

                using (SqlCommand cmd = new SqlCommand(
                    updateMachine, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineID);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();

                // Xử lý người tiếp theo trong hàng chờ
                try
                {
                    LaundryQueueDAL.ProcessQueue();
                }
                catch
                {
                    // Có thể xử lý lại ở lần tiếp theo
                }

                return earlyReturn
                    ? "Đã ghi nhận yêu cầu trả máy sớm. Hệ thống mô phỏng việc kết thúc phiên giặt và mở cửa."
                    : "Phiên giặt đã hoàn tất! Bạn có thể đến lấy đồ.";
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); }
                catch { }

                return "Lỗi kết thúc phiên giặt: " + ex.Message;
            }
        }
    }
}
