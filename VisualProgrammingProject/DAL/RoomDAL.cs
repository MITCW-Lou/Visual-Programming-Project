using System.Data;
using VisualProgrammingProject.DTO;

namespace VisualProgrammingProject.DAL
{
    public static class RoomDAL
    {
        public static List<RoomDTO> GetAll()
        {
            DataTable table = Database.GetData(@"
                SELECT RoomID, RoomName, Floor, Area, MonthlyRent, Status
                FROM Rooms
                ORDER BY RoomID");

            return table.AsEnumerable().Select(DtoMapper.ToRoom).ToList();
        }

        public static List<RoomDTO> GetAvailable()
        {
            DataTable table = Database.GetData(@"
                SELECT RoomID, RoomName
                FROM Rooms
                WHERE Status = 'Available'
                ORDER BY RoomName");

            return table.AsEnumerable().Select(DtoMapper.ToRoom).ToList();
        }
    }
}