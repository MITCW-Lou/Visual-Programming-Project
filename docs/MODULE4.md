# Module 4 — Thông báo, Bảo trì và An ninh

## Chạy ứng dụng

Yêu cầu: Windows và .NET 10 SDK (project dùng `net10.0-windows`, WinForms).
Tại thư mục repository:

```powershell
dotnet build "Visual Programming Project.slnx"
dotnet run --project VisualProgrammingProject -- --module4
```

Tham số `--module4` mở trực tiếp Module 4 để học/test, không yêu cầu SQL.
Chọn tài khoản mô phỏng và mở chức năng. Đóng cửa sổ chức năng để đổi tài khoản.
Các cửa sổ mở dạng modal nên không đổi vai trò trong lúc sửa dữ liệu.
Chỉ khi dùng --module4, dữ liệu thử mới mất khi thoát.

Chạy không có tham số mở PreviewShell với giao diện Guna UI2. Module 4 dùng
chung phiên đăng nhập của PreviewStore và lưu dữ liệu trong SQL Server. Chạy riêng với
--module4 dùng bộ đổi vai trò và các tài khoản dưới đây.

| Tài khoản mẫu | UserID | TenantID | Quyền ra vào ban đầu |
|---|---:|---:|---|
| Admin | 1 | — | Không dùng để giả lập cư dân |
| Nguyễn An / P101 | 2 | 101 | Được phép |
| Trần Bình / P102 | 3 | 102 | Không được phép |

Chế độ --module4 không kết nối SQL. Vân tay và mở cửa luôn là mô phỏng.
Không thu thập dữ liệu sinh trắc học. Các kết quả mở cửa chỉ là kết quả mô phỏng.

## Chức năng và quyền

| Chức năng | Admin | Tenant |
|---|---|---|
| Thông báo | Thêm/sửa/xóa, tìm kiếm, lọc, chi tiết | Đọc, tìm kiếm, lọc, chi tiết |
| Bảo trì | Xem tất cả, lọc, chi tiết, cập nhật trạng thái/ghi chú | Gửi yêu cầu, chỉ xem/lọc/đọc yêu cầu của mình |
| Thất lạc/nhặt được | Đăng tin, tìm/lọc, chi tiết, cập nhật trạng thái | Đăng cả hai loại tin, tìm/lọc và đọc chi tiết |
| Ra vào | Cấp/thu hồi quyền, xem quyền và toàn bộ lịch sử | Xem quyền của mình, thử vân tay khớp/sai và mở cửa giả lập |

Quyền ghi được kiểm tra tại BUS, không chỉ bằng việc ẩn nút.
Tenant không thể lấy yêu cầu bảo trì của người khác bằng ID.
Hoàn thành/từ chối bảo trì phải có ghi chú. Admin được đổi lại trạng thái khi cần sửa xử lý.
Chỉ Admin cập nhật trạng thái tin thất lạc theo phạm vi phân quyền hiện tại.

## Kiến trúc theo BT05

```text
GUI (sự kiện Click, đọc ô nhập, hiển thị DataTable)
  -> BUS (kiểm tra quyền, dữ liệu và nghiệp vụ)
    -> DAO / Repository interface (đọc, ghi dữ liệu)
DTO là các class truyền dữ liệu giữa các tầng.

Modules/Module4/
  GUI/Frm{Notifications,Maintenance,LostFound,AccessHistory}.cs
  GUI/FrmModule4Demo.cs
  GUI/UiSupport.cs
  BUS/{Notification,Maintenance,LostFound,Access,Authorization}BUS.cs
  DAO/Interfaces/Repositories.cs
  DAO/Mock/Mock*Repository.cs
  DAO/Mock/MockSeedData.cs
  DTO/*DTO.cs
  DTO/Enums.cs
  Helpers/{UserContext,DisplayText}.cs
  Module4Composition.cs
```

Cách tổ chức tương ứng bài `23521048_BT05`: GUI lấy dữ liệu màn hình vào DTO,
gọi BUS; BUS kiểm tra rồi gọi DAO. GUI nhận kết quả và tải lại DataGridView qua
DataTable. Mỗi nút có hàm được đặt tên như `btnThem_Click`, `btnSua_Click`,
`btnTimKiem_Click`; hàm `LayDuLieuManHinh` tạo DTO từ ô nhập.

Ví dụ thông báo: `btnThem_Click` mở hộp nhập; khi Lưu, GUI gọi
`bus.SaveAsync(LayDuLieuManHinh(edit, id))`. BUS kiểm tra Admin, tiêu đề và nội dung;
nếu Id bằng 0 thì thêm mới, nếu có Id thì cập nhật. DAO tự cấp Id; GUI tải lại bảng.

DTO dùng class, constructor và thuộc tính get/set; không dùng record/with.
DAO trả bản sao DTO để việc sửa ô nhập hoặc đối tượng bên ngoài không tự thay đổi
kho dữ liệu. Đã bỏ MemoryTable generic dùng chung và reflection khi lấy Id của dòng.
Điều kiện vân tay được trình bày bằng if/else: sai vân tay, không có quyền, hoặc được phép.

Giữ async/await và interface Repository để dùng chung BUS cho SQL và bộ nhớ.
không chép phần Provider/Stored Procedure của BT05 trong lần refactor này.
`Mock*Repository` chính là các lớp DAO mẫu, mỗi nhóm có một file riêng.
`Module4Composition` tạo một bộ DAO/BUS dùng chung trong phiên. GUI không đọc danh sách
bộ nhớ trực tiếp và không tự tạo DAO mới mỗi lần bấm nút.

`UiSupport` gom bố cục, hộp nhập, thông báo lỗi và khóa nút khi đang xử lý.
Các form dùng Guna UI2 qua AppButton, AppTextBox, AppComboBox và Guna2DataGridView.
Các lớp này dùng chung giao diện với những module còn lại.

### Khi ghép code cũ

Namespace đổi: Forms -> GUI, Services -> BUS, Models -> DTO, Repositories -> DAO
(trong phạm vi Modules.Module4). Các lớp Service đổi hậu tố thành BUS, các model
đổi hậu tố thành DTO. `AuthorizationBUS` chuyển vào BUS. SaveAsync của thông báo
và CreateAsync của bảo trì/thất lạc nhận DTO. Cần cập nhật using và các nơi gọi API
này khi ghép với unofficial_code; không giữ đồng thời hai bản Module 4 trong project.

## Tích hợp SQL Server và Module 1

Chạy ứng dụng bình thường để dùng Guna UI và SQL. Tài khoản, vai trò và TenantID lấy từ Users và Tenants.
PreviewApplication.CreateSql tạo DAO trong DAO/SqlDao.cs và chuyển vào BUS. Cả bốn form dùng chung phiên đăng nhập.
Tham số --module4 chỉ dành cho bài thực hành độc lập trong bộ nhớ.

Máy hiện tại dùng Windows Authentication, server (localdb)\MSSQLLocalDB, database SQL2025DEV.
Máy khác có thể đặt SMARTSTAY_SQL_CONNECTION trỏ tới database riêng. Ví dụ cho cấu hình cũ trong PowerShell

    $env:SMARTSTAY_SQL_CONNECTION = 'Server=localhost\SQL2025DEV;Database=SmartBoardingHouseDB;Integrated Security=True;TrustServerCertificate=True'
    sqlcmd -S 'localhost\SQL2025DEV' -d SmartBoardingHouseDB -E -C -b -i UpgradeSmartStay.sql
    dotnet run --project VisualProgrammingProject

Chạy script trên database đã chọn. Script bổ sung bảng và cột còn thiếu, giữ dữ liệu hiện có và không tạo tài khoản mặc định.
Cần có tài khoản quản trị trong Users để đăng nhập. Không chạy script dữ liệu mẫu trên database đang sử dụng.

Kiểm thử từ thư mục gốc bằng lệnh dưới đây. Bài kiểm thử đọc cấu hình hiện tại rồi tạo và xóa một database riêng trên LocalDB.

    dotnet run --project tests/Preview.Tests -- --sql

| Bảng SQL | Model | Trường chính |
|---|---|---|
| AppNotifications | NotificationDTO | Id, Title, Content, Category, CreatedByUserId, CreatedAt, UpdatedAt |
| MaintenanceRequests | MaintenanceRequestDTO | Id, TenantId, Room, Title, Description, Status, ProcessingNotes, CreatedAt, UpdatedAt |
| LostFoundItems | LostFoundItemDTO | Id, PostedByUserId, TenantId (nullable), Title, Description, Location, Contact, Type, Status, CreatedAt, UpdatedAt |
| AccessLogs | AccessLogDTO | Id, UserId, TenantId, OccurredAt, Result, DoorOpened, Reason |
| Chờ thống nhất: quyền ra vào | AccessPermissionDTO | TenantId, IsGranted, ChangedByUserId, UpdatedAt |

- ID hiện là `int` tạm thời; khóa và quan hệ UserID/TenantID phải thống nhất với nhóm.
  Nếu đổi kiểu ID ở database, thống nhất lớp ánh xạ hoặc cập nhật contract trước tích hợp.
- Lưu thời gian UTC bằng `DateTimeOffset`; giao diện hiển thị giờ địa phương.
- Giới hạn dữ liệu: tiêu đề/địa điểm/liên hệ 200 ký tự; phòng 50; nội dung/mô tả/ghi chú 4000.
  Repository SQL cần dùng Unicode, tham số hóa truy vấn và ràng buộc tương ứng.
- Không trả `IQueryable`, đối tượng connection hoặc entity theo dõi trực tiếp ra UI.
  `AddAsync` trả bản ghi có ID; update/delete không tìm thấy phải báo lỗi.
- Giữ ánh xạ enum ổn định; quy định FK, ràng buộc và migration cùng nhóm sau.
- AccessLog chỉ có thêm/đọc. Chưa có quyền thì mặc định từ chối. Ghi log cả vân tay
  sai và không có quyền. Nếu ghi log thất bại, BUS không trả kết quả mở cửa thành công.
- `SemaphoreSlim` đồng bộ thao tác quyền/xác thực trong một phiên demo. Hệ thống SQL
  nhiều tiến trình hoặc thiết bị thật cần thiết kế transaction, concurrency và audit ở
  server phù hợp; khóa bộ nhớ hiện tại không thay thế các bảo đảm đó.
- Quyền cấp/thu hồi lưu người thay đổi gần nhất và thời điểm. Nhật ký đầy đủ mọi lần
  thay đổi quyền chưa thuộc phạm vi yêu cầu hiện tại.

## Kiểm thử

Test runner không cần package test bên ngoài, trả exit code 1 nếu có lỗi.
Đây là console test harness; chạy bằng `dotnet run`, không phải `dotnet test`.

```powershell
# Kiểm thử nghiệp vụ, dữ liệu và phân quyền
dotnet run --project tests/Module4.Tests

# Thêm kiểm thử form, thao tác nhập/lưu và ảnh render (cần Windows desktop session)
dotnet run --project tests/Module4.Tests -- --ui-smoke

# Kiểm tra cấu hình phát hành
dotnet build "Visual Programming Project.slnx" -c Release
```

Lần kiểm chứng triển khai: **95 assertions đạt**, gồm kiểm tra nghiệp vụ/DAO,
bản sao DTO, phân quyền và form/thao tác. Ảnh kiểm tra được tạo trong `work/qa` (không commit).
Đây là kiểm thử tự động và render, không phải chứng nhận tương thích mọi DPI/độ phân giải.

Kịch bản feedback nhanh:

1. Admin tạo thông báo, tìm/lọc rồi sửa/xóa; thử bỏ trống tiêu đề.
2. Chuyển Nguyễn An: xem thông báo, gửi bảo trì; đổi Trần Bình để kiểm tra không thấy yêu cầu đó.
3. Admin xử lý bảo trì và ghi chú; Nguyễn An xem lại kết quả.
4. Tenant đăng tin thất lạc/nhặt được, Admin cập nhật đã trao trả hoặc đóng tin.
5. Nguyễn An thử vân tay khớp/sai. Admin thu hồi quyền; Nguyễn An thử khớp lại phải bị từ chối.
6. Admin cấp quyền Trần Bình, đổi sang tài khoản này để thử; quay lại Admin kiểm tra lịch sử.
7. Đóng/mở demo giữ dữ liệu; thoát hẳn ứng dụng rồi chạy lại phải trở về dữ liệu mẫu.

## Phạm vi hoàn thành

Đã triển khai bốn form, BUS phân quyền, mock repository, dữ liệu mẫu, demo role switcher,
test harness và tài liệu tích hợp. Build Debug và Release được kiểm tra trong quá trình bàn giao.
Bản chính dùng SQL Server và đăng nhập chung. Chưa kết nối thiết bị thật.
