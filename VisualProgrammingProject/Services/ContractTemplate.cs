using System.Globalization;

namespace VisualProgrammingProject.Services
{
    public enum ContractBlockKind
    {
        National,   // Quốc hiệu, tiêu ngữ (căn giữa, in đậm)
        Title,      // Tên hợp đồng (căn giữa, chữ lớn)
        Heading,    // ĐIỀU 1, ĐIỀU 2... (in đậm)
        Normal,     // Đoạn văn thường
        Gap         // Dòng trống
    }

    public record ContractBlock(ContractBlockKind Kind, string Text);

    /// <summary>Dữ liệu thay đổi theo từng hợp đồng (Bên B, phòng, ngày, giá).</summary>
    public class ContractTextData
    {
        public DateTime ContractDate { get; set; } = DateTime.Today;
        public string TenantName { get; set; } = "";
        public DateTime? TenantBirth { get; set; }
        public string TenantCitizenId { get; set; } = "";
        public string TenantPhone { get; set; } = "";
        public string RoomName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal RentPrice { get; set; }
    }

    public static class ContractTemplate
    {
        // ===== THÔNG TIN BÊN A (chủ nhà) - sửa tại đây khi cần =====
        public const string BrandName = "Nhà Trọ";
        public const string OwnerName = "Nguyễn Phương Nguyên";
        public const string OwnerBirth = "12/05/1985";
        public const string OwnerCitizenId = "079085012345";       // số mẫu
        public const string OwnerIdIssuedDate = "20/06/2021";
        public const string OwnerIdIssuedPlace = "Cục cảnh sát";
        public const string OwnerPhone = "0901 234 567";           // số mẫu
        public const string OwnerAddress = "Landmark 81, Bình Thạnh, TP. Hồ Chí Minh";
        public const string SignPlace = "Bình Thạnh";

        private static string Money(decimal v) =>
            v.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');

        private static string Day(DateTime d) => d.ToString("dd/MM/yyyy");

        private static int MonthsBetween(DateTime start, DateTime end)
        {
            int m = (end.Year - start.Year) * 12 + end.Month - start.Month;
            if (end.Day < start.Day) m--;
            return Math.Max(m, 1);
        }

        public static List<ContractBlock> Build(ContractTextData d)
        {
            var b = new List<ContractBlock>();
            void Add(ContractBlockKind k, string t) => b.Add(new ContractBlock(k, t));
            void N(string t) => Add(ContractBlockKind.Normal, t);
            void H(string t) => Add(ContractBlockKind.Heading, t);
            void Gap() => Add(ContractBlockKind.Gap, "");

            string rent = Money(d.RentPrice);
            string start = Day(d.StartDate);
            string end = Day(d.EndDate);
            int months = MonthsBetween(d.StartDate, d.EndDate);

            Add(ContractBlockKind.National, "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM");
            Add(ContractBlockKind.National, "Độc lập - Tự do - Hạnh phúc");
            Add(ContractBlockKind.Title, "HỢP ĐỒNG CHO THUÊ NHÀ TRỌ");

            N($"Hôm nay, ngày {d.ContractDate.Day} tháng {d.ContractDate.Month} năm {d.ContractDate.Year}, " +
              $"tại {SignPlace}, chúng tôi gồm:");
            Gap();

            H("BÊN CHO THUÊ (BÊN A):");
            N($"Ông: {OwnerName}");
            N($"Ngày sinh: {OwnerBirth}");
            N($"CCCD số: {OwnerCitizenId}   Ngày cấp: {OwnerIdIssuedDate}   Nơi cấp: {OwnerIdIssuedPlace}");
            N($"Điện thoại: {OwnerPhone}");
            N($"Địa chỉ: {OwnerAddress}");
            Gap();

            H("BÊN THUÊ (BÊN B):");
            N($"Ông/Bà: {d.TenantName.ToUpperInvariant()}");
            N($"Ngày sinh: {(d.TenantBirth.HasValue ? Day(d.TenantBirth.Value) : "........")}");
            N($"CCCD số: {(string.IsNullOrWhiteSpace(d.TenantCitizenId) ? "........" : d.TenantCitizenId)}");
            N($"Điện thoại: {(string.IsNullOrWhiteSpace(d.TenantPhone) ? "........" : d.TenantPhone)}");
            Gap();

            H("ĐIỀU 1: NỘI DUNG THỎA THUẬN");
            N($"Bên A cho bên B thuê 01 chỗ ở tại phòng số: {d.RoomName}, thuộc hệ thống {BrandName}.");
            N($"Thời hạn thuê: Từ ngày {start} đến ngày {end}.");
            N($"Giá thuê là: {rent} VNĐ/tháng.");
            N("Lộ trình thanh toán thực tế của Bên B:");
            N($"- Từ ngày {start} đến ngày {end}: Số tiền thuê cần thanh toán hàng tháng là: {rent} VNĐ/tháng.");
            Gap();

            H("ĐIỀU 2: TIỀN ĐẶT CỌC VÀ TRÁCH NHIỆM");
            N($"Tiền đặt cọc: Bên B đặt cọc số tiền là {rent} VNĐ (Tương đương 01 tháng tiền thuê) ngay khi ký hợp đồng.");
            N("Mục đích đặt cọc: Khoản cọc này nhằm đảm bảo trách nhiệm thực hiện hợp đồng của Bên B, " +
              "bao gồm: Đảm bảo thời hạn thuê, giữ gìn tài sản không làm hư hỏng, tuân thủ tuyệt đối nội quy " +
              $"{BrandName} và thực hiện nghĩa vụ thông báo khi hết hạn hợp đồng.");
            N("Quy định báo trước: Khi hết hạn hợp đồng, nếu Bên B không có nhu cầu tiếp tục thuê thì phải " +
              "thông báo cho Bên A trước ít nhất 01 tháng (30 ngày).");
            N("Nếu Bên B tự ý dọn đi mà không báo trước đủ thời gian quy định, Bên A có quyền không hoàn trả " +
              "số tiền đặt cọc này.");
            Gap();

            H("ĐIỀU 3: DỊCH VỤ BAO GỒM (TRỌN GÓI 100%)");
            N("Bên A cam kết cung cấp các dịch vụ sau mà không thu thêm chi phí:");
            N("1. Hệ thống máy lạnh lắp sẵn, Wifi tốc độ cao.");
            N("2. Dịch vụ vệ sinh, dọn dẹp phòng và hành lang sạch sẽ hàng ngày.");
            N("3. Sử dụng máy giặt, khu vực giặt phơi rộng rãi, bếp chung và khu học tập.");
            N("4. An ninh ra vào bằng cổng vân tay riêng biệt cho từng phòng.");
            Gap();

            H("ĐIỀU 4: NỘI QUY VÀ QUYỀN CHẤM DỨT HỢP ĐỒNG SỚM");
            N($"Bên B có trách nhiệm tuân thủ nghiêm túc Bản nội quy chung của hệ thống {BrandName} " +
              "(về giờ giấc, vệ sinh, an ninh và lối sống văn minh).");
            N("Trường hợp Bên B vi phạm nội quy nhiều lần (sau khi đã được Bên A nhắc nhở bằng văn bản hoặc " +
              "tin nhắn) tới mức không thể tiếp tục cho thuê, Bên A có toàn quyền đơn phương chấm dứt hợp " +
              "đồng trước thời hạn.");
            N("Khi xảy ra trường hợp chấm dứt hợp đồng do Bên B vi phạm nội quy tại Khoản 2 Điều này, Bên B " +
              "phải dọn ra khỏi nhà trọ theo yêu cầu của Bên A và Bên A sẽ KHÔNG hoàn trả lại số tiền đặt " +
              "cọc của Bên B.");
            Gap();

            H("ĐIỀU 5: ĐIỀU KHOẢN THI HÀNH");
            N("Bên B thanh toán tiền thuê định kỳ vào ngày 5 hàng tháng.");
            N($"Hợp đồng có thời hạn {months} tháng.");
            N($"Tính từ ngày {start} đến ngày {end}.");
            N("Kết thúc hợp đồng và thực hiện đầy đủ nghĩa vụ, Bên A sẽ hoàn trả lại toàn bộ tiền cọc cho " +
              "Bên B trong vòng 03 ngày sau khi đã khấu trừ chi phí bồi thường hư hỏng tài sản do Bên B " +
              "gây ra (nếu có).");
            N("Hợp đồng được lập thành 02 bản có giá trị pháp lý như nhau, mỗi bên giữ 01 bản.");

            return b;
        }

        /// <summary>Gộp thành chuỗi để hiện trong TextBox của form ký.</summary>
        public static string ToPlainText(IEnumerable<ContractBlock> blocks) =>
            string.Join(Environment.NewLine,
                blocks.Select(x => x.Kind == ContractBlockKind.Gap ? "" : x.Text));
    }
}