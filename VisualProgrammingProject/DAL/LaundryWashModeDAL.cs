
using System.Collections.Generic;
using System.Linq;

namespace VisualProgrammingProject.DAL
{
    // Thông tin một chế độ giặt mà máy hỗ trợ
    public class WashModeOption
    {
        public string ModeCode { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public int DurationMinutes { get; set; }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    public static class LaundryWashModeDAL
    {
        // DANH SÁCH MÔ PHỎNG
        // Khi tích hợp máy thật, thay dữ liệu này bằng dữ liệu
        // nhận từ bộ điều khiển của máy giặt.
        private static readonly List<WashModeOption> simulatedModes =
            new List<WashModeOption>
            {
                new WashModeOption
                {
                    ModeCode = "QUICK",
                    DisplayName = "Giặt nhanh",
                    DurationMinutes = 30
                },
                new WashModeOption
                {
                    ModeCode = "NORMAL",
                    DisplayName = "Giặt thường",
                    DurationMinutes = 60
                },
                new WashModeOption
                {
                    ModeCode = "INTENSIVE",
                    DisplayName = "Giặt chuyên sâu",
                    DurationMinutes = 90
                }
            };

        // Lấy danh sách chế độ máy hỗ trợ
        public static List<WashModeOption> GetModes(int machineID)
        {
            return simulatedModes
                .Select(mode => new WashModeOption
                {
                    ModeCode = mode.ModeCode,
                    DisplayName = mode.DisplayName,
                    DurationMinutes = mode.DurationMinutes
                })
                .ToList();
        }

        // Lấy thời lượng của chế độ được chọn
        public static WashModeOption? GetMode(
            int machineID,
            string modeCode)
        {
            return simulatedModes
                .Where(mode => mode.ModeCode == modeCode)
                .Select(mode => new WashModeOption
                {
                    ModeCode = mode.ModeCode,
                    DisplayName = mode.DisplayName,
                    DurationMinutes = mode.DurationMinutes
                })
                .FirstOrDefault();
        }
    }
}
