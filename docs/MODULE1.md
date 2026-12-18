# Module 1 — Quản lý Tài khoản, Phòng và Người thuê

## 1. Giới thiệu

Module 1 phụ trách các chức năng quản lý tài khoản, phòng, người thuê và hợp đồng trong hệ thống Smart Boarding House.

Module được xây dựng bằng C# WinForms, sử dụng SQL Server để lưu trữ dữ liệu. Đây là module nền tảng, cung cấp thông tin tài khoản, người thuê, phòng và hợp đồng cho các module khác tích hợp.

## 2. Công nghệ sử dụng

- C#: ngôn ngữ lập trình chính.
- Windows Forms: xây dựng giao diện desktop.
- SQL Server: quản lý cơ sở dữ liệu.
- Microsoft.Data.SqlClient: kết nối và thao tác với SQL Server.
- Visual Studio Community 2026: môi trường phát triển.
- GitHub: quản lý mã nguồn và phối hợp nhóm.
- QuestPDF: tạo file PDF hợp đồng.
- Google Drive API: hỗ trợ tải và lưu trữ file PDF hợp đồng.

## 3. Chức năng chính

### 3.1. Đăng nhập và phân quyền

- Đăng nhập bằng tài khoản đã được tạo trong hệ thống.
- Đăng xuất khỏi hệ thống.
- Phân biệt hai vai trò Admin và Tenant.
- Hiển thị giao diện và chức năng phù hợp với quyền của từng vai trò.
- Quản lý trạng thái hoạt động của tài khoản.

### 3.2. Quản lý phòng

Admin có thể:
- Xem danh sách phòng.
- Thêm phòng mới.
- Chỉnh sửa thông tin phòng.
- Cập nhật trạng thái phòng.
- Xem thông tin cơ bản của phòng như tên phòng, tầng, diện tích và giá thuê.

### 3.3. Quản lý người thuê

Admin có thể:
- Xem danh sách người thuê.
- Thêm thông tin người thuê.
- Chỉnh sửa thông tin người thuê.
- Liên kết người thuê với tài khoản đăng nhập.
- Theo dõi thông tin người thuê trong hệ thống.

### 3.4. Quản lý hợp đồng

Admin có thể:
- Tạo hợp đồng thuê phòng.
- Xem danh sách hợp đồng.
- Theo dõi thông tin phòng, người thuê, ngày bắt đầu, ngày kết thúc và giá thuê.
- Hỗ trợ gia hạn hợp đồng.
- Theo dõi trạng thái xác nhận hợp đồng.

Tenant có thể:
- Xem thông tin hợp đồng của mình.
- Nhận thông báo nhắc xác nhận hợp đồng khi có hợp đồng cần xác nhận.
- Xác nhận nội dung hợp đồng trên ứng dụng.
- Mở và xem file PDF hợp đồng sau khi hoàn tất quy trình.

### 3.5. Xác nhận hợp đồng và lưu trữ PDF

Quy trình tổng quát:

1. Admin tạo người thuê và hợp đồng trong hệ thống.
2. Người thuê đăng nhập vào ứng dụng.
3. Hệ thống hiển thị thông báo khi có hợp đồng đang chờ xác nhận.
4. Người thuê xem nội dung và thực hiện xác nhận trên ứng dụng.
5. Hệ thống tạo file PDF hợp đồng.
6. File PDF được tải lên Google Drive.
7. Thông tin trạng thái xác nhận và đường dẫn file được lưu trong SQL Server.
8. Người thuê và Admin có thể mở file hợp đồng theo quyền được cấp.

**Lưu ý:** Chức năng xác nhận bằng tên và thao tác đồng ý trên giao diện là quy trình xác nhận mô phỏng của ứng dụng; không nên xem đây là chữ ký số được chứng thực hoặc chữ ký điện tử đáp ứng mọi yêu cầu pháp lý.

## 4. Phân quyền người dùng

| Chức năng | Admin | Tenant |
|---|---|---|
| Đăng nhập / Đăng xuất | Có | Có |
| Quản lý phòng | Có | Không |
| Quản lý người thuê | Có | Không |
| Quản lý tài khoản người thuê | Có | Không |
| Tạo hợp đồng | Có | Không |
| Gia hạn hợp đồng | Có | Không |
| Xem hợp đồng | Có | Hợp đồng của mình |
| Xác nhận hợp đồng | Không | Có |
| Xem PDF hợp đồng | Có quyền | Hợp đồng của mình |

Quyền thực tế cần được kiểm tra ở cả giao diện và tầng xử lý dữ liệu, không chỉ dựa vào việc ẩn hoặc hiện nút trên Form.

## 5. Cấu trúc và kiến trúc

Module sử dụng cách tổ chức theo các nhóm chức năng:

- `DAL/`: kết nối và thao tác với SQL Server.
- `Models/`: các lớp dữ liệu và thông tin phiên đăng nhập.
- `Forms/`: giao diện WinForms.
- `Services/`: xử lý nghiệp vụ như tạo PDF, xác nhận hợp đồng và Google Drive.
- `Helpers/`: các thành phần hỗ trợ dùng chung nếu có.

Một số Form chính:

| Form | Chức năng |
|---|---|
| `FrmLogin` | Đăng nhập |
| `FrmMainAdmin` | Giao diện chính Admin |
| `FrmMainTenant` | Giao diện chính Tenant |
| `FrmRooms` | Quản lý phòng |
| `FrmTenants` | Quản lý người thuê |
| `FrmContracts` | Quản lý hợp đồng |
| `FrmContractSigning` | Xác nhận hợp đồng |
| `FrmContractDetail` | Xem chi tiết hợp đồng |

Một số lớp xử lý nghiệp vụ:

| Class | Chức năng |
|---|---|
| `Database` | Kết nối và thực thi truy vấn SQL |
| `Session` | Lưu thông tin người dùng đang đăng nhập |
| `ContractPdfService` | Tạo PDF hợp đồng |
| `GoogleDriveService` | Tải PDF lên Google Drive |
| `ContractSignatureService` | Xử lý quy trình xác nhận hợp đồng |

Tên file và cấu trúc thư mục cần được đối chiếu với mã nguồn thực tế của repository trước khi hoàn thiện tài liệu.

## 6. Cơ sở dữ liệu

Các bảng chính của Module 1:

| Bảng | Mục đích |
|---|---|
| `Users` | Lưu tài khoản, mật khẩu đã mã hóa/băm, vai trò và trạng thái |
| `Rooms` | Lưu thông tin phòng và giá thuê |
| `Tenants` | Lưu thông tin người thuê |
| `Contracts` | Lưu thông tin hợp đồng thuê phòng |
| `ContractSignatures` | Lưu thông tin xác nhận hợp đồng |

Một số trường mở rộng được sử dụng cho quy trình hợp đồng:

- `SignatureStatus`: trạng thái xác nhận.
- `SignedAt`: thời điểm xác nhận.
- `SignedBy`: người thực hiện xác nhận.
- `PdfDriveUrl`: đường dẫn PDF trên Google Drive.
- `PdfLocalPath`: đường dẫn PDF lưu cục bộ.

Các trường mở rộng cần tồn tại trong database trước khi chạy những chức năng tương ứng. Hãy sử dụng script SQL thực tế của dự án để tạo hoặc cập nhật database.

## 7. Cấu hình và chạy chương trình

### 7.1. Yêu cầu môi trường

- Windows.
- Visual Studio Community 2026.
- .NET 10 SDK.
- SQL Server.
- SQL Server Management Studio (SSMS).
- Kết nối Internet khi sử dụng chức năng Google Drive.

### 7.2. Chuẩn bị cơ sở dữ liệu

1. Mở SQL Server Management Studio.
2. Kết nối đến SQL Server đang sử dụng.
3. Tạo database `SmartBoardingHouseDB` nếu database chưa tồn tại.
4. Mở và chạy script SQL của dự án để tạo bảng và dữ liệu cần thiết.
5. Kiểm tra các bảng `Users`, `Rooms`, `Tenants`, `Contracts` và `ContractSignatures`.

### 7.3. Cấu hình chuỗi kết nối

Mở file `DAL/Database.cs` và kiểm tra chuỗi kết nối SQL Server.

Ví dụ:

```csharp
@"Data Source=localhost\SQL2025DEV;Initial Catalog=SmartBoardingHouseDB;Integrated Security=True;TrustServerCertificate=True;";
```

Thay `localhost\SQL2025DEV` bằng tên SQL Server instance đang cài trên máy của bạn. Không sử dụng nguyên chuỗi ví dụ nếu instance thực tế khác.

### 7.4. Chạy ứng dụng

1. Mở file `Visual Programming Project.slnx` bằng Visual Studio 2026.
2. Chờ Visual Studio tải các project và NuGet packages.
3. Kiểm tra cấu hình database.
4. Chọn project WinForms làm Startup Project.
5. Build Solution.
6. Chạy ứng dụng bằng nút Start trong Visual Studio.

## 8. Cấu hình Google Drive

Để sử dụng chức năng tải PDF hợp đồng lên Google Drive:

1. Chuẩn bị Google Cloud project.
2. Bật Google Drive API.
3. Cấu hình OAuth theo phương thức xác thực mà project đang sử dụng.
4. Đặt file thông tin xác thực đúng vị trí mà `GoogleDriveService` yêu cầu.
5. Cấu hình ID thư mục Google Drive dùng để lưu hợp đồng.
6. Chạy thử chức năng tải PDF và kiểm tra kết quả.

Không đưa file thông tin xác thực, token hoặc thông tin bí mật lên GitHub. Không nên cấp quyền công khai cho thư mục hợp đồng vì file có thể chứa thông tin cá nhân của người thuê.

## 9. Kiểm thử

Các trường hợp nên kiểm thử trước khi tích hợp:

| STT | Trường hợp | Kết quả mong đợi |
|---|---|---|
| 1 | Đăng nhập bằng tài khoản hợp lệ | Vào đúng giao diện theo vai trò |
| 2 | Đăng nhập sai thông tin | Hiển thị thông báo lỗi |
| 3 | Admin mở chức năng quản lý phòng | Hiển thị và thao tác được danh sách phòng |
| 4 | Admin thêm hoặc sửa phòng | Dữ liệu được cập nhật trong database |
| 5 | Admin thêm người thuê | Thông tin được lưu đúng |
| 6 | Admin tạo hợp đồng | Hợp đồng được lưu đúng |
| 7 | Tenant đăng nhập khi có hợp đồng chờ xác nhận | Hiển thị nhắc xác nhận |
| 8 | Tenant xác nhận hợp đồng | Trạng thái xác nhận được cập nhật |
| 9 | Tạo PDF hợp đồng | File PDF được tạo |
| 10 | Tải PDF lên Google Drive | Nhận được đường dẫn file hợp lệ |
| 11 | Mở chi tiết hợp đồng | Hiển thị đúng thông tin hợp đồng |
| 12 | Tenant truy cập hợp đồng của người khác | Bị từ chối truy cập |

Chỉ đánh dấu các trường hợp đã thực sự chạy và kiểm tra thành công trong quá trình kiểm thử.

## 10. Tích hợp với các Module khác

Module 1 cung cấp các thông tin nền tảng để các module khác sử dụng:

- `UserID`: định danh tài khoản đăng nhập.
- `TenantID`: định danh người thuê.
- `RoomID`: định danh phòng.
- `ContractID`: định danh hợp đồng.

Khi tích hợp, các module cần sử dụng đúng định danh và thông tin người dùng đang đăng nhập. Không tự tạo dữ liệu tài khoản hoặc người thuê khác với dữ liệu của Module 1 nếu mục tiêu là dùng chung hệ thống.

## 11. Phạm vi và giới hạn

- Module tập trung vào tài khoản, phòng, người thuê và hợp đồng.
- Quy trình xác nhận hợp đồng trên ứng dụng không đồng nghĩa với việc đã triển khai chữ ký số được chứng thực.
- Chức năng Google Drive phụ thuộc vào cấu hình API và thông tin xác thực hợp lệ.
- Các module khác có thể có dữ liệu demo hoặc database riêng; cần kiểm tra tài liệu từng module trước khi tích hợp.

## 12. Checklist hoàn thành

- [ ] Đăng nhập và đăng xuất.
- [ ] Phân quyền Admin/Tenant.
- [ ] Quản lý phòng.
- [ ] Quản lý người thuê.
- [ ] Quản lý tài khoản người thuê.
- [ ] Tạo và gia hạn hợp đồng.
- [ ] Tenant xác nhận hợp đồng.
- [ ] Tạo PDF hợp đồng.
- [ ] Tải PDF lên Google Drive.
- [ ] Mở và xem chi tiết hợp đồng.
- [ ] Kiểm tra quyền truy cập dữ liệu.
- [ ] Kiểm thử trên database thực tế.
- [ ] Kiểm tra khả năng tích hợp với các module khác.
