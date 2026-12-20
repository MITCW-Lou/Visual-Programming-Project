
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using VisualProgrammingProject.DTO;

namespace VisualProgrammingProject.DAL
{
    public class LaundryHistoryDAL
    {
        // Lấy toàn bộ lịch sử sử dụng máy giặt
        public static List<LaundryHistoryDTO> GetAll()
        {
            string sql = @"
                SELECT
                    h.HistoryID,
                    h.BookingID,
                    h.MachineID,
                    m.MachineName,
                    h.TenantID,
                    h.StartTime,
                    h.EndTime,
                    h.Note
                FROM LaundryHistory h
                INNER JOIN WashingMachines m
                    ON h.MachineID = m.MachineID
                ORDER BY h.EndTime DESC";

            return Database.GetData(sql).AsEnumerable().Select(DtoMapper.ToHistory).ToList();
        }

        // Lấy lịch sử của một người thuê
        public static List<LaundryHistoryDTO> GetByTenant(int tenantID)
        {
            string sql = @"
                SELECT
                    h.HistoryID,
                    h.BookingID,
                    m.MachineName,
                    h.TenantID,
                    h.StartTime,
                    h.EndTime,
                    h.Note
                FROM LaundryHistory h
                INNER JOIN WashingMachines m
                    ON h.MachineID = m.MachineID
                WHERE h.TenantID = @TenantID
                ORDER BY h.EndTime DESC";

            return Database.GetData(
        sql,
        new SqlParameter("@TenantID", tenantID))
    .AsEnumerable().Select(DtoMapper.ToHistory).ToList();
        }

        // Tra cứu lịch sử theo máy giặt
        public static DataTable GetByMachine(int machineID)
        {
            string sql = @"
                SELECT
                    h.HistoryID,
                    h.BookingID,
                    m.MachineName,
                    h.TenantID,
                    h.StartTime,
                    h.EndTime,
                    h.Note
                FROM LaundryHistory h
                INNER JOIN WashingMachines m
                    ON h.MachineID = m.MachineID
                WHERE h.MachineID = @MachineID
                ORDER BY h.EndTime DESC";

            return Database.GetData(
                sql,
                new SqlParameter("@MachineID", machineID)
            );
        }

        // Hàm tương thích với code cũ.
        // Việc hoàn tất lượt giặt phải thông qua phiên giặt.
        public static string CompleteBooking(
            int bookingID,
            string note = "")
        {
            if (bookingID <= 0)
                return "Mã lượt đặt không hợp lệ!";

            string sql = @"
                SELECT TOP 1
                    SessionID,
                    TenantID
                FROM LaundryMachineSessions
                WHERE BookingID = @BookingID
                AND SessionStatus = 'InProgress'";

            DataTable table = Database.GetData(
                sql,
                new SqlParameter("@BookingID", bookingID)
            );

            if (table.Rows.Count == 0)
                return "Không tìm thấy phiên giặt đang hoạt động!";

            int sessionID =
                Convert.ToInt32(table.Rows[0]["SessionID"]);

            int tenantID =
                Convert.ToInt32(table.Rows[0]["TenantID"]);

            // Giao việc hoàn tất cho LaundryMachineSessionDAL
            return LaundryMachineSessionDAL.CompleteWash(
                sessionID,
                tenantID
            );
        }
    }
}
