# Visual-Programming-Project

**TRƯỜNG ĐẠI HỌC CÔNG NGHỆ THÔNG TIN – ĐHQG-HCM**  
**SMARTSTAY – HỆ THỐNG QUẢN LÝ NHÀ TRỌ THÔNG MINH**  
*Đồ án môn Lập trình trực quan (Visual Programming) – Nền tảng .NET WinForms & SQL Server*

---

## 1. Thông tin đồ án

| Mục | Nội dung |
| :--- | :--- |
| **Tên đề tài** | SmartStay – Smart Boarding House (Quản lý nhà trọ thông minh) |
| **Môn học** | Lập trình trực quan |
| **Mã lớp** | IT008.R12 |
| **Giảng viên hướng dẫn** | Nguyễn Tấn Toàn |
| **Năm học** | 2026–2027 |
| **Tên nhóm** | Nhóm 13 |
| **Công nghệ** | C#, .NET 10, Windows Forms, SQL Server, Microsoft.Data.SqlClient |
| **Thư viện chính** | Guna.UI2.WinForms, FontAwesome.Sharp, QuestPDF, Google Drive API, VietQR.Core |
| **Mã nguồn** | https://github.com/MITCW-Lou/Visual-Programming-Project |
| **Mô tả** | SmartStay là ứng dụng desktop hỗ trợ chủ nhà trọ (Admin) và người thuê (Tenant) trong việc quản lý phòng, hợp đồng, hóa đơn, giặt ủi, thông báo, bảo trì và an ninh. Hệ thống phân quyền rõ ràng: Admin quản trị toàn bộ, Tenant chỉ thao tác với dữ liệu của chính mình. |

## 2. Thành viên nhóm

| STT | Họ và tên | MSSV | Vai trò / Phụ trách |
| :---: | :--- | :---: | :--- |
| 1 | Lý Thiện Nhân | 25521279 | Module 1 – Tài khoản, Phòng, Người thuê, Hợp đồng |
| 2 | Nguyễn Gia Hân | 25520491 | Module 2 – Quản lý giặt ủi |
| 3 | Nguyễn Vũ Hoàng Minh | 25521129 | Module 3 – Quản lý Tài chính |
| 4 | Nguyễn Phương Nguyên | 23521048 | Module 4 – Thông báo, Bảo trì, An ninh |

## 3. Chức năng chính

### Module 1 — Quản lý Tài khoản, Phòng và Người thuê

Module WinForms C# kết hợp SQL Server, phụ trách quản lý tài khoản đăng nhập, phân quyền Admin/Tenant, thông tin phòng, người thuê và hợp đồng thuê phòng.

Các chức năng chính:
- Đăng nhập, đăng xuất và phân quyền Admin/Tenant.
- Quản lý phòng: xem, thêm, sửa và cập nhật trạng thái phòng.
- Quản lý thông tin người thuê và tài khoản người thuê.
- Tạo và gia hạn hợp đồng thuê phòng.
- Hỗ trợ người thuê xác nhận hợp đồng trực tuyến, tạo PDF và lưu trữ hợp đồng trên Google Drive.

Hướng dẫn cài đặt, cấu trúc, chức năng, cơ sở dữ liệu và kiểm thử: [docs/MODULE1.md](docs/MODULE1.md).

### Module 2 - Quản lý Máy giặt (Người 2)

Demo WinForms quản lý hệ thống máy giặt trong nhà trọ, bao gồm quản lý máy giặt, đặt lịch sử dụng, xác nhận đến nhận máy, danh sách chờ, theo dõi phiên giặt, trả máy sớm và lịch sử sử dụng. Hệ thống hỗ trợ thông báo khi đến lượt và khi hoàn tất quá trình giặt.

Chạy ứng dụng bằng Visual Studio 2026 (`Visual Programming Project.slnx`) hoặc lệnh:

```bash
dotnet run --project VisualProgrammingProject
```

Sau khi đăng nhập, chọn chức năng **Quản lý máy giặt** tại màn hình Admin hoặc các chức năng đặt lịch, danh sách chờ và lịch sử giặt tại màn hình Tenant.

Chi tiết chức năng, quy trình xử lý, cấu trúc database và hướng dẫn tích hợp SQL Server: [docs/MODULE2.md](docs/MODULE2.md).

### Module 3 - Quản lý Tài chính (Người 3)

Demo WinForms độc lập database với dữ liệu mẫu (hóa đơn, thanh toán, công nợ, nhắc đóng tiền, doanh thu) và tài khoản Admin / Tenant mô phỏng.

Chạy ứng dụng bằng Visual Studio 2026 (`Visual Programming Project.slnx`) hoặc lệnh `dotnet run --project VisualProgrammingProject`, sau đó bấm **Mở Module 3 - Quản lý Tài chính (Demo)**.

Chạy kiểm thử: `dotnet run --project tests/Module3.Tests`.

Chi tiết chức năng, phân quyền và hướng dẫn tích hợp SQL Server: [docs/MODULE3.md](docs/MODULE3.md).

### Module 4 — Thông báo, Bảo trì và An ninh

Demo WinForms độc lập database, có tài khoản Admin/Tenant mô phỏng. Chạy `dotnet run --project VisualProgrammingProject`, sau đó chọn **Mở Module 4**.

Hướng dẫn chức năng, kiểm thử và tích hợp: [docs/MODULE4.md](docs/MODULE4.md).

## 4. Cấu trúc thư mục

```text
Visual-Programming-Project/
├── Visual Programming Project.slnx     # Solution
├── SmartBoardingHouseDB.sql            # Script tạo DB + dữ liệu mẫu
├── UpgradeSmartStay.sql                # Script nâng cấp DB (không có dữ liệu mẫu)
├── VisualProgrammingProject/           # Ứng dụng WinForms chính
│   ├── DAL/  DTO/  Models/  Helpers/   # Truy cập dữ liệu, mô hình, tiện ích
│   ├── Forms/                          # Giao diện Module 1 & giặt ủi
│   ├── Services/                       # PDF, Google Drive, xác nhận hợp đồng
│   ├── Modules/Module3/                # Tài chính
│   ├── Modules/Module4/                # Thông báo – Bảo trì – An ninh (BUS/DAO/DTO/GUI)
│   └── Preview/                        # Giao diện tích hợp (PreviewShell)
├── tests/                              # Module3.Tests, Module4.Tests, Preview.Tests
└── docs/                               # Tài liệu chi tiết từng module
```

## 5. Hướng dẫn cài đặt

### 5.1. Yêu cầu
- Windows 10/11
- .NET 10 SDK
- Visual Studio 2026 (workload .NET desktop development) hoặc dùng dotnet CLI
- SQL Server (Express/Developer) và SQL Server Management Studio (SSMS)
- Kết nối Internet (khi dùng Google Drive và khôi phục NuGet)

### 5.2. Tải mã nguồn
```bash
git clone [https://github.com/MITCW-Lou/Visual-Programming-Project](https://github.com/MITCW-Lou/Visual-Programming-Project)
cd Visual-Programming-Project
```

### 5.3. Tạo cơ sở dữ liệu
1. Mở SSMS và kết nối tới SQL Server của bạn.
2. Mở file `SmartBoardingHouseDB.sql` và nhấn **Execute**. Script sẽ tự tạo database `SmartBoardingHouseDB`, các bảng và dữ liệu mẫu.
3. Nếu đã có database cũ cần nâng cấp, chạy `UpgradeSmartStay.sql` trên database đó (script này không thêm dữ liệu mẫu).

### 5.4. Cấu hình chuỗi kết nối
Ứng dụng đọc biến môi trường `SMARTSTAY_SQL_CONNECTION`. Nếu không có, sẽ dùng giá trị mặc định:
```text
Data Source=localhost\SQL2025DEV;Initial Catalog=SmartBoardingHouseDB;Integrated Security=True;TrustServerCertificate=True;
```
Đặt biến môi trường cho đúng máy của bạn (PowerShell):
```powershell
$env:SMARTSTAY_SQL_CONNECTION = "Data Source=localhost\SQLEXPRESS;Initial Catalog=SmartBoardingHouseDB;Integrated Security=True;TrustServerCertificate=True;"
```
Hoặc sửa trực tiếp trong `VisualProgrammingProject/DAL/Database.cs`.

### 5.5. (Tùy chọn) Cấu hình Google Drive
Chỉ cần khi dùng tính năng lưu PDF hợp đồng lên Drive:
1. Tạo Google Cloud project và bật Google Drive API.
2. Tạo OAuth client, tải file `credentials.json`.
3. Đặt `credentials.json` cạnh file chạy của chương trình (thư mục `bin/.../`).
4. Lần chạy đầu tiên, đăng nhập Google để cấp quyền.

**Lưu ý:** Không commit `credentials.json` hoặc token lên GitHub.

### 5.6. Build và chạy
- **Cách 1 – Visual Studio:** Mở `Visual Programming Project.slnx`, đặt `VisualProgrammingProject` làm Startup Project, chọn **Build > Build Solution** rồi nhấn **F5**.
- **Cách 2 – Dòng lệnh:**
```bash
dotnet build "Visual Programming Project.slnx"
dotnet run --project VisualProgrammingProject
```

### 5.7. Chạy kiểm thử
```bash
dotnet run --project tests/Module3.Tests
dotnet run --project tests/Module4.Tests -- --ui-smoke
dotnet run --project tests/Preview.Tests -- --ui
```

## 6. Phân quyền

| Chức năng | Admin | Tenant |
| :--- | :---: | :---: |
| Quản lý phòng, người thuê, tài khoản | Có | Không |
| Tạo / gia hạn hợp đồng | Có | Không |
| Xem hợp đồng | Tất cả | Của mình |
| Xác nhận hợp đồng | Không | Có |
| Lập hóa đơn, ghi nhận thanh toán, doanh thu | Có | Không |
| Xem hóa đơn, công nợ | Tất cả | Của mình |
| Đặt máy giặt | Quản lý | Có |
| Gửi yêu cầu bảo trì | Xử lý | Gửi |

## 7. Tài liệu chi tiết
- [Module 1 – Tài khoản, Phòng, Người thuê](docs/MODULE1.md)
- [Module 2 – Quản lý máy giặt](docs/MODULE2.md)
- [Module 3 – Tài chính](docs/MODULE3.md)
- [Module 4 – Thông báo, Bảo trì, An ninh](docs/MODULE4.md)

## 8. Lưu ý
- Chức năng xác nhận hợp đồng là quy trình xác nhận mô phỏng, không có giá trị pháp lý như chữ ký số.
- Đây là sản phẩm học tập, không nhập thông tin cá nhân thật khi chạy thử.

## 9. Liên kết
- **GitHub:** https://github.com/MITCW-Lou/Visual-Programming-Project
- **Video demo (nếu có):** `<LINK VIDEO>`

---
*Nhóm 13 – Trường Đại học Công nghệ Thông tin (UIT), ĐHQG-HCM*
