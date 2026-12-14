# SmartStay — UI Block

Nhánh `new-ui-block-code` được tách từ SmartStay Guna `60c773d` trên `unofficial_code`.

- Giao diện block trắng bo tròn, nền xám nhạt, sidebar navy và nút xanh dương theo bố cục ảnh tham khảo; icon được căn giữa độc lập với độ dài nhãn, thích ứng màn hình desktop.
- Trang chủ có các ô chức năng bấm để mở trang tương ứng.
- Tenant có khối phòng/hợp đồng đang hiệu lực, thời gian còn lại, giá thuê, dư nợ và hạn gần nhất từ dịch vụ hiện có.
- Admin giữ thống kê và biểu đồ bên dưới các ô chức năng.
- Không thêm dữ liệu giả về tiền cọc, giường, sạc xe hoặc trạng thái đã thanh toán; không thay đổi quyền gia hạn hợp đồng.
- Không sao chép thông tin cá nhân và đồ họa Giáng sinh trong ảnh mẫu.
- Giữ nguyên Services/Repositories/Models/DAL, SQL vẫn không được kết nối trong demo.

Chạy `Run-BlockPreview.cmd` để build/chạy source hiện tại. Bản publish local ở `work/block-preview/`.
Kiểm tra: build Release/publish thành công, 207 Preview checks qua; cửa sổ 1366×768, 1440×900, 1920×1080.
Còn 91 cảnh báo nullable từ code cũ; giới hạn dữ liệu mẫu và Designer của bản Guna vẫn áp dụng.

File chính thay đổi: Presentation/AppTheme.cs; Preview/PortalBlocks.cs; Preview/DashboardView.cs; PreviewShell.cs và Designer; PreviewLoginForm.cs và Designer.
