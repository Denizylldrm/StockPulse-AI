# MS SQL Server şeması

Boş bir kurulumda önce `01_schema.sql` ile tabloları ve kısıtları oluşturun. Demo verisi gerekiyorsa ardından `02_seed_data.sql` betiğini çalıştırın. Çalışan veritabanındaki satış ve stok verisini doğrulamak için demo verisini yeniden yüklemeye gerek yoktur. [Veritabanı modeli ve veri sözlüğü](../docs/veritabani-modeli-ve-sozluk.md)

## Tablolar ve kolonlar

Tüm kolonlar `NOT NULL` olmalıdır. `PK` birincil anahtarı, `FK` yabancı anahtarı gösterir. Tüm birincil anahtarlar `INT IDENTITY(1,1)` türündedir.

| Tablo | Kolonlar ve kısıtlar |
| --- | --- |
| `Users` | `UserId` (PK), `Username NVARCHAR(100)` (benzersiz), `PasswordHash NVARCHAR(255)`, `Role NVARCHAR(5)` (`Admin` veya `User`), `FullName NVARCHAR(150)` |
| `Categories` | `CategoryId` (PK), `CategoryName NVARCHAR(100)` |
| `Suppliers` | `SupplierId` (PK), `SupplierName NVARCHAR(150)`, `LeadTimeDays INT` (≥ 0) |
| `Products` | `ProductId` (PK), `Sku NVARCHAR(50)` (benzersiz), `ProductName NVARCHAR(150)`, `CategoryId INT` (FK → `Categories.CategoryId`), `SupplierId INT` (FK → `Suppliers.SupplierId`), `UnitPrice DECIMAL(18,2)` (≥ 0), `UnitCost DECIMAL(18,2)` (≥ 0), `StockQty INT` (≥ 0), `CriticalStock INT` (≥ 0), `IsActive BIT` |
| `Sales` | `SaleId` (PK), `SaleDate DATETIME2(0)` (UTC), `UserId INT` (FK → `Users.UserId`), `TotalAmount DECIMAL(18,2)` (≥ 0) |
| `SaleItems` | `SaleItemId` (PK), `SaleId INT` (FK → `Sales.SaleId`), `ProductId INT` (FK → `Products.ProductId`), `Quantity INT` (> 0), `UnitPrice DECIMAL(18,2)` (≥ 0, satış anındaki fiyat) |

## Satış ve örnek veri kuralları

- Aynı satıştaki aynı ürüne ait miktarları topla. Her ürünün stoğunu, `StockQty >= toplam miktar` koşuluyla atomik olarak düş.
- Satış kaydını, kalemleri ve stok güncellemelerini tek veritabanı işlemi içinde kaydet. Bir üründe bile stok yetersizse işlemin tamamını geri al.
- `Sales.TotalAmount` değerini satışa bağlı kalemlerin `Quantity × UnitPrice` tutarları toplamı olarak kaydet.
- Altı aylık örnek satışları farklı günlere, ürünlere ve miktarlara dağıt. Her örnek kalemi geçerli bir satışa ve ürüne bağla, satış toplamlarını kalemlerle tutarlı tut.

## Parola saklama

WinForms, parolanın UTF-8 baytlarından 64 karakterlik SHA-256 hex özeti üretir ve `Users.PasswordHash` alanını bu özetle doğrular. Kayıtlı hesaplar ve demo hesapları bu tuzsuz biçimi kullanır. Hızlı ve tuzsuz SHA-256, veritabanı özeti sızdığında çevrimdışı parola denemelerine karşı zayıftır.

Üretim geçişinde hesap başına kriptografik olarak rastgele tuz içeren bir parola türetme algoritması (Argon2id veya PBKDF2-HMAC-SHA-256) ve sürümlü bir özet biçimi kullanılır. Mevcut hesaplar için doğru eski parola ile girişte yeni özet üretilebilir veya parola sıfırlama akışı uygulanabilir. Bu geçiş gelecekteki bir güvenlik çalışmasıdır. Mevcut kayıtlar ve parola biçimi aynen kullanılır.
