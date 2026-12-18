# unofficial_code — bản tích hợp để xem thử

## Nguồn đã ghép

| Nhánh | Commit nguồn | Cách dùng |
|---|---|---|
| member-1-account-room-tenant | d248e72 | Giữ source đăng nhập, phòng, người thuê và hợp đồng đầy đủ |
| laundry-management | ba9516e | Giữ source máy giặt, đặt chỗ, hàng chờ, phiên giặt, lịch sử và thông báo |
| member-3-finance | f2b56a0 | Dùng trực tiếp forms/services/repository mẫu của Module 3 |
| member-4-notifications-security | 2dad0ce | Dùng trực tiếp forms/services/repository mẫu của Module 4 |

Nhánh bắt đầu từ Module 4; ba merge commit giữ lịch sử nguồn. Khi xung đột,
giữ form người thuê/hợp đồng đầy đủ của Module 1, giữ cả hai bộ test Module 3/4,
thống nhất namespace Designer về `VisualProgrammingProject.Forms`.
Không lấy các commit xóa source trên `main`; không sửa nhánh của thành viên.

## Chạy thử

Windows, .NET 10 SDK:

```powershell
dotnet run --project VisualProgrammingProject -- --demo-admin
```

Hoặc mở `Run-UnofficialDemo.cmd`. Bỏ `--demo-admin` để bắt đầu ở trạng thái chưa đăng nhập.

| Vai trò | Tài khoản | Mật khẩu demo |
|---|---|---|
| Admin | admin | Admin@123 |
| Tenant P101 | tenant1 | Tenant@123 |
| Tenant P102 | tenant2 | Tenant@123 |
| Tenant P103 | tenant3 | Tenant@123 |

Các tài khoản do Admin tạo có thể đăng nhập ngay trong phiên. Đổi tài khoản/đăng xuất
không mất dữ liệu; thoát toàn bộ ứng dụng sẽ mất mọi thay đổi. Không nhập thông tin thật.

## Cách ghép chạy offline

`Program` mở `PreviewShell`; `PreviewApplication` tạo một bộ dữ liệu và service cho cả phiên.
`PreviewStore` cung cấp:

- Tài khoản và phiên dùng chung, tái sử dụng PasswordHelper PBKDF2 từ Module 1.
- Hai adapter `ICurrentUserContext` cho Module 3/4, cùng UserID/TenantID/Role.
- `ITenantBillingDirectory` từ danh sách hợp đồng hiệu lực trong bộ nhớ.
- Danh sách Tenant cho quyền ra vào được cập nhật khi thêm/sửa/khóa/mở tài khoản.
- Dữ liệu mẫu phòng, người thuê, hợp đồng, máy giặt, lượt giặt, hàng chờ và thông báo giặt.

Để đáp ứng lựa chọn **không SQL**, phần account/room/contract/laundry có màn hình và
bộ xử lý offline riêng trong `Preview/`. Source SQL gốc vẫn nằm ở `Forms/`, `DAL/`,
`Models/`, `Helpers/` để tiếp tục tích hợp thật sau; các màn hình đó không được mở từ
trang chính offline. `Database.GetConnection()` bị chặn rõ ràng trong nhánh thử này.
Đây không phải bản đã chuyển toàn bộ truy vấn SQL sang repository hoặc chứng minh
các transaction SQL gốc hoạt động. Không dùng nhánh preview này thay bản phát hành thật.

## Phạm vi dùng thử

| Nhóm | Chức năng trên giao diện tích hợp |
|---|---|
| Tài khoản/người thuê | Đăng nhập, đăng xuất, tạo/sửa người thuê, đổi mật khẩu, điện thoại/email/CCCD mẫu, khóa/mở khóa |
| Phòng | Thêm/sửa/xóa phòng chưa có hợp đồng, giá, tầng, diện tích, sức chứa, bảo trì, tìm kiếm |
| Hợp đồng | Tạo hợp đồng, kiểm tra trùng lịch/sức chứa, gia hạn, kết thúc; Tenant chỉ xem hợp đồng của mình |
| Máy giặt | Quản lý máy, giữ chỗ 5 phút, chọn chế độ, bắt đầu, trả máy, giặt tiếp, hủy giữ chỗ, hàng chờ FIFO, tự cấp máy, hết hạn, lịch sử, thông báo |
| Tài chính | Hóa đơn điện/nước/phòng/dịch vụ, thanh toán một phần/đủ, công nợ, nhắc nợ riêng, báo cáo doanh thu theo kỳ hóa đơn |
| Cộng đồng/an ninh | Thông báo chung, bảo trì, thất lạc/nhặt được, quyền ra vào và vân tay/cửa mô phỏng |

Máy giặt tái sử dụng danh mục chế độ gốc `LaundryWashModeDAL`: nhanh 30 phút,
thường 60 phút, chuyên sâu 90 phút. Có thể bấm **Trả máy / Hoàn tất** để thử kết thúc
ngay mà không cần chờ hết thời gian. Bộ đếm chạy khi ứng dụng còn mở; bấm Làm mới
để cập nhật bảng. Hàng chờ được xử lý trước khi cho phép đặt/giặt tiếp để không vượt hàng.

## Kịch bản thử liên module

1. Admin tạo người thuê mới, nhập mật khẩu demo, tạo phòng hoặc dùng P104.
2. Tạo hợp đồng bắt đầu hôm nay cho người đó.
3. Mở Hóa đơn: người vừa tạo đã có trong danh sách lập hóa đơn.
4. Lập hóa đơn, ghi nhận thanh toán một phần, mở Công nợ và gửi nhắc tiền.
5. Đổi sang tài khoản mới: chỉ thấy hóa đơn/nhắc nợ của mình; gửi yêu cầu bảo trì.
6. Admin xử lý yêu cầu, cấp quyền ra vào; Tenant thử vân tay khớp/sai.
7. Tenant1 đặt máy 01 và bắt đầu; Tenant2 đặt máy 02 và bắt đầu.
8. Tenant3 vào hàng chờ. Tenant1 trả máy; máy 01 được giữ cho Tenant3 và có thông báo.
9. Tenant3 mở Lượt đặt/Lịch sử, chọn lượt được cấp, bắt đầu hoặc hủy giữ chỗ.
10. Admin khóa một tài khoản; tài khoản đó không đăng nhập được nữa.

## Giới hạn có chủ ý của bản xem thử

- Không có lưu dữ liệu bền vững, migration, SQL transaction, phần cứng hoặc thanh toán ngân hàng thật.
- Luồng offline của Module 1/2 mô phỏng các thao tác chính, không tái hiện từng câu SQL,
  cơ chế khóa giao dịch, mọi trường phụ hoặc mọi chi tiết UI của nhánh gốc.
- Hàng chờ offline cấp máy trống đầu tiên theo FIFO; đây là mô phỏng một tiến trình.
- Hợp đồng đang hiệu lực là nguồn lập hóa đơn; kết thúc hợp đồng không xóa hóa đơn/lịch sử cũ.
- Chi phí giặt chưa tự động cộng vào hóa đơn. Nhánh máy giặt gốc cũng chưa nối tài chính.
- Nhắc nợ riêng xem trong Công nợ; thông báo giặt xem trong Máy giặt; thông báo chung
  xem trong Thông báo. Không đưa tin riêng của Tenant lên bảng thông báo chung.
- Module 3 vẫn thống kê khoản thu theo kỳ hóa đơn. Các hạn chế đã nêu khi review nhánh
  tài chính (trạng thái quá hạn lưu sẵn, transaction khi đổi sang SQL) chưa được sửa toàn diện.
- 91 cảnh báo nullable có sẵn từ source máy giặt SQL được giữ để không che khuất vấn đề
  của code nguồn. Source mới được kiểm tra build và các luồng dưới đây; chưa phải kiểm thử
  tương thích mọi DPI/màn hình hoặc kiểm thử bảo mật sản phẩm thật.

## Kiểm thử

```powershell
dotnet build "Visual Programming Project.slnx"
dotnet run --project tests/Preview.Tests -- --ui
dotnet run --project tests/Module3.Tests
dotnet run --project tests/Module4.Tests -- --ui-smoke
```

Kết quả kiểm chứng: **68 kiểm tra preview**, **6 bài test Module 3**,
**90 assertions Module 4** đạt. Preview có 20 lượt mở/render màn hình Admin/Tenant,
kiểm thử đăng nhập qua UI, thêm phòng, đặt/bắt đầu giặt, đăng xuất và phân quyền menu.
Ảnh render và log ở `work/`, không commit. Test runner là console app, dùng `dotnet run`.

Các file bổ sung chính: `PreviewStore.cs`, `PreviewApplication.cs`, `PreviewShell.cs`,
`PreviewAccountForms.cs`, `PreviewLaundryForm.cs` và `tests/Preview.Tests`.
