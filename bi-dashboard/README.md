# Power BI satış ve stok panosu

Pano, satış ve kârlılık eğilimlerini gösterir ve stok yenileme önceliklerini ürün bazında belirlemeyi sağlar. Tahminler talep, tükenme, risk ve sipariş hesaplarını kullanır. [Tahmin ve test ölçütleri](../docs/test-ve-degerlendirme.md)

## CSV dosyalarını üretme

Python 3.11 veya üzeri ile proje kökünden çalıştırın. Gerekirse bağımlılıkları kullandığınız Python ortamına kurun.

```powershell
python -m pip install pyodbc python-dotenv "pydantic>=2" tzdata
python -B bi-dashboard/export_bi_data.py
```

Betik mevcut `SQL_*` bağlantı ayarlarını kullanır. SQL Server'a erişilemediğinde veya ürün tablosu boş olduğunda iki dosyayı da örnek veriden üretir. SQL'de ürün bulunup dönem içinde satış yoksa satış CSV'si yalnızca başlık içerir. SQL'e bağlanmadan çalıştırmak için PowerShell'de `$env:USE_MOCK_DATA = "true"` ayarlayın. Betik etkin kaynağı terminalde gösterir. Repodaki CSV'ler yerel SQL Server dışa aktarımından alınmış bir anlık görüntüdür.

| Dosya | Satır düzeyi | Alanlar |
| --- | --- | --- |
| `data/products_forecasts.csv` | Dışa aktarım anında ürün başına bir satır, pasif ürünler dahil | `product_id`, `sku`, `product_name`, `category_name`, `supplier_name`, `is_active`, `stock_qty`, `critical_stock`, `lead_time_days`, `unit_cost`, `unit_price`, `estimated_daily_demand`, `estimated_days_left`, `estimated_stockout_date`, `recommended_order_qty`, `risk_level`, `observation_start`, `as_of_date`, `data_source` |
| `data/sales_history.csv` | Satış kalemi başına bir satır | `sale_id`, `sale_date`, `sale_month`, `sale_year`, `product_id`, `product_name`, `category_name`, `supplier_name`, `quantity`, `unit_price`, `unit_cost`, `total_sales_amount`, `estimated_gross_profit` |

- `observation_start` dahil, `as_of_date` hariçtir. Dönem, Türkiye yerel tarihine göre bugünden önceki altı aydır. Satışsız günler talep tahmininin paydasına girer.
- Satış kaydından sonra betiği çalıştırın ve iki CSV'yi üreten komut tamamlandığında Power BI Desktop'ta **Yenile**'yi seçin. Stok kartları ve tahminler yeni stoku gösterir. Bugünkü satış kalemi, yerel gün tamamlandığında satış geçmişine ve talep ortalamasına girer. Canlı zinciri doğrularken servis logunda SQL Server'ı ve tahmin CSV'sinde `data_source=sql` değerini kontrol edin.
- Satış fiyatı, satış kaleminde kaydedilen fiyattır. Satış anındaki maliyet saklanmadığından `estimated_gross_profit = quantity × (unit_price − unit_cost)` hesabı güncel ürün maliyetini kullanır. Kategori ve tedarikçi bilgileri güncel ürün kartından gelir. Örnek kategori ve maliyet değerleri temsilidir.
- Sıfır talepte kalan gün ve tükenme tarihi boş kalır. `data_source` alanı `sql` veya `mock`, `is_active` alanı 1 veya 0, `risk_level` alanı `Critical`, `Warning` veya `Safe` olur.

## Power BI veri modeli

Hazır `stockpulse_dashboard.pbix` dosyası iki CSV'yi içe aktarır. Farklı bir klasöre veya bilgisayara taşıdıysanız Power BI Desktop'ta **Veri dönüştürme → Veri kaynağı ayarları** üzerinden iki CSV yolunu yeni `bi-dashboard/data` klasörüne yönlendirin. Model, tarih ve sayı türlerini CSV biçimine göre dönüştürür. Ürün-satış eşlemesinde etkin ilişki `product_id` üzerinden kurulur.

1. Power BI Desktop'ta **Veri Al → Metin/CSV** ile iki dosyayı içe aktarın. İlk satırı başlık olarak kullanın. Kodlama UTF-8 (65001), ayırıcı virgül, tarih biçimi `YYYY-MM-DD` ve ondalık ayırıcı noktadır. Metinden sayı ve tarih türüne dönüşümde **Türü Değiştir → Yerel Ayarı Kullan → İngilizce (ABD)** seçilebilir. [Metin/CSV bağlayıcısı](https://learn.microsoft.com/power-query/connectors/text-csv) · [Power Query veri türleri](https://learn.microsoft.com/power-query/data-types)
2. Tabloları `ProductsForecasts` ve `SalesHistory` olarak adlandırın. Kimlik, miktar, eşik, tedarik günü, ay, yıl ve aktiflik alanlarına Tam Sayı türünü verin. Maliyet, fiyat, satış tutarı ve kâr alanlarını Sabit Ondalık Sayı, tahmini talep ve kalan günü Ondalık Sayı, tarih alanlarını Tarih olarak ayarlayın. `sku`, adlar, risk ve veri kaynağı metin türündedir.
3. `ProductsForecasts[product_id]` (1) → `SalesHistory[product_id]` (*) ilişkisini tek yönlü kurun. Ürün, kategori, tedarikçi ve aktiflik dilimleyicilerini `ProductsForecasts` alanlarından oluşturun. Aktiflik filtresini stok görünümünde 1 olarak başlatın. Geçmiş satışlar sayfasında tüm ürün durumlarını başlangıçta dahil edin.
4. Aşağıdaki `Calendar` tablosunu ve `YearMonth` hesaplanan sütununu ekleyin. Tabloyu `Date` sütunu ile tarih tablosu olarak işaretleyin. `Calendar[Date]` (1) → `SalesHistory[sale_date]` (*) ilişkisini tek yönlü kurun. Dönem filtresi satış ölçülerini etkiler. Stok ve tahmin kartları son dışa aktarım anını gösterir. [Power BI tarih tabloları](https://learn.microsoft.com/power-bi/transform-model/desktop-date-tables)

```dax
Calendar =
CALENDAR(
    MIN(ProductsForecasts[observation_start]),
    MAX(ProductsForecasts[as_of_date]) - 1
)
```

```dax
YearMonth = FORMAT('Calendar'[Date], "yyyy-MM")
```

### MS SQL Server ile kurulum

Her iki tabloyu SQL'den beslemek için dışa aktarımı SQL bağlantısıyla çalıştırıp üretilen CSV'leri yenileyin. Satış tablosunu doğrudan SQL Server'dan almak için Power BI'da **Veri Al → SQL Server → İçe Aktar** seçin ve aşağıdaki sorguyu kullanın. `ProductsForecasts` tablosunu aynı SQL veritabanından üretilmiş, `data_source = sql` olan tahmin CSV'sinden yükleyin. İki kaynağı aynı tarihte yenileyin. Sorgudaki `@StartDate` ve `@AsOfDate` değerlerini tahmin CSV'sindeki `observation_start` ve `as_of_date` ile eşleştirin. [SQL Server bağlayıcısı](https://learn.microsoft.com/power-query/connectors/sql-server)

```sql
DECLARE @AsOfDate date = CONVERT(date, SYSDATETIMEOFFSET() AT TIME ZONE 'Turkey Standard Time');
DECLARE @StartDate date = DATEADD(month, -6, @AsOfDate);
DECLARE @StartUtc datetime2(0) =
    CAST(CAST(@StartDate AS datetime2(0)) AT TIME ZONE 'Turkey Standard Time' AT TIME ZONE 'UTC' AS datetime2(0));
DECLARE @EndUtc datetime2(0) =
    CAST(CAST(@AsOfDate AS datetime2(0)) AT TIME ZONE 'Turkey Standard Time' AT TIME ZONE 'UTC' AS datetime2(0));

SELECT s.SaleId AS sale_id, local_sale.sale_date,
       MONTH(local_sale.sale_date) AS sale_month, YEAR(local_sale.sale_date) AS sale_year,
       p.ProductId AS product_id, p.ProductName AS product_name,
       c.CategoryName AS category_name, sp.SupplierName AS supplier_name,
       i.Quantity AS quantity, i.UnitPrice AS unit_price, p.UnitCost AS unit_cost,
       i.Quantity * i.UnitPrice AS total_sales_amount,
       i.Quantity * (i.UnitPrice - p.UnitCost) AS estimated_gross_profit
FROM dbo.Sales AS s
INNER JOIN dbo.SaleItems AS i ON i.SaleId = s.SaleId
INNER JOIN dbo.Products AS p ON p.ProductId = i.ProductId
INNER JOIN dbo.Categories AS c ON c.CategoryId = p.CategoryId
INNER JOIN dbo.Suppliers AS sp ON sp.SupplierId = p.SupplierId
CROSS APPLY (VALUES (CAST(s.SaleDate AT TIME ZONE 'UTC' AT TIME ZONE 'Turkey Standard Time' AS date)))
    AS local_sale(sale_date)
WHERE s.SaleDate >= @StartUtc AND s.SaleDate < @EndUtc;
```

## KPI tanımları

| KPI | Hesap |
| --- | --- |
| Stok Devir Hızı (Yaklaşık) | Seçili dönemdeki tahmini satılan mal maliyeti ÷ güncel stok değeri. Gerçek devir hızı için paydada aynı dönemin ortalama stok değeri gerekir. Kaynakta stok anlık görüntüsü bulunduğu için bu ölçü güncel değeri kullanır. |
| Kritik Stoktaki Ürün Oranı | Stok adedi kritik eşiğine eşit veya altında olan ürün sayısı ÷ filtrelenen ürün sayısı. |
| Ortalama Tahmini Tükenme Süresi | Kalan gün tahmini bulunan ürünlerin aritmetik ortalaması. Stokta kalmamış ve talebi olan ürünlerin 0 günlük tahmini ortalamaya girer. |
| Toplam Stok Değeri | Ürün bazında güncel stok adedi × güncel birim maliyet toplamı. |
| Önerilen Sipariş Maliyeti | Ürün bazında önerilen sipariş adedi × güncel birim maliyet toplamı. Önerilen adet tedarik süresini ve izleyen yedi günü kapsar. |
| Kategori Bazlı Satış Büyümesi | Her kategoride (seçilen tam ayın satış tutarı − önceki tam ayın satış tutarı) ÷ önceki tam ayın satış tutarı. İki tam ay veya geçerli karşılaştırma tabanı yoksa sonuç boştur. |
| Brüt Kâr Marjı (Tahmini) | Tahmini brüt kâr toplamı ÷ satış tutarı toplamı. |
| Yüksek Riskli Ürün Sayısı | Risk seviyesi `Critical` olan ürün sayısı. Stok eşiği veya tedarik süresi bu durumu tetikleyebilir. |

## Örnek DAX ölçüleri

Her tanımı **Yeni ölçü** ile ayrı ekleyin. Oranları yüzde, parasal ölçüleri para birimi, stok devir hızını ondalık sayı olarak biçimlendirin.

```dax
Toplam Satış Tutarı = SUM(SalesHistory[total_sales_amount])
Satış Sayısı = COALESCE(DISTINCTCOUNT(SalesHistory[sale_id]), 0)
Satılan Adet = COALESCE(SUM(SalesHistory[quantity]), 0)
Mevcut Stok = SUM(ProductsForecasts[stock_qty])
Önerilen Sipariş Adedi = SUM(ProductsForecasts[recommended_order_qty])

Toplam Stok Değeri =
SUMX(ProductsForecasts, ProductsForecasts[stock_qty] * ProductsForecasts[unit_cost])

Tahmini Satılan Mal Maliyeti =
SUMX(SalesHistory, SalesHistory[quantity] * SalesHistory[unit_cost])

Stok Devir Hızı (Yaklaşık) =
DIVIDE(COALESCE([Tahmini Satılan Mal Maliyeti], 0), [Toplam Stok Değeri])

Kritik Stoktaki Ürün Sayısı =
COALESCE(
    COUNTROWS(FILTER(ProductsForecasts, ProductsForecasts[stock_qty] <= ProductsForecasts[critical_stock])),
    0
)

Kritik Stoktaki Ürün Oranı =
DIVIDE([Kritik Stoktaki Ürün Sayısı], COUNTROWS(ProductsForecasts))

Ortalama Tahmini Tükenme Süresi = AVERAGE(ProductsForecasts[estimated_days_left])

Önerilen Sipariş Maliyeti =
SUMX(ProductsForecasts, ProductsForecasts[recommended_order_qty] * ProductsForecasts[unit_cost])

Brüt Kâr Marjı (Tahmini) =
DIVIDE(SUM(SalesHistory[estimated_gross_profit]), [Toplam Satış Tutarı])

Yüksek Riskli Ürün Sayısı =
COALESCE(CALCULATE(COUNTROWS(ProductsForecasts), KEEPFILTERS(ProductsForecasts[risk_level] = "Critical")), 0)

Uyarı Seviyesindeki Ürün Sayısı =
COALESCE(CALCULATE(COUNTROWS(ProductsForecasts), KEEPFILTERS(ProductsForecasts[risk_level] = "Warning")), 0)
```

Büyüme ölçüsünü `Calendar[YearMonth]` ekseni veya tek aylık seçimle kullanın. Ölçü, ilgili ayın tamamını önceki tam ayla karşılaştırır. Satışsız tam ayı sıfır kabul eder.

```dax
Kategori Bazlı Satış Büyümesi =
VAR SelectedDate = MAX('Calendar'[Date])
VAR MonthStart = EOMONTH(SelectedDate, -1) + 1
VAR MonthEnd = EOMONTH(SelectedDate, 0)
VAR PreviousMonthStart = EOMONTH(SelectedDate, -2) + 1
VAR PreviousMonthEnd = MonthStart - 1
VAR HistoryStart = CALCULATE(MIN(ProductsForecasts[observation_start]), REMOVEFILTERS(ProductsForecasts))
VAR HistoryEnd = CALCULATE(MAX(ProductsForecasts[as_of_date]), REMOVEFILTERS(ProductsForecasts))
VAR CurrentSales =
    CALCULATE(
        [Toplam Satış Tutarı],
        FILTER(ALL('Calendar'), 'Calendar'[Date] >= MonthStart && 'Calendar'[Date] <= MonthEnd)
    )
VAR PreviousSales =
    CALCULATE(
        [Toplam Satış Tutarı],
        FILTER(ALL('Calendar'), 'Calendar'[Date] >= PreviousMonthStart && 'Calendar'[Date] <= PreviousMonthEnd)
    )
RETURN
    IF(
        HASONEVALUE('Calendar'[YearMonth]) && PreviousMonthStart >= HistoryStart && MonthEnd < HistoryEnd,
        DIVIDE(COALESCE(CurrentSales, 0) - PreviousSales, PreviousSales)
    )
```

## Görsel yerleşim

| Sayfa | Konum | Görsel ve alanlar |
| --- | --- | --- |
| Satış ve kârlılık | Üst | Tarih, kategori, ürün ve tedarikçi dilimleyicileri. Toplam satış, satılan adet, satış sayısı ve tahmini brüt kâr marjı kartları. |
| Satış ve kârlılık | Orta | Aylık çizgi grafik. X ekseni `Calendar[YearMonth]`, Y ekseni toplam satış tutarı. Günlük detayda `Calendar[Date]` kullanın. |
| Satış ve kârlılık | Alt | Matris. Satırlarda kategori, sütunlarda ay, değerlerde satış tutarı, satış büyümesi ve tahmini brüt kâr marjı. |
| Stok ve tedarik | Üst | Kategori, ürün, tedarikçi ve aktiflik dilimleyicileri. Stok değeri, kritik stok oranı, ortalama kalan gün, yüksek riskli ürün sayısı ve sipariş maliyeti kartları. |
| Stok ve tedarik | Orta | Kategori bazında risk dağılımı için yığılmış sütun grafik. Eksen kategori, gösterge risk, değer ürün sayısı. Risk etiketlerini Kritik, Uyarı ve Güvenli olarak gösterin. |
| Stok ve tedarik | Alt | Ürün, tedarikçi, stok, kritik eşik, tedarik süresi, günlük talep, kalan gün, tükenme tarihi, risk, önerilen sipariş adedi ve maliyet tablosu. Risk sütununa koşullu renklendirme uygulayın. |

Tedarik tablosunda kalan günü artan sıralayın. Boş tahminleri sona almak için `Kalan Gün Boş = IF(ISBLANK(ProductsForecasts[estimated_days_left]), 1, 0)` hesaplanan sütununu ilk sıralama alanı olarak kullanın. Ardından kalan gün, risk ve ürün kimliğini artan sıralayın. Risk metinlerinin artan sırası `Critical`, `Safe`, `Warning` olduğundan tedarik önceliği tablosunu `Critical` ve `Warning` değerlerine filtreleyin.
