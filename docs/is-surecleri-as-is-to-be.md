# İşletme analizi ve iş süreçleri

## Problem ve işletme analizi

StockPulse-AI, ürünlerini stoktan satan ve tedarikçiden ikmal yapan küçük bir perakende işletmesini hedefler. Satış ve stok ayrı takip edildiğinde eldeki miktar geç güncellenebilir. Satış hızı ile teslim süresi birlikte değerlendirilmediğinde ikmal gecikebilir veya gereğinden fazla stok tutulabilir. İşletmenin ihtiyacı, satışın stok üzerindeki etkisini hemen görüp hangi ürünü, ne zaman ve kaç adet sipariş edeceğine eldeki verilerle karar vermektir.

Süreç sahipleri satış ve ürün erişimi için `User`, katalog, stok ve tedarik kararları için `Admin` rolüdür. Tedarikçi, teslim süresini belirleyen dış paydaştır. AS-IS modeli, saha ölçümü verilmediği için manuel kayıt yapan bir işletme varsayımıdır. TO-BE modeli mevcut proje bileşenlerine ve tanımlı iş kurallarına dayanır.

## AS-IS · mevcut süreç

| Süreç | İşleyiş | Muhtemel aksama |
| --- | --- | --- |
| Satış kaydı | Satış tutarı ve kalemleri elle kaydedilir. | Ürün kodu, miktar veya tutar farklı kayıtlarda uyuşmayabilir. |
| Stok takibi | Satıştan sonra stok tablosu ayrı güncellenir. Farklar sayımla aranır. | Güncelleme unutulabilir veya gecikebilir. |
| Talep tahmini | Yönetici geçmiş kayıtları toplar ve satış hızını kabaca çıkarır. | Kayıt aralığı ve satışsız günler tutarsız ele alınabilir. |
| Kritik stok uyarısı | Azalan stok, liste taraması veya sayım sırasında fark edilir. | Tedarik süresi uzun olan bir ürün, eşik altına inmeden tükenme riski taşıyabilir. |
| Tedarik kararı | Yönetici eldeki miktarı ve geçmiş deneyimini kullanarak sipariş verir. | Sipariş miktarının dayanağını sonradan açıklamak güçleşir. |

```mermaid
flowchart TD
    Sale[Satışı kaydet] --> Stock[Stok çizelgesini ayrı güncelle]
    Stock --> Count[Çizelgeyi fiziksel stokla karşılaştır]
    Count --> History[Geçmiş satışları topla]
    History --> Review{Stok yeterli görünüyor mu?}
    Review -->|Evet| Watch[Bir sonraki kontrole kadar izle]
    Review -->|Hayır| Supplier[Tedarikçiyi ve teslim süresini kontrol et]
    Supplier --> Order[Sipariş miktarını belirle]
    Order --> Receive[Teslimatı al ve stoğu elle artır]
    Receive --> Count
```

## TO-BE · StockPulse-AI ile süreç

| Süreç | Sorumlu ve iş kuralı | Çıktı |
| --- | --- | --- |
| Sepetten satın alma | `User` sepetten satın alır. WinForms aynı ürünün miktarlarını toplar ve aktif üründe stok ile fiyatı doğrular. | SQL Server satış başlığını, kalemleri ve stok düşümünü birlikte kaydeder. Hata durumunda işlem geri alınır. |
| Stok takibi | SQL Server güncel `StockQty` değerini tutar. Yönetici fiziksel teslimat sonrası stok yeniler. | Katalog ve analizler yeni stok miktarını okur. Yönetici maliyet ve ürün kartındaki kritik eşiği de görür. |
| Talep tahmini | FastAPI, son altı aylık tamamlanmış Türkiye takvim günlerindeki satılan adedi gün sayısına böler. Satışsız günler paydaya girer. | Günlük tahmin, pozitif talep varsa kalan gün ve tükenme tarihi. |
| Kritik stok ve tehlike | Eldeki stok kritik eşiğe eşit veya altındaysa ya da tahmini kalan gün tedarik süresini aşmıyorsa risk kritiktir. Kalan gün bunun üzerindeyse ve tedarik süresi artı yedi günü aşmıyorsa risk uyarı düzeyindedir. | Yönetici Panelindeki Tehlike Listesi kritik ve uyarı düzeylerini servis sırasıyla gösterir. |
| Tedarik ve sipariş | Yönetici risk, stok ve öneriyi birlikte değerlendirir. Hedef stok, günlük talebin tedarik süresi artı yedi günle çarpılıp yukarı yuvarlanmasıdır. Öneri hedef eksi mevcut stoktur ve alt sınırı sıfırdır. | Pozitif öneriler genel sohbet listesine girer. Ürüne özel sıfır önerisi hesap ve risk gerekçesiyle görünür. Tedarikçiye siparişi yönetici iletir. |
| Yönetim takibi | BI dışa aktarımı SQL verisini ve ortak tahmin hesabını kullanır. Yönetici panoyu dışa aktarım sonrasında yeniler. | Satış ve kârlılık eğilimleri ile stok ve tedarik görünümü. |

```mermaid
flowchart TD
    Cart[Sepeti onayla] --> Tx[Satış ve stok işlemini başlat]
    Tx --> Check{Ürün aktif, stok yeterli ve fiyat güncel mi?}
    Check -->|Hayır| Rollback[İşlemi geri al ve nedeni göster]
    Check -->|Evet| Commit[Satış ve kalemleri kaydet, stoğu düş ve işlemi tamamla]
    Commit --> SQL[(SQL Server)]
    SQL --> Forecast[Güncel stok ve tamamlanmış günlerden tahmin üret]
    Forecast --> Risk[Risk, tehlike listesi ve sipariş önerisini hesapla]
    Risk --> Review[Yönetici tehlike listesini inceler]
    Review --> Decision{Yönetici ikmal kararı verdi mi?}
    Decision -->|Hayır| Monitor[Stoğu izlemeye devam et]
    Decision -->|Evet| Supply[Tedarikçiye siparişi ilet]
    Supply --> Receive[Teslimatı kontrol et ve stoğu yenile]
    Receive --> SQL
    SQL --> Export[Satış ve stok verisini dışa aktar]
    Forecast -. Ortak hesap .-> Export
    Export --> Dashboard[Power BI veri kümesini yenile]
```

Bugünkü satış, kayıt tamamlanınca stoğu düşürür. Talep ve BI satış geçmişi tamamlanmış günleri kullandığından satış kalemi Türkiye saatiyle gün değişiminden sonraki sorgu ve dışa aktarımda bu geçmişe girer. Örneğin stok 26, günlük talep 2 ve tedarik süresi 6 günse sipariş hedefi `(6 + 7) × 2 = 26` olur. Stok hedefi karşılar ve sipariş önerisi sıfırdır. Kritik eşik 30 ise ürün yine kritik görünür ve yönetici ikmali değerlendirebilir.

## Başarı ölçütleri

| Ölçüt | Kontrol |
| --- | --- |
| Satış ve stok tutarlılığı | Bir satışta stok düşüşü ürün bazında toplam miktara eşit olmalı. Başlık toplamı kalem tutarlarına eşit olmalı. Reddedilen satış stok veya satış kaydı bırakmamalı. |
| Risk ve ikmal görünürlüğü | Bu örnekteki gibi kritik eşiğin altında kalan fakat sipariş hedefini karşılayan ürün için uyarı ve sıfır önerisinin gerekçesi birlikte görülebilmeli. |
| BI ve AI uyumu | Aynı SQL kaynağı, ürün ve referans günü için aynı stok anında talep, risk ve öneri sonuçları eşleşmeli. |
| İşletme performansı | Kritik stoktaki ürün oranı, yüksek riskli ürün sayısı ve önerilen sipariş maliyeti düzenli izlenebilir. İyileşme değerlendirmesi işletmenin kendi başlangıç ölçümlerini gerektirir. |

[Sistem tasarımı ve gereksinimler](sistem-tasarimi-ve-use-case.md) · [Veritabanı modeli](veritabani-modeli-ve-sozluk.md)
