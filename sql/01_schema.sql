-- Veritabanını oluştur (yoksa)
IF DB_ID(N'StockPulseAI') IS NULL
BEGIN
    CREATE DATABASE StockPulseAI;
END
GO

USE StockPulseAI;
GO

-- 1. Users
CREATE TABLE dbo.Users (
    UserId       INT IDENTITY(1,1) NOT NULL,
    Username     NVARCHAR(100)     NOT NULL,
    PasswordHash NVARCHAR(255)     NOT NULL,
    Role         NVARCHAR(5)       NOT NULL,
    FullName     NVARCHAR(150)     NOT NULL,
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'User'))
);
GO

-- 2. Categories
CREATE TABLE dbo.Categories (
    CategoryId   INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (CategoryId)
);
GO

-- 3. Suppliers
CREATE TABLE dbo.Suppliers (
    SupplierId   INT IDENTITY(1,1) NOT NULL,
    SupplierName NVARCHAR(150)     NOT NULL,
    LeadTimeDays INT               NOT NULL,
    CONSTRAINT PK_Suppliers PRIMARY KEY (SupplierId),
    CONSTRAINT CK_Suppliers_LeadTimeDays CHECK (LeadTimeDays >= 0)
);
GO

-- 4. Products
CREATE TABLE dbo.Products (
    ProductId     INT IDENTITY(1,1) NOT NULL,
    Sku           NVARCHAR(50)      NOT NULL,
    ProductName   NVARCHAR(150)     NOT NULL,
    CategoryId    INT               NOT NULL,
    SupplierId    INT               NOT NULL,
    UnitPrice     DECIMAL(18,2)     NOT NULL,
    UnitCost      DECIMAL(18,2)     NOT NULL,
    StockQty      INT               NOT NULL,
    CriticalStock INT               NOT NULL,
    IsActive      BIT               NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT (1),
    CONSTRAINT PK_Products PRIMARY KEY (ProductId),
    CONSTRAINT UQ_Products_Sku UNIQUE (Sku),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId),
    CONSTRAINT FK_Products_Suppliers  FOREIGN KEY (SupplierId) REFERENCES dbo.Suppliers(SupplierId),
    CONSTRAINT CK_Products_UnitPrice     CHECK (UnitPrice >= 0),
    CONSTRAINT CK_Products_UnitCost      CHECK (UnitCost >= 0),
    CONSTRAINT CK_Products_StockQty      CHECK (StockQty >= 0),
    CONSTRAINT CK_Products_CriticalStock CHECK (CriticalStock >= 0)
);
GO

-- 5. Sales
CREATE TABLE dbo.Sales (
    SaleId      INT IDENTITY(1,1) NOT NULL,
    SaleDate    DATETIME2(0)      NOT NULL CONSTRAINT DF_Sales_SaleDate DEFAULT (SYSUTCDATETIME()),
    UserId      INT               NOT NULL,
    TotalAmount DECIMAL(18,2)     NOT NULL,
    CONSTRAINT PK_Sales PRIMARY KEY (SaleId),
    CONSTRAINT FK_Sales_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_Sales_TotalAmount CHECK (TotalAmount >= 0)
);
GO

-- 6. SaleItems
CREATE TABLE dbo.SaleItems (
    SaleItemId INT IDENTITY(1,1) NOT NULL,
    SaleId     INT               NOT NULL,
    ProductId  INT               NOT NULL,
    Quantity   INT               NOT NULL,
    UnitPrice  DECIMAL(18,2)     NOT NULL,
    CONSTRAINT PK_SaleItems PRIMARY KEY (SaleItemId),
    CONSTRAINT FK_SaleItems_Sales    FOREIGN KEY (SaleId)    REFERENCES dbo.Sales(SaleId),
    CONSTRAINT FK_SaleItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
    CONSTRAINT CK_SaleItems_Quantity  CHECK (Quantity > 0),
    CONSTRAINT CK_SaleItems_UnitPrice CHECK (UnitPrice >= 0)
);
GO

-- Python AI tahmin sorguları ve BI Dashboard performansı için indeksler
CREATE INDEX IX_Products_CategoryId ON dbo.Products(CategoryId);
CREATE INDEX IX_Products_SupplierId ON dbo.Products(SupplierId);
CREATE INDEX IX_Sales_SaleDate      ON dbo.Sales(SaleDate);
CREATE INDEX IX_Sales_UserId        ON dbo.Sales(UserId);
CREATE INDEX IX_SaleItems_SaleId    ON dbo.SaleItems(SaleId);
CREATE INDEX IX_SaleItems_ProductId ON dbo.SaleItems(ProductId);
GO