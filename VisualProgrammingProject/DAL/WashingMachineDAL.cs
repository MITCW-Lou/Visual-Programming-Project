using System.Linq;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using VisualProgrammingProject.DTO;

namespace VisualProgrammingProject.DAL
{
    public class WashingMachineDAL
    {
        // Lấy danh sách máy giặt
        public static DataTable GetAll(string keyword = "")
        {
            string sql = @"
                SELECT
                    MachineID,
                    MachineName,
                    Status,
                    Description
                FROM WashingMachines
                WHERE MachineName LIKE @Keyword
                ORDER BY MachineID";

            return Database.GetData(
                sql,
                new SqlParameter("@Keyword", "%" + keyword + "%")
            );
        }

        public static List<WashingMachineDTO> GetAvailableForBooking()
        {
            string sql = @"
        SELECT m.MachineID, m.MachineName, m.Status, m.Description
        FROM WashingMachines m
        WHERE m.Status = 'Available'
            AND NOT EXISTS (SELECT 1 FROM LaundryBookings b
                            WHERE b.MachineID = m.MachineID
                              AND b.BookingStatus IN ('Pending', 'Confirmed', 'InProgress'))
            AND NOT EXISTS (SELECT 1 FROM LaundryQueue q
                            WHERE q.MachineID = m.MachineID
                              AND q.QueueStatus = 'Offered'
                              AND q.OfferExpiresAt > SYSDATETIME())
        ORDER BY m.MachineID";

            return Database.GetData(sql).AsEnumerable().Select(DtoMapper.ToMachine).ToList();
        }

        // Thêm máy giặt với trạng thái ban đầu là Đang trống
        public static int Add(
            string name,
            string status,
            string description)
        {
            if (!string.Equals(
                status,
                "Available",
                StringComparison.OrdinalIgnoreCase))
            {
                return 0;
            }

            string sql = @"
                INSERT INTO WashingMachines
                    (MachineName, Status, Description)
                VALUES
                    (@Name, 'Available', @Description)";

            return Database.Execute(
                sql,
                new SqlParameter("@Name", name),
                new SqlParameter(
                    "@Description",
                    string.IsNullOrWhiteSpace(description)
                        ? DBNull.Value
                        : description
                )
            );
        }

        // Cập nhật thông tin và trạng thái máy giặt an toàn
        public static int Update(
            int id,
            string name,
            string status,
            string description)
        {
            string sql = @"
                UPDATE wm
                SET
                    MachineName = @Name,
                    Description = @Description,
                    Status = @Status
                FROM WashingMachines wm
                WHERE wm.MachineID = @ID
                AND
                (
                    wm.Status = @Status

                    OR

                    (
                        @Status IN ('Available', 'Maintenance')

                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM LaundryBookings b
                            WHERE b.MachineID = wm.MachineID
                            AND b.BookingStatus IN
                                ('Pending', 'Confirmed', 'InProgress')
                        )

                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM LaundryMachineSessions s
                            WHERE s.MachineID = wm.MachineID
                            AND s.SessionStatus IN
                                ('InProgress', 'WaitingForPreviousWash')
                        )

                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM LaundryQueue q
                            WHERE q.MachineID = wm.MachineID
                            AND q.QueueStatus = 'Offered'
                            AND q.OfferExpiresAt > SYSDATETIME()
                        )
                    )
                )";

            return Database.Execute(
                sql,
                new SqlParameter("@ID", id),
                new SqlParameter("@Name", name),
                new SqlParameter("@Status", status),
                new SqlParameter(
                    "@Description",
                    string.IsNullOrWhiteSpace(description)
                        ? DBNull.Value
                        : description
                )
            );
        }

        // Xóa máy giặt
        public static int Delete(int id)
        {
            string sql = @"
                DELETE FROM WashingMachines
                WHERE MachineID = @ID
                AND NOT EXISTS
                (
                    SELECT 1
                    FROM LaundryBookings b
                    WHERE b.MachineID = WashingMachines.MachineID
                    AND b.BookingStatus IN
                        ('Pending', 'Confirmed', 'InProgress')
                )
                AND NOT EXISTS
                (
                    SELECT 1
                    FROM LaundryMachineSessions s
                    WHERE s.MachineID = WashingMachines.MachineID
                    AND s.SessionStatus IN
                        ('InProgress', 'WaitingForPreviousWash')
                )
                AND NOT EXISTS
                (
                    SELECT 1
                    FROM LaundryQueue q
                    WHERE q.MachineID = WashingMachines.MachineID
                    AND q.QueueStatus = 'Offered'
                    AND q.OfferExpiresAt > SYSDATETIME()
                )";

            return Database.Execute(
                sql,
                new SqlParameter("@ID", id)
            );
        }
    }
}
