# StockPulse-AI test ve değerlendirme

## Ortam ve doğrulama kapsamı

İlk doğrulama 7 Aralık 2026 tarihinde yerel Windows, .NET 8 hedefli WinForms çözümü, SQL Server Express, Python 3.13, ODBC Driver 18 ve Power BI Desktop ile yürütüldü. Satış yazan testler için şema ve örnek veri ayrı bir SQL veritabanında kuruldu. FastAPI test örneği loopback üzerinde ayrı bir bağlantı noktasında çalıştırıldı ve BI dışa aktarımı geçici klasöre yazıldı. Power BI Desktop’ta PBIX dosyasının geçici kopyası kullanıldı. Rol ayrımı 8 Aralık 2026’da yeni WinForms derlemesiyle yeniden doğrulandı. Bu koşuda 17 tahmin, 4 risk kaydı ve 575 dönem satış kalemi SQL, API ve CSV üzerinden karşılaştırıldı. Canlı veritabanının altı tablosunda test öncesi ve sonrası satır sayıları ve SHA-256 özetleri eşleşti. [Çalıştırma kaydı](kanitlar/calistirma-kaydi.txt)

| Alan | Uygulanan kontrol | Sonuç ve kanıt |
| --- | --- | --- |
| WinForms derleme | `dotnet build winforms-app/StockPulseApp/StockPulseApp.sln --nologo` | Geçti. **0 uyarı, 0 hata.** |
| WinForms rol ayrımı | Yalıtılmış SQL’de `satis1` ve `admin` oturumlarıyla menü, form yetkisi ve analiz akışı sınandı. | Geçti. `satis1` için Ürün Kataloğu, Alışveriş Sepeti ve Satın Almalarım görüntülendi. `MainForm` standart oturumu reddetti. Yönetici stok tahminini, tehlike listesini ve Türkçe sohbeti açtı. |
| SQL şema ve örnek veri | `01_schema.sql` ve `02_seed_data.sql` ile boş veritabanı kurulumu | Geçti. 3 kullanıcı, 5 kategori, 4 tedarikçi, 16 ürün, 366 satış ve 575 kalem üretildi. Seed’in toplam uyumsuzluğu sorgusu boş döndü. |
| SQL satış ve geri alma | Bir ürünün iki kalemi, yetersiz stoklu ikinci ürün ve güncel olmayan fiyat. | Geçti. Hatalı işlemlerde stok ve satış sayısı korundu. Satış 367’de `PRD-1001` için 1 + 2 adet satın alındı, stok 8 → 5 oldu. Satış başlığı ve kalem toplamı 1.350,00 TL olarak eşleşti. |
| SQL ve RBAC | Geçersiz parola, standart kullanıcıyla genel satış raporu ve kullanıcı listesi çağrısı, sipariş sahipliği. | Geçti. Geçersiz parola reddedildi. `satis1` yönetim çağrılarından reddedildi, yeni satış kendi geçmişinde göründü ve `satis2` geçmişinde yer almadı. Yönetici kullanıcı listesini okuyabildi. |
| Canlı FastAPI | Sağlık, tahmin, tehlike listesi, geçerli ve boş sohbet isteği. | Geçti. Sağlık ve geçerli istekler `200`, boş mesaj `422`. SQL’den 16 tahmin ve beklenen sırada 4 risk kaydı geldi. “Hava nasıl?” sorusu desteklenen konulara yönlendirildi. |
| Türkçe sohbet birim testleri | `ai-service` dizininde `python -B -m unittest -v test_chat_engine` | Geçti. 7/7. Özetler, kapsam, ürün ve konu eşleştirmesi, satış hızı, tükenme ve pozitif/sıfır sipariş önerisi. |
| BI dışa aktarımı | İzole SQL kaynağından oluşturulan CSV’lerde API, satış miktarı, tarih aralığı ve hesapların bağımsız karşılaştırması. | Geçti. `data_source=sql`, 16 ürün ve 575 tamamlanmış gün satış kalemi. Tüm ürünlerde talep, kalan gün, tükenme tarihi, risk ve öneri API ile eşleşti. `PRD-1001` için yeni stok 5, kritik eşik 15 ve sipariş önerisi 0 olarak açıklandı. |
| Power BI Desktop | PBIX kopyasını mevcut bağlı CSV’lerle açma ve yenileme. | Geçti. Satış ve Kârlılık sayfasında satış eğrisi, kategori/ay matrisi ve kartlar, Stok ve Tedarik sayfasında risk dağılımı, ürün tablosu ve stok kartları görüntülendi. Yenileme hata göstermeden tamamlandı. İzole satışın panoya görsel olarak yansıması demo provasında ayrıca gösterilebilir. |

## Final prova kabul kontrolleri

| Senaryo | Beklenen durum | Kanıt veya son prova |
| --- | --- | --- |
| Standart kullanıcı menüsü ve yönetici analizi | `satis1` sol menüde üç sekme görür ve yönetici formuna erişemez. `admin`, Stok Tahmini, Tehlike Listesi ve Stok Sohbeti ekranlarını açar. | İki demo hesabıyla ayrı oturum açın. [Şekil 7–10](final-raporu.md#sekil-7). |
| Satış ve stok | Aynı ürünün iki ayrı kaleminin toplamı kadar stok düşer. Bir kalemde yetersizlik veya eski fiyat varsa önceki güncelleme geri alınır, satış eklenmez. | Satış öncesi/sonrası stok ve işlem sayısı SQL hizmetiyle karşılaştırılır. Canlı prova ekranında Satın Almalarım satırını gösterin. |
| RBAC ve sipariş sahipliği | Standart kullanıcı genel rapor ve kullanıcı yönetiminden reddedilir, kendi işlemini görür. Yönetici bu yönetim ekranlarına erişir. | Standart ve yönetici oturumlarını karşılaştırın. Standart kullanıcı erişim sınırı API’ye veya doğrudan SQL bağlantısına taşınmaz. |
| FastAPI | Sağlık `200`, iki tahmin uç noktası `200`, Türkçe sohbet `200`, boş mesaj `422` ve metin `detail`. | `/health` ile birlikte tahmin ve sohbeti çağırın. SQL veya örnek veri ayrımını servis logunda teyit edin. |
| BI veri bütünlüğü | Ürün CSV’sinde `data_source=sql`. API ve CSV talep, gün, tükenme, risk ve öneride eşleşir. | Aynı SQL veritabanı, stok anı ve referans gününü kullanın. Satış kalemi tarihi gözlem aralığında olmalı ve satır tutarı miktar × fiyat olmalı. |
| BI görselleri | İki sayfa açılır, CSV yenilemesi tamamlanır, filtreler beklenen ölçüleri etkiler. | Demo bilgisayarında iki kaynağın yolunu kontrol edin ve filtre/KPI provasını yapın. Tarihin satışa etkisini ve stok kartlarının son anlık görünümü kullandığını gösterin. |
| Arıza ve olumsuz senaryolar | Veri erişilemezken örnek veri kaynağı logda belirtilir. Örnek veriye de erişilemezse sözleşmedeki `503`, beklenmedik hatada `500` gözlenir. | Kontrollü arıza enjeksiyonu ile `503` ve `500`, paralel satış yükü ve güvenlik denetimi ayrıca sınanmalıdır. |

## Tahmin ve sipariş önerisi

| Durum | Girdi ve hesap | Beklenen davranış |
| --- | --- | --- |
| Satışsız günler | 184 tamamlanmış günde 368 adet | Günlük talep 2 adet. Satışsız günler paydadan çıkarılmaz. |
| Tedarik süresine eşit kalan gün | Stok 12, talep 2, tedarik 6, eşik 10 | 6 gün, kritik, hedef 26, öneri 14. |
| Uyarı bölgesi | Stok 18, talep 2, tedarik 6, eşik 10 | 9 gün, uyarı, hedef 26, öneri 8. |
| Kritik ve sıfır öneri | Stok 26, talep 2, tedarik 6, eşik 30 | Eşik nedeniyle kritik. Stok hedefe eşit olduğu için öneri 0. Sohbet iki hesabı açıklar. |
| Sıfır talep | Stok 0, talep 0 | API tarih ve günü `null`, öneriyi 0 ve riski kritik döndürür. Sohbet ürünün stokta olmadığını belirtir. |
| Bugünkü satış | Stok bir birim düştü, yerel gün henüz bitmedi | Sonraki analiz yeni stoku okur. Dönem satışı ve günlük talep için yeni işlem, gün tamamlandıktan sonra hesaba katılır. |

Tükenme tarihine kalan günün yukarı yuvarlanmış değeri eklenir. Risk karşılaştırmasında yuvarlanmamış süre kullanılır. Tehlike listesi kritik ve uyarı kayıtlarını artan kalan güne göre döndürür. Boş süre sona, eşitlikte kritik risk ve ardından artan ürün kimliği gelir. [Tahmin hesapları](../ai-service/app/forecaster.py)

## Güvenlik sınırları ve işletme katkısı

| Alan | Bugünkü kapsam | Pilot ve üretim değerlendirmesi |
| --- | --- | --- |
| Kimlik ve yetki | WinForms oturumu SQL hesabı kaydıyla doğrulanır. Yönetici Paneli yalnızca Admin rolüyle açılır. Yönetim çağrılarında uygulama rolü kontrol edilir. | Tuzlu parola türetme algoritması, ayrı SQL hizmet hesapları, en az ayrıcalık ve erişim kaydı. |
| FastAPI | Loopback üzerinde okuma ve hesaplama yapar. WinForms oturumu HTTP isteğinde iletilmez. | Paylaşılan ortamda hizmet kimlik doğrulaması, rol kontrolü ve TLS. |
| BI ve KVKK | CSV’lerde kullanıcı adı ve parola özeti bulunmaz. Dosyalar satış ve maliyet bilgisi içerir. | Dosya erişimi, saklama, imha ve gerekli aydınlatmanın veri sorumlusu tarafından belirlenmesi. |
| Karar desteği | Yüksek riskli ürünler ve önerilen ikmal maliyeti görünür. | Stokta yok ürün-gün, sayım farkı, öneriye cevap süresi ve ortalama stok yatırımının pilot öncesi/sonrası ölçümü. |
| Tahmin kalitesi | Hesap kuralları tekrarlanabilir. Satış geçmişi temsili ve günlük hız sabit varsayılır. | Gerçek dönem verisinde ileri yönlü MAE ve ikmal sonuçları. Ticari fayda saha ölçümüyle belirlenecek. |

## 100 puanlık rubriğe göre tahmin

Bu öz değerlendirme, verilen yönergenin **§5** tablosuna ve prototip ile belge taslaklarına dayanır. Canlı final sunumu ve ek kanıtlar değerlendirme sonucunu değiştirebilir.

| Kalem | Tahmin | Dayanak ve puan farkı |
| --- | ---: | --- |
| Problem ve işletme analizi | 9/10 | Sektör, paydaş, nedenler ve ölçülebilir hedefler tanımlı. AS-IS kurgusal senaryoya dayanıyor. |
| Gereksinim analizi | 9/10 | Roller, işlevler, işlevsel olmayan gereksinimler ve kabul koşulları mevcut. Paydaş onayı ve saha ölçüleri eksik. |
| İş süreçleri ve sistem tasarımı | 10/10 | AS-IS/TO-BE, mimari, Use Case ve veri modeli mevcut. |
| Veritabanı tasarımı | 10/10 | İlişkisel şema, anahtarlar, veri sözlüğü ve örnek veri mevcut. |
| Çalışan sistem/prototip | 23/25 | Derleme, rol ve çekirdek işlem akışları güçlü. Temiz kurulum provası ve geniş regresyon kapsamı puanı destekler. |
| Veri analitiği / BI / Dashboard | 8/10 | İki açılan sayfa, risk ve satış görselleri ile KPI’lar mevcut. Dilimleyici ve görsel yerleşim son provada kontrol edilmeli. |
| AI / karar destek / yenilikçilik | 8/10 | Ortak tahmin, stok riski, açıklanabilir öneri ve Türkçe sohbet var. Gerçek veriyle tahmin geri testi yok. |
| Proje raporu | 9/10 | Yönerge yapısı ve ekler mevcut. Kapak, sayfalama ve görsel kanıtlar teslim için tamamlanmalı. |
| Final sunumu ve demo | 4/5 | Zamanlanmış akış ve yedek plan hazır. Canlı sunum performansı prova ve değerlendirmeyle belirlenecek. |
| **Toplam** | **90/100** | Elde bulunan kanıtlara dayalı tahmin. |

Son kontroller ve 12 dakikalık akış için [sunum ve demo rehberi](sunum-ve-demo-rehberi.md#teslim-ve-prova-kontrolü).
