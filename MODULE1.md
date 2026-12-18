# Module 1 — Quản lý tài khoản, phòng, người thuê và hợp đồng

## 1. Chạy ứng dụng

### Yêu cầu

- Windows.
- Visual Studio Community hỗ trợ .NET 10.
- .NET 10 SDK.
- SQL Server.
- SQL Server Management Studio (SSMS).
- Các package NuGet được khai báo trong project.

### Cấu hình database

1. Mở SQL Server Management Studio.
2. Kết nối đến SQL Server instance đang sử dụng.
3. Tạo hoặc khôi phục database `SmartBoardingHouseDB`.
4. Chạy các file SQL của dự án theo thứ tự tạo database, bảng, khóa ngoại và dữ liệu mẫu.
5. Mở `DAL/Database.cs`.
6. Kiểm tra connection string có đúng SQL Server instance và tên database trên máy hay không.

Ví dụ connection string:

```csharp
@"Data Source=localhost\SQL2025DEV;Initial Catalog=SmartBoardingHouseDB;Integrated Security=True;TrustServerCertificate=True;";
```

Không sử dụng connection string mẫu nếu SQL Server trên máy có tên instance khác.

### Build và chạy

Tại thư mục repository:

```powershell
dotnet build "Visual Programming Project.slnx"
dotnet run --project VisualProgrammingProject
```

Nếu chạy bằng Visual Studio:

1. Mở Solution.
2. Chọn project WinForms làm Startup Project.
3. Kiểm tra cấu hình Debug.
4. Nhấn F5 để chạy.

---

## 2. Chức năng và quyền

| Chức năng | Admin | Tenant |
|---|---|---|
| Đăng nhập/đăng xuất | Có | Có |
| Quản lý tài khoản | Thêm, sửa, khóa hoặc quản lý theo phạm vi được triển khai | Không được quản lý tài khoản khác |
| Quản lý phòng | Thêm, sửa, xóa, xem danh sách | Xem thông tin phòng của mình nếu được cấp quyền |
| Quản lý người thuê | Thêm, sửa, xem thông tin người thuê | Xem thông tin cá nhân của mình |
| Quản lý hợp đồng | Tạo, xem, cập nhật và gia hạn hợp đồng | Xem hợp đồng của mình |
| Xác nhận hợp đồng | Theo dõi trạng thái xác nhận | Xác nhận hợp đồng được giao |
| Xem PDF hợp đồng | Mở PDF hợp đồng | Mở PDF hợp đồng của mình nếu được cấp quyền truy cập |

Lưu ý: Chỉ ghi những quyền thực sự được kiểm tra trong code. Không xem việc ẩn nút trên giao diện là cơ chế phân quyền đầy đủ.

### Luồng nghiệp vụ chính

1. Admin đăng nhập hệ thống.
2. Admin tạo tài khoản cho người thuê.
3. Admin nhập hoặc cập nhật thông tin người thuê.
4. Admin chọn phòng và tạo hợp đồng thuê.
5. Người thuê đăng nhập bằng tài khoản được cấp.
6. Người thuê xem thông tin hợp đồng của mình.
7. Nếu hợp đồng đang chờ xác nhận, người thuê thực hiện xác nhận theo chức năng được triển khai.
8. Hệ thống tạo PDF và lưu thông tin đường dẫn theo cấu hình.
9. Admin và người thuê xem lại hợp đồng theo quyền truy cập.

---

## 3. Kiến trúc và cấu trúc module

Module 1 sử dụng WinForms C# và SQL Server.

Cấu trúc tham khảo:

```text
VisualProgrammingProject/
│
├── DAL/
│   └── Database.cs
│
├── Models/
│   └── Session.cs
│
├── Forms/
│   ├── FrmLogin.cs
│   ├── FrmMainAdmin.cs
│   ├── FrmMainTenant.cs
│   ├── FrmRooms.cs
│   ├── FrmTenants.cs
│   ├── FrmContracts.cs
│   ├── FrmContractSigning.cs
│   └── FrmContractDetail.cs
│
├── Services/
│   ├── ContractPdfService.cs
│   ├── GoogleDriveService.cs
│   └── ContractSignatureService.cs
│
└── Helpers/
    └── PasswordHelper.cs
```

Cần đối chiếu với Solution Explorer và cập nhật tên file nếu project thực tế có khác biệt.

### Vai trò các thành phần

- **Forms:** Hiển thị giao diện, nhận thao tác và gọi các chức năng nghiệp vụ.
- **Models:** Chứa dữ liệu và thông tin phiên đăng nhập.
- **DAL:** Thực hiện kết nối và truy vấn SQL Server.
- **Services:** Xử lý nghiệp vụ tạo PDF, xác nhận hợp đồng và tích hợp Google Drive.
- **Helpers:** Chứa các hàm hỗ trợ như xử lý mật khẩu.

Không nên đặt toàn bộ câu truy vấn SQL, xử lý PDF và Google Drive trực tiếp trong sự kiện Click của Form.

---

## 4. Database

Các bảng chính của Module 1:

| Bảng | Chức năng | Trường chính |
|---|---|---|
| Users | Lưu tài khoản đăng nhập | UserID, Username, PasswordHash, Role, IsActive, CreatedAt |
| Rooms | Quản lý phòng | RoomID, RoomName, Floor, Area, MonthlyRent, Status, CreatedAt |
| Tenants | Lưu thông tin người thuê | TenantID, UserID, FullName, Phone, Email, CitizenID, DateOfBirth, Gender, CreatedAt |
| Contracts | Quản lý hợp đồng | ContractID, RoomID, TenantID, StartDate, EndDate, RentPrice, Status, CreatedAt |

### Các trường mở rộng phục vụ xác nhận hợp đồng

Bảng `Contracts` có thể có thêm:

| Trường | Ý nghĩa |
|---|---|
| SignatureStatus | Trạng thái xác nhận hợp đồng |
| SignedAt | Thời gian xác nhận |
| SignedBy | Họ tên người xác nhận |
| PdfDriveUrl | Đường dẫn PDF trên Google Drive |
| PdfLocalPath | Đường dẫn PDF lưu tại máy |

Bảng `ContractSignatures` lưu lịch sử xác nhận:

| Trường | Ý nghĩa |
|---|---|
| SignatureID | Mã bản ghi xác nhận |
| ContractID | Mã hợp đồng |
| TenantID | Mã người thuê |
| SignedBy | Người xác nhận |
| SignedAt | Thời gian xác nhận |
| ConfirmationText | Nội dung xác nhận |

Tên và kiểu dữ liệu của các trường phải khớp với script SQL thực tế.

### Quan hệ dữ liệu

```text
Users
  |
  | 1 - 0..1 (theo thiết kế hiện tại)
  |
Tenants
  |
  | 1 - N
  |
Contracts
  |
  | N - 1
  |
Rooms

Contracts
  |
  | 1 - N hoặc 1 - 1 tùy ràng buộc thực tế
  |
ContractSignatures
```

Cần xác nhận lại các khóa ngoại, quy tắc một tài khoản có thể gắn với bao nhiêu hồ sơ người thuê và số lần xác nhận được lưu trước khi chốt sơ đồ.

---

## 5. Xác nhận hợp đồng và Google Drive

### Quy trình

1. Admin tạo hợp đồng cho người thuê.
2. Hợp đồng có trạng thái chờ xác nhận.
3. Người thuê đăng nhập và mở màn hình hợp đồng.
4. Người thuê kiểm tra thông tin hợp đồng.
5. Người thuê nhập họ tên và xác nhận.
6. `ContractSignatureService` kiểm tra hợp đồng và người thuê.
7. `ContractPdfService` tạo file PDF.
8. `GoogleDriveService` tải PDF lên Google Drive.
9. Hệ thống cập nhật trạng thái và đường dẫn PDF trong database.
10. Người dùng mở PDF từ màn hình chi tiết hợp đồng.

### Cấu hình Google Drive

Ứng dụng cần OAuth credentials và ID thư mục Drive được cấu hình.

Không commit các dữ liệu sau lên GitHub:

- `credentials.json`.
- Token OAuth.
- Thông tin bí mật hoặc thông tin xác thực tài khoản.

Không đặt hợp đồng chứa thông tin cá nhân ở chế độ công khai. Cần cấp quyền xem đúng tài khoản người dùng được phép truy cập.

### Giới hạn chức năng

Nếu chức năng chỉ yêu cầu người thuê nhập họ tên và tích xác nhận, cần mô tả đây là xác nhận điện tử mô phỏng. Không gọi đây là chữ ký số có chứng thư số nếu hệ thống chưa tích hợp nhà cung cấp chữ ký số.

---

## 6. Bảo mật và kiểm tra dữ liệu

- Kiểm tra quyền Admin/Tenant ở tầng xử lý nghiệp vụ.
- Người thuê chỉ được truy cập hồ sơ và hợp đồng thuộc tài khoản của mình.
- Không tin tưởng `TenantID` nhận trực tiếp từ giao diện; phải đối chiếu với phiên đăng nhập đã xác thực.
- Sử dụng truy vấn SQL có tham số.
- Mật khẩu cần được băm bằng phương pháp phù hợp, không lưu mật khẩu dạng văn bản thuần.
- Kiểm tra dữ liệu đầu vào trước khi ghi database.
- Không để lộ connection string hoặc OAuth token trong repository.
- Kiểm tra trạng thái hợp đồng trước khi xác nhận để tránh xác nhận lặp.
- Kiểm tra quyền truy cập file PDF trước khi mở.

---

## 7. Kiểm thử

Thực hiện các trường hợp kiểm thử sau và ghi lại kết quả thực tế:

| STT | Trường hợp kiểm thử | Kết quả cần đạt |
|---:|---|---|
| 1 | Đăng nhập Admin với thông tin hợp lệ | Mở giao diện Admin |
| 2 | Đăng nhập Tenant với thông tin hợp lệ | Mở giao diện Tenant |
| 3 | Đăng nhập sai mật khẩu | Từ chối đăng nhập |
| 4 | Admin tạo phòng | Phòng được lưu vào database |
| 5 | Admin cập nhật thông tin phòng | Dữ liệu được cập nhật |
| 6 | Admin tạo người thuê | Hồ sơ người thuê được lưu |
| 7 | Admin tạo tài khoản người thuê | Tài khoản được tạo và liên kết đúng hồ sơ |
| 8 | Admin tạo hợp đồng | Hợp đồng được lưu và liên kết đúng phòng/người thuê |
| 9 | Tenant xem hợp đồng | Chỉ hiển thị hợp đồng được phép xem |
| 10 | Tenant xác nhận hợp đồng | Trạng thái và thời gian xác nhận được lưu |
| 11 | Kiểm tra PDF | PDF được tạo đúng thông tin |
| 12 | Kiểm tra Google Drive | File được tải lên đúng thư mục |
| 13 | Mở chi tiết hợp đồng | Hiển thị đúng thông tin hợp đồng |
| 14 | Người không có quyền mở hợp đồng | Hệ thống từ chối truy cập |

Chỉ đánh dấu kiểm thử đạt sau khi chạy thực tế.

### Kịch bản demo

1. Đăng nhập Admin.
2. Tạo một phòng mới.
3. Tạo tài khoản và hồ sơ người thuê.
4. Tạo hợp đồng cho người thuê.
5. Đăng xuất Admin.
6. Đăng nhập bằng tài khoản người thuê.
7. Mở hợp đồng và xác nhận nếu hợp đồng đang chờ.
8. Kiểm tra PDF và thông tin trên Google Drive.
9. Đăng nhập lại Admin.
10. Kiểm tra trạng thái và mở chi tiết hợp đồng.

---

## 8. Tích hợp với các module khác

Module 1 cung cấp các dữ liệu nền tảng cho những chức năng khác:

- `UserID`: định danh tài khoản đăng nhập.
- `TenantID`: định danh hồ sơ người thuê.
- `RoomID`: định danh phòng.
- `ContractID`: định danh hợp đồng.

Các module cần dùng thống nhất kiểu dữ liệu, tên khóa và quy tắc liên kết với database chung.

Khi tích hợp Module 4, cần thống nhất cách lấy danh tính người dùng đang đăng nhập, vai trò và `TenantID`. Không tạo một bộ tài khoản hoặc danh sách người thuê độc lập nếu hệ thống chung đã có dữ liệu này.

---

## 9. Phạm vi hoàn thành

Cập nhật phần này theo tình trạng thực tế trước khi bàn giao:

- [ ] Đăng nhập và đăng xuất.
- [ ] Phân quyền Admin/Tenant.
- [ ] Quản lý tài khoản người thuê.
- [ ] Quản lý phòng.
- [ ] Quản lý thông tin người thuê.
- [ ] Tạo hợp đồng.
- [ ] Gia hạn hợp đồng.
- [ ] Xem chi tiết hợp đồng.
- [ ] Xác nhận hợp đồng.
- [ ] Tạo PDF.
- [ ] Upload PDF lên Google Drive.
- [ ] Kiểm thử SQL và quyền truy cập.
- [ ] Build Debug và Release.
- [ ] Kiểm tra tích hợp với các module khác.

**Lưu ý:** Checklist chỉ thể hiện các hạng mục cần nghiệm thu, không tự xác nhận rằng chúng đã hoàn thành.
