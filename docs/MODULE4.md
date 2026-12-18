# Module 4 — Thông báo, Bảo trì và An ninh

## Chạy ứng dụng

Yêu cầu: Windows và .NET 10 SDK (project dùng `net10.0-windows`, WinForms).
Tại thư mục repository:

```powershell
dotnet build "Visual Programming Project.slnx"
dotnet run --project VisualProgrammingProject
```

Trong `Form1`, bấm **Mở Module 4**. Chọn tài khoản mô phỏng và mở chức năng.
Đóng cửa sổ chức năng để đổi tài khoản. Các cửa sổ mở dạng modal nên không đổi
vai trò trong lúc sửa dữ liệu. Đóng/mở lại màn hình demo vẫn giữ cùng bộ dữ liệu;
thoát ứng dụng sẽ mất các thay đổi.

| Tài khoản mẫu | UserID | TenantID | Quyền ra vào ban đầu |
|---|---:|---:|---|
| Admin | 1 | — | Không dùng để giả lập cư dân |
| Nguyễn An / P101 | 2 | 101 | Được phép |
| Trần Bình / P102 | 3 | 102 | Không được phép |

Không sử dụng SQL Server, connection string, database thật, SDK vân tay hay thiết bị cửa.
Không thu thập dữ liệu sinh trắc học. Các kết quả mở cửa chỉ là kết quả mô phỏng.

## Chức năng và quyền

| Chức năng | Admin | Tenant |
|---|---|---|
| Thông báo | Thêm/sửa/xóa, tìm kiếm, lọc, chi tiết | Đọc, tìm kiếm, lọc, chi tiết |
| Bảo trì | Xem tất cả, lọc, chi tiết, cập nhật trạng thái/ghi chú | Gửi yêu cầu, chỉ xem/lọc/đọc yêu cầu của mình |
| Thất lạc/nhặt được | Đăng tin, tìm/lọc, chi tiết, cập nhật trạng thái | Đăng cả hai loại tin, tìm/lọc và đọc chi tiết |
| Ra vào | Cấp/thu hồi quyền, xem quyền và toàn bộ lịch sử | Xem quyền của mình, thử vân tay khớp/sai và mở cửa giả lập |

Quyền ghi được kiểm tra tại service, không chỉ bằng việc ẩn nút.
Tenant không thể lấy yêu cầu bảo trì của người khác bằng ID.
Hoàn thành/từ chối bảo trì phải có ghi chú. Admin được đổi lại trạng thái khi cần sửa xử lý.
Chỉ Admin cập nhật trạng thái tin thất lạc theo phạm vi phân quyền hiện tại.

## Kiến trúc

```text
Form -> Service -> Repository interface -> Mock Repository
           |
           +-> AuthorizationService -> ICurrentUserContext

Modules/Module4/
  Models/Entities.cs
  Repositories/Interfaces/Repositories.cs
  Repositories/Mock/MockRepositories.cs
  Repositories/Mock/MockSeedData.cs
  Services/{Notification,Maintenance,LostFound,Access}Service.cs
  Forms/Frm{Notifications,Maintenance,LostFound,AccessHistory}.cs
  Forms/FrmModule4Demo.cs
  Forms/UiSupport.cs
  Helpers/{UserContext,DisplayText}.cs
  Module4Composition.cs
```

Models và interface được gom theo nhóm trong file để giữ project nhỏ, nhưng từng
repository có lớp/interface riêng. Form không truy cập mock hoặc danh sách dữ liệu
trực tiếp. `Module4Composition` tạo service và inject dependency qua constructor.
Mỗi phiên chỉ tạo một bộ repository dùng chung. Mock lưu record bất biến, trả snapshot,
tự cấp ID, kiểm tra bản ghi mất và hỗ trợ CancellationToken.

`Form1.cs` chỉ thêm lời gọi `InitializeModule4Launcher()`; nút và vòng đời demo nằm
trong partial `Form1.Module4.cs`. `Program.cs`, Designer và resource gốc được giữ nguyên.

## Tích hợp Module 1

1. Cài đặt `ICurrentUserContext` từ phiên đăng nhập thật: `Current` gồm UserId,
   TenantId, DisplayName, Role. Dùng danh tính được hệ thống xác thực, không lấy từ form nhập.
2. Cung cấp danh sách cư dân hợp lệ cho `tenantDirectory` tại composition root.
   Demo dùng snapshot hai cư dân. Khi hệ thống chung có quản lý cư dân động, nạp lại
   danh sách tại vòng đời phiên phù hợp hoặc bổ sung provider danh sách ở tầng composition/service.
3. Tạo `Module4Composition` với context và repository của ứng dụng chung. Mở bốn Form
   bằng service và `Authorization` tương ứng. Bỏ `FrmModule4Demo` và launcher khi
   navigation thật đã sẵn sàng; không phải sửa bốn form nghiệp vụ.
4. Đóng cửa sổ nghiệp vụ khi đăng xuất/đổi phiên. Không dùng role switcher demo trong bản thật.

## Tích hợp SQL Server sau này

Chưa có script hoặc lớp kết nối SQL trong giai đoạn này. Tạo các lớp
`SqlNotificationRepository`, `SqlMaintenanceRepository`, `SqlLostFoundRepository`,
`SqlAccessLogRepository`, `SqlAccessPermissionRepository` thực hiện các interface hiện có,
rồi thay dependency tại composition root. Không cần thay giao diện hoặc logic nghiệp vụ
cho việc thay nơi lưu dữ liệu.

| Bảng dự kiến | Model | Trường chính |
|---|---|---|
| Notifications | Notification | Id, Title, Content, Category, CreatedByUserId, CreatedAt, UpdatedAt |
| MaintenanceRequests | MaintenanceRequest | Id, TenantId, Room, Title, Description, Status, ProcessingNotes, CreatedAt, UpdatedAt |
| LostFoundItems | LostFoundItem | Id, PostedByUserId, TenantId (nullable), Title, Description, Location, Contact, Type, Status, CreatedAt, UpdatedAt |
| AccessLogs | AccessLog | Id, UserId, TenantId, OccurredAt, Result, DoorOpened, Reason |
| Chờ thống nhất: quyền ra vào | AccessPermission | TenantId, IsGranted, ChangedByUserId, UpdatedAt |

- ID hiện là `int` tạm thời; khóa và quan hệ UserID/TenantID phải thống nhất với nhóm.
  Nếu đổi kiểu ID ở database, thống nhất lớp ánh xạ hoặc cập nhật contract trước tích hợp.
- Lưu thời gian UTC bằng `DateTimeOffset`; giao diện hiển thị giờ địa phương.
- Giới hạn dữ liệu: tiêu đề/địa điểm/liên hệ 200 ký tự; phòng 50; nội dung/mô tả/ghi chú 4000.
  Repository SQL cần dùng Unicode, tham số hóa truy vấn và ràng buộc tương ứng.
- Không trả `IQueryable`, đối tượng connection hoặc entity theo dõi trực tiếp ra UI.
  `AddAsync` trả bản ghi có ID; update/delete không tìm thấy phải báo lỗi.
- Giữ ánh xạ enum ổn định; quy định FK, ràng buộc và migration cùng nhóm sau.
- AccessLog chỉ có thêm/đọc. Chưa có quyền thì mặc định từ chối. Ghi log cả vân tay
  sai và không có quyền. Nếu ghi log thất bại, service không trả kết quả mở cửa thành công.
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

Lần kiểm chứng triển khai: **90 assertions đạt**, gồm **56** kiểm tra nghiệp vụ/repository
và **34** kiểm tra form/thao tác. Ảnh kiểm tra được tạo trong `work/qa` (không commit).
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

Đã triển khai bốn form, service phân quyền, mock repository, dữ liệu mẫu, demo role switcher,
test harness và tài liệu tích hợp. Build Debug và Release được kiểm tra trong quá trình bàn giao.
SQL Server, database chung, đăng nhập thật và thiết bị thật thuộc giai đoạn sau.
