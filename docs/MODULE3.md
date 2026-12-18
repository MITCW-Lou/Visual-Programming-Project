# Module 3 - Quản lý tài chính

## Chạy với SQL Server

1. Trong SSMS, chạy `SmartBoardingHouseDB_Full.sql` do nhóm cung cấp để tạo database và các bảng.
2. Chạy [DataMau.sql](../DataMau.sql) trên database demo. Script nạp dữ liệu cho cả bốn module và có thể chạy lại mà không tạo thêm bản ghi mẫu trùng.
3. Nếu tên instance trên máy khác cấu hình mặc định, mở PowerShell tại repo và chạy lệnh dưới đây. Thay `.\SQLEXPRESS01` bằng tên instance của bạn.

```powershell
$env:SMARTSTAY_SQL_CONNECTION = 'Server=.\SQLEXPRESS01;Database=SmartBoardingHouseDB;Integrated Security=True;TrustServerCertificate=True'
dotnet run --project VisualProgrammingProject
```

4. Đăng nhập bằng `smartstay.demo.admin` hoặc `smartstay.demo.tenant`. Mật khẩu demo chung là `SmartStayDemo!2026`. Chọn **Tài chính → Hóa đơn** và tìm phòng `DEMO-301`.

## Tình huống demo

| Hóa đơn | Đã đóng | Còn phải đóng |
|---|---:|---:|
| Chưa đóng | 0 đ | 3.200.000 đ |
| Đóng một phần | 1.000.000 đ | 2.200.000 đ |
| Đóng đủ | 3.200.000 đ | 0 đ |

Admin cấu hình tài khoản nhận tiền tại **Hóa đơn → Tài khoản nhận tiền** trên máy chạy app. VietQR lấy số dư từ SQL Server. Người thuê chỉ thấy dữ liệu của chính mình.

Dữ liệu SQL của Module 4 có sẵn sau khi nạp. Màn hình Module 4 hiện vẫn dùng nguồn demo trong bộ nhớ.

## Kiểm thử

```powershell
dotnet build "Visual Programming Project.slnx"
dotnet run --project tests/Module3.Tests
```
