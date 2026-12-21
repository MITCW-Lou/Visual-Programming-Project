# MODULE 2 - QUẢN LÝ MÁY GIẶT

## 1. Giới thiệu

Module 2 - Quản lý máy giặt là chức năng thuộc phần mềm quản lý nhà trọ thông minh (Smart Boarding House), hỗ trợ quản lý và theo dõi quá trình sử dụng máy giặt của người thuê.

Module được xây dựng bằng C# WinForms, kết hợp SQL Server để lưu trữ thông tin máy giặt, lịch đặt máy, danh sách chờ, phiên giặt, lịch sử sử dụng và thông báo.

Các chức năng chính:
- Quản lý danh sách máy giặt.
- Đặt lịch sử dụng máy giặt.
- Xác nhận đến nhận máy.
- Quản lý danh sách chờ khi máy giặt bận.
- Theo dõi và quản lý phiên giặt.
- Hỗ trợ trả máy sớm.
- Lưu trữ lịch sử sử dụng máy giặt.
- Gửi thông báo khi đến lượt và khi hoàn thành quá trình giặt.

## 2. Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ lập trình | C# |
| Giao diện | Windows Forms |
| Môi trường phát triển | Visual Studio 2026 |
| Framework | .NET 10 |
| Cơ sở dữ liệu | SQL Server |
| Kết nối cơ sở dữ liệu | Microsoft.Data.SqlClient |
| Kiến trúc | Forms - DAL - Models |

## 3. Các chức năng chính

### 3.1. Quản lý máy giặt

Admin có thể quản lý danh sách máy giặt trong hệ thống thông qua các chức năng:
- Xem danh sách máy giặt.
- Thêm máy giặt mới.
- Cập nhật thông tin máy giặt.
- Tìm kiếm máy giặt.
- Xóa máy giặt khi đáp ứng điều kiện cho phép.

Mỗi máy giặt có các trạng thái:
- Available: Đang trống.
- InUse: Đang sử dụng.
- Maintenance: Đang bảo trì.

Hệ thống kiểm tra các lịch đặt, phiên giặt và lượt chờ đang hoạt động trước khi cho phép thay đổi trạng thái hoặc xóa máy giặt.

### 3.2. Đặt lịch máy giặt

Người thuê có thể xem danh sách máy giặt và đặt máy khi còn khả dụng.

Sau khi đặt thành công, hệ thống giữ máy trong vòng 15 phút để người thuê đến xác nhận nhận máy.

Nếu người thuê không xác nhận trong thời gian quy định, lượt đặt sẽ hết hạn và máy được đưa trở lại quy trình phân phối cho người tiếp theo.

### 3.3. Quản lý danh sách chờ

Khi tất cả máy giặt đều bận, người thuê có thể đăng ký vào danh sách chờ.

Hệ thống xử lý theo nguyên tắc:
- Người đăng ký trước được ưu tiên trước.
- Khi có máy trống, hệ thống phân phối máy cho người đứng đầu hàng chờ.
- Lượt được mời nhận máy có thời hạn giữ chỗ 15 phút.
- Nếu lượt mời hết hạn, hệ thống chuyển sang người tiếp theo.

### 3.4. Xác nhận nhận máy

Khi đến lượt, người thuê xác nhận tình trạng máy trước khi bắt đầu sử dụng.

Có hai trường hợp:

- **READY:** Lồng giặt đã trống hoặc cửa máy có thể mở để người thuê lấy quần áo cũ ra và đưa quần áo mới vào.
- **PREVIOUS_WASH_RUNNING:** Máy vẫn đang trong quá trình giặt trước đó, cửa chưa thể mở. Hệ thống ghi nhận trạng thái chờ và tiếp tục cấp điện cho đến khi chu trình trước hoàn tất.

### 3.5. Quản lý phiên giặt

Sau khi nhận máy, người thuê chọn chế độ giặt trên máy.

Thời gian giặt phụ thuộc vào chế độ được chọn, không yêu cầu người thuê tự nhập thời lượng.

Hệ thống ghi nhận:
- Chế độ giặt.
- Thời lượng giặt.
- Thời điểm bắt đầu.
- Thời gian dự kiến hoàn thành.
- Thời điểm hoàn thành thực tế.
- Trạng thái cửa và nguồn điện.

Trong giai đoạn mô phỏng, hệ thống sử dụng các chế độ giặt mẫu để minh họa việc xác định thời gian theo chế độ. Các giá trị này có thể được thay thế bằng dữ liệu thực tế từ bộ điều khiển máy giặt khi tích hợp phần cứng.

### 3.6. Trả máy sớm

Người thuê có thể yêu cầu kết thúc phiên giặt sớm khi đã hoàn thành việc sử dụng máy.

Hệ thống yêu cầu xác nhận trước khi thực hiện trả máy.

Sau khi hoàn tất, phiên giặt được cập nhật trạng thái, lịch sử sử dụng được lưu lại và máy được đưa vào quy trình phục vụ người tiếp theo.

### 3.7. Lịch sử sử dụng máy giặt

Hệ thống lưu lại thông tin các lần sử dụng máy giặt, bao gồm:
- Mã lịch sử.
- Mã đặt máy.
- Máy giặt được sử dụng.
- Người thuê.
- Thời điểm bắt đầu.
- Thời điểm kết thúc.
- Ghi chú.

Admin có thể xem lịch sử sử dụng, trong khi người thuê xem lịch sử của mình.

### 3.8. Thông báo

Hệ thống hỗ trợ lưu thông báo cho người thuê trong hai trường hợp chính:
- TURN_AVAILABLE: Đến lượt nhận máy giặt.
- WASH_COMPLETED: Quá trình giặt đã hoàn thành.

Thông tin thông báo bao gồm nội dung, trạng thái đã đọc, trạng thái đã phát và thời gian tạo.

## 4. Cấu trúc cơ sở dữ liệu

Module sử dụng các bảng dữ liệu sau:

| Bảng | Chức năng |
|---|---|
| WashingMachines | Lưu thông tin và trạng thái máy giặt |
| LaundryBookings | Lưu thông tin đặt máy |
| LaundryQueue | Quản lý danh sách chờ |
| LaundryMachineSessions | Theo dõi các phiên sử dụng máy |
| LaundryHistory | Lưu lịch sử sử dụng |
| LaundryNotifications | Lưu thông báo cho người thuê |

### 4.1. WashingMachines

Lưu thông tin máy giặt:
- MachineID: Mã máy giặt.
- MachineName: Tên máy giặt.
- Status: Trạng thái máy.
- Description: Mô tả.

### 4.2. LaundryBookings

Lưu thông tin đặt máy:
- BookingID: Mã đặt máy.
- MachineID: Mã máy giặt.
- TenantID: Mã người thuê.
- StartTime: Thời điểm bắt đầu dự kiến.
- EndTime: Thời điểm kết thúc dự kiến.
- BookingStatus: Trạng thái đặt máy.
- CreatedAt: Thời điểm tạo.
- ReservationExpiresAt: Thời hạn giữ máy.
- ArrivalConfirmedAt: Thời điểm xác nhận đến.
- ArrivalCondition: Tình trạng máy khi người thuê đến.

### 4.3. LaundryQueue

Quản lý lượt chờ:
- QueueID: Mã lượt chờ.
- MachineID: Máy được phân phối.
- TenantID: Mã người thuê.
- StartTime và EndTime: Thời gian dự kiến.
- QueueStatus: Trạng thái lượt chờ.
- CreatedAt: Thời điểm đăng ký.
- OfferedAt: Thời điểm được mời nhận máy.
- OfferExpiresAt: Thời hạn nhận máy.

### 4.4. LaundryMachineSessions

Theo dõi quá trình sử dụng máy:
- SessionID: Mã phiên giặt.
- BookingID: Mã đặt máy.
- MachineID: Mã máy giặt.
- TenantID: Mã người thuê.
- ArrivalTime: Thời điểm đến nhận máy.
- WashStartTime: Thời điểm bắt đầu giặt.
- ExpectedEndTime: Thời gian dự kiến hoàn thành.
- ActualEndTime: Thời gian hoàn thành thực tế.
- WashDuration: Thời lượng giặt.
- WashMode: Chế độ giặt.
- DoorStatus: Trạng thái cửa.
- PowerStatus: Trạng thái nguồn điện.
- SessionStatus: Trạng thái phiên.
- Note: Ghi chú.

### 4.5. LaundryHistory

Lưu lại lịch sử sử dụng máy giặt sau khi hoàn thành phiên:
- HistoryID.
- BookingID.
- MachineID.
- TenantID.
- StartTime.
- EndTime.
- Note.

### 4.6. LaundryNotifications

Lưu thông báo:
- NotificationID.
- TenantID.
- BookingID.
- SessionID.
- NotificationType.
- Message.
- IsRead.
- IsPlayed.
- CreatedAt.

## 5. Cấu trúc chương trình

Module được tổ chức theo các thành phần chính:

### 5.1. Forms

| Tệp | Chức năng |
|---|---|
| FrmLaundry.cs | Giao diện quản lý máy giặt |
| FrmBooking.cs | Giao diện đặt lịch và quản lý phiên giặt |
| FrmLaundryQueue.cs | Giao diện danh sách chờ |
| FrmLaundryHistory.cs | Giao diện lịch sử sử dụng |

### 5.2. DAL

| Tệp | Chức năng |
|---|---|
| WashingMachineDAL.cs | Xử lý dữ liệu máy giặt |
| LaundryBookingDAL.cs | Xử lý đặt máy và xác nhận đến |
| LaundryQueueDAL.cs | Xử lý danh sách chờ và phân phối máy |
| LaundryMachineSessionDAL.cs | Xử lý phiên giặt |
| LaundryHistoryDAL.cs | Truy xuất lịch sử sử dụng |
| LaundryNotificationDAL.cs | Xử lý thông báo |
| LaundryWashModeDAL.cs | Quản lý các chế độ giặt mô phỏng |

### 5.3. Models và thành phần dùng chung

Module sử dụng lớp Session để lấy thông tin người dùng hiện tại, đặc biệt là TenantID và Role, phục vụ việc phân quyền và truy xuất dữ liệu.

Lớp Database cung cấp các phương thức kết nối và thao tác với SQL Server.

## 6. Quy trình hoạt động

Quy trình sử dụng máy giặt:

1. Người thuê đăng nhập hệ thống.
2. Chọn chức năng đặt máy giặt.
3. Hệ thống kiểm tra tình trạng máy.
4. Nếu có máy trống, người thuê được đặt máy và giữ chỗ trong 15 phút.
5. Nếu không có máy trống, người thuê đăng ký vào hàng chờ.
6. Khi được phân phối máy, người thuê xác nhận đến nhận máy.
7. Người thuê xác nhận tình trạng máy.
8. Chọn chế độ giặt trên máy.
9. Hệ thống theo dõi phiên giặt.
10. Khi hoàn thành hoặc trả máy sớm hợp lệ, hệ thống cập nhật trạng thái và lưu lịch sử.
11. Máy được đưa trở lại quy trình phục vụ người tiếp theo.

## 7. Phân quyền

### Admin
- Quản lý danh sách máy giặt.
- Xem thông tin và lịch sử sử dụng máy giặt.

### Tenant
- Xem và đặt máy giặt.
- Đăng ký danh sách chờ.
- Xác nhận nhận máy.
- Theo dõi phiên giặt.
- Trả máy sớm.
- Xem lịch sử sử dụng của bản thân.
- Nhận thông báo liên quan đến lượt sử dụng máy.

## 8. Hướng dẫn chạy module

Mở solution bằng Visual Studio 2026:

`Visual Programming Project.slnx`

Chạy project `VisualProgrammingProject`.

Sau khi đăng nhập:
- Admin chọn **Quản lý máy giặt** để quản lý danh sách máy.
- Tenant chọn các chức năng đặt lịch, danh sách chờ và lịch sử giặt tại màn hình chính.

Module hiện sử dụng SQL Server để lưu trữ dữ liệu và mô phỏng một số thông tin chế độ giặt trong code. Việc kết nối bộ điều khiển máy giặt thực tế cần được triển khai ở giai đoạn tích hợp phần cứng.

## 9. Hướng phát triển

- Tích hợp bộ điều khiển và cảm biến thực tế của máy giặt.
- Nhận trạng thái cửa, nguồn điện và thời gian chu trình trực tiếp từ thiết bị.
- Đồng bộ thời gian hoàn thành theo dữ liệu thực tế của máy.
- Hoàn thiện cơ chế thông báo âm thanh.
- Tăng cường kiểm soát an toàn khi mở cửa và ngắt nguồn điện.
- Hoàn thiện liên kết dữ liệu người thuê với các module quản lý phòng và tài khoản của toàn hệ thống.
