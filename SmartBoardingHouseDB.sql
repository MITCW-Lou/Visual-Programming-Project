IF DB_ID(N'SmartBoardingHouseDB') IS NULL
    CREATE DATABASE SmartBoardingHouseDB;
GO
USE SmartBoardingHouseDB;
GO

/* 1. Identity and core accommodation tables */
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users(
        UserID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username nvarchar(50) NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
        PasswordHash nvarchar(300) NOT NULL,
        Role nvarchar(20) NOT NULL,
        IsActive bit NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT(1),
        CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT CK_Users_Role CHECK(Role IN(N'Admin',N'Tenant'))
    );
END;
GO
IF OBJECT_ID(N'dbo.Rooms', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Rooms(
        RoomID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Rooms PRIMARY KEY,
        RoomName nvarchar(30) NOT NULL CONSTRAINT UQ_Rooms_RoomName UNIQUE,
        Floor int NOT NULL,
        Area decimal(8,2) NOT NULL,
        MonthlyRent decimal(18,2) NOT NULL,
        Status nvarchar(20) NOT NULL CONSTRAINT DF_Rooms_Status DEFAULT(N'Available'),
        CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_Rooms_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT CK_Rooms_Area CHECK(Area>0),
        CONSTRAINT CK_Rooms_Rent CHECK(MonthlyRent>=0),
        CONSTRAINT CK_Rooms_Status CHECK(Status IN(N'Available',N'Occupied',N'Maintenance'))
    );
END;
GO
IF OBJECT_ID(N'dbo.Tenants', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tenants(
        TenantID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tenants PRIMARY KEY,
        UserID int NOT NULL CONSTRAINT UQ_Tenants_User UNIQUE,
        FullName nvarchar(120) NOT NULL,
        Phone nvarchar(25) NULL,
        Email nvarchar(254) NULL,
        CitizenID nvarchar(30) NULL,
        DateOfBirth date NULL,
        Gender nvarchar(20) NULL,
        CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_Tenants_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_Tenants_Users FOREIGN KEY(UserID) REFERENCES dbo.Users(UserID)
    );
END;
GO
IF OBJECT_ID(N'dbo.Contracts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Contracts(
        ContractID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Contracts PRIMARY KEY,
        RoomID int NOT NULL,
        TenantID int NOT NULL,
        StartDate date NOT NULL,
        EndDate date NOT NULL,
        RentPrice decimal(18,2) NOT NULL,
        Status nvarchar(20) NOT NULL CONSTRAINT DF_Contracts_Status DEFAULT(N'Active'),
        CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_Contracts_CreatedAt DEFAULT(SYSDATETIME()),
        SignatureStatus nvarchar(20) NOT NULL CONSTRAINT DF_Contracts_SignatureStatus DEFAULT(N'Pending'),
        SignedAt datetime2(0) NULL,
        SignedBy nvarchar(120) NULL,
        PdfDriveUrl nvarchar(1000) NULL,
        PdfLocalPath nvarchar(1000) NULL,
        CONSTRAINT FK_Contracts_Rooms FOREIGN KEY(RoomID) REFERENCES dbo.Rooms(RoomID),
        CONSTRAINT FK_Contracts_Tenants FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT CK_Contracts_Dates CHECK(EndDate>=StartDate),
        CONSTRAINT CK_Contracts_Rent CHECK(RentPrice>=0),
        CONSTRAINT CK_Contracts_Status CHECK(Status IN(N'Active',N'Expired',N'Cancelled'))
    );
END;
GO
IF OBJECT_ID(N'dbo.ContractSignatures', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ContractSignatures(
        SignatureID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ContractSignatures PRIMARY KEY,
        ContractID int NOT NULL,
        TenantID int NOT NULL,
        SignedBy nvarchar(120) NOT NULL,
        SignedAt datetime2(0) NOT NULL CONSTRAINT DF_ContractSignatures_SignedAt DEFAULT(SYSDATETIME()),
        ConfirmationText nvarchar(500) NULL,
        CONSTRAINT FK_ContractSignatures_Contracts FOREIGN KEY(ContractID) REFERENCES dbo.Contracts(ContractID),
        CONSTRAINT FK_ContractSignatures_Tenants FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID)
    );
END;
GO

/* 2. Laundry tables */
IF OBJECT_ID(N'dbo.WashingMachines',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WashingMachines(
        MachineID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_WashingMachines PRIMARY KEY,
        MachineName nvarchar(60) NOT NULL CONSTRAINT UQ_WashingMachines_Name UNIQUE,
        Status nvarchar(20) NOT NULL CONSTRAINT DF_WashingMachines_Status DEFAULT(N'Available'),
        Location nvarchar(120) NULL,
        CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_WashingMachines_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT CK_WashingMachines_Status CHECK(Status IN(N'Available',N'InUse',N'Maintenance'))
    );
END;
GO
IF OBJECT_ID(N'dbo.LaundryBookings',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LaundryBookings(
        BookingID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_LaundryBookings PRIMARY KEY,
        MachineID int NOT NULL,
        TenantID int NOT NULL,
        StartTime datetime2(0) NOT NULL,
        EndTime datetime2(0) NOT NULL,
        BookingStatus nvarchar(30) NOT NULL CONSTRAINT DF_LaundryBookings_Status DEFAULT(N'Pending'),
        ReservationExpiresAt datetime2(0) NULL,
        ArrivalConfirmedAt datetime2(0) NULL,
        ArrivalCondition nvarchar(40) NULL,
        CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_LaundryBookings_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_LaundryBookings_Machines FOREIGN KEY(MachineID) REFERENCES dbo.WashingMachines(MachineID),
        CONSTRAINT FK_LaundryBookings_Tenants FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT CK_LaundryBookings_Status CHECK(BookingStatus IN(N'Pending',N'Confirmed',N'InProgress',N'Completed',N'Cancelled',N'Expired'))
    );
END;
GO
IF OBJECT_ID(N'dbo.LaundryQueue',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LaundryQueue(
        QueueID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_LaundryQueue PRIMARY KEY,
        MachineID int NULL,
        TenantID int NOT NULL,
        StartTime datetime2(0) NOT NULL,
        EndTime datetime2(0) NOT NULL,
        QueueStatus nvarchar(20) NOT NULL CONSTRAINT DF_LaundryQueue_Status DEFAULT(N'Waiting'),
        CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_LaundryQueue_CreatedAt DEFAULT(SYSDATETIME()),
        OfferedAt datetime2(0) NULL,
        OfferExpiresAt datetime2(0) NULL,
        CONSTRAINT FK_LaundryQueue_Machines FOREIGN KEY(MachineID) REFERENCES dbo.WashingMachines(MachineID),
        CONSTRAINT FK_LaundryQueue_Tenants FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT CK_LaundryQueue_Status CHECK(QueueStatus IN(N'Waiting',N'Offered',N'Confirmed',N'Cancelled',N'Expired'))
    );
END;
GO
IF OBJECT_ID(N'dbo.LaundryMachineSessions',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LaundryMachineSessions(
        SessionID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_LaundryMachineSessions PRIMARY KEY,
        BookingID int NOT NULL,
        MachineID int NOT NULL,
        TenantID int NOT NULL,
        ArrivalTime datetime2(0) NOT NULL CONSTRAINT DF_LaundrySessions_Arrival DEFAULT(SYSDATETIME()),
        WashStartTime datetime2(0) NULL,
        ExpectedEndTime datetime2(0) NULL,
        ActualEndTime datetime2(0) NULL,
        WashDuration int NULL,
        WashMode nvarchar(30) NULL,
        DoorStatus nvarchar(30) NULL,
        PowerStatus nvarchar(30) NULL,
        SessionStatus nvarchar(40) NOT NULL,
        Note nvarchar(1000) NULL,
        CONSTRAINT FK_LaundrySessions_Bookings FOREIGN KEY(BookingID) REFERENCES dbo.LaundryBookings(BookingID),
        CONSTRAINT FK_LaundrySessions_Machines FOREIGN KEY(MachineID) REFERENCES dbo.WashingMachines(MachineID),
        CONSTRAINT FK_LaundrySessions_Tenants FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID)
    );
END;
GO
IF OBJECT_ID(N'dbo.LaundryHistory',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LaundryHistory(
        HistoryID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_LaundryHistory PRIMARY KEY,
        BookingID int NOT NULL,
        MachineID int NOT NULL,
        TenantID int NOT NULL,
        StartTime datetime2(0) NOT NULL,
        EndTime datetime2(0) NOT NULL,
        Note nvarchar(1000) NULL,
        CONSTRAINT FK_LaundryHistory_Bookings FOREIGN KEY(BookingID) REFERENCES dbo.LaundryBookings(BookingID),
        CONSTRAINT FK_LaundryHistory_Machines FOREIGN KEY(MachineID) REFERENCES dbo.WashingMachines(MachineID),
        CONSTRAINT FK_LaundryHistory_Tenants FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID)
    );
END;
GO
IF OBJECT_ID(N'dbo.LaundryNotifications',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LaundryNotifications(
        NotificationID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_LaundryNotifications PRIMARY KEY,
        TenantID int NOT NULL,
        BookingID int NULL,
        SessionID int NULL,
        NotificationType nvarchar(40) NOT NULL,
        Message nvarchar(1000) NOT NULL,
        IsRead bit NOT NULL CONSTRAINT DF_LaundryNotifications_IsRead DEFAULT(0),
        IsPlayed bit NOT NULL CONSTRAINT DF_LaundryNotifications_IsPlayed DEFAULT(0),
        CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_LaundryNotifications_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_LaundryNotifications_Tenants FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT FK_LaundryNotifications_Bookings FOREIGN KEY(BookingID) REFERENCES dbo.LaundryBookings(BookingID),
        CONSTRAINT FK_LaundryNotifications_Sessions FOREIGN KEY(SessionID) REFERENCES dbo.LaundryMachineSessions(SessionID)
    );
END;
GO

/* 3. Finance and notifications/security tables */
IF OBJECT_ID(N'dbo.Invoices',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Invoices(
        InvoiceID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Invoices PRIMARY KEY,
        ContractID int NOT NULL, TenantID int NOT NULL,
        BillingMonth tinyint NOT NULL, BillingYear smallint NOT NULL,
        RoomPrice decimal(18,2) NOT NULL,
        ElectricityOld int NOT NULL, ElectricityNew int NOT NULL, ElectricityUnitPrice decimal(18,2) NOT NULL,
        WaterOld int NOT NULL, WaterNew int NOT NULL, WaterUnitPrice decimal(18,2) NOT NULL,
        ServiceFee decimal(18,2) NOT NULL CONSTRAINT DF_Invoices_ServiceFee DEFAULT(0),
        TotalAmount decimal(18,2) NOT NULL,
        DueDate date NOT NULL,
        Status nvarchar(20) NOT NULL CONSTRAINT DF_Invoices_Status DEFAULT(N'Unpaid'),
        Notes nvarchar(1000) NULL,
        CreatedByUserID int NOT NULL, CreatedAt datetimeoffset(0) NOT NULL CONSTRAINT DF_Invoices_CreatedAt DEFAULT(SYSDATETIMEOFFSET()),
        UpdatedAt datetimeoffset(0) NOT NULL CONSTRAINT DF_Invoices_UpdatedAt DEFAULT(SYSDATETIMEOFFSET()),
        CONSTRAINT FK_Invoices_Contracts FOREIGN KEY(ContractID) REFERENCES dbo.Contracts(ContractID),
        CONSTRAINT FK_Invoices_Tenants FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT FK_Invoices_Creator FOREIGN KEY(CreatedByUserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT CK_Invoices_Period CHECK(BillingMonth BETWEEN 1 AND 12 AND BillingYear BETWEEN 2000 AND 2100),
        CONSTRAINT CK_Invoices_Meters CHECK(ElectricityNew>=ElectricityOld AND WaterNew>=WaterOld),
        CONSTRAINT CK_Invoices_Amounts CHECK(RoomPrice>=0 AND ElectricityUnitPrice>=0 AND WaterUnitPrice>=0 AND ServiceFee>=0 AND TotalAmount>=0),
        CONSTRAINT CK_Invoices_Status CHECK(Status IN(N'Unpaid',N'Partial',N'Paid',N'Overdue')),
        CONSTRAINT UQ_Invoices_ContractPeriod UNIQUE(ContractID,BillingMonth,BillingYear)
    );
END;
GO
IF OBJECT_ID(N'dbo.Payments',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments(
        PaymentID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Payments PRIMARY KEY,
        InvoiceID int NOT NULL, TenantID int NOT NULL,
        AmountPaid decimal(18,2) NOT NULL,
        PaymentDate datetimeoffset(0) NOT NULL CONSTRAINT DF_Payments_Date DEFAULT(SYSDATETIMEOFFSET()),
        Method nvarchar(30) NOT NULL,
        Note nvarchar(1000) NULL,
        RecordedByUserID int NOT NULL,
        TransactionReference nvarchar(120) NULL,
        CONSTRAINT FK_Payments_Invoices FOREIGN KEY(InvoiceID) REFERENCES dbo.Invoices(InvoiceID),
        CONSTRAINT FK_Payments_Tenants FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT FK_Payments_Recorder FOREIGN KEY(RecordedByUserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT CK_Payments_Amount CHECK(AmountPaid>0),
        CONSTRAINT CK_Payments_Method CHECK(Method IN(N'Cash',N'BankTransfer',N'QR'))
    );
END;
GO
IF OBJECT_ID(N'dbo.PaymentReminders',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PaymentReminders(
        ReminderID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PaymentReminders PRIMARY KEY,
        InvoiceID int NOT NULL, TenantID int NOT NULL, UserID int NOT NULL,
        Title nvarchar(200) NOT NULL, Message nvarchar(1000) NOT NULL,
        RemainingDebt decimal(18,2) NOT NULL, DueDate date NOT NULL,
        SentByUserID int NOT NULL, SentAt datetimeoffset(0) NOT NULL CONSTRAINT DF_PaymentReminders_SentAt DEFAULT(SYSDATETIMEOFFSET()),
        IsRead bit NOT NULL CONSTRAINT DF_PaymentReminders_IsRead DEFAULT(0),
        CONSTRAINT FK_PaymentReminders_Invoices FOREIGN KEY(InvoiceID) REFERENCES dbo.Invoices(InvoiceID),
        CONSTRAINT FK_PaymentReminders_Tenants FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT FK_PaymentReminders_User FOREIGN KEY(UserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_PaymentReminders_Sender FOREIGN KEY(SentByUserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT CK_PaymentReminders_Debt CHECK(RemainingDebt>=0)
    );
END;
GO
IF OBJECT_ID(N'dbo.PaymentQrAccounts',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PaymentQrAccounts(
        QrAccountID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PaymentQrAccounts PRIMARY KEY,
        BankName nvarchar(100) NOT NULL, BankCode nvarchar(30) NULL,
        AccountNumber nvarchar(50) NOT NULL, AccountName nvarchar(150) NOT NULL,
        TemplateCode nvarchar(30) NULL, IsActive bit NOT NULL CONSTRAINT DF_PaymentQrAccounts_Active DEFAULT(1),
        CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_PaymentQrAccounts_CreatedAt DEFAULT(SYSDATETIME())
    );
END;
GO
IF OBJECT_ID(N'dbo.AppNotifications',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AppNotifications(
        NotificationID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppNotifications PRIMARY KEY,
        Title nvarchar(200) NOT NULL, Content nvarchar(2000) NOT NULL,
        Category nvarchar(30) NOT NULL, CreatedByUserID int NOT NULL,
        CreatedAt datetimeoffset(0) NOT NULL CONSTRAINT DF_AppNotifications_CreatedAt DEFAULT(SYSDATETIMEOFFSET()),
        UpdatedAt datetimeoffset(0) NOT NULL CONSTRAINT DF_AppNotifications_UpdatedAt DEFAULT(SYSDATETIMEOFFSET()),
        CONSTRAINT FK_AppNotifications_Creator FOREIGN KEY(CreatedByUserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT CK_AppNotifications_Category CHECK(Category IN(N'General',N'Payment',N'Maintenance',N'Security'))
    );
END;
GO
IF OBJECT_ID(N'dbo.NotificationRecipients',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NotificationRecipients(
        NotificationID int NOT NULL, UserID int NOT NULL,
        IsRead bit NOT NULL CONSTRAINT DF_NotificationRecipients_Read DEFAULT(0), ReadAt datetimeoffset(0) NULL,
        CONSTRAINT PK_NotificationRecipients PRIMARY KEY(NotificationID,UserID),
        CONSTRAINT FK_NotificationRecipients_Notification FOREIGN KEY(NotificationID) REFERENCES dbo.AppNotifications(NotificationID),
        CONSTRAINT FK_NotificationRecipients_User FOREIGN KEY(UserID) REFERENCES dbo.Users(UserID)
    );
END;
GO
IF OBJECT_ID(N'dbo.MaintenanceRequests',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MaintenanceRequests(
        RequestID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_MaintenanceRequests PRIMARY KEY,
        TenantID int NOT NULL, RoomID int NULL, Title nvarchar(200) NOT NULL, Description nvarchar(2000) NOT NULL,
        Status nvarchar(20) NOT NULL CONSTRAINT DF_MaintenanceRequests_Status DEFAULT(N'Pending'),
        ProcessingNotes nvarchar(2000) NULL,
        CreatedAt datetimeoffset(0) NOT NULL CONSTRAINT DF_MaintenanceRequests_CreatedAt DEFAULT(SYSDATETIMEOFFSET()),
        UpdatedAt datetimeoffset(0) NOT NULL CONSTRAINT DF_MaintenanceRequests_UpdatedAt DEFAULT(SYSDATETIMEOFFSET()),
        CONSTRAINT FK_MaintenanceRequests_Tenant FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT FK_MaintenanceRequests_Room FOREIGN KEY(RoomID) REFERENCES dbo.Rooms(RoomID),
        CONSTRAINT CK_MaintenanceRequests_Status CHECK(Status IN(N'Pending',N'InProgress',N'Completed',N'Rejected'))
    );
END;
GO
IF OBJECT_ID(N'dbo.LostFoundItems',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LostFoundItems(
        ItemID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_LostFoundItems PRIMARY KEY,
        PostedByUserID int NOT NULL, TenantID int NULL,
        Title nvarchar(200) NOT NULL, Description nvarchar(2000) NOT NULL,
        Location nvarchar(300) NOT NULL, Contact nvarchar(300) NOT NULL,
        ItemType nvarchar(10) NOT NULL, Status nvarchar(20) NOT NULL CONSTRAINT DF_LostFound_Status DEFAULT(N'Open'),
        CreatedAt datetimeoffset(0) NOT NULL CONSTRAINT DF_LostFound_CreatedAt DEFAULT(SYSDATETIMEOFFSET()),
        UpdatedAt datetimeoffset(0) NOT NULL CONSTRAINT DF_LostFound_UpdatedAt DEFAULT(SYSDATETIMEOFFSET()),
        CONSTRAINT FK_LostFound_User FOREIGN KEY(PostedByUserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_LostFound_Tenant FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT CK_LostFound_Type CHECK(ItemType IN(N'Lost',N'Found')),
        CONSTRAINT CK_LostFound_Status CHECK(Status IN(N'Open',N'Resolved',N'Closed'))
    );
END;
GO
IF OBJECT_ID(N'dbo.AccessLogs',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AccessLogs(
        AccessLogID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AccessLogs PRIMARY KEY,
        UserID int NOT NULL, TenantID int NOT NULL,
        OccurredAt datetimeoffset(0) NOT NULL CONSTRAINT DF_AccessLogs_OccurredAt DEFAULT(SYSDATETIMEOFFSET()),
        Result nvarchar(30) NOT NULL, DoorOpened bit NOT NULL CONSTRAINT DF_AccessLogs_DoorOpened DEFAULT(0),
        Reason nvarchar(1000) NULL,
        CONSTRAINT FK_AccessLogs_User FOREIGN KEY(UserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_AccessLogs_Tenant FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT CK_AccessLogs_Result CHECK(Result IN(N'Granted',N'FingerprintFailed',N'PermissionDenied'))
    );
END;
GO
IF OBJECT_ID(N'dbo.AccessPermissions',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AccessPermissions(
        TenantID int NOT NULL CONSTRAINT PK_AccessPermissions PRIMARY KEY,
        IsGranted bit NOT NULL,
        ChangedByUserID int NOT NULL,
        UpdatedAt datetimeoffset(0) NOT NULL CONSTRAINT DF_AccessPermissions_UpdatedAt DEFAULT(SYSDATETIMEOFFSET()),
        CONSTRAINT FK_AccessPermissions_Tenant FOREIGN KEY(TenantID) REFERENCES dbo.Tenants(TenantID),
        CONSTRAINT FK_AccessPermissions_ChangedBy FOREIGN KEY(ChangedByUserID) REFERENCES dbo.Users(UserID)
    );
END;
GO

/* 4. Base demo rows */
IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE Username=N'tenant.demo')
    INSERT dbo.Users(Username,PasswordHash,Role,IsActive)
    VALUES(N'tenant.demo',N'AQIDBAUGBwgJCgsMDQ4PEA==.NiDZA13YBNzQCOiWmAbMfgHQkFhKA5yXzuBoG8yFzF4=',N'Tenant',1);
IF NOT EXISTS(SELECT 1 FROM dbo.Tenants t JOIN dbo.Users u ON u.UserID=t.UserID WHERE u.Username=N'tenant.demo')
    INSERT dbo.Tenants(UserID,FullName,Phone,Email,CitizenID,DateOfBirth,Gender)
    SELECT UserID,N'Nguyễn Văn Demo',N'0900000001',N'tenant.demo@example.local',N'DEMO0001','2000-01-01',N'Khác'
    FROM dbo.Users WHERE Username=N'tenant.demo';
IF NOT EXISTS(SELECT 1 FROM dbo.Rooms WHERE RoomName=N'P101')
    INSERT dbo.Rooms(RoomName,Floor,Area,MonthlyRent,Status) VALUES(N'P101',1,25,3000000,N'Available');
IF NOT EXISTS(SELECT 1 FROM dbo.Rooms WHERE RoomName=N'P102')
    INSERT dbo.Rooms(RoomName,Floor,Area,MonthlyRent,Status) VALUES(N'P102',1,28,3500000,N'Available');
IF NOT EXISTS(SELECT 1 FROM dbo.Rooms WHERE RoomName=N'P201')
    INSERT dbo.Rooms(RoomName,Floor,Area,MonthlyRent,Status) VALUES(N'P201',2,32,4200000,N'Maintenance');
IF NOT EXISTS(SELECT 1 FROM dbo.WashingMachines WHERE MachineName=N'Máy giặt 01')
    INSERT dbo.WashingMachines(MachineName,Status,Location) VALUES(N'Máy giặt 01',N'Available',N'Tầng trệt');
IF NOT EXISTS(SELECT 1 FROM dbo.WashingMachines WHERE MachineName=N'Máy giặt 02')
    INSERT dbo.WashingMachines(MachineName,Status,Location) VALUES(N'Máy giặt 02',N'Available',N'Tầng trệt');
IF NOT EXISTS(SELECT 1 FROM dbo.PaymentQrAccounts)
    INSERT dbo.PaymentQrAccounts(BankName,BankCode,AccountNumber,AccountName,TemplateCode,IsActive)
    VALUES(N'Chưa cấu hình',NULL,N'0000000000',N'THAY BẰNG TÀI KHOẢN CỦA BẠN',NULL,0);
GO

/* 5. Extended demo seed */
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRAN;

    DECLARE @Admin int, @User int, @Tenant int, @Room int, @Contract int, @Machine int, @Booking int;
    DECLARE @Today date=CONVERT(date,GETDATE());
    DECLARE @Month date=DATEFROMPARTS(YEAR(@Today),MONTH(@Today),1);
    DECLARE @Lock int;
    EXEC @Lock=sys.sp_getapplock @Resource=N'SmartStay.DataMau',@LockMode=N'Exclusive',@LockTimeout=10000,@LockOwner=N'Transaction';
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
    FROM @NewInvoices i JOIN @Cases d ON i.Label=d.Label
    WHERE d.Paid>0
      AND NOT EXISTS (SELECT 1 FROM dbo.Payments p WHERE p.InvoiceID=i.InvoiceID AND p.Note=d.Label);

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
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
GO

SELECT s.name AS SchemaName, t.name AS TableName FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id ORDER BY t.name;
SELECT Username,Role,IsActive FROM dbo.Users;
SELECT RoomID,RoomName,MonthlyRent,Status FROM dbo.Rooms ORDER BY RoomName;
SELECT MachineID,MachineName,Status FROM dbo.WashingMachines ORDER BY MachineID;
GO