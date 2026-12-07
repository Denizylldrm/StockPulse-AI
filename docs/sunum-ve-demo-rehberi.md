# StockPulse-AI sunum ve canlı demo rehberi

## Sunum akışı

Önerilen süre 12 dakikadır. İlk 5 dakika problemi ve tasarımı, sonraki 5 dakika canlı uygulamayı, son 2 dakika değerlendirme ve soruları kapsar.

| Süre | Slayt | Anlatılacak içerik ve gösterilecek kanıt |
| --- | --- | --- |
| 0:00–0:50 | 1. İşletme problemi | Küçük perakendecide geciken stok güncellemesi ve ikmal kararı. Örnek işletme ve paydaşlar. |
| 0:50–1:55 | 2. AS-IS, TO-BE ve roller | Elle stok güncellemesinden tek satış işlemine geçiş. `User` ve `Admin` kullanım senaryoları. |
| 1:55–3:05 | 3. Mimari ve ER | WinForms, SQL Server, FastAPI ve BI akışı. Satış başlığı, kalem ve ürün ilişkisi. |
| 3:05–4:05 | 4. Talep, risk ve öneri | Tamamlanmış altı ay, tedarik süresi, yedi günlük tampon ve açıklanabilir örnek. |
| 4:05–5:00 | 5. Yönetim göstergeleri | Kritik stok oranı, yüksek riskli ürün sayısı, sipariş maliyeti, satış tutarı, tahmini brüt marj ve stok değeri. |
| 5:00–10:00 | 6. Canlı demo | Rol, satış ve stok, tahmin, Türkçe sohbet, Power BI. Aşağıdaki adımları izleyin. |
| 10:00–11:00 | 7. Doğrulama ve sınırlılıklar | Derleme, SQL işlem bütünlüğü, hesap eşleşmesi, demo kapsamı ve üretim güvenliği. |
| 11:00–12:00 | 8. Sonuç ve soru | Sipariş kararının dayanağı, saha pilotu ve sorular. |

[Rapor](final-raporu.md) · [Süreç diyagramları](is-surecleri-as-is-to-be.md) · [Use Case ve mimari](sistem-tasarimi-ve-use-case.md) · [ER diyagramı](veritabani-modeli-ve-sozluk.md)

## Demo öncesi kurulum

1. Ayrı bir SQL demo veritabanında örnek veriyi hazırlayın. WinForms, FastAPI ve BI dışa aktarımında aynı sunucu ve veritabanını kullanın. `admin` ve `satis1` hesaplarını, seçilen SKU’yu, başlangıç stoğunu ve fiyatı prova edin. Parolaları slayta veya ekran görüntüsüne eklemeyin. [SQL kurulumu](../sql/README.md)
2. FastAPI’yi loopback üzerinde başlatın. `/health` yanıtını ve tahmin çağrısında logun SQL Server kaynağını gösterdiğini doğrulayın. Prova bitene kadar servis açık kalsın. [FastAPI kurulumu](../ai-service/README.md)
3. Çözümü derleyin ve uygulamayı açın. Power BI dosyasını önceden yükleyin. İki CSV yolunu kontrol edin ve bir yenileme provası yapın. Sadece demo kapsamında güncellenmesi gereken veri dosyalarını kullanın. [WinForms kurulumu](../winforms-app/README.md) · [PBIX ve CSV ayarları](../bi-dashboard/README.md)
4. Stokta en az 1 adet bulunan bir SKU ile kritik veya uyarı düzeyinde bir ikinci SKU seçin. Örnek SQL veri setinde ürün sorgusu için `PRD-1001` ile başlayın. Satış öncesi stok, tahmin, risk ve öneriyi not alın. Sıfır öneriyi açıklamak için uygun bir SKU da belirleyin.

## Beş dakikalık canlı demo

| Demo süresi | Ekran ve işlem | Beklenen sonuç |
| --- | --- | --- |
| 0:00–0:45 | Önceden açılmış yönetici örneğinde ürün ve rol menülerini gösterin. `satis1` oturumuna geçin. | Ahmet Yılmaz için `KULLANICI PANELİ` görünür. Sol menüde Ürün Kataloğu, Alışveriş Sepeti ve Satın Almalarım görünür. |
| 0:45–1:45 | Katalogda seçilen SKU’nun mevcut stoğunu okuyun, bir adet sepete ekleyip satın almayı tamamlayın. Kataloğu ve Satın Almalarım’ı açın. | Stok bir birim düşer. Tamamlanan işlem standart kullanıcının siparişlerine eklenir. |
| 1:45–2:35 | Standart oturumdan çıkıp `admin` ile giriş yapın. **Stok Tahmini** ekranında ilgili ürünü, ardından **Tehlike Listesi**’ni gösterin. | Sol üst rozet `YÖNETİCİ PANELİ` olur. Günlük talep, kalan gün, tarih, risk ve öneri görünür. Tehlike listesi kritik ve uyarı düzeyleriyle sınırlıdır. |
| 2:35–3:30 | Yönetici oturumunda **Stok Sohbeti** ekranında “PRD-1001 ne zaman tükenir, kaç adet sipariş etmeliyim?” ve “Hangi ürünler tehlikede?” yazın. | Türkçe çıktı aynı veri kaynağındaki rakamları açıklar. Örnek SKU farklıysa provada belirlediğiniz SKU’yu kullanın. |
| 3:30–5:00 | `python -B bi-dashboard/export_bi_data.py` komutunu çalıştırın. SQL kaynağı teyit edildikten sonra **Yenile**’yi seçin. Satış ve Kârlılık sayfasında kategori/ay matrisini, Stok ve Tedarik sayfasında risk grafiği ve ürün satırını gösterin. | Yeni anlık stok görünür. Bugünkü satış, yerel gün tamamlanınca satış geçmişinde ve ortalamada yer alır. |

Öneri sorusundan sonra tek cümlede karar verin. Örneğin, “Bu ürün için sistemin önerdiği adedi, teslim süresini ve açık siparişlerimizi birlikte kontrol edip ikmali onaylayacağım.”

### Yedek sorgular ve durumlar

| Durum | Gösterim |
| --- | --- |
| Satış hızı özeti | “Hangi ürünler daha hızlı satılıyor?” |
| Sıfır sipariş | “Seçilen SKU için neden sipariş önerilmiyor?” ifadesinde SKU’yu gerçek kodla değiştirin. Yanıtta stok, hedef ve kritik eşik ilişkisini gösterin. |
| Kapsam sınırı | “Bana hava durumunu söyle.” Asistan desteklediği stok konularını Türkçe belirtir. |
| SQL veya API erişimi kesildi | Daha önce alınmış ekranları ve kayıtlı sonuçları kullanın. Örnek moda geçerseniz sahnede veri kaynağını belirtin. Örnek SKU olarak `CAY-002` kullanılabilir. |
| Power BI yenilemesi gecikti | Önceden yenilenmiş kopyada her iki sayfayı gösterin. Satış sonrası yeniden hesaplanan CSV satırının hangi görsele beslendiğini açıklayın. |

## Teslim ve prova kontrolü

- Kapak alanlarını doldurun. Süreç, Use Case ve ER diyagramlarını görüntü olarak numaralandırın. Raporun içindekiler, kaynakça ve sayfa düzenini bölüm şablonunda kontrol edin.
- Temiz demo ortamında iki rol ile açılışı, `satis1` hesabının üç sekmesini, yönetici tahmin ve tehlike ekranlarını, örnek satışın stok etkisini ve sohbet çıktısını tek seferde prova edin. Prova sırasında sipariş numarası, SKU, önceki ve sonraki stok değerlerini kaydedin.
- Power BI dosyasını sunum bilgisayarında açın. İki CSV yolu, veri türleri, KPI kartları ve yenileme süresini doğrulayın. Dilimleyiciler gösterilecekse tarih ve kategori filtrelerini önce pano rehberine göre ekleyip prova edin.
- Şema, seed, API ve uygulama başlatma adımlarını hazır tutun. Satış öncesi ve sonrası ekran görüntüleriyle raporun eklerini tamamlayın. Soru-cevap dahil 12 dakikayı ölçün.
