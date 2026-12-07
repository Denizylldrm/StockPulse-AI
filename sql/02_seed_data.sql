USE StockPulseAI;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Mevcut veri varsa örnek veri yüklemesini atla.
    IF EXISTS (SELECT 1 FROM dbo.Users WITH (UPDLOCK, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.Categories)
       OR EXISTS (SELECT 1 FROM dbo.Suppliers)
       OR EXISTS (SELECT 1 FROM dbo.Products)
       OR EXISTS (SELECT 1 FROM dbo.Sales)
       OR EXISTS (SELECT 1 FROM dbo.SaleItems)
    BEGIN
        COMMIT TRANSACTION;
        PRINT N'Veritabanında mevcut veri bulunduğu için örnek veri yüklemesi atlandı.';
        RETURN;
    END;

    -------------------------------------------------------------------------
    -- 1. USERS (Demo şifreleri: 123456 -> SHA-256 hex karşılığı)
    -------------------------------------------------------------------------
    INSERT INTO dbo.Users (Username, PasswordHash, Role, FullName)
    VALUES
        (N'admin',  N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Admin', N'Sistem Yöneticisi'),
        (N'satis1', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'User',  N'Ahmet Yılmaz'),
        (N'satis2', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'User',  N'Zeynep Demir');

    -------------------------------------------------------------------------
    -- 2. CATEGORIES
    -------------------------------------------------------------------------
    INSERT INTO dbo.Categories (CategoryName)
    VALUES
        (N'Bilgisayar Çevre Birimleri'),
        (N'Ağ ve Bağlantı'),
        (N'Depolama ve Bellek'),
        (N'Ofis Elektroniği'),
        (N'Sarf Malzemeleri');

    -------------------------------------------------------------------------
    -- 3. SUPPLIERS (Farklı LeadTimeDays değerleri ile risk eşiği testi)
    -------------------------------------------------------------------------
    INSERT INTO dbo.Suppliers (SupplierName, LeadTimeDays)
    VALUES
        (N'Anadolu Teknoloji Dağıtım', 3),
        (N'Marmara Bilişim Tedarik',   7),
        (N'Ege Donanım Lojistik',     10),
        (N'Global Elektronik İthalat', 14);

    -------------------------------------------------------------------------
    -- 4. PRODUCTS (Critical, Warning, Safe, 0-Talep ve Pasif senaryoları)
    -------------------------------------------------------------------------
    DECLARE @Cat1 INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Bilgisayar Çevre Birimleri');
    DECLARE @Cat2 INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Ağ ve Bağlantı');
    DECLARE @Cat3 INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Depolama ve Bellek');
    DECLARE @Cat4 INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Ofis Elektroniği');
    DECLARE @Cat5 INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName = N'Sarf Malzemeleri');

    DECLARE @Sup1 INT = (SELECT SupplierId FROM dbo.Suppliers WHERE SupplierName = N'Anadolu Teknoloji Dağıtım');  -- 3 gün
    DECLARE @Sup2 INT = (SELECT SupplierId FROM dbo.Suppliers WHERE SupplierName = N'Marmara Bilişim Tedarik');    -- 7 gün
    DECLARE @Sup3 INT = (SELECT SupplierId FROM dbo.Suppliers WHERE SupplierName = N'Ege Donanım Lojistik');       -- 10 gün
    DECLARE @Sup4 INT = (SELECT SupplierId FROM dbo.Suppliers WHERE SupplierName = N'Global Elektronik İthalat');  -- 14 gün

    INSERT INTO dbo.Products (Sku, ProductName, CategoryId, SupplierId, UnitPrice, UnitCost, StockQty, CriticalStock, IsActive)
    VALUES
        -- [1] CRITICAL (StockQty <= CriticalStock)
        (N'PRD-1001', N'Kablosuz Optik Mouse',          @Cat1, @Sup1,  450.00,  260.00,   8,  15, 1),
        -- [2] CRITICAL (StockQty > CriticalStock ama kalan gün <= LeadTimeDays=14)
        (N'PRD-1002', N'Mekanik Oyuncu Klavyesi',       @Cat1, @Sup4, 1850.00, 1150.00,  28,  10, 1),
        -- [3] CRITICAL (Hızlı dönen sarf ürünü, LeadTime=7)
        (N'PRD-1003', N'A4 Fotokopi Kağıdı (500lü)',    @Cat5, @Sup2,  195.00,  125.00,  20,  25, 1),
        -- [4] WARNING (LeadTime=7, kalan gün ~10 -> LeadTime+7=14 altında)
        (N'PRD-1004', N'USB-C Çoklayıcı Hub 7-in-1',    @Cat2, @Sup2,  790.00,  470.00,  22,   8, 1),
        -- [5] WARNING (LeadTime=10, kalan gün ~14 -> LeadTime+7=17 altında)
        (N'PRD-1005', N'Cat6 Patch Kablo 5m',           @Cat2, @Sup3,  160.00,   85.00,  34,  10, 1),
        -- [6] WARNING (LeadTime=3, kalan gün ~8 -> LeadTime+7=10 altında)
        (N'PRD-1006', N'64GB USB 3.2 Flash Bellek',     @Cat3, @Sup1,  320.00,  190.00,  18,   8, 1),
        -- [7] SAFE
        (N'PRD-1007', N'1TB NVMe M.2 SSD',              @Cat3, @Sup4, 2950.00, 2100.00,  95,  12, 1),
        -- [8] SAFE
        (N'PRD-1008', N'Full HD 1080p Webcam',          @Cat1, @Sup2, 1250.00,  780.00,  80,  10, 1),
        -- [9] SAFE
        (N'PRD-1009', N'Gigabit 8 Port Switch',         @Cat2, @Sup3, 1490.00,  920.00,  70,   8, 1),
        -- [10] SAFE
        (N'PRD-1010', N'Termal Fiş Yazıcı Rulosu 10lu', @Cat5, @Sup1,  280.00,  165.00, 140,  20, 1),
        -- [11] SAFE
        (N'PRD-1011', N'Lazer Yazıcı Siyah Toner',      @Cat5, @Sup2,  950.00,  540.00,  65,  10, 1),
        -- [12] SAFE
        (N'PRD-1012', N'Masaüstü Barkod Okuyucu',       @Cat4, @Sup3, 2150.00, 1380.00,  55,   6, 1),
        -- [13] SAFE (Yavaş hareketli)
        (N'PRD-1013', N'Ergonomik Laptop Standı',       @Cat4, @Sup1,  640.00,  370.00,  90,  10, 1),
        -- [14] SIFIR TALEP TESTİ (Hiç satışı olmayacak -> null tarih/gün testi)
        (N'PRD-1014', N'Yedek UPS Aküsü 12V 9Ah',       @Cat4, @Sup4, 1100.00,  720.00,  25,   5, 1),
        -- [15] PASİF ÜRÜN (Eski satışları var, artık pasif)
        (N'PRD-1015', N'VGA - HDMI Dönüştürücü (Eski)', @Cat2, @Sup1,  210.00,  110.00,  12,   5, 0),
        -- [16] PASİF ÜRÜN + SIFIR TALEP
        (N'PRD-1016', N'PS/2 Kablolu Klavye (Arşiv)',   @Cat1, @Sup3,  290.00,  160.00,   4,   5, 0);

    -------------------------------------------------------------------------
    -- 5. 6 AYLIK SATIŞ VE KALEM VERİLERİ
    -------------------------------------------------------------------------
    CREATE TABLE #UserMap (
        RowNum INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL
    );
    INSERT INTO #UserMap (UserId)
    SELECT UserId FROM dbo.Users ORDER BY UserId;

    CREATE TABLE #ProdMap (
        RowNum    INT IDENTITY(1,1) PRIMARY KEY,
        ProductId INT           NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL
    );
    INSERT INTO #ProdMap (ProductId, UnitPrice)
    SELECT ProductId, UnitPrice FROM dbo.Products ORDER BY Sku;

    DECLARE @Today DATE = CAST(SYSUTCDATETIME() AT TIME ZONE 'UTC' AT TIME ZONE 'Turkey Standard Time' AS DATE);
    DECLARE @DayOffset  INT = DATEDIFF(DAY, DATEADD(MONTH, -6, @Today), @Today);
    DECLARE @SalesToday INT;
    DECLARE @s          INT;
    DECLARE @SaleId     INT;
    DECLARE @SaleDate   DATETIME2(0);
    DECLARE @UserId     INT;
    DECLARE @P1         INT;
    DECLARE @P2         INT;
    DECLARE @P3         INT;
    DECLARE @Qty1       INT;
    DECLARE @Qty2       INT;
    DECLARE @Qty3       INT;
    DECLARE @ProdId     INT;
    DECLARE @Price      DECIMAL(18,2);

    WHILE @DayOffset >= 1
    BEGIN
        -- Günde 1 ile 3 arası satış
        SET @SalesToday = 1 + (@DayOffset % 3);
        SET @s = 1;

        WHILE @s <= @SalesToday
        BEGIN
            -- UTC saatini gün içine dağıt (07:00 - 17:00 UTC arası)
            SET @SaleDate = DATEADD(
                MINUTE,
                ((@DayOffset * 37 + @s * 53) % 60),
                DATEADD(
                    HOUR,
                    7 + ((@DayOffset + @s * 3) % 10),
                    CAST(DATEADD(DAY, -@DayOffset, @Today) AS DATETIME2(0))
                )
            );

            -- Satışı yapan kullanıcıyı seç (1..3)
            SELECT @UserId = UserId
            FROM #UserMap
            WHERE RowNum = 1 + ((@DayOffset + @s) % 3);

            -- Satış başlığını ekle (TotalAmount kalemlerden sonra güncellenecek)
            INSERT INTO dbo.Sales (SaleDate, UserId, TotalAmount)
            VALUES (@SaleDate, @UserId, 0.00);

            SET @SaleId = SCOPE_IDENTITY();

            -- Kalem 1: Hızlı dönen ürünler (RowNum 1..6) -> yüksek/orta günlük talep
            SET @P1   = 1 + ((@DayOffset * 3 + @s) % 6);
            SET @Qty1 = 1 + ((@DayOffset + @s) % 4);
            IF @P1 IN (1, 2, 3) SET @Qty1 = @Qty1 + 1; -- Critical ürünlerde daha yüksek talep

            SELECT @ProdId = ProductId, @Price = UnitPrice FROM #ProdMap WHERE RowNum = @P1;
            INSERT INTO dbo.SaleItems (SaleId, ProductId, Quantity, UnitPrice)
            VALUES (@SaleId, @ProdId, @Qty1, @Price);

            -- Kalem 2: Düzenli ürünler (RowNum 4..12)
            IF ((@DayOffset + @s) % 2 = 0)
            BEGIN
                SET @P2   = 4 + ((@DayOffset * 5 + @s * 2) % 9);
                SET @Qty2 = 1 + ((@DayOffset + @s * 2) % 3);

                SELECT @ProdId = ProductId, @Price = UnitPrice FROM #ProdMap WHERE RowNum = @P2;
                INSERT INTO dbo.SaleItems (SaleId, ProductId, Quantity, UnitPrice)
                VALUES (@SaleId, @ProdId, @Qty2, @Price);
            END

            -- Kalem 3: Yavaş hareketli ürün (RowNum 13) veya eski dönem pasif ürün (RowNum 15)
            IF (@DayOffset % 7 = 0 AND @s = 1)
            BEGIN
                SET @P3   = CASE WHEN @DayOffset > 100 THEN 15 ELSE 13 END;
                SET @Qty3 = 1 + (@DayOffset % 2);

                SELECT @ProdId = ProductId, @Price = UnitPrice FROM #ProdMap WHERE RowNum = @P3;
                INSERT INTO dbo.SaleItems (SaleId, ProductId, Quantity, UnitPrice)
                VALUES (@SaleId, @ProdId, @Qty3, @Price);
            END

            SET @s = @s + 1;
        END

        SET @DayOffset = @DayOffset - 1;
    END

    -- Sales.TotalAmount alanını SaleItems toplamıyla birebir eşitle
    UPDATE s
    SET s.TotalAmount = agg.CalcTotal
    FROM dbo.Sales s
    INNER JOIN (
        SELECT
            SaleId,
            SUM(CAST(Quantity AS DECIMAL(18,2)) * UnitPrice) AS CalcTotal
        FROM dbo.SaleItems
        GROUP BY SaleId
    ) agg ON agg.SaleId = s.SaleId;

    DROP TABLE #UserMap;
    DROP TABLE #ProdMap;

    COMMIT TRANSACTION;
    PRINT N'02_seed_data.sql başarıyla tamamlandı.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
GO

-------------------------------------------------------------------------
-- DOĞRULAMA SORGUSU (Sonuçları İletiler/Sonuçlar sekmesinden kontrol et)
-------------------------------------------------------------------------
SELECT
    (SELECT COUNT(*) FROM dbo.Users)      AS UserCount,
    (SELECT COUNT(*) FROM dbo.Categories) AS CategoryCount,
    (SELECT COUNT(*) FROM dbo.Suppliers)  AS SupplierCount,
    (SELECT COUNT(*) FROM dbo.Products)   AS ProductCount,
    (SELECT COUNT(*) FROM dbo.Sales)      AS SaleCount,
    (SELECT COUNT(*) FROM dbo.SaleItems)  AS SaleItemCount,
    (SELECT MIN(SaleDate) FROM dbo.Sales) AS FirstSaleUtc,
    (SELECT MAX(SaleDate) FROM dbo.Sales) AS LastSaleUtc;

-- Kalemsiz satış ve tutar uyumsuzluğu kontrolü (0 satır dönmelidir)
SELECT s.SaleId, s.TotalAmount, SUM(si.Quantity * si.UnitPrice) AS ItemsTotal
FROM dbo.Sales s
LEFT JOIN dbo.SaleItems si ON si.SaleId = s.SaleId
GROUP BY s.SaleId, s.TotalAmount
HAVING COUNT(si.SaleItemId) = 0
    OR s.TotalAmount <> SUM(si.Quantity * si.UnitPrice);
GO
