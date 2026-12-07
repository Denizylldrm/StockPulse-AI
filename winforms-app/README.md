# C# WinForms masaüstü istemcisi

Alper, ekranlarda Türkçe başlıklar, alan etiketleri ve hata mesajları kullan. Alan adları için [veri sözlüğüne](../docs/veritabani-modeli-ve-sozluk.md) ve [API modellerine](../ai-service/app/models.py) bak.

## Ekran gereksinimleri

| Ekran | Beklenen işlev |
| --- | --- |
| Giriş | Kullanıcı adı ve parola alır. Oturumdaki kullanıcı `Sales.UserId` alanıyla satışa bağlanır. Kullanıcı rolleri `Admin` ve `User` olarak tanımlıdır. |
| Ürün ve stok | Yönetici ürünleri, maliyetleri, kritik eşikleri ve aktiflik durumlarını görür, ürün ekler ve stok yeniler. Standart kullanıcı aktif ürünleri, satış fiyatını ve mevcut stoku katalogda görür. |
| Satış | Standart kullanıcı sepetinden satın alma yapar ve kendi siparişlerini görür. Yönetici Satış Kaydı ile işlem yapabilir ve tüm satışları raporlayabilir. Yetersiz stok veya fiyat değişikliğinde işlemin tamamı geri alınır. |
| Stok tahmini | Günlük tahmini talebi, tahmini kalan günü, tükenme tarihini, risk düzeyini ve önerilen sipariş adedini gösterir. Talep sıfırsa kalan gün ve tarih için `—` gösterir. |
| Tehlike listesi | Kritik ve uyarı düzeyindeki ürünleri servis sırasıyla listeler. Boş liste için Türkçe durum mesajı gösterir. |
| Stok sohbeti | Stok Tahmini, Tehlike Listesi ve Türkçe Stok Sohbeti yalnızca Yönetici Panelinde yer alır. Standart kullanıcı menüsünde Ürün Kataloğu, Alışveriş Sepeti ve Satın Almalarım bulunur. |

## FastAPI uç noktaları

WinForms varsayılan olarak Windows kimlik doğrulamasıyla `(local)\SQLEXPRESS` üzerindeki `StockPulseAI` veritabanını kullanır. Farklı bir yerel kurulum için uygulamayı başlatan işlemde `SQL_SERVER` ve `SQL_DATABASE` ortam değişkenlerini tanımlayın ve AI ile BI'ı aynı hedefe bağlayın. Yerel API ile WinForms oturumu bağımsızdır. [Yerel API oturum ve veri kaynağı notları](../ai-service/README.md#yerel-api-ve-winforms-oturumu)

Temel adres `http://127.0.0.1:8000`. JSON alanları `snake_case` biçimindedir. [Etkileşimli API belgeleri](http://127.0.0.1:8000/docs)

| Yöntem ve yol | İstek ve başarılı yanıt |
| --- | --- |
| `GET /health` | `200 OK` ve `{"status":"ok"}` |
| `GET /api/v1/forecasts` | `200 OK` ve pasifler dahil her ürün için bir tahmin nesnesi. Ürün yoksa `[]`. |
| `GET /api/v1/forecasts/danger-list` | `200 OK` ve `Critical` veya `Warning` düzeyindeki ürünlerin tahminleri. `estimated_days_left` artan sıradadır, `null` değerler sondadır. Eşitlikte `Critical` önce gelir, ardından `product_id` artan sıralanır. Uygun ürün yoksa `[]`. |
| `POST /api/v1/chat` | Kırpıldığında boş olmayan bir `message` metni alır. `200 OK` ve Türkçe `answer` metni döndürür. Stok, talep, tükenme tarihi, tehlike listesi ve sipariş önerisiyle ilgili soruları destekler. Kapsam dışı sorularda desteklenen konuları belirtir. |

Tahmin nesnesinde `product_id` tam sayı, `product_name` metin, `estimated_daily_demand` negatif olmayan sayı ve `recommended_order_qty` negatif olmayan tam sayıdır. `risk_level` değeri `Critical`, `Warning` veya `Safe` olur. `estimated_stockout_date` alanı `YYYY-MM-DD` biçiminde tarih veya `null`, `estimated_days_left` alanı negatif olmayan sayı veya `null` olabilir. Tüm alanlar zorunludur.

Hata yanıtlarında JSON gövdesindeki `detail` metnini okuyun. API geçersiz istek gövdesi için `422`, gerekli veri kaynağına erişilemediğinde `503`, beklenmeyen sunucu hatasında `500` kullanır.
