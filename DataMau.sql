-- Chạy sau SmartBoardingHouseDB_Full.sql trên database demo.
USE SmartBoardingHouseDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;

-- Tài khoản, phòng và hợp đồng
DECLARE @Admin int, @User int, @Tenant int, @Room int, @Contract int, @Machine int, @Booking int;
DECLARE @Today date=CONVERT(date,GETDATE());
DECLARE @Month date=DATEFROMPARTS(YEAR(@Today),MONTH(@Today),1);
DECLARE @Lock int;
EXEC @Lock=sys.sp_getapplock @Resource='SmartStay.DataMau',@LockMode='Exclusive',@LockTimeout=10000;
IF @Lock<0 THROW 51100,N'Không lấy được khóa nạp dữ liệu mẫu.',1;

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username=N'smartstay.demo.admin')
    INSERT dbo.Users(Username,PasswordHash,Role)
    VALUES (N'smartstay.demo.admin',N'Z6tSn+O7xdPyE6zoyXCI8g==.6oFMuUjw3QPBh79eB1yCAO/MVmc1wSbl0NkaWD+EXgc=',N'Admin');
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username=N'smartstay.demo.tenant')
    INSERT dbo.Users(Username,PasswordHash,Role)
    VALUES (N'smartstay.demo.tenant',N'MEul334IVy5Ieg+u9RSrug==.rorkz5g3KOSdSWD0gqv/wYUltEx6C29+/OHg/MRL1Oo=',N'Tenant');
SELECT @Admin=UserID FROM dbo.Users WHERE Username=N'smartstay.demo.admin' AND Role=N'Admin';
SELECT @User=UserID FROM dbo.Users WHERE Username=N'smartstay.demo.tenant' AND Role=N'Tenant';
IF @Admin IS NULL OR @User IS NULL THROW 51101,N'Tên tài khoản demo đã được dùng với vai trò khác.',1;

IF NOT EXISTS (SELECT 1 FROM dbo.Tenants WHERE UserID=@User)
    INSERT dbo.Tenants(UserID,FullName,Email)
    VALUES (@User,N'Nguyễn An (Demo)',N'smartstay.demo.tenant@example.invalid');
SELECT @Tenant=TenantID FROM dbo.Tenants WHERE UserID=@User;

IF NOT EXISTS (SELECT 1 FROM dbo.Rooms WHERE RoomName=N'DEMO-301')
    INSERT dbo.Rooms(RoomName,Floor,Area,MonthlyRent,Status)
    VALUES (N'DEMO-301',3,25,3000000,N'Available');
IF NOT EXISTS (SELECT 1 FROM dbo.Rooms WHERE RoomName=N'DEMO-302')
    INSERT dbo.Rooms(RoomName,Floor,Area,MonthlyRent,Status)
    VALUES (N'DEMO-302',3,23,2800000,N'Available');
SELECT @Room=RoomID FROM dbo.Rooms WHERE RoomName=N'DEMO-301';

SELECT TOP (1) @Contract=ContractID FROM dbo.Contracts
WHERE RoomID=@Room AND TenantID=@Tenant AND Status=N'Active'
ORDER BY ContractID DESC;
IF @Contract IS NULL
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.Contracts WHERE Status=N'Active' AND (RoomID=@Room OR TenantID=@Tenant))
        THROW 51102,N'Phòng hoặc người thuê demo đã được dùng trong hợp đồng khác.',1;
    INSERT dbo.Contracts(RoomID,TenantID,StartDate,EndDate,RentPrice,Status)
    VALUES (@Room,@Tenant,DATEADD(month,-2,@Month),DATEADD(year,1,@Month),3000000,N'Active');
    SET @Contract=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Rooms SET Status=N'Occupied' WHERE RoomID=@Room;
END;

-- Máy giặt
SELECT @Machine=MachineID FROM dbo.WashingMachines WHERE MachineName=N'Máy giặt Demo';
IF @Machine IS NULL
BEGIN
    INSERT dbo.WashingMachines(MachineName,Status) VALUES (N'Máy giặt Demo',N'Available');
    SET @Machine=CONVERT(int,SCOPE_IDENTITY());
END;
SELECT TOP (1) @Booking=BookingID FROM dbo.LaundryBookings
WHERE MachineID=@Machine AND TenantID=@Tenant AND BookingStatus=N'Completed'
ORDER BY BookingID;
IF @Booking IS NULL
BEGIN
    DECLARE @WashStart datetime2(0)=DATEADD(hour,8,CONVERT(datetime2(0),DATEADD(day,-1,@Today)));
    INSERT dbo.LaundryBookings(MachineID,TenantID,StartTime,EndTime,BookingStatus)
    VALUES (@Machine,@Tenant,@WashStart,DATEADD(minute,45,@WashStart),N'Completed');
    SET @Booking=CONVERT(int,SCOPE_IDENTITY());
END;
IF NOT EXISTS (SELECT 1 FROM dbo.LaundryHistory WHERE BookingID=@Booking)
    INSERT dbo.LaundryHistory(BookingID,MachineID,TenantID,StartTime,EndTime,Note)
    SELECT BookingID,MachineID,TenantID,StartTime,EndTime,N'Giặt xong (demo)'
    FROM dbo.LaundryBookings WHERE BookingID=@Booking;

-- Hóa đơn và thanh toán
DECLARE @Cases table (Label nvarchar(100), Period date, Paid decimal(18,2), DueDate date);
INSERT @Cases VALUES
(N'[Demo] Đóng đủ',DATEADD(month,-2,@Month),3200000,DATEADD(day,9,DATEADD(month,-2,@Month))),
(N'[Demo] Đóng một phần',DATEADD(month,-1,@Month),1000000,DATEADD(day,1,@Today)),
(N'[Demo] Chưa đóng',@Month,0,DATEADD(day,10,@Today));
DECLARE @NewInvoices table (InvoiceID int, Label nvarchar(100));
INSERT dbo.Invoices(ContractID,TenantID,BillingMonth,BillingYear,RoomPrice,
    ElectricityOld,ElectricityNew,ElectricityUnitPrice,WaterOld,WaterNew,WaterUnitPrice,
    ServiceFee,TotalAmount,DueDate,Status,Notes,CreatedByUserID)
OUTPUT INSERTED.InvoiceID,INSERTED.Notes INTO @NewInvoices
SELECT @Contract,@Tenant,MONTH(Period),YEAR(Period),3000000,100,130,3000,20,24,15000,
    50000,3200000,DueDate,
    CASE WHEN Paid=3200000 THEN N'Paid' WHEN Paid>0 THEN N'Partial' ELSE N'Unpaid' END,Label,@Admin
FROM @Cases d WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Invoices i
    WHERE i.ContractID=@Contract AND i.BillingMonth=MONTH(d.Period) AND i.BillingYear=YEAR(d.Period)
) AND NOT EXISTS (SELECT 1 FROM dbo.Invoices i WHERE i.ContractID=@Contract AND i.Notes=d.Label);
INSERT dbo.Payments(InvoiceID,TenantID,AmountPaid,Method,Note,RecordedByUserID,PaymentDate)
SELECT i.InvoiceID,@Tenant,d.Paid,N'BankTransfer',d.Label,@Admin,CONVERT(datetimeoffset(0),DATEADD(day,8,d.Period))
FROM @NewInvoices i JOIN @Cases d ON i.Label=d.Label WHERE d.Paid>0;

-- Thông báo, bảo trì và an ninh
DECLARE @Notice int;
SELECT @Notice=NotificationID FROM dbo.AppNotifications WHERE Title=N'[Demo] Bảo trì khu giặt' AND CreatedByUserID=@Admin;
IF @Notice IS NULL
BEGIN
    INSERT dbo.AppNotifications(Title,Content,Category,CreatedByUserID)
    VALUES (N'[Demo] Bảo trì khu giặt',N'Khu giặt bảo trì lúc 8 giờ sáng.',N'Maintenance',@Admin);
    SET @Notice=CONVERT(int,SCOPE_IDENTITY());
END;
IF NOT EXISTS (SELECT 1 FROM dbo.NotificationRecipients WHERE NotificationID=@Notice AND UserID=@User)
    INSERT dbo.NotificationRecipients(NotificationID,UserID) VALUES (@Notice,@User);
IF NOT EXISTS (SELECT 1 FROM dbo.MaintenanceRequests WHERE TenantID=@Tenant AND Title=N'[Demo] Vòi nước bị rò')
    INSERT dbo.MaintenanceRequests(TenantID,RoomID,Title,Description)
    VALUES (@Tenant,@Room,N'[Demo] Vòi nước bị rò',N'Cần kiểm tra đầu nối trong phòng tắm.');
IF NOT EXISTS (SELECT 1 FROM dbo.LostFoundItems WHERE PostedByUserID=@User AND Title=N'[Demo] Nhặt được chìa khóa')
    INSERT dbo.LostFoundItems(PostedByUserID,TenantID,Title,Description,Location,Contact,ItemType)
    VALUES (@User,@Tenant,N'[Demo] Nhặt được chìa khóa',N'Chìa khóa có móc xanh.',N'Khu giặt',N'Liên hệ lễ tân',N'Found');
IF NOT EXISTS (SELECT 1 FROM dbo.AccessPermissions WHERE TenantID=@Tenant)
    INSERT dbo.AccessPermissions(TenantID,IsGranted,ChangedByUserID) VALUES (@Tenant,1,@Admin);
IF NOT EXISTS (SELECT 1 FROM dbo.AccessLogs WHERE TenantID=@Tenant AND Reason=N'[Demo] Mở cửa thành công')
    INSERT dbo.AccessLogs(UserID,TenantID,Result,DoorOpened,Reason)
    VALUES (@User,@Tenant,N'Granted',1,N'[Demo] Mở cửa thành công');

COMMIT;
PRINT N'Đã nạp dữ liệu mẫu SmartStay cho 4 module.';
