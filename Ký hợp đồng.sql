
USE SmartBoardingHouseDB;
GO

-- Bổ sung thông tin trạng thái ký hợp đồng
IF COL_LENGTH('dbo.Contracts', 'SignatureStatus') IS NULL
BEGIN
    ALTER TABLE dbo.Contracts
    ADD SignatureStatus NVARCHAR(30)
        NOT NULL
        CONSTRAINT DF_Contracts_SignatureStatus
        DEFAULT N'Pending';
END
GO

-- Thời điểm người thuê ký
IF COL_LENGTH('dbo.Contracts', 'SignedAt') IS NULL
BEGIN
    ALTER TABLE dbo.Contracts
    ADD SignedAt DATETIME2 NULL;
END
GO

-- Họ tên người ký
IF COL_LENGTH('dbo.Contracts', 'SignedBy') IS NULL
BEGIN
    ALTER TABLE dbo.Contracts
    ADD SignedBy NVARCHAR(150) NULL;
END
GO

-- Đường dẫn PDF trên Google Drive
IF COL_LENGTH('dbo.Contracts', 'PdfDriveUrl') IS NULL
BEGIN
    ALTER TABLE dbo.Contracts
    ADD PdfDriveUrl NVARCHAR(1000) NULL;
END
GO

-- Đường dẫn PDF lưu tại máy chủ ứng dụng
IF COL_LENGTH('dbo.Contracts', 'PdfLocalPath') IS NULL
BEGIN
    ALTER TABLE dbo.Contracts
    ADD PdfLocalPath NVARCHAR(1000) NULL;
END
GO

-- Lưu thời điểm tạo hợp đồng
IF COL_LENGTH('dbo.Contracts', 'CreatedAt') IS NULL
BEGIN
    ALTER TABLE dbo.Contracts
    ADD CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_Contracts_CreatedAt
        DEFAULT SYSDATETIME();
END
GO

-- Lịch sử xác nhận ký
IF OBJECT_ID('dbo.ContractSignatures', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ContractSignatures
    (
        SignatureID INT IDENTITY(1,1) PRIMARY KEY,
        ContractID INT NOT NULL,
        TenantID INT NOT NULL,
        SignedBy NVARCHAR(150) NOT NULL,
        SignedAt DATETIME2 NOT NULL
            DEFAULT SYSDATETIME(),
        ConfirmationText NVARCHAR(500) NOT NULL,

        CONSTRAINT FK_ContractSignatures_Contracts
            FOREIGN KEY (ContractID)
            REFERENCES dbo.Contracts(ContractID),

        CONSTRAINT FK_ContractSignatures_Tenants
            FOREIGN KEY (TenantID)
            REFERENCES dbo.Tenants(TenantID)
    );
END
GO
