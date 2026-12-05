# Power BI satış ve stok panosu

Pano, satış performansını izlemeyi ve tükenme riski olan ürünler için sipariş önceliği belirlemeyi destekler. Satış ve ürün bilgilerini MS SQL Server tablolarından, risk ve sipariş önerilerini stok tahmin servisinden alın. Alanlar ve hesap kuralları [çekirdek sözleşmede](../openspec/specs/core-contract.md) yer alır.

## KPI hedefleri

| KPI | Hesap ve gösterim |
| --- | --- |
| Toplam satış tutarı | Satış düzeyinde `SUM(Sales.TotalAmount)`. Ürün veya kategori kırılımında `SaleItems.Quantity × SaleItems.UnitPrice` toplamını kullanın. |
| Satış sayısı | Farklı `SaleId` sayısı. Ürün kırılımında ilgili ürünü içeren satışları sayın. |
| Satılan adet | `SUM(SaleItems.Quantity)`. Son altı ay için günlük veya aylık satış eğilimini gösterin. |
| Mevcut stok | `SUM(Products.StockQty)`. Ürün, kategori ve tedarikçi kırılımlarını destekleyin. |
| Kritik stok eşiğindeki ürün sayısı | `StockQty <= CriticalStock` koşulunu sağlayan ürünlerin sayısı. |
| Tükenme riski taşıyan ürün sayısı | `Critical` ve `Warning` ürün sayılarını ayrı gösterin. Risk, mevcut stok eşiğini ve tedarik süresini dikkate alır. |
| Önerilen sipariş adedi | Ürün bazında `recommended_order_qty` değerini gösterin ve seçilen ürünler için toplayın. Öneri, tedarik süresini ve izleyen yedi günü kapsar. |

## Pano görünümleri

- Satış eğilimi için tarih, ürün, kategori ve tedarikçi filtreleri kullanın. UTC olarak saklanan `SaleDate` değerlerini günlük ve aylık gruplama öncesinde Türkiye yerel saatine dönüştürün.
- Tedarik görünümünde ürün, tedarikçi, mevcut stok, tahmini günlük talep, tahmini kalan gün, tahmini tükenme tarihi, risk ve önerilen sipariş adedini gösterin. Kalan güne göre artan sıralayın ve boş değerleri sonda gösterin. Eşitlikte kritik ürünleri önce, ardından ürün kimliklerini artan sırada gösterin.
- Tahmini talep sıfır olduğunda kalan gün ve tükenme tarihi boş kalır. Tahmin uç noktası pasif ürünleri de kapsadığı için aktiflik filtresini `Products.IsActive` üzerinden uygulayın.
