# Visual-Programming-Project

A visual programming project carried out by students from UIT to fulfill the requirements of the course.

## Module 1 — Quản lý Tài khoản, Phòng và Người thuê

Module WinForms C# kết hợp SQL Server, phụ trách quản lý tài khoản đăng nhập, phân quyền Admin/Tenant, thông tin phòng, người thuê và hợp đồng thuê phòng.

Các chức năng chính:
- Đăng nhập, đăng xuất và phân quyền Admin/Tenant.
- Quản lý phòng: xem, thêm, sửa và cập nhật trạng thái phòng.
- Quản lý thông tin người thuê và tài khoản người thuê.
- Tạo và gia hạn hợp đồng thuê phòng.
- Hỗ trợ người thuê xác nhận hợp đồng trực tuyến, tạo PDF và lưu trữ hợp đồng trên Google Drive.

Hướng dẫn cài đặt, cấu trúc, chức năng, cơ sở dữ liệu và kiểm thử: [docs/MODULE1.md](docs/MODULE1.md).

## Module 2 - Quản lý Máy giặt (Người 2)

Demo WinForms quản lý hệ thống máy giặt trong nhà trọ, bao gồm quản lý máy giặt, đặt lịch sử dụng, xác nhận đến nhận máy, danh sách chờ, theo dõi phiên giặt, trả máy sớm và lịch sử sử dụng. Hệ thống hỗ trợ thông báo khi đến lượt và khi hoàn tất quá trình giặt.

Chạy ứng dụng bằng Visual Studio 2026 (`Visual Programming Project.slnx`) hoặc lệnh:

```bash
dotnet run --project VisualProgrammingProject
```

Sau khi đăng nhập, chọn chức năng **Quản lý máy giặt** tại màn hình Admin hoặc các chức năng đặt lịch, danh sách chờ và lịch sử giặt tại màn hình Tenant.

Chi tiết chức năng, quy trình xử lý, cấu trúc database và hướng dẫn tích hợp SQL Server: [docs/MODULE2.md](docs/MODULE2.md).


## Module 3 - Quản lý Tài chính (Người 3)

Demo WinForms độc lập database với dữ liệu mẫu (hóa đơn, thanh toán, công nợ, nhắc đóng tiền, doanh thu) và tài khoản Admin / Tenant mô phỏng.

Chạy ứng dụng bằng Visual Studio 2026 (`Visual Programming Project.slnx`) hoặc lệnh `dotnet run --project VisualProgrammingProject`, sau đó bấm **Mở Module 3 - Quản lý Tài chính (Demo)**.

Chạy kiểm thử: `dotnet run --project tests/Module3.Tests`.

Chi tiết chức năng, phân quyền và hướng dẫn tích hợp SQL Server: [docs/MODULE3.md](docs/MODULE3.md).

## Module 4 — Thông báo, Bảo trì và An ninh

Demo WinForms độc lập database, có tài khoản Admin/Tenant mô phỏng. Chạy `dotnet run --project VisualProgrammingProject`, sau đó chọn **Mở Module 4**.

Hướng dẫn chức năng, kiểm thử và tích hợp: [docs/MODULE4.md](docs/MODULE4.md).

