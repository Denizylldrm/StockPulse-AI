# C# WinForms masaüstü istemcisi

Alper, ekranlarda Türkçe başlıklar, alan etiketleri ve hata mesajları kullan. Veritabanı ve API alan adları için [çekirdek sözleşmeyi](../openspec/specs/core-contract.md) esas al.

## Ekran gereksinimleri

| Ekran | Beklenen işlev |
| --- | --- |
| Giriş | Kullanıcı adı ve parola alır. Oturumdaki kullanıcı `Sales.UserId` alanıyla satışa bağlanır. Kullanıcı rolleri `Admin` ve `User` olarak tanımlıdır. |
| Ürün ve stok | SKU, ürün adı, kategori, tedarikçi, fiyat, maliyet, mevcut stok, kritik stok eşiği ve aktiflik durumunu gösterir. |
| Satış | Ürün ve miktar seçtirir. Satış anındaki birim fiyatı, kalem tutarını ve satış toplamını gösterir. Yetersiz stok durumunda kullanıcıya Türkçe mesaj verir ve satışın tamamı geri alınır. |
| Stok tahmini | Günlük tahmini talebi, tahmini kalan günü, tükenme tarihini, risk düzeyini ve önerilen sipariş adedini gösterir. Talep sıfırsa kalan gün ve tarih için `—` gösterir. |
| Tehlike listesi | Kritik ve uyarı düzeyindeki ürünleri servis sırasıyla listeler. Boş liste için Türkçe durum mesajı gösterir. |
| Stok sohbeti | Kullanıcının sorusunu gönderir ve servisin Türkçe yanıtını gösterir. |

## FastAPI uç noktaları

Temel adres `http://127.0.0.1:8000`. JSON alanları `snake_case` biçimindedir. [Etkileşimli API belgeleri](http://127.0.0.1:8000/docs)

| Yöntem ve yol | İstek ve başarılı yanıt |
| --- | --- |
| `GET /health` | `200 OK` ve `{"status":"ok"}` |
| `GET /api/v1/forecasts` | `200 OK` ve pasifler dahil her ürün için bir tahmin nesnesi. Ürün yoksa `[]`. |
| `GET /api/v1/forecasts/danger-list` | `200 OK` ve `Critical` veya `Warning` düzeyindeki ürünlerin tahminleri. `estimated_days_left` artan sıradadır, `null` değerler sondadır. Eşitlikte `Critical` önce gelir, ardından `product_id` artan sıralanır. Uygun ürün yoksa `[]`. |
| `POST /api/v1/chat` | Kırpıldığında boş olmayan bir `message` metni alır. `200 OK` ve Türkçe `answer` metni döndürür. Stok, talep, tükenme tarihi, tehlike listesi ve sipariş önerisiyle ilgili soruları destekler. Kapsam dışı sorularda desteklenen konuları belirtir. |

Tahmin nesnesinde `product_id` tam sayı, `product_name` metin, `estimated_daily_demand` negatif olmayan sayı ve `recommended_order_qty` negatif olmayan tam sayıdır. `risk_level` değeri `Critical`, `Warning` veya `Safe` olur. `estimated_stockout_date` alanı `YYYY-MM-DD` biçiminde tarih veya `null`, `estimated_days_left` alanı negatif olmayan sayı veya `null` olabilir. Tüm alanlar zorunludur.

Hata yanıtlarında JSON gövdesindeki `detail` metnini okuyun. API geçersiz istek gövdesi için `422`, gerekli veri kaynağına erişilemediğinde `503`, beklenmeyen sunucu hatasında `500` kullanır.
