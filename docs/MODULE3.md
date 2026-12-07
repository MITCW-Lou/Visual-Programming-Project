# Module 3 - Quản lý Tài chính

## Chạy ứng dụng & kiểm thử

Yêu cầu: Windows và .NET 10 SDK (`net10.0-windows`, WinForms).
Tại thư mục gốc của repository:

```powershell
dotnet build "Visual Programming Project.slnx"
dotnet run --project VisualProgrammingProject
dotnet run --project tests/Module3.Tests
```

Trong `Form1`, bấm **Mở Module 3 - Quản lý Tài chính (Demo)**. Có thể chuyển nhanh giữa các tài khoản mẫu để kiểm tra phân quyền:

| Tài khoản mẫu | UserID | TenantID | Quyền hạn |
|---|---:|---:|---|
| Quản trị viên (Admin) | 1 | (không) | Toàn quyền tạo/sửa/xóa hóa đơn, ghi nhận thanh toán, gửi nhắc nợ, xem thống kê doanh thu |
| Nguyễn An - P101 | 2 | 101 | Chỉ xem hóa đơn, lịch sử thanh toán, công nợ và thông báo nhắc đóng tiền của P101 |
| Trần Bình - P102 | 3 | 102 | Chỉ xem dữ liệu của P102 (có sẵn hóa đơn quá hạn & trả một phần để test) |
| Lê Cường - P103 | 4 | 103 | Chỉ xem dữ liệu của P103 |

## Chức năng & Form đã xây dựng

1. **`FrmInvoices`**: Tạo hóa đơn phòng, tự gợi ý chỉ số điện/nước cũ từ kỳ trước, tự tính tiền điện (`kWh * đơn giá`), tiền nước (`m³ * đơn giá`), phí dịch vụ và tổng cộng theo thời gian thực; lọc theo tháng/năm/trạng thái; sửa/xóa (chặn xóa hóa đơn đã thu tiền).
2. **`FrmPayments`**: Ghi nhận thanh toán (đóng đủ hoặc đóng một phần), tự động cập nhật trạng thái hóa đơn (`Unpaid` / `Partial` / `Paid` / `Overdue`), xem và lọc lịch sử thanh toán theo phương thức (`Tiền mặt` / `Chuyển khoản`).
3. **`FrmDebt`**: Theo dõi danh sách hóa đơn còn nợ, tính số ngày quá hạn, gửi thông báo nhắc thanh toán (đơn lẻ hoặc hàng loạt cho các phòng sắp đến hạn/quá hạn), xem và đánh dấu đã đọc thông báo.
4. **`FrmRevenue`**: Thống kê doanh thu theo năm hoặc từng tháng với 4 thẻ KPI (Tổng phải thu, Đã thu thực tế, Còn nợ, Tỷ lệ thu hồi), bảng cơ cấu (Tiền phòng, Điện, Nước, Dịch vụ) và biểu đồ cột so sánh Phải thu vs Đã thu.

## Kiến trúc & Tích hợp SQL Server sau này

```text
Form -> Service -> Repository Interface -> Mock Repository (hiện tại)
                                      -> SQL Server Repository (sau này)
```

Toàn bộ dữ liệu dùng giao diện `IInvoiceRepository`, `IPaymentRepository`, `IPaymentReminderRepository`, `ITenantBillingDirectory` trong `Modules/Module3/Repositories/Interfaces/Repositories.cs`.
Khi nhóm hoàn tất thiết kế SQL Server cho bảng `Invoices` và `Payments` (cùng `Users`, `Rooms`, `Tenants`, `Contracts`, `Notifications`), chỉ cần tạo implementation đọc/ghi SQL và thay thế tại `Module3Composition.cs`.
