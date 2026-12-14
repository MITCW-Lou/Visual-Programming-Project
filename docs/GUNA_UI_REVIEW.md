# Báo cáo giao diện Guna — unofficial_code

Bản local: SmartStay — Quản lý nhà trọ thông minh. Không commit/push trong đợt chỉnh UI này.

## Đã triển khai
- Guna.UI2.WinForms 2.0.5.1 và FontAwesome.Sharp 6.6.0.
- Sidebar navy, trạng thái trang đang chọn, hover, header tài khoản; điều hướng trong một cửa sổ qua UserControl.
- Dashboard theo vai trò; số liệu từ Store/Services hiện có, 6 thẻ quản trị, biểu đồ thu tiền theo kỳ hóa đơn và tỷ lệ phòng có người thuê, danh sách hóa đơn/bảo trì/hợp đồng sắp hết hạn.
- Thẻ phòng, tìm kiếm, lọc tầng/trạng thái, chuyển dạng bảng, tái sử dụng trình sửa phòng hiện có.
- Đăng nhập hai cột, hiện/ẩn mật khẩu, ghi nhớ tên trong phiên; quên mật khẩu hướng dẫn liên hệ Admin.
- Đồng bộ input, button, DataGridView, tab công nợ và editor; thanh công cụ xuống dòng, trạng thái trống/lỗi, bảng rộng cuộn ngang để đọc đủ số tiền.
- Giữ nguyên Models, Services, Repositories, PreviewStore, PreviewApplication và DAL. Không kết nối SQL hoặc thiết bị vân tay thật.

## Xác minh
- Build Debug và publish Release thành công: 0 lỗi; còn 91 cảnh báo nullable từ các form máy giặt/đặt máy cũ.
- Module 4: 90 assertions qua; Module 3: 6 bài kiểm tra qua.
- Preview có kiểm tra nghiệp vụ, tương tác editor/đăng nhập/đặt máy và toàn bộ route tại 1366×768, 1440×900, 1920×1080. Kết quả cuối: 207 kiểm tra qua, xem work/ui-redesign/final-preview-tests.log.
- Ảnh chụp các trang: work/ui-redesign/screens/. Đây là kiểm tra kích thước cửa sổ trên máy hiện tại, không phải thay đổi độ phân giải màn hình Windows.
- Đã trực tiếp mở PreviewShell và PreviewLoginForm trong Visual Studio 2026 Designer. Hai form có constructor không tham số, file Designer riêng và metadata SubType/DependentUpon.

## Giới hạn còn lại
- Các trang nghiệp vụ cũ vẫn dựng control bằng C# và được nhúng qua ModuleHostView; chưa chuyển toàn bộ sang form kéo/thả Designer. Dashboard và thẻ phòng là giao diện dựng động.
- Bố cục dùng kích thước/font pixel nhất quán; chưa xác minh đa màn hình với DPI khác nhau hoặc chế độ tăng cỡ chữ trợ năng.
- Guna là thư viện thương mại; cần giấy phép/trial hợp lệ khi thiết kế và phân phối theo điều khoản nhà cung cấp. Không kích hoạt hoặc can thiệp cơ chế bản quyền.
- Dữ liệu demo mất khi đóng ứng dụng. Biểu đồ doanh thu phản ánh kỳ hóa đơn, không phải ngày thực thu. Vân tay/cửa là mô phỏng.

## Chạy thử
Mở `Run-GunaPreview.cmd` để chạy bản Release đã đóng gói, đăng nhập sẵn Admin. Đổi vai trò bằng nút Đăng nhập / Đổi.
Admin: `admin / Admin@123`; Tenant: `tenant1 / Tenant@123` (hoặc tenant2, tenant3).
Bản đã đóng gói: `work/guna-preview/VisualProgrammingProject.exe`.
Nếu tiếp tục sửa source, chạy `Run-UnofficialDemo.cmd` để build/chạy code mới nhất, hoặc publish lại bản Release.

## File đã tạo/sửa
- `VisualProgrammingProject/Modules/Module3/Forms/FrmDebt.cs`
- `VisualProgrammingProject/Modules/Module3/Forms/FrmInvoices.cs`
- `VisualProgrammingProject/Modules/Module3/Forms/FrmModule3Demo.cs`
- `VisualProgrammingProject/Modules/Module3/Forms/FrmPayments.cs`
- `VisualProgrammingProject/Modules/Module3/Forms/FrmRevenue.cs`
- `VisualProgrammingProject/Modules/Module3/Forms/UiSupport.cs`
- `VisualProgrammingProject/Modules/Module4/Forms/FrmAccessHistory.cs`
- `VisualProgrammingProject/Modules/Module4/Forms/FrmLostFound.cs`
- `VisualProgrammingProject/Modules/Module4/Forms/FrmMaintenance.cs`
- `VisualProgrammingProject/Modules/Module4/Forms/FrmModule4Demo.cs`
- `VisualProgrammingProject/Modules/Module4/Forms/FrmNotifications.cs`
- `VisualProgrammingProject/Modules/Module4/Forms/UiSupport.cs`
- `VisualProgrammingProject/Preview/PreviewAccountForms.cs`
- `VisualProgrammingProject/Preview/PreviewLaundryForm.cs`
- `VisualProgrammingProject/Preview/PreviewShell.cs`
- `VisualProgrammingProject/VisualProgrammingProject.csproj`
- `tests/Module4.Tests/Program.cs`
- `tests/Preview.Tests/Program.cs`
- `Run-GunaPreview.cmd`
- `VisualProgrammingProject/Presentation/AppTheme.cs`
- `VisualProgrammingProject/Preview/DashboardView.cs`
- `VisualProgrammingProject/Preview/PreviewLoginForm.Designer.cs`
- `VisualProgrammingProject/Preview/PreviewLoginForm.cs`
- `VisualProgrammingProject/Preview/PreviewLoginForm.resx`
- `VisualProgrammingProject/Preview/PreviewShell.Designer.cs`
- `VisualProgrammingProject/Preview/PreviewShell.resx`
- `VisualProgrammingProject/Preview/RoomsView.cs`
- `tests/Preview.Tests/ModernUi.cs`
