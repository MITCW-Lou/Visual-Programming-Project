# Visual-Programming-Project
A visual programming project carried out by students from UIT to fulfill the requirements of the coures.

## unofficial_code — bản demo tích hợp offline

Nhánh này ghép source của 4 module và có trang chính dùng chung tài khoản/dữ liệu mẫu.
Không kết nối SQL Server, không sửa database và không điều khiển phần cứng.

Chạy `dotnet run --project VisualProgrammingProject -- --demo-admin` hoặc mở `Run-UnofficialDemo.cmd`.
Admin: `admin / Admin@123`. Tenant: `tenant1`, `tenant2`, `tenant3` với mật khẩu `Tenant@123`.

Xem [phạm vi tích hợp, khác biệt với code SQL và kịch bản thử](docs/UNOFFICIAL_PREVIEW.md).
Hướng dẫn từng module bên dưới mô tả bản độc lập; nhánh này mở thẳng trang chính tích hợp.

## Module 4 — Thông báo, Bảo trì và An ninh

Demo WinForms độc lập database, có tài khoản Admin/Tenant mô phỏng.
Chạy `dotnet run --project VisualProgrammingProject`, sau đó chọn **Mở Module 4**.

Hướng dẫn chức năng, kiểm thử và tích hợp: [docs/MODULE4.md](docs/MODULE4.md).
## Module 3 - Quản lý Tài chính (Người 3)

Demo WinForms độc lập database với dữ liệu mẫu (hóa đơn, thanh toán, công nợ, nhắc đóng tiền, doanh thu) và tài khoản Admin / Tenant mô phỏng.

Chạy ứng dụng bằng Visual Studio 2026 (`Visual Programming Project.slnx`) hoặc lệnh `dotnet run --project VisualProgrammingProject`, sau đó bấm **Mở Module 3 - Quản lý Tài chính (Demo)**.

Chạy kiểm thử: `dotnet run --project tests/Module3.Tests`.

Chi tiết chức năng, phân quyền và hướng dẫn tích hợp SQL Server: [docs/MODULE3.md](docs/MODULE3.md).
