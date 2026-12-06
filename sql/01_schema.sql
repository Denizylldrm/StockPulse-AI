USE master;
GO

-- Veritabanını oluştur (yoksa)
IF DB_ID(N'StockPulseAI') IS NULL
BEGIN
    CREATE DATABASE StockPulseAI;
END
GO

USE StockPulseAI;
GO

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Users
    IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
    BEGIN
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
    END;

    -- 2. Categories
    IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Categories (
            CategoryId   INT IDENTITY(1,1) NOT NULL,
            CategoryName NVARCHAR(100)     NOT NULL,
            CONSTRAINT PK_Categories PRIMARY KEY (CategoryId)
        );
    END;

    -- 3. Suppliers
    IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Suppliers (
            SupplierId   INT IDENTITY(1,1) NOT NULL,
            SupplierName NVARCHAR(150)     NOT NULL,
            LeadTimeDays INT               NOT NULL,
            CONSTRAINT PK_Suppliers PRIMARY KEY (SupplierId),
            CONSTRAINT CK_Suppliers_LeadTimeDays CHECK (LeadTimeDays >= 0)
        );
    END;

    -- 4. Products
    IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
    BEGIN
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
    END;

    -- 5. Sales
    IF OBJECT_ID(N'dbo.Sales', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Sales (
            SaleId      INT IDENTITY(1,1) NOT NULL,
            SaleDate    DATETIME2(0)      NOT NULL CONSTRAINT DF_Sales_SaleDate DEFAULT (SYSUTCDATETIME()),
            UserId      INT               NOT NULL,
            TotalAmount DECIMAL(18,2)     NOT NULL,
            CONSTRAINT PK_Sales PRIMARY KEY (SaleId),
            CONSTRAINT FK_Sales_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
            CONSTRAINT CK_Sales_TotalAmount CHECK (TotalAmount >= 0)
        );
    END;

    -- 6. SaleItems
    IF OBJECT_ID(N'dbo.SaleItems', N'U') IS NULL
    BEGIN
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
    END;

    -- Python AI tahmin sorguları ve BI Dashboard performansı için indeksler
    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Products', N'U')
          AND name = N'IX_Products_CategoryId'
    )
    BEGIN
        EXEC(N'CREATE INDEX IX_Products_CategoryId ON dbo.Products(CategoryId)');
    END;
    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Products', N'U')
          AND name = N'IX_Products_SupplierId'
    )
    BEGIN
        EXEC(N'CREATE INDEX IX_Products_SupplierId ON dbo.Products(SupplierId)');
    END;
    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Sales', N'U')
          AND name = N'IX_Sales_SaleDate'
    )
    BEGIN
        EXEC(N'CREATE INDEX IX_Sales_SaleDate ON dbo.Sales(SaleDate)');
    END;
    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Sales', N'U')
          AND name = N'IX_Sales_UserId'
    )
    BEGIN
        EXEC(N'CREATE INDEX IX_Sales_UserId ON dbo.Sales(UserId)');
    END;
    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.SaleItems', N'U')
          AND name = N'IX_SaleItems_SaleId'
    )
    BEGIN
        EXEC(N'CREATE INDEX IX_SaleItems_SaleId ON dbo.SaleItems(SaleId)');
    END;
    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.SaleItems', N'U')
          AND name = N'IX_SaleItems_ProductId'
    )
    BEGIN
        EXEC(N'CREATE INDEX IX_SaleItems_ProductId ON dbo.SaleItems(ProductId)');
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
GO
