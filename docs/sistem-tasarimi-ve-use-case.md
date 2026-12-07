# Gereksinim analizi ve sistem tasarımı

## Kapsam ve aktörler

- `Admin` ürünleri ve kullanıcıları yönetir, stoğu yeniler ve tüm satışların raporunu inceler. Tahmine, tehlike listesine ve stok sohbetine erişir. Tedarik kararını verir ve Power BI çıktısını yönetim için kullanır.
- `User` standart hesap açabilir, aktif kataloğu inceler, sepetten satın alır ve kendi satın alma geçmişini görür. Oturum menüsü Ürün Kataloğu, Alışveriş Sepeti ve Satın Almalarım sekmelerinden oluşur.

Satış kalemleri ve mevcut stok SQL Server'da tutulur. Tedarikçiye sipariş iletimi ve fiziksel teslimat kontrolü işletme sürecinde yapılır. Uygulama bu karara miktar önerisi sunar ve teslimat sonrası stok yenilemesini kaydeder.

## Kullanım senaryoları ve kabul koşulları

| Kimlik | Aktör | Kullanım senaryosu | Kabul koşulu |
| --- | --- | --- | --- |
| UC-01 | Admin, User | Giriş ve çıkış | Geçerli kullanıcı adı ve parola ile rolüne uygun panel açılır. Çıkış oturumu kapatır. |
| UC-02 | User | Standart hesap oluştur | Benzersiz kullanıcı adıyla hesap `User` rolünde açılır. Aynı adla ikinci kayıt reddedilir. |
| UC-03 | Admin, User | Ürün listesini incele | Yönetici ürün kartlarını maliyet ve kritik eşikle görür. Standart satış kataloğunda yalnızca aktif ürünler, satış fiyatı ve stok miktarı gösterilir. |
| UC-04 | Admin | Ürün ekle ve stoğu yenile | Yeni ürün benzersiz SKU ve geçerli kategori/tedarikçi ile kaydedilir. Geçerli stok yenilemesi ürünün miktarını artırır. |
| UC-05 | User | Sepetten satın al | Sepet onaylandığında satış, kalemler ve stok düşümü tek işlemde tamamlanır. Stok yetersizse veya fiyat değişmişse işlemin tamamı geri alınır. |
| UC-06 | Admin, User | Satış geçmişini görüntüle | Yönetici tüm satışları raporlayabilir. Standart kullanıcı oturumdaki `UserId` ile ilişkili kayıtları görür. |
| UC-07 | Admin | Tahmin ve tehlike listesini incele | Tahminde talep, tükenme, risk ve sipariş alanları görünür. Tehlike listesi sadece kritik ve uyarı düzeylerini servis sırasıyla sunar. |
| UC-08 | Admin | Türkçe stok sorusu sor | Ürün adı veya SKU ile sorulduğunda yanıt aynı hesaplara dayanır. Sıfır sipariş gerekçesi ürün bazında açıklanır. Genel sipariş önerisi pozitif adetleri listeler. |
| UC-09 | Admin | Kullanıcı rollerini yönet | Yönetici hesapları listeleyip rol güncelleyebilir. Kendi yönetici rolünü düşürme eylemi engellenir. |
| UC-10 | Admin | BI panosunu yenile ve incele | Dışa aktarımdan sonra Power BI'da satış ve kârlılık ile stok ve tedarik sayfaları yenilenir. Aynı veri kaynağı, referans günü ve stok miktarlarıyla API ve BI tahminleri eşleşir. |

```mermaid
flowchart LR
    Admin[Admin]
    User[User]
    subgraph System[StockPulse-AI]
        Login([Giriş ve çıkış])
        Register([Standart hesap oluştur])
        Catalog([Ürün listesini incele])
        Manage([Ürün ekle ve stoğu yenile])
        Sale([Sepetten satın al])
        History([Satış geçmişini görüntüle])
        Forecast([Tahmin ve tehlikeyi incele])
        Chat([Stok sohbetini kullan])
        Roles([Kullanıcı rollerini yönet])
        BI([BI panosunu yenile ve incele])
    end
    Admin --- Login & Catalog & Manage & History & Forecast & Chat & Roles & BI
    User --- Login & Register & Catalog & Sale & History
```

### Satış senaryosu · UC-05

1. Oturum açmış kullanıcı aktif ürünleri seçer ve sepeti onaylar.
2. WinForms, aynı ürün için birden fazla kalemin miktarını toplar. SQL Server her ürünün stoğunu aktiflik ve yeterlilik koşuluyla düşürür. Bu sırada güncel fiyat alınır ve sepetteki fiyatla karşılaştırılır.
3. Tüm kontroller geçerse ürün fiyatları satış kalemlerine, toplam da satış başlığına yazılır. Satış, oturumdaki kullanıcı kimliğiyle ilişkilendirilir.
4. İşlem tamamlanınca stok ve işlem geçmişi tekrar okunabilir. Hatalı kalem varsa SQL işlemi geri alınır ve kullanıcı Türkçe mesaj görür.

## İşlevsel olmayan gereksinimler

| Alan | Tasarım ve doğrulama |
| --- | --- |
| Veri bütünlüğü | SQL anahtar ve kısıtları ile uygulama işlemi birlikte çalışır. Yetersiz stok, fiyat değişikliği ve bölünmüş sepet kalemi senaryoları doğrulanır. |
| Kullanılabilirlik | Arayüz ve sohbet Türkçedir. Boş listeler, sıfır talep ve geçersiz istekler için okunabilir durum bilgisi verilir. |
| Yetki ve oturum | Yönetici Paneli açılırken Admin rolü, yönetim veri erişiminde ise SQL üzerinden rol denetlenir. FastAPI, yerel oturumdan bağımsız ve yalnızca loopback adresinde çalıştırılır. Power BI dosyasına erişim yayınlama veya dosya paylaşımı yetkileriyle yönetilir. |
| Hesap tekrarlanabilirliği | BI ve FastAPI aynı tahmin fonksiyonunu ve Türkiye takviminden türetilen UTC aralığını kullanır. Etkin SQL/örnek veri kaynağı servis logu ve BI dışa aktarımı üzerinden kontrol edilir. |
| Bakım ve teslim | API alanları ve risk kuralları çekirdek sözleşmeden izlenir. WinForms çözümü `dotnet build` ile, sohbet senaryoları Python birim testleriyle doğrulanır. |

## Mimari ve veri akışı

```mermaid
flowchart TB
    Client[C# WinForms]
    DB[(SQL Server · StockPulseAI)]
    API[Python FastAPI]
    Calc[Ortak Python tahmin fonksiyonu]
    Export[Python BI dışa aktarımı]
    CSV[Ürün tahminleri ve satış CSV dosyaları]
    Dashboard[Power BI Desktop]
    Client -->|Oturum, satış ve stok işlemleri| DB
    DB -->|Katalog ve işlem geçmişi| Client
    Client -->|Yönetici Panelinden yerel HTTP isteği| API
    API -->|JSON tahmin ve Türkçe sohbet yanıtı| Client
    DB -->|Stok, eşik, tedarik süresi ve satış miktarı| API
    API --> Calc
    DB -->|Ürünler ve satış kalemleri| Export
    Export --> Calc
    Export --> CSV --> Dashboard
```

- **WinForms ve SQL Server.** WinForms oturumu, ürün ve stok yönetimi ile satış işlemlerini SQL Server'a bağlar. SQL Server iş kayıtlarının ana kaynağıdır ve zamanı UTC saklar.
- **FastAPI ve WinForms.** Tahmin, tehlike listesi ve stok sohbeti WinForms’ta Yönetici Panelinden kullanılır. `GET /health` servis durumunu, `GET /api/v1/forecasts` ürün tahminlerini, `GET /api/v1/forecasts/danger-list` öncelikli riskleri ve `POST /api/v1/chat` Türkçe stok yanıtını döndürür. Tahmin satış verisine, sohbet de bu tahmin ile ürün verisine dayanır. Harici bir dil modeli çağrısı yoktur.
- **BI ve SQL Server.** Dışa aktarım, satış kalemi ve ürün verisinden iki CSV üretir. Power BI içe aktarılan ürünleri satışlara `product_id`, takvimi satışlara `sale_date` üzerinden bağlar. CSV üretimi bittikten sonra pano yenilenir. Bugünkü satışın stok etkisi yeni dışa aktarımda görünür. Satış geçmişi ve talep aralığı dün sona erer.
- **Yerel bağlantı.** Canlı doğrulamada `SQL_SERVER` ve `SQL_DATABASE` değerleri aynı hedefi göstermeli. FastAPI ve dışa aktarım örnek veriye geçebildiği için kaynak bilgisi doğrulanmalı. API'de uygulama oturumu taşınmadığından loopback dışına açılan bir kurulum için ayrıca erişim denetimi gerekir.

[İş süreçleri](is-surecleri-as-is-to-be.md) · [Veritabanı modeli](veritabani-modeli-ve-sozluk.md) · [API uç noktaları](../ai-service/README.md#uç-noktalar) · [Power BI modeli](../bi-dashboard/README.md#power-bi-veri-modeli)
