# Veritabanı modeli ve veri sözlüğü

`StockPulseAI`, SQL Server'da `dbo` şeması altında altı tablo kullanır. Ürün kartı mevcut stoğu, satış başlığı işlemi, satış kalemi ürün bazındaki miktar ve tarihsel fiyatı temsil eder. Birincil anahtarların tümü `INT IDENTITY(1,1)` türündedir. Tüm kolonlar `NOT NULL` tanımlıdır. `PK` birincil anahtar, `FK` yabancı anahtar, `UQ` benzersizlik kısıtıdır.

## İlişkisel model

```mermaid
erDiagram
    Users ||--o{ Sales : kaydeder
    Categories ||--o{ Products : siniflandirir
    Suppliers ||--o{ Products : tedarik_eder
    Sales ||--o{ SaleItems : icerir
    Products ||--o{ SaleItems : satilir

    Users {
        int UserId PK
        nvarchar Username UK
        nvarchar PasswordHash
        nvarchar Role
        nvarchar FullName
    }
    Categories {
        int CategoryId PK
        nvarchar CategoryName
    }
    Suppliers {
        int SupplierId PK
        nvarchar SupplierName
        int LeadTimeDays
    }
    Products {
        int ProductId PK
        nvarchar Sku UK
        nvarchar ProductName
        int CategoryId FK
        int SupplierId FK
        decimal UnitPrice
        decimal UnitCost
        int StockQty
        int CriticalStock
        bit IsActive
    }
    Sales {
        int SaleId PK
        datetime2 SaleDate
        int UserId FK
        decimal TotalAmount
    }
    SaleItems {
        int SaleItemId PK
        int SaleId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }
```

Her ürün tam olarak bir kategoriye ve bir tedarikçiye bağlıdır. Her satış tek bir kullanıcıyla ilişkilidir. Her kalem tek bir satışa ve tek bir ürüne bağlıdır. Şema satış başlığına bağlı sıfır veya daha çok kaleme izin verir. Uygulama satış kaydında en az bir kalem olmasını sağlar. Satış ve ürün arasındaki çoktan çoğa ilişki `SaleItems` üzerinden kurulur.

## Veri sözlüğü

| Tablo | Kolon | SQL türü | Anahtar, kısıt veya varsayılan | Anlam |
| --- | --- | --- | --- | --- |
| `Users` | `UserId` | `INT` | PK, otomatik artan | Oturumda kullanılan kullanıcı kimliği. |
| `Users` | `Username` | `NVARCHAR(100)` | UQ | Giriş adı. |
| `Users` | `PasswordHash` | `NVARCHAR(255)` | Zorunlu | Mevcut WinForms akışında UTF-8 parolanın SHA-256 hex özeti. |
| `Users` | `Role` | `NVARCHAR(5)` | `Admin` veya `User` | Uygulama yetki rolü. |
| `Users` | `FullName` | `NVARCHAR(150)` | Zorunlu | Ad ve soyad. |
| `Categories` | `CategoryId` | `INT` | PK, otomatik artan | Kategori kimliği. |
| `Categories` | `CategoryName` | `NVARCHAR(100)` | Zorunlu | Kategori adı. |
| `Suppliers` | `SupplierId` | `INT` | PK, otomatik artan | Tedarikçi kimliği. |
| `Suppliers` | `SupplierName` | `NVARCHAR(150)` | Zorunlu | Tedarikçi adı. |
| `Suppliers` | `LeadTimeDays` | `INT` | `>= 0` | Takvim günü cinsinden teslim süresi. |
| `Products` | `ProductId` | `INT` | PK, otomatik artan | Ürün kimliği ve BI ilişki anahtarı. |
| `Products` | `Sku` | `NVARCHAR(50)` | UQ | Ürün takip kodu. |
| `Products` | `ProductName` | `NVARCHAR(150)` | Zorunlu | Ürün adı. |
| `Products` | `CategoryId` | `INT` | FK → `Categories.CategoryId` | Ürünün kategorisi. |
| `Products` | `SupplierId` | `INT` | FK → `Suppliers.SupplierId` | Ürünün tedarikçisi. |
| `Products` | `UnitPrice` | `DECIMAL(18,2)` | `>= 0` | Güncel birim satış fiyatı. |
| `Products` | `UnitCost` | `DECIMAL(18,2)` | `>= 0` | Güncel birim maliyet. |
| `Products` | `StockQty` | `INT` | `>= 0` | Eldeki güncel adet. |
| `Products` | `CriticalStock` | `INT` | `>= 0` | Kritik risk uyarısının stok eşiği. |
| `Products` | `IsActive` | `BIT` | Varsayılan `1` | Ürünün satışa açık olup olmadığı. |
| `Sales` | `SaleId` | `INT` | PK, otomatik artan | Satış işleminin kimliği. |
| `Sales` | `SaleDate` | `DATETIME2(0)` | Varsayılan `SYSUTCDATETIME()` | UTC satış zamanı. |
| `Sales` | `UserId` | `INT` | FK → `Users.UserId` | Satışı veya satın almayı yapan kullanıcı. |
| `Sales` | `TotalAmount` | `DECIMAL(18,2)` | `>= 0` | Satışın kalem tutarları toplamı. |
| `SaleItems` | `SaleItemId` | `INT` | PK, otomatik artan | Satış kalemi kimliği. |
| `SaleItems` | `SaleId` | `INT` | FK → `Sales.SaleId` | Kalemin bağlı olduğu satış. |
| `SaleItems` | `ProductId` | `INT` | FK → `Products.ProductId` | Satılan ürün. |
| `SaleItems` | `Quantity` | `INT` | `> 0` | Kalemde satılan adet. |
| `SaleItems` | `UnitPrice` | `DECIMAL(18,2)` | `>= 0` | Satış sırasında geçerli birim fiyat. |

## Bütünlük ve analitik alanlar

- `Username` ve `Sku` benzersizdir. Yabancı anahtarlar geçerli kayıt gerektirir. Şema `Products.CategoryId`, `Products.SupplierId`, `Sales.SaleDate`, `Sales.UserId`, `SaleItems.SaleId` ve `SaleItems.ProductId` üzerinde sorguları destekleyen indeksler tanımlar.
- WinForms aynı ürüne ait kalemleri stok güncellemesi için toplar. `StockQty >= toplam miktar` ve ürünün aktif olması koşulları stok düşümüyle aynı SQL komutunda denetlenir. Fiyat değişimi veya stok yetersizliği tüm satış işlemini geri alır. Başlık toplamı `SUM(Quantity × UnitPrice)` olarak uygulama işlemi içinde hesaplanır.
- Türkiye takvimine göre `observation_start` dahil, `as_of_date` hariç olmak üzere tamamlanmış altı aylık dönem kullanılır. `estimated_daily_demand`, `estimated_days_left`, `estimated_stockout_date`, `risk_level` ve `recommended_order_qty` AI ve BI tarafından hesaplanır. Sıfır talepte kalan gün ve tarih API'de `null`, CSV'de boş olur. Pasif ürünler tahmin veri kümesinde bulunur ve BI'da `is_active` ile filtrelenebilir.
- BI satış verisi kalem düzeyindedir. `total_sales_amount` tarihsel satış fiyatıyla, `estimated_gross_profit` güncel ürün maliyetiyle hesaplanır. Bu kâr, tahmini bir yönetim ölçüsüdür. Sipariş önerisi ve risk, analiz çıktısı olarak API ve CSV'de görünür.
- Kimlik doğrulama, örnek hesaplar dahil, mevcut tuzsuz SHA-256 özetleriyle uyumludur. Üretim için hesap başına rastgele tuz ve parola türetme algoritmasına geçiş [SQL güvenlik notunda](../sql/README.md#parola-saklama) açıklanır.

[SQL şeması](../sql/01_schema.sql) · [Sistem tasarımı](sistem-tasarimi-ve-use-case.md)
