IF DB_ID(N'2500010196') IS NULL
BEGIN
    CREATE DATABASE [2500010196];
END
GO

USE [2500010196];
GO

IF OBJECT_ID(N'dbo.InvoiceDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.InvoiceDetails
    (
        InvoiceDetailId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        InvoiceId INT NOT NULL,
        ProductId INT NULL,
        ProductName NVARCHAR(200) NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        Quantity INT NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Invoices', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Invoices
    (
        InvoiceId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserId INT NOT NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Invoices_CreatedAt DEFAULT(GETDATE()),
        TotalAmount DECIMAL(18,2) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        PasswordHash NVARCHAR(256) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT(1),
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT(GETDATE()),
        CONSTRAINT UQ_Users_Email UNIQUE(Email)
    );
END
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        CategoryId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CategoryName NVARCHAR(100) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        ProductId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CategoryId INT NULL,
        Name NVARCHAR(200) NOT NULL,
        Description NVARCHAR(1000) NULL,
        Price DECIMAL(18,2) NOT NULL,
        ImageUrl NVARCHAR(500) NULL,
        IsFeatured BIT NOT NULL CONSTRAINT DF_Products_IsFeatured DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT(1)
    );
END
GO

IF OBJECT_ID(N'dbo.Contacts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Contacts
    (
        ContactId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        Message NVARCHAR(2000) NOT NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Contacts_CreatedAt DEFAULT(GETDATE())
    );
END
GO

IF OBJECT_ID(N'dbo.Promotions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Promotions
    (
        PromotionId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        Description NVARCHAR(1000) NULL,
        StartDate DATE NULL,
        EndDate DATE NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Promotions_IsActive DEFAULT(1)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Products_Categories')
    ALTER TABLE dbo.Products ADD CONSTRAINT FK_Products_Categories
    FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Invoices_Users')
    ALTER TABLE dbo.Invoices ADD CONSTRAINT FK_Invoices_Users
    FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_InvoiceDetails_Invoices')
    ALTER TABLE dbo.InvoiceDetails ADD CONSTRAINT FK_InvoiceDetails_Invoices
    FOREIGN KEY (InvoiceId) REFERENCES dbo.Invoices(InvoiceId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_InvoiceDetails_Products')
    ALTER TABLE dbo.InvoiceDetails ADD CONSTRAINT FK_InvoiceDetails_Products
    FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
BEGIN
    INSERT INTO dbo.Categories(CategoryName)
    VALUES (N'Trà sữa'), (N'Trà trái cây'), (N'Matcha');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products(CategoryId, Name, Description, Price, ImageUrl, IsFeatured, IsActive)
    VALUES
    (3, N'Matcha Latte', N'Matcha thơm béo kết hợp cùng sữa tươi.', 45000, N'~/Content/images/matcha-latte.jpg', 1, 1),
    (1, N'Trà sữa truyền thống', N'Trà sữa đậm vị, thơm ngon.', 35000, N'~/Content/images/tra-sua-truyen-thong.jpg', 1, 1),
    (2, N'Trà đào cam sả', N'Trà đào kết hợp cam và sả thanh mát.', 39000, N'~/Content/images/tra-dao-cam-sa.jpg', 1, 1),
    (3, N'Matcha đá xay', N'Matcha đá xay mát lạnh.', 49000, N'~/Content/images/matcha-da-xay.jpg', 1, 1),
    (1, N'Trà sữa trân châu đường đen', N'Trà sữa cùng trân châu đường đen.', 45000, N'~/Content/images/tra-sua-duong-den.jpg', 0, 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Promotions)
BEGIN
    INSERT INTO dbo.Promotions(Title, Description, StartDate, EndDate, IsActive)
    VALUES
    (N'Ưu đãi Azalea', N'Ưu đãi đồ uống dành cho khách hàng Azalea Drinks.', NULL, NULL, 1);
END
GO

PRINT N'Da tao/kiem tra xong database Azalea Drinks.';
GO
