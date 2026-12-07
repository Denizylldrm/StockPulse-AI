# StockPulse-AI

## Kapak

**T.C. İSTANBUL AREL ÜNİVERSİTESİ**  
**İKTİSADİ VE İDARİ BİLİMLER FAKÜLTESİ**  
**YÖNETİM BİLİŞİM SİSTEMLERİ BÖLÜMÜ**

**BİTİRME PROJESİ**

**StockPulse-AI**  
**Küçük Perakende İşletmeleri İçin Stok, Satış ve Tedarik Karar Destek Sistemi**

| Teslim bilgisi | Bilgi |
| --- | --- |
| Hazırlayanlar | Deniz Yıldırım — 250208075<br>Zeynep Miçooğulları — 240208010<br>Alper Kaltan — 250208076 |
| Bölüm Başkanı | Ali Anıl Ünsal |
| Akademik yıl ve dönem | 2026–2027 Güz Dönemi |

## Özet

Küçük perakende işletmelerinde satış ve stok ayrı kayıtlarda izlendiğinde satışın eldeki miktara geç yansıması mümkündür. Fiziksel sayım veya sabit stok eşiğiyle yürütülen kontroller de satış hızı ve tedarik süresi farklı ürünler için ikmal kararını geciktirebilir. Bu çalışmada, satışın kayda alınmasından stok riskinin değerlendirilmesine uzanan karar zincirini örnek bir perakende işletmesi için birleştiren StockPulse-AI adlı yönetim bilgi sistemi prototipi incelenmiştir. Kurgusal işletmenin mevcut süreci AS-IS, geliştirilen çözümün işleyişi TO-BE modeliyle açıklanmış ve gereksinimler kullanım senaryolarına bağlanmıştır.

C# WinForms istemcisinde standart kullanıcı ürün kataloğu, sepet ve kendi satın alma geçmişine erişir. Tahmin, tehlike listesi ve stok sohbeti Yönetici Panelinde yer alır. Satış başlığı, kalemler ve stok düşüşü `StockPulseAI` adlı SQL Server veritabanında tek işlem içinde kaydedilir. FastAPI, Türkiye yerel tarihine göre altı takvim ayı geriye uzanan penceredeki tamamlanmış günlerin satış adedinden günlük ortalama üretir. Güncel stok ve tedarik süresiyle tahmini kalan gün, tükenme tarihi, risk ve sipariş miktarı hesaplanır. Türkçe stok asistanı bu çıktıları kural tabanlı olarak açıklar. Power BI Desktop panosu, ortak tahmin hesabıyla hazırlanan ürün tablosu ile satış kalemi tablosunu kullanır.

Yerel test kayıtlarında stok ve satış bütünlüğü, rol ayrımı, Türkçe sohbet ve SQL kaynaklı API–CSV hesap uyumu doğrulanmıştır. Temsili SQL verisinde 448 ürün-günlük zaman sıralı geri test, genişleyen geçmiş ortalaması için 0,6822 ve sıfır tahmini için 0,5223 adet/ürün-gün MAE vermiştir. Ayrı test veritabanındaki örnekte, üç adetlik satış ürün stoğunu 8’den 5’e düşürmüş ve işlem tutarı kalem toplamıyla eşleşmiştir. Power BI dosyasının geçici kopyasında iki rapor sayfası açılmış ve mevcut kaynaklar yenilenmiştir. Bulgular prototipin işleyişine ilişkindir. Tahmin doğruluğu, stokta yok kalma süresindeki değişim ve ekonomik katkı için gerçek işletme verisiyle pilot değerlendirme öngörülmüştür. [Proje test kayıtları](test-ve-degerlendirme.md)

**Anahtar kelimeler** Perakende, stok yönetimi, talep tahmini, karar destek sistemi, iş zekâsı.

## Abstract

Small retailers that maintain separate sales and stock records may discover inventory discrepancies or replenishment needs after the point of sale. StockPulse-AI is a management information system prototype that links sales recording, inventory updates, analytical reporting and replenishment advice in a representative retail scenario. The study describes the assumed current process, models the proposed workflow and links business requirements to use cases and technical checks.

In the Windows Forms client, standard users access the catalogue, cart and their own purchase history. Forecasts, the danger list and stock chat are available to administrators. SQL Server stores sale headers, line items and inventory changes within a single transaction. A FastAPI service estimates average daily demand from a six-calendar-month window ending before the current day in Türkiye. The service combines sales history with current stock and supplier lead time to estimate days of cover, stockout date, risk and recommended replenishment quantity. A rule-based Turkish assistant explains these outputs. The Power BI Desktop report imports product forecasts and line-item sales data prepared from the same source and forecasting function.

Documented local tests confirmed the tested transaction and role behaviours, seven chat unit tests and agreement between SQL-backed forecasts and exported results for all 17 products in the test snapshot. A 448 product-day backtest on seeded data returned MAE values of 0.6822 for the available-history mean and 0.5223 for the zero-sales baseline. Two Power BI report pages and data refresh were verified using a temporary copy of the report with its linked CSV files. The evidence covers prototype behaviour using representative data. A field pilot would be required to estimate forecast error, stockout reduction and financial impact. [Test and evaluation record](test-ve-degerlendirme.md)

**Keywords** Retail, inventory management, demand forecasting, decision support, business intelligence.

### İçindekiler

**1. Kısım**

- [Kapak](#kapak)
- [Özet](#özet)
- [Abstract](#abstract)
- [1. Giriş](#1-giriş)
- [2. İşletme ve Sektör Analizi](#2-işletme-ve-sektör-analizi)
- [3. Problem Tanımı](#3-problem-tanımı)
- [4. Literatür ve Benzer Sistemler](#4-literatür-ve-benzer-sistemler)
- [5. Gereksinim Analizi](#5-gereksinim-analizi)
- [6. İş Süreçlerinin Analizi](#6-iş-süreçlerinin-analizi)

**2. Kısım**

- [7. Sistem Analizi ve Tasarımı](#7-sistem-analizi-ve-tasarımı)
- [8. Veritabanı Tasarımı](#8-veritabanı-tasarımı)
- [9. Sistem Geliştirme](#9-sistem-geliştirme)
- [10. Veri Analitiği ve Dashboard](#10-veri-analitiği-ve-dashboard)
- [11. AI / Karar Destek Modülü](#11-ai--karar-destek-modülü)
- [12. Sistem Testleri](#12-sistem-testleri)
- [13. Bilgi Güvenliği, KVKK ve Etik Değerlendirme](#13-bilgi-güvenliği-kvkk-ve-etik-değerlendirme)
- [14. Sistemin İşletmeye Sağladığı Katkılar](#14-sistemin-işletmeye-sağladığı-katkılar)
- [15. Sonuç ve Öneriler](#15-sonuç-ve-öneriler)
- [Kaynakça](#kaynakça)
- [Ekler](#ekler)

## 1. Giriş

### 1.1. Çalışmanın arka planı

Perakende satışında ürünün el değiştirmesi, hem bir gelir kaydı hem eldeki miktarda azalma doğurur. Satış kaydı sadece gün sonu raporu için tutulduğunda ürünün güncel bulunabilirliği ikinci bir kayıt üzerinden takip edilir. Bu iki kayıt arasındaki gecikme, raftaki veya depodaki miktarla sistemde görünen miktarı geçici olarak ayırabilir. Satış geçmişi ayrıca tedarik kararına girdi sağlar. Yönetici hangi ürünün hızlı hareket ettiğini ve tedarikçinin kaç günde teslimat yapabildiğini birlikte gördüğünde, aynı stok seviyesindeki iki ürünü farklı önceliklerle ele alabilir.

StockPulse-AI bu ilişkiyi üç karar düzeyinde ele alır. Operasyon düzeyinde işlemi kimin yaptığı, neyin satıldığı ve ne kadar stoğun azaldığı kaydedilir. Taktik düzeyde güncel stok ve geçmiş satıştan ürün bazında kapsama süresi ve sipariş miktarı hesaplanır. Yönetim düzeyinde işlem ve ürün verisi dönem, kategori ve tedarikçi bağlamında okunabilir. Böylece prototip bir satış ekranı, ilişkisel veri tabanı ve analitik raporun ayrı ayrı varlığından öte, aralarındaki veri akışını incelemeye imkân verir. [Proje bileşenleri](../README.md)

### 1.2. Amaç, araştırma soruları ve kapsam

Çalışmanın amacı, küçük bir perakendecinin satış verisini açıklanabilir bir ikmal kararına dönüştürebildiği prototipi tasarlamak ve bu zincirin teknik olarak sınanabilir olduğunu göstermektir. Temel araştırma sorusu, stok azalmasıyla başlayan olayın hangi işlem ve veri kurallarıyla güvenilir bir yönetim girdisine dönüştürülebileceğidir. Üç alt soru işlem bütünlüğünü, tahminin açıklanabilirliğini ve raporlanabilirliği ele alır.

| Araştırma sorusu | İnceleme yaklaşımı | Değerlendirme dayanağı |
| --- | --- | --- |
| Satış ile stok kaydı başarılı ve başarısız işlemlerde tutarlı kalıyor mu? | Satış başlığı, kalemler ve stok değişimi işlem sınırı içinde incelenir. | SQL şeması, işlem kodu ve izole kabul sonuçları |
| Ürün riskinin ve önerilen adedin dayanağı izlenebiliyor mu? | Aynı dönemin satış miktarı, kritik eşik, tedarik süresi ve güncel stok kullanılarak çıktı yeniden hesaplanır. | FastAPI kodu, çekirdek sözleşme ve sayısal sınır örnekleri |
| Aynı operasyon verisi yönetsel bir göstergeye dönüşebiliyor mu? | API ve BI hesabı aynı SQL kaynağıyla karşılaştırılır; pano filtreleri ve veri taneleri incelenir. | CSV dışa aktarımı, PBIX gözlemi ve pano rehberi |
| Yönetsel fayda nasıl ölçülebilir? | Başlangıç gözlemi ve pilot dönemi için metrik ve veri kaynağı tasarlanır. | Bölüm 14’teki ileriye dönük ölçüm planı |

İnceleme bir Windows masaüstü istemcisi, SQL Server işlem veritabanı, yerel tahmin servisi ve Power BI Desktop raporuyla sınırlıdır. Referans işletmenin şube ve tedarik operasyonu senaryo düzeyinde tanımlanmıştır. Kurulan prototipte gerçek ödeme, irsaliye, tedarikçi bağlantısı veya ticari muhasebe süreci yer almaz. Şirket görüşmesine, iş yeri gözlemine ya da üretim performansı kaydına dayalı bir sonuç sunulmamıştır.

### 1.3. Yöntem ve kanıtların yorumlanması

Çalışma senaryo temelli sistem tasarımı ve teknik prototip değerlendirmesi yöntemini kullanır. İş problemi süreç modeliyle tanımlanmış, süreç adımları kabul ölçütlerine dönüştürülmüş, SQL ve uygulama kodu bu koşullar bakımından incelenmiştir. Analitik katmanın değerlendirilebilmesi için aynı girdilerden üretilen FastAPI ve CSV çıktıları karşılaştırılmıştır. Bu yaklaşım bir bileşenin hesap doğruluğunu, tahmin yönteminin ticari doğruluğu ile karıştırmadan değerlendirmeyi sağlar.

Rapor boyunca **uygulama bulgusu** kaynak kodu veya şemada görülen davranışı, **test gözlemi** proje test belgesinde kayda alınmış sonucu, **senaryo varsayımı** işletme bağlamını kurmak için kabul edilen koşulu, **pilot önerisi** ileriye dönük ölçüm veya geliştirmeyi ifade eder. SQL seed ve Python örnek modu iki ayrı temsili veri kaynağıdır. Gerçeğe yakın örnek verinin örüntüsü, perakende sektöründeki bir yaygınlık veya müşteri davranışı bulgusu olarak yorumlanmamıştır. [Test ve değerlendirme kaydı](test-ve-degerlendirme.md)

## 2. İşletme ve Sektör Analizi

### 2.1. Referans işletme ve faaliyet çerçevesi

Referans işletme, çeşitli ürünleri fiziksel stoktan satan ve her ürün kartını kayıtlı bir tedarikçiye bağlayan kurgusal küçük perakendecidir. Bir satış yürütülürken katalogdaki fiyat ve eldeki miktar değerlendirilir. Yönetici gerektiğinde ürün kartı açar, teslim alınan adedi sisteme ekler ve dönemsel satışları inceler. İşletmenin adı, personel sayısı, cirosu, raf alanı ve pazar payı hakkında veri sağlanmamıştır. Bu yüzden değerlendirme ürün, stok, satış ve tedarikçi ilişkilerine dayalı bir işletme modeliyle yürütülmüştür.

Mal akışında siparişin verilmesi ile ürünün satılabilir stoğa dönüşmesi arasında teslim süresi bulunur. Bilgi akışında ise satışın gerçekleşmesi, veritabanına yazılması, tahmine dahil edilmesi ve raporda görünmesi farklı zamanlarda olabilir. Prototip bu zaman farklarını ürün kimliğiyle ilişkilendirir. Bir ürünün güncel stoğu satıştan hemen sonra azalır. Tamamlanmış günlerin satış ölçüleri ve günlük ortalaması ise o satışın yerel günü kapandığında genişler. Panodaki ürün anlık görüntüsünün yeniliği dışa aktarım ve Power BI yenilemesine bağlıdır.

### 2.2. Paydaşlar ve karar yetkileri

| Paydaş | Süreçteki yeri | Bilgi gereksinimi ve karar |
| --- | --- | --- |
| Standart kullanıcı | Aktif katalog, sepet ve kendi geçmişi | Satılabilir ürün, geçerli fiyat ve miktarı görür; satın almayı onaylar ve kendi işlemini bulur. |
| Yönetici | Ürün, stok, kullanıcı ve satış yönetimi | Kritik ürünleri ve satış eğilimini inceler; ikmal, stok yenileme ve rol kararını verir. |
| Tedarikçi | Sipariş ve teslimatın dış tarafı | Gönderilecek adet ve teslim zamanı işletme dışında kesinleşir. Tedarik süresi ürün analizine girdi olur. |
| Müşteri | Ürün bulunabilirliğinden etkilenen dış paydaş | Stok açığı ürüne erişimi etkileyebilir. Sistemde bağımsız müşteri kartı tanımlı değildir. |
| Teknik işletim sorumlusu | Yerel kurulum, veri bütünlüğü ve rapor yenileme | SQL kaynağını, servis durumunu, yedekleri ve Power BI bağlantılarını izler. Bu görev ayrı uygulama rolü olarak tanımlı değildir. |

`User` bir masaüstü uygulama rolü, “müşteri” ise işletme analizi bağlamındaki paydaştır. Örneğin bir demo hesabının kendi “Satın Almalarım” ekranı olması, prototipte müşteri ana verisi veya tedarik siparişi modülü bulunduğu anlamına gelmez. Bu ekran `Sales.UserId` ile ilişkilendirilmiş satın alma/satış kayıtlarına dayanır. [Aktörler ve kullanım senaryoları](sistem-tasarimi-ve-use-case.md)

### 2.3. Stok bulunabilirliği ve sermaye dengesi

Stokta daha fazla adet tutmak, tedarik gecikmesi karşısında ürüne erişim olanağını artırabilir ve stokta bağlı sermayeyi yükseltir. Stoku azaltmak, güncel maliyet üzerinden stok değerini düşürür ve eldeki miktarın talep karşısında hızla tükenmesine neden olabilir. Bu etki ürünün satış hızına ve tedarik süresine bağlıdır. Yönetim açısından ürün sıralamak için stok miktarı tek başına yetersiz kalabilir. Örneğin altışar adet stoğu olan iki üründen daha hızlı satılan veya daha geç teslim edilen ürün daha önce incelenebilir. Bu analitik örnek işletmede ölçülmüş vaka sayısı içermez.

Yönetici için üç karar farklı kanıtlara ihtiyaç duyar. Günlük operasyon, doğru stok miktarı ve geçerli satış fiyatına dayanır. Ürün bazlı ikmal, satış hızı ve tedarik süresini gerektirir. Dönem değerlendirmesi ise tarihsel satış fiyatları, ürün sınıfları ve uygun karşılaştırma dönemleriyle yapılır. Prototipte bu üç ihtiyaç sırasıyla katalog ve işlem ekranları, FastAPI tahminleri ve Power BI ölçüleriyle karşılanır. [AS-IS ve TO-BE süreç belgesi](is-surecleri-as-is-to-be.md)

### 2.4. İşletme varsayımları ve doğrulama gereksinimi

AS-IS modelinde satış ve stok çizelgesinin ayrı tutulduğu, sayımın belirli aralıklarla yapıldığı ve tedarik kararının büyük ölçüde personel deneyimiyle verildiği varsayılmıştır. Pilot aşamada bu varsayımlar satışın kayda giriş zamanı, son güncelleme zamanı ve fiziksel sayım farkına bakılarak doğrulanabilir. Örnek ürün çeşitliliği ve tedarik süreleri, önceliklendirme hesabının farklı koşullarını göstermek için kullanılmıştır. Belirli sektörlerdeki fiyat, stok maliyeti veya teknoloji benimseme oranına ilişkin nicel bir iddia bu çalışmanın kanıt kapsamının dışındadır.

## 3. Problem Tanımı

### 3.1. Temel problem ve nedenleri

Problem, satışın meydana geldiği andan yöneticinin ikmal kararına ulaşmasına kadar olan zincirde stok ve satış bilgisinin farklı zamanlarda, farklı kayıtlardan okunmasıdır. Kayıtlar ayrıldığında aynı ürünün miktarı iki yerde farklı kalabilir. Satış kalemi, katalogdaki gelecekte değişebilecek fiyatla ilişkilendirildiğinde geriye dönük tutar yeniden hesaplanırken hata oluşabilir. Günlük talep yalnız satış görülen günlere bölünürse satışsız günler dışarıda kalır ve ürünün takvim gününe göre ortalama tüketimi olduğundan yüksek yorumlanabilir.

| Neden | Olası süreç sonucu | Prototipteki karşılık | Saha kanıtı gerektiren durum |
| --- | --- | --- | --- |
| Satış ve stok ayrı güncellenir | Güncel stok ile satış toplamı ayrışır. | Satış, kalem ve stok düşümü aynı SQL işleminde yer alır. | Fiziksel sayım farkının azalıp azalmadığı |
| Satış fiyatı yalnız ürün kartında izlenir | Fiyat değişikliği geçmiş tutarı etkileyebilir. | Satış kalemine işlem anındaki fiyat yazılır. | İade, indirim, vergi ve maliyet işlemlerinin kapsamı |
| Sabit eşik ve elle kontrol | Uzun tedarik süresi öncelik sırasına geç yansıyabilir. | Tedarik süresi ile tahmini kalan gün birlikte karşılaştırılır. | Gerçek teslim sürelerinin değişkenliği |
| Analiz penceresi dönemden döneme değişir | Ürün hızı ve aylık raporlar karşılaştırılamaz. | Türkiye yerel tarihli aralık ve ortak tahmin fonksiyonu kullanılır. | İşletme gününün yerel takvimle uyumu |
| Sipariş kararı yalnız deneyimle açıklanır | Karar gerekçesini geriye dönük incelemek güçleşir. | Türkçe sohbet girdileri ve öneriyi açıklayabilir. | Karar ve gerekçe kaydı için operasyon prosedürü |

### 3.2. Problem sınırı ve beklenen çıktı

Sistem hangi ürünün stok eşiğine geldiği, tahmini stok kapsamasının kaç gün olduğu ve güncel girdilerle kaç adet önerildiği sorularına ürün düzeyinde yanıt verir. Miktar önerisinden sonraki sipariş yetkilendirmesi, açık siparişlerin kontrolü ve tedarikçiye iletim yönetici sorumluluğundadır. Raf ve depo stokları tek ürün miktarında temsil edilir. Çok şubeli rezervasyon, transfer, raf ömrü ve kayıtlı stok hareket defteri bu modelde yer almaz. Bu sınırlar, prototipin sunduğu kararın hangi verilerle geçerli olduğunu belirler.

Başarı, kayıt işleminin tamamlanması, sorguların tutarlı veri kullanması ve tahmin çıktısının gerekçelendirilebilmesi üzerinden teknik olarak sınanır. Gerçek işletmenin daha düşük stokta yok kalma oranına ulaşıp ulaşmadığı ayrı araştırma sorusudur. Örneğin satışın doğru kaydedilmesi, fiziki kayıp veya yanlış sayımın kendiliğinden azalacağını göstermez. Fiziksel envanter örneklemi ve pilot öncesi temel ölçüm bu nedenle gereklidir.

## 4. Literatür ve Benzer Sistemler

### 4.1. Açıklanabilir başlangıç tahmini

Hyndman ve Athanasopoulos geçmiş değerlerin ortalamasını temel tahmin yöntemlerinden biri olarak ele alır. Seçilen penceredeki gözlemlere eşit ağırlık vermek hesabı denetlenebilir kılar. Model geçmiş düzenin devam edeceğini varsayar. Geçmiş dönem karma bir trend veya mevsimsel örüntü içeriyorsa aynı sabit ortalama farklı tahmin ufuklarında farklı hatalar üretebilir. Projede satış toplamının tamamlanmış gün sayısına bölünmesi, her kapalı günü gözlem birimi olarak tanımlar. Dönemin kaç gün sürdüğü, toplam miktarın nasıl seçildiği ve sıfır satış günlerinin etkisi izlenebilir. [1]

Model seçiminin bir sonraki adımı gerçek veri üzerinde daha kısa veya daha uzun pencereleri ve alternatif yöntemleri ortak test dönemlerinde karşılaştırmaktır. Rastgele bölme zaman serisinde gelecek bilgisi sızıntısına yol açabileceği için tahmin başlangıçları ileri kaydırılarak değerlendirme yapılır. Ortalama mutlak hata adet cinsinden anlaşılır bir hata ölçüsü sağlar. Sıfır satışlı günlerin yaygın olduğu ürünlerde yüzde hatası, sıfır taban nedeniyle dikkatle ele alınmalıdır. Sipariş kararına esas ufuk tedarik süresiyle ilişkili olduğundan, tek günlük hata yanında kümülatif ufuk hatası da anlamlıdır. [1]

### 4.2. Yeniden sipariş noktası ve stok hedefi

Yeniden sipariş noktası yaklaşımı, tedarik süresindeki öngörülen talebi ve emniyet stokunu değerlendirir. Oracle Inventory belgesinde planlanmış girişler ve eldeki stok, sipariş kararında birlikte ele alınır. StockPulse-AI, kalan süreyi tedarik süresiyle karşılaştıran bir risk kuralı ve tedarik süresinden sonraki yedi günü de kapsayan ayrı bir miktar hedefi kullanır. Yedi gün sabit bir kapsama süresidir. Olasılık dağılımına, hedef hizmet seviyesine veya ölçülmüş talep sapmasına göre ayarlanmış emniyet stoğu hesabı çalışma kapsamında uygulanmamıştır. [2]

Odoo’nun stok yenileme kuralları, öngörülen stok minimumun altına düştüğünde seçilen yenileme akışıyla bir üst hedefe ulaşmayı amaçlar. Bu ürün belgesi, kural tabanlı stok planlamasının kurumsal yazılım örneğini sunar. StockPulse-AI’de önerinin uygulanması yöneticiye bağlıdır. İkmal önerisi satın alma kaydı üretmediği için belirsiz tedarik koşullarında kullanılmadan önce açık siparişler ve fiziksel stok ayrıca kontrol edilir. [3]

### 4.3. İşlemsel sistem ve iş zekâsı

İlişkisel işlem modeli satışın tutarlılığına odaklanır. Ürün, tedarikçi, kategori ve kullanıcı kayıtları anahtarlarla paylaşılır. Analitik model satış kalemi satırlarını toplama, ürün ve tarih bağlamını filtreleme için kullanır. Microsoft’un Power BI rehberindeki yıldız şema ilkeleri, ölçülerin ve filtre boyutlarının satır düzeyinin açık olmasını vurgular. Projedeki `ProductsForecasts` tablosu ürün filtrelerini taşıdığı gibi stok ve sipariş ölçülerinin anlık değerlerini de taşır. Bu nedenle model boyutsal filtreleme ilkelerinden yararlanan bir MVP düzenidir ve geçmiş stok ölçümü için ayrı bir olgu tablosuna ihtiyaç duyar. [4]

| Yaklaşım | İş problemine katkısı | StockPulse-AI için çıkarım |
| --- | --- | --- |
| Elektronik tablo ve düzenli sayım | Başlangıçta kavraması kolaydır, fiziksel kontrolü görünür kılar. | Satış ve stok kaydının birlikte güncellenmesi elle mutabakatı destekler. Sayım ayrı kalır. |
| Satış noktası ve stok kartı | Mevcut stok ve işlem geçmişi sağlar. | Rol temelli katalog, sepet ve işlem geçmişi yerel istemcide uygulanır. |
| Yeniden sipariş noktası | Talep hızı ve teslim süresini birlikte ele alır. | Kritik zaman sınırı, ürün eşiğiyle birlikte risk düzeyini belirler. |
| Min–maks yenileme | Eşik aşımında hedef stok düzeyine yönelir. | Hedef tedarik süresi ve yedi günlük kapsama üzerinden ürüne göre hesaplanır. |
| Basit ortalama ve alternatif zaman serileri | Gözlemlenen talebi ileri döneme taşımak için ölçülebilir hipotezler sunar. | Ortalama başlangıç tahminidir. Karşılaştırmalı doğruluk saha verisinde ölçülecektir. |

## 5. Gereksinim Analizi

### 5.1. İşlevsel gereksinimler ve kabul ölçütleri

Gereksinimler iki rolün iş akışları ve bunların kullandığı bileşenler üzerinden tanımlanmıştır. Aktör görünen ekranı, servis uygulama kuralını ve SQL şeması veri sınırını belirler. Aşağıdaki kimlikler, mevcut tasarım belgesindeki kullanım durumlarıyla eşleşir. Kabul ölçütü, geliştirilen davranışın hangi gözlemle sınanacağını belirtir. Test kaydı düzeyleri Bölüm 12’de gösterilmiştir. [Kullanım senaryoları ve kabul koşulları](sistem-tasarimi-ve-use-case.md#kullanım-senaryoları-ve-kabul-koşulları)

| Kimlik | Aktör ve işlev | Kabul ölçütü | Dayanak |
| --- | --- | --- | --- |
| UC-01 | Admin, User giriş ve çıkış | Geçerli kimlik bilgisi rol panelini açar. Hatalı parola oturum oluşturmaz. Çıkış oturumu sonlandırır. | `LoginForm`, `Program.cs`, `Authenticate` |
| UC-02 | User standart hesap kaydı | Benzersiz giriş adı kaydedilir. Yeni rol `User` olarak atanır. Aynı adla ikinci kayıt engellenir. | `RegisterForm`, `RegisterUser`, `UQ_Users_Username` |
| UC-03 | Ürün listelerini inceleme | Standart kullanıcı aktif kataloğu görür. Yönetici, Ürün ve Stok tablosunda maliyeti ve kritik eşiği de görür. | `GetProducts`, `Products.IsActive` |
| UC-04 | Admin ürün açma ve stok yenileme | Yeni ürün benzersiz SKU ve geçerli ilişkilerle oluşur. Geçerli ikmal stoğu seçili adet kadar artırır. | `CreateProduct`, `RestockProducts` |
| UC-05 | User sepetten satın alma | Tek işlemde geçerli stok azalır, başlık ve kalem kaydedilir. Eski fiyat veya stok yetersizliği bütün işlemi geri aldırır. | `CreateSale`, `Sales`, `SaleItems` |
| UC-06 | İki rol işlem geçmişi | Yönetici genel satış raporuna erişir. Standart görünüm oturum kullanıcısının işlemlerini listeler. | `GetSalesReport`, `GetUserSales` |
| UC-07 | Yönetici stok analizi | Tahmin satırları gösterilir. Tehlike listesinde kritik ve uyarı düzeyleri servis sırasıyla yer alır. | `MainForm`, tahmin ve tehlike uç noktaları |
| UC-08 | Yönetici Türkçe stok asistanı | Ürün adı veya SKU ile soru aynı kaynaktan hesaplanan değerlerle yanıtlanır. Sıfır önerisi gerekçesiyle açıklanır. | `POST /api/v1/chat`, `chat_engine.py` |
| UC-09 | Admin rol yönetimi | Yönetici hesapları listeler ve geçerli role günceller. Kendi yönetici rolünü düşürmesi engellenir. | `GetUsers`, `UpdateUserRole` |
| UC-10 | Yönetim Power BI inceleme | Satış ve stok sayfaları kaynak yenilemesiyle açılır. Eşdeğer SQL anlık verisinden tahminler örtüşür. | CSV dışa aktarım betiği, PBIX, test belgesi |

### 5.2. İşlevsel olmayan gereksinimler

| Alan | Gereksinim | Sınanabilir karşılığı |
| --- | --- | --- |
| Veri bütünlüğü | Hatalı kalem satışın herhangi bir etkisini bırakmamalıdır. | Önce stok düşen çok ürünlü sepetin sonraki hatada bütünüyle geri alınması |
| Yetki ayrımı | Yönetim işlemi yalnız yönetici çağrısıyla yürütülmelidir. | Standart oturumla genel rapor ve kullanıcı listesi çağrısının reddi |
| Kullanılabilirlik | Kullanıcı işlem sonucu, hata ve stok riskini Türkçe okuyabilmelidir. | Yönetici analiz ekranının başlığı, hata metni, boş alan ve sohbet yanıtı |
| Hesap tekrarlanabilirliği | Aynı kaynak, dönem ve stok anında tahmin, sohbet ve BI eşleşmelidir. | Ürün kimliği bazında hesaplanan beş tahmin çıktısının karşılaştırılması |
| Taşınabilir yerel kurulum | Ortam ayarları tek SQL hedefini ve istemci servis adresini tanımlamalıdır. | Yeni kurulumda şema, veri, API, uygulama ve BI bağlantı kontrolü |
| Veri kaynağı izlenebilirliği | Temsili mod ve SQL kaynağı ayırt edilebilir olmalıdır. | API logu ve ürün CSV’sindeki `data_source` alanı |
| Performans | Satış ve tahmin işlemleri demo kapsamındaki veriyle tamamlanabilmelidir. | Yerel kabul testi; yük ve tepki süresi hedefleri saha beklentisiyle belirlenir. |

### 5.3. Öncelikler ve kabul kapsamı

Ürün seçimi, geçerli oturum, satışın atomik olarak tamamlanması ve analitik verinin kaynağının doğrulanması, prototip zincirinin temel kabul koşullarıdır. Panoda daha fazla karşılaştırmalı ölçü ve arayüzde ek açıklamalar yönetim kullanımını zenginleştirir. İlk tercih, üzerinde anlaşılmış iş kurallarının tek kaynaktan tutarlı biçimde uygulanmasıdır. Süreçte ödeme ve satın alma siparişi gibi ek modüller daha geniş işletme kapsamına aittir. Güvenlik ve performansın saha hedefleri bir pilot ortamının kullanıcı yükü ve veri sınıfı belirlendikten sonra ayrıca sınanabilir.

## 6. İş Süreçlerinin Analizi

### 6.1. AS-IS mevcut süreç

Mevcut süreç modelinin başlangıcı satışın gerçekleşmesidir. Personel ürün ve fiyatı satış çizelgesine geçirir, ardından stok çizelgesinden miktarı düşer. İkinci adım gecikirse satış tamamlandığı halde eldeki miktar eski kalabilir. Sayımda fark bulunursa hangi satışın kayda yansımadığını belirlemek için kayıtlar karşılaştırılır. Yönetici geçmiş satış adetlerini dönem sonunda derler, kritik ürünü gözle veya sabit eşikle ayırır ve tedarik süresini ayrı kaynaktan kontrol eder. Sipariş tamamlandığında teslim alınan miktar çizelgeye eklenir.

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

**Şekil 1. AS-IS satış, stok kontrolü ve ikmal akışı.** Diyagram satış kaydı ile ayrı stok güncellemesini, sayım kontrolünü, yeterlilik kararını ve teslim sonrası yeniden kontrolü gösterir. Süreç, saha ölçümü bulunmadığı için referans işletme varsayımıdır. [Şekil 1’in Mermaid diyagramı](is-surecleri-as-is-to-be.md#as-is--mevcut-süreç)

### 6.2. TO-BE önerilen süreç

Standart kullanıcı geçerli oturumla ürün seçer ve sepeti onaylar. Sistem aynı ürüne ait kalemleri toplar. Aktiflik, stok yeterliliği ve fiyat denetimi satış işleminin parçasıdır. Başarılı işlem stok ve satış kayıtlarını birlikte tamamlar. Uyuşmazlıkta işlem geri alınır ve kullanıcıya nedeni gösterilir. Satın alma kaydı işlemden hemen sonra kullanıcının geçmişinde görünür. Sonraki katalog veya yönetici tahmin çağrısı güncel stoğu SQL’den okur. Satış, yerel gün tamamlandığında analitik satış geçmişine girer.

Tahmin servisi risk ve sipariş adedini üretir. Yönetici güncel stoğu, tahmini tükenme zamanını, tedarik süresini ve işletme dışında bilinen açık siparişleri karşılaştırır. İkmal uygun görülürse tedarikçiye siparişi yönetici iletir. Teslim alınan miktar kontrol edilir ve yetkili stok yenilemesiyle veritabanına yansıtılır. Power BI için CSV’ler hazırlanır ve dosya yenilenir. Satışın yazılması ile raporun okunması bu süreçte farklı olaylardır.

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

**Şekil 2. TO-BE satış işlemi ve ikmal karar akışı.** Diyagram SQL işlem kapısını, geri alma yolunu, tahmin ve yönetici kararını, stok yenilemesini ve BI dışa aktarımını gösterir. [Şekil 2’nin Mermaid diyagramı](is-surecleri-as-is-to-be.md#to-be--stockpulse-ai-ile-süreç)

### 6.3. Karar noktaları ve istisnalar

| Adım | AS-IS kontrolü | TO-BE karar noktası | Sorumlu ve çıktı |
| --- | --- | --- | --- |
| Ürün seçimi | Liste veya personel teyidi | Aktiflik, güncel fiyat ve yeterli stok | Kullanıcı sepeti onaylar, SQL hizmeti işlemi denetler. |
| Stok düşümü | Ayrı elle kayıt | Aynı satış işleminde koşullu miktar düşümü | SQL Server başlığı, kalemleri ve stoğu birlikte tamamlar. |
| Talep inceleme | Geçmiş kayıtları derleme | Altı aylık tamamlanmış günler ve geçerli kaynak | FastAPI günlük talep ve kalan günü üretir. |
| Kritik ürün seçimi | Sabit eşik veya sayım | Ürün eşiği veya tedarik süresinde tükenme | Yönetici tehlike listesini ve ilgili ürün kartını inceler. |
| Sipariş adedi | Deneyim ve eldeki miktar | Hedef kapsama eksi stok, alt sınır sıfır | Yönetici miktarı doğrular ve işletme dışı sipariş sürecini yürütür. |
| Teslim ve takip | Çizelgeye elle ekleme | Gerçek teslim adediyle yetkili stok yenileme | Yönetici miktarı artırır, yeni analiz güncel değeri okur. |
| Raporlama | Elle kayıtların birleştirilmesi | Dışa aktarım ve Power BI yenilemesi | Operatör kaynak ve dönem bilgilerini kontrol eder. |

Tek ürünlü bir işlemde yetersizlik aynı üründe hemen görülebilir. Çok ürünlü sepette bir ürünün stoğu düşürüldükten sonra başka bir kalem başarısız olabilir. Bu durumda geri alma mekanizmasının ilk ürünün miktarını da koruması gerekir. Öte yandan SQL kaynağına erişilemiyorsa FastAPI örnek veriye geçebilir. Ekranda tahmin görünmesi devam edebilir ve işletme kaydıyla bağ kopar. Bu nedenle doğrulama sırasında SQL kaynağı log üzerinden teyit edilmelidir. AS-IS ve TO-BE karşılaştırmasının işletme açısından sonucu, bir aksamanın hangi karar noktasında tespit edilebildiğinin açık hâle gelmesidir. [Süreç modeli ve başarı ölçütleri](is-surecleri-as-is-to-be.md)

## 7. Sistem Analizi ve Tasarımı

### 7.1. Bileşenler ve sorumluluklar

Sistem yerel bir Windows masaüstü istemcisi, ilişkisel işlem veritabanı, okuma ve hesaplama servisi ile dosya üzerinden beslenen analitik rapordan oluşur. WinForms istemcisi oturum, katalog, stok ve satış için `DatabaseService` üzerinden SQL Server’a bağlanır. Tahmin ve sohbet için `ApiService` yerel HTTP istekleri yürütür. Analitik katmanda Python dışa aktarımı SQL’den ürün ve satış kalemlerini okur, tahmin fonksiyonunu doğrudan kullanır ve iki CSV üretir. Power BI Desktop bu dosyaları içe aktarır. WinForms satışını tamamlamak için FastAPI veya Power BI yanıtı beklenmez.

| Bileşen | Girdi | Çıktı ve sorumluluk |
| --- | --- | --- |
| C# WinForms | Oturum bilgisi, sepet, yetkili ürün ve stok işlemleri | Ekranlar, SQL hizmet çağrıları ve Türkçe hata iletileri |
| SQL Server | Yetkili işlem komutları ve parametreli sorgular | Ana kayıtlar, güncel stok ve tarihsel satış |
| FastAPI | Okuma isteği, Türkiye referans tarihi ve etkin veri kaynağı | Tahmin JSON’u, tehlike listesi ve Türkçe sohbet |
| Python dışa aktarımı | Ürün anlık görünümü ve dönem satış kalemleri | Ürün tahmini ve satış geçmişi CSV dosyaları |
| Power BI Desktop | Tipleri dönüştürülmüş iki CSV ve takvim tanımı | Filtrelenebilir satış, marj, stok riski ve ikmal görünümü |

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

**Şekil 3. Bileşen mimarisi ve veri akışı.** Mevcut diyagram, WinForms’un SQL yazma ve HTTP okuma yollarını, tahmin fonksiyonunun paylaşımını ve Power BI’ın dosya akışını birlikte gösterir. [Mimari veri akışı diyagramı](sistem-tasarimi-ve-use-case.md#mimari-ve-veri-akışı)

### 7.2. Use Case modeli ve yetki matrisi

`Admin` ve `User` aynı kayıt altyapısını farklı ekranlarla kullanır. Yönetici genel satış geçmişini ve ürünün maliyet ile kritik eşik alanlarını inceler. Standart kullanıcı aktif katalog, sepet ve kendi siparişlerine ulaşır. WinForms’ta Stok Tahmini, Tehlike Listesi ve Stok Sohbeti yalnızca Yönetici Panelinde yer alır. Power BI panosu yöneticinin kullanımına yönelik ayrı bir Desktop dosyasıdır. Dosya erişimi işletim sistemi ve paylaşım ayarlarıyla belirlenir.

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

**Şekil 4. StockPulse-AI kullanım durumları.** Diyagram UC-01–UC-10 işlevlerini iki aktörle ilişkilendirir. Sepetten satın alma standart kullanıcıya aittir. Ürün ve rol yönetimi, tahmin, tehlike listesi ve stok sohbeti yöneticiye aittir. [Use Case diyagramı](sistem-tasarimi-ve-use-case.md#kullanım-senaryoları-ve-kabul-koşulları)

| İşlev | Admin | User | Denetim noktası |
| --- | --- | --- | --- |
| Ürün listesi ve satın alma | Ürün ve Stok yönetim tablosu | Aktif katalog ve satın alma sepeti | Rol bilgisi, aktiflik, stok ve fiyat |
| Ürün, ikmal ve hesap yönetimi | Ürün ekleme, stok yenileme, kullanıcı rolü | Yönetim düğmeleri gösterilmez. | SQL hizmetinde `EnsureAdmin` |
| Satış geçmişi | Tüm işlemler ve kullanıcı bilgisi | Kendi geçmişi | Yönetici rolü veya oturum `UserId` filtresi |
| Tahmin, tehlike ve sohbet | Stok Tahmini, Tehlike Listesi ve Stok Sohbeti | Erişim yok | `MainForm` girişinde Admin rolü |
| Power BI | Operasyon dışı yönetim raporu | Uygulama üzerinden erişim tanımlı değildir. | PBIX ve CSV paylaşım izinleri |

### 7.3. Uçtan uca işlem senaryoları

**Satış ve analiz.** Standart kullanıcı, Kullanıcı Paneli’nde ürünleri sepete ekler. İstemci fiyat ve miktarı işlem hizmetine gönderir. SQL işlemi başarılı olduğunda satış kimliği alınır ve stok yeniden okunabilir. Kullanıcı panelindeki geçmiş, işlem sahibinin kimliğine göre filtrelenir. Bir sonraki tahmin çağrısı SQL kaynağında yeni stoğu okur. Aynı gün içindeki satış adedinin ortalamaya ve analitik satış geçmişine katılması için Türkiye yerel gününün tamamlanması gerekir. Böylece stok sayısı ile satış geçmişi için farklı güncellik anları tanımlanır.

**Stok inceleme ve tedarik kararı.** Yönetici tehlike listesinden bir ürünü seçer, tedarik süresini ve tahmini kalan günü okur. Gerekirse Türkçe asistandan önerilen miktarın gerekçesini sorar. Ürünün eldeki adedi kritik eşiğe takılmış olabilir ve talep hedefi karşılandığı için öneri sıfır çıkabilir. Yönetici bu veriye ek olarak fiilî stoğu, açık taahhütleri ve tedarik planını inceler. Teslimat sonrası stok yenileme işlemi mevcut adedi artırır. Bu artışın tedarikçi siparişine veya irsaliyeye bağlandığı bir veri tablosu prototipte bulunmaz.

**Analitik yenileme.** Dışa aktarım betiği gözlem dönemini ve kaynağını seçer, ürün ve satış dosyalarını üretir. Operatör betik başarılı tamamlandıktan sonra Power BI’ı yeniler. Aynı kaynağın iki çalıştırma arasında değişmesi veya Türkiye referans gününün değişmesi, API ve pano arasında farklılık yaratabilir. Karşılaştırmada ürün kimliği, kaynak, referans tarihi ve stok anı birlikte kullanılmalıdır. [Uçtan uca demo akışı](sunum-ve-demo-rehberi.md)

### 7.4. Tasarım kararları ve ödünleşimler

Yerel istemci ile SQL Server arasındaki doğrudan erişim, masaüstü prototipinde işlem geliştirmeyi basitleştirir. Ortamlar arası yetkilendirme, denetim kaydı ve çok konumlu işletim için uygulama bağımsız bir işlem API’si seçeneği gelecekte değerlendirilebilir. Mevcut FastAPI sözleşmesi okuma ve karar desteği sağlar. CSV kullanımı, Power BI Desktop kurulumunda veriyi kolay incelemeye ve taşımaya imkân verir. Aynı tercih, raporun güncelliğini operatörün dışa aktarım ve yenileme sırasına bağlar. Tek tahmin fonksiyonu iki yerde kural uygulama maliyetini azaltır. Bir API çağrısı ile dışa aktarım ayrı zamanlarda başladığından ortak fonksiyon otomatik olarak ortak veri anı sağlamaz.

## 8. Veritabanı Tasarımı

### 8.1. Mantıksal model ve ilişkiler

`StockPulseAI` veritabanında `dbo` şeması altında altı tablo bulunur. `Products`, güncel stok miktarını ve ürün kartını taşır. `Sales`, kullanıcıya bağlı işlem başlığıdır. `SaleItems`, satış başlığı ile ürünün çoktan çoğa ilişkisini çözen ve işlemin anındaki miktar ile fiyatı taşıyan kalem tablosudur. Kategori ve tedarikçi ayrı tablolarda tutulduğu için ad ve tedarik süresi her ürün satırında yeniden saklanmaz. Böylece aynı tedarikçiye bağlı ürünler aynı `LeadTimeDays` değerini okur.

![Şekil 5. StockPulseAI varlık–ilişki diyagramı](kanitlar/sekil-05.png)

**Şekil 5. StockPulseAI varlık–ilişki diyagramı.** Diyagram bir kullanıcıya bağlı satışları, kategori ve tedarikçiye bağlı ürünleri ve satış kaleminin iki yabancı anahtarını gösterir. Her kalem bir ürüne ve bir satışa bağlıdır. SQL şeması başlık için sıfır veya daha çok kaleme izin verir. Uygulama işlem açmadan önce en az bir kalem ister. [ER diyagramı ve tam veri sözlüğü](veritabani-modeli-ve-sozluk.md)

### 8.2. Tablo ve alanların iş anlamı

Bütün birincil anahtarlar `INT IDENTITY(1,1)` ve bütün alanlar `NOT NULL` tanımlıdır. `NVARCHAR` ad ve rol alanlarında Türkçe metinleri taşır. Fiyat, maliyet ve toplamda `DECIMAL(18,2)` kullanılır. Bu alanlar kuruş hassasiyetinde saklanır. Tamsayı stok ve satış miktarları adet düzeyindeki iş modeline uygundur.

| Tablo ve birincil anahtar | İlişkiler ve ek kısıtlar | Alanların iş anlamı |
| --- | --- | --- |
| `Users(UserId)` | `Username NVARCHAR(100)` benzersiz, `Role NVARCHAR(5)` iki geçerli rolü kabul eder. | `FullName NVARCHAR(150)` görünen ad, `PasswordHash NVARCHAR(255)` parola özetidir. |
| `Categories(CategoryId)` | Ürünler ilişkiyi kategori kimliğiyle kurar. | `CategoryName NVARCHAR(100)` katalog ve pano sınıflandırmasıdır. |
| `Suppliers(SupplierId)` | `LeadTimeDays INT >= 0` | `SupplierName NVARCHAR(150)` dış paydaşı, teslim süresi takvim günü girdisini temsil eder. |
| `Products(ProductId)` | `CategoryId` ve `SupplierId` FK, `Sku NVARCHAR(50)` benzersiz. | `ProductName NVARCHAR(150)`, güncel fiyat ve maliyet, güncel adet, kritik eşik, varsayılanı 1 olan `IsActive`. |
| `Sales(SaleId)` | `UserId` FK, `TotalAmount >= 0` | `SaleDate DATETIME2(0)` UTC, işlemin zamanı. `TotalAmount` kalem toplamı. |
| `SaleItems(SaleItemId)` | `SaleId` ve `ProductId` FK, `Quantity > 0`, `UnitPrice >= 0` | Miktar ve işlemde geçerli birim fiyat, kalem tutarının girdileridir. |

Ürün kartındaki `UnitPrice` ile satış kalemindeki `UnitPrice` aynı kavramın farklı zamanlardaki değerini temsil eder. Katalog fiyatı değiştikten sonra önceki satışın tutarı kalem satırındaki değerle korunur. Satış tarihinde geçerli maliyet ayrı saklanmadığından BI kâr hesabı güncel `UnitCost` alanını kullanır. Bu tercih geçmiş brüt kâr tahmininin yeni bir maliyetle tekrar hesaplanabileceği anlamına gelir. Benzer biçimde dışa aktarımda satış satırının ürün adı, kategori ve tedarikçisi güncel ürün kartından gelir. [DDL ve kısıtlar](../sql/01_schema.sql)

### 8.3. Veri bütünlüğü ve işlem sınırı

Şema, geçersiz kategori veya tedarikçiye bağlı ürün ve geçersiz satışa bağlı kalem yazılmasını yabancı anahtarlarla engeller. Ürün maliyeti, fiyatı, stoğu ve kritik eşiği için negatif olmayan değer koşulu vardır. Stok yeterliliğinin sipariş miktarıyla karşılaştırılması ve başlık toplamının kalem toplamına eşitliği, birden çok değer ve satırı içeren uygulama kurallarıdır. `CreateSale` bu koşulları aynı işlemde denetler ve gerçekleştirdiği yazımları birlikte tamamlar.

Başlık toplamı ayrı kaydedildiği için rapor başlık tutarına doğrudan erişebilir. Bu saklama biçimi iki ayrı sorgunun tutarları karşılaştırabileceği bir mutabakat koşulu doğurur. Seed betiğinin sonunda kalemsiz başlıklar ve tutar uyuşmazlıkları sorgulanır. Benzer bir kontrol pilot işletimde de hata veya yetkisiz veri değiştirme incelemesi için uygulanabilir. Şemadaki `CHECK` kısıtları tek satır düzeyindedir. Başlık–kalem toplamı aralarındaki işlem disiplinine dayanır. [Satış işlem kodu](../winforms-app/StockPulseApp/Services/DatabaseService.cs) · [Seed mutabakat sorgusu](../sql/02_seed_data.sql)

### 8.4. İndeksler ve zaman alanı

Şema ürünün kategori ve tedarikçi anahtarları, satışın tarih ve kullanıcı alanları ve kalemin satış ile ürün anahtarları için altı ek indeks tanımlar. Kullanıcıya göre geçmiş sorgusu, `Sales.UserId` filtresini kullanır. Dönem sorgusu `Sales.SaleDate` alanında başlangıca eşit veya büyük ve sona küçük UTC parametrelerle çalışır. Bu biçim UTC zamanını önce tüm tablo için yerel tarihe dönüştürmek yerine zaman aralığını doğrudan filtrelemeyi mümkün kılar. Seçilen kalemler daha sonra Türkiye gününe ayrılır. İndekslerin fiilî sorgu planı ve büyük hacim performansı ayrı ölçüm gerektirir. [SQL şeması](../sql/01_schema.sql) · [Tahmin sorgusu ve dönem davranışı](../ai-service/app/data_provider.py)

WinForms satış geçmişindeki UTC zamanı bilgisayarın yerel saatiyle gösterirken, Python tahmin ve dışa aktarım Türkiye zaman dilimini açıkça kullanır. Demo ortamı Türkiye saatine ayarlı olduğunda bu görünümler aynı takvim gününe karşılık gelir. Farklı saat dilimindeki bir masaüstü kullanımında işlem ekranı ile Türkiye gününe göre gruplanmış raporun tarih etiketi farklı olabilir. Karşılaştırma UTC işlem zamanı ve analitik referans tarihi üzerinden yapılmalıdır.

### 8.5. Temsili veri ve tarihsel kapsam

`01_schema.sql` tabloları ve indeksleri kurar. `02_seed_data.sql` örnek kullanıcılar, kategoriler, tedarikçiler ve ürün kartlarıyla altı aylık döneme yayılan temsili satışlar üretir. Yerel temiz kurulum testinde 3 kullanıcı, 5 kategori, 4 tedarikçi, 16 ürün, 366 satış ve 575 satış kalemi kaydedilmiştir. Bunlar Bölüm 12’de tanımlanan kurulum gözlemidir. Tarih penceresi ve veritabanı durumu değiştiğinde aynı satış ve kalem sayıları beklenmemelidir. Python örnek modu altı kendi ürününü kullanır ve aynı referans gününde tekrarlanabilen ayrı bir geçmiş üretir. SQL seed kurulumu ile Python örnek modu farklı senaryoları temsil eder. [Seed betiği](../sql/02_seed_data.sql) · [Python örnek veri üretimi](../ai-service/app/data_provider.py) · [Yerel kurulum testi](test-ve-degerlendirme.md)

## 9. Sistem Geliştirme

### 9.1. İstemci, oturum ve ekranlar

WinForms uygulaması Windows için .NET 8’i hedefler. `Program.cs` giriş formunun doğruladığı oturumla yönetici için `MainForm`, standart hesap için `UserPanelForm` açar. Çıkış isteği uygulamayı giriş döngüsüne geri döndürür. Standart kayıt akışı `RegisterForm` ve `RegisterUser` üzerinden benzersiz kullanıcı adıyla `User` hesabı açar. Yönetici oturumunda hesapların listelenmesi ve rol değiştirilmesi ayrı hizmet fonksiyonlarından geçer. Yönetici kendi yönetici rolünü düşüremez.

Standart panelin sol menüsü Ürün Kataloğu, Alışveriş Sepeti ve Satın Almalarım sekmelerinden oluşur. Katalog satışa açık ürünleri, satın alma geçmişi oturum sahibinin işlemlerini gösterir. Yönetici Paneli ürün ekleme, stok yenileme, genel satış raporu, kullanıcı yönetimi, Stok Tahmini, Tehlike Listesi ve Stok Sohbeti işlevlerini sunar. `MainForm` yalnızca Admin rolüyle açılır. Satın alma akışı standart kullanıcı panelinde yer alır. Ana pencere ekranın kullanılabilir alanına sığacak şekilde ortalanır ve yeterli alan varsa içerik boyutu 1520 × 820 pikseldir. Ürün ve Stok tablosunda ürün adı, kategori ve tedarikçi sütunları boş alanı paylaşır. Uzun metinler sonraki satıra geçer ve satır yüksekliği metne göre ayarlanır. Maliyet ve kritik stok eşiği yöneticiye gösterilir. [Uygulama başlangıcı](../winforms-app/StockPulseApp/Program.cs) · [Standart panel](../winforms-app/StockPulseApp/Forms/UserPanelForm.cs) · [Yönetim ve analiz formu](../winforms-app/StockPulseApp/Forms/MainForm.cs)

Giriş ve rol ekranları [Şekil 6](#sekil-6) ve [Şekil 7](#sekil-7) içinde gösterilir.

![Şekil 6 kanıt önizlemesi](kanitlar/sekil-06.png) ![Şekil 7 kanıt önizlemesi](kanitlar/sekil-07.png)

### 9.2. Satış işleminin uygulanması

`CreateSale` boş sepeti ve pozitif olmayan adetleri reddeder. Aynı ürüne ait adetler `ProductId` üzerinden gruplanır ve ürün kimliğine göre sıralanır. Her ürünün güncellemesi, `IsActive = 1` ve `StockQty >= @Qty` koşullarını uygular. Komut güncellenen kaydın `UnitPrice` değerini döndürür. Ürün yoksa, kapalıysa veya yeterli stok yoksa geçerli fiyat dönmez ve işlem kesilir. Bütün sepetteki katalog fiyatları SQL’den alınan güncel fiyatlarla karşılaştırılır. Fiyat değişikliği algılanırsa kullanıcı ürünü güncel fiyatla yeniden seçebilir.

Denetimler geçerse satış başlığı `SYSUTCDATETIME()`, oturum `UserId` ve kalem tutarlarının toplamıyla yazılır. Satış kimliği `OUTPUT INSERTED.SaleId` ile alınır ve her orijinal sepet kalemi bu kimliğe bağlanır. Miktarlar stok güncellemesi için gruplanır. Satış kalemleri sepetteki satırları korur. Tüm yazımlar başarılı tamamlanırsa işlem onaylanır. Hata durumunda yakalama bloğu açık işlemi geri alır. Stok yeterliliğinin aynı SQL güncellemesinde denetlenmesi, bir arayüzün önceden okuduğu eski miktara dayanarak satış yapılmasını önleyen tasarım koşuludur. Eşzamanlı yük altında performans ve kilit davranışı Bölüm 12’de önerilen ayrı kontrolleri gerektirir. [CreateSale kaynak kodu](../winforms-app/StockPulseApp/Services/DatabaseService.cs#L388)

Satış öncesi ve sonrası stok ile oturum sahibinin satın alma kaydı [Şekil 8](#sekil-8) üzerinde izlenebilir.

![Şekil 8 kanıt önizlemesi](kanitlar/sekil-08.png)

### 9.3. Stok yenileme ve yönetim işlemleri

`RestockProducts` seçilen satırların miktarını ürün bazında toplar. Yönetici rolünü açık işlem içinde denetler, ardından ilgili ürün kayıtlarında `StockQty + @Qty` yazar. Bulunamayan ürün, geçersiz miktar veya tamsayı sınırının aşılması işlemin geri alınmasına yol açar. Stok yenileme ile satış arasındaki yön farkı iş kuralına yansır. Satış aktif ve yeterli üründe stoku azaltır. İkmal geçerli teslim miktarını ekler. İkmal ekranındaki maliyet, satış başlığı veya alış faturası oluşturmaz. Teslim tarihi ve satın alma fiyatının tarihsel kaydı için ayrı işletme ve veri modeli gereklidir. [Yönetim ve stok hizmetleri](../winforms-app/StockPulseApp/Services/DatabaseService.cs)

### 9.4. FastAPI istek ve yanıt sözleşmesi

FastAPI’nin yerel varsayılan adresi `http://127.0.0.1:8000`’dir. Pydantic modelleri tahmin alanlarını ve sohbet gövdesini doğrular. C# istemcisi JSON alanlarını kendi modellerine eşler ve servis hatalarını Türkçe iletilere dönüştürür. Sağlık kontrolü erişilebilirliği uç nokta düzeyinde değerlendirir. SQL kaynağının etkin olup olmadığı servis logundan anlaşılır.

| HTTP yöntemi ve yol | Başarılı davranış | İstemci açısından anlamı |
| --- | --- | --- |
| `GET /health` | `200`, `{"status":"ok"}` | API sürecinin istek alabildiğini bildirir. |
| `GET /api/v1/forecasts` | `200`, her ürün için tahmin nesnesi içeren dizi | Tahmin tablosunu doldurur. SQL sorgusu pasif ürünleri de kapsar. |
| `GET /api/v1/forecasts/danger-list` | `200`, sadece `Critical` ve `Warning` ürünleri | Kalan gün temelli öncelik sırasını verir. |
| `POST /api/v1/chat` | `200`, metin türünde `answer` | Kırpıldığında boş olmayan `message` alanını alır ve Türkçe cevap üretir. |

Tahmin nesnesinde `product_id` tam sayı ve `product_name` metindir. `estimated_daily_demand` negatif olmayan sayıdır. `estimated_days_left` ve `estimated_stockout_date`, hesap mümkün olmadığında `null` olarak döner. Tarih biçimi `YYYY-MM-DD`’dir. `recommended_order_qty` negatif olmayan tamsayı ve `risk_level` üç sabit değerden biridir. Tehlike listesinde uygun ürün yoksa boş dizi döner. Tüm ürün tahmini için kaynak sağlayıcısı boş SQL kataloğunda örnek veriye geçtiğinden istemci boş kataloğu sadece tahmin dizisinden ayırt edemez. [API uygulaması ve veri modelleri](../ai-service/app/main.py) · [Pydantic modelleri](../ai-service/app/models.py) · [Servis ve uç nokta kılavuzu](../ai-service/README.md)

HTTP yanıtı ve yalıtılmış hizmetin SQL kaynağı [Şekil 11](#sekil-11) üzerinde doğrulandı.

![Şekil 11 kanıt önizlemesi](kanitlar/sekil-11.png)

### 9.5. Hata ve kurulum davranışı

Geçersiz istek gövdesi `422`, gerekli veri kaynağı kullanılamazsa tanımlı hata akışı `503`, beklenmeyen hata `500` döndürür. Hata gövdesinin `detail` alanı metindir. Kapsam dışı ve geçerli bir sohbet isteğinde servis desteklenen başlıklara yönlendirir. WinForms HTTP bağlantı ve zaman aşımı hataları için dil uyumlu mesaj verir. `ApiService`, 15 saniyelik zaman aşımı kullanır ve tahminlerde geçersiz risk, negatif veya sonlu olmayan sayılar ile bozuk JSON için hata üretir. [API istemcisi](../winforms-app/StockPulseApp/Services/ApiService.cs)

Kurulum SQL şeması ve temsili verinin hazırlanmasıyla başlar. WinForms ve Python ayarları aynı SQL Server hedefini işaret etmelidir. Yerel Python ayarlarında işlem ortamındaki değişkenler `.env` değerlerinden önceliklidir. Demo modu seçildiğinde SQL sorgusu atlanır. SQL erişilemediğinde veya okunabilir ürün yoksa servis örnek moda geçer ve nedeni loglar. SQL kaynağında ürünler var, dönem satışı yoksa gerçek katalog kullanılır ve talep sıfır hesaplanır. Analiz doğrulamasında etkin veri kaynağının yanı sıra aynı ürün ve referans günü kontrol edilir. [SQL kurulumu](../sql/README.md) · [WinForms kurulumu](../winforms-app/README.md) · [Yerel FastAPI kurulum ve kaynak seçimi](../ai-service/README.md)

## 10. Veri Analitiği ve Dashboard

### 10.1. Veri hazırlama ve model ilişkileri

`export_bi_data.py` aynı referans dönemi için iki veri kümesi üretir. `products_forecasts.csv` satır başına bir ürün ve dışa aktarım anındaki stok, eşik, tedarik süresi, fiyat, maliyet, risk ve sipariş alanlarını taşır. Ayrıca `observation_start`, `as_of_date` ve `data_source` alanları gözlem dönemi ve kökeni tanımlar. `sales_history.csv` satış kalemi düzeyindedir. Kalem satırında satış kimliği, yerel gün, ürün, miktar, tarihsel satış fiyatı, güncel maliyet ve türetilmiş tutarlar bulunur. Bir başlığa birden fazla kalem bağlı olabildiği için satış işlemi sayısı, satış satırı sayısı üzerinden hesaplanmaz.

Betiğin SQL yolu ürün ve dönem satışlarını tek sorguda ilişkilendirir. Geçmiş satışı olmayan ürünler ürün çıktı kümesinde korunur. Dönem miktarları ürün kimliğine göre toplanır ve FastAPI tarafından kullanılan `calculate_forecast` fonksiyonuna gönderilir. CSV’ler UTF-8 BOM ve standart tarih biçimiyle yazılır. Betik önce geçici dosyalara yazar, her hedefi hazırlanan dosyayla değiştirir. İki hedef dosya ardışık güncellendiğinden, Power BI yenilemesi betik başarıyla tamamlandıktan sonra başlatılır. [Dışa aktarım kodu](../bi-dashboard/export_bi_data.py)

| Tablo | Satır düzeyi ve anahtar | Filtre ilişkisi |
| --- | --- | --- |
| `ProductsForecasts` | Dışa aktarım anında ürün başına bir satır, `product_id` | Kategori, ürün, tedarikçi ve aktiflik bağlamından satış satırlarına birden çoğa tek yönlü filtre |
| `SalesHistory` | Satış kalemi başına bir satır, aynı `sale_id` birden çok satırda olabilir | Ürün ve tarih tablolarındaki filtreleri alan satış olgusu |
| `Calendar` | Gözlem başlangıcından referans gününden bir gün öncesine kadar gün başına bir satır | `Calendar[Date]` → `SalesHistory[sale_date]`, birden çoğa tek yönlü tarih filtresi |

Power BI rehberinde tarih ve sayı sütunlarının uygun türlere dönüştürülmesi, ürün ve takvim ilişkilerinin kurulması ve İngilizce (ABD) yerel ayarıyla noktalı ondalıkların içe aktarılması açıklanır. Satış sayfasında seçilen tarih, `SalesHistory` üzerinde filtreleme yapar. Stok ve tahmin kartları güncel ürün görüntüsünü temsil eder. Örneğin önceki ay seçildiğinde geçmiş ay satışları ölçülür ve stok kartı son dışa aktarımın miktarını korur. Tarihsel stok sorusunun yanıtı için dönemsel stok görüntülerini kaydeden ayrı veri gerekir. [Power BI veri modeli ve kurulum](../bi-dashboard/README.md#power-bi-veri-modeli)

### 10.2. KPI sözlüğü ve yorumlama

Yönergede en az beş anlamlı KPI beklenir. Uygulama rehberi satış hacmi, kârlılık, stok, risk ve ikmal kararına yönelik ölçüler tanımlar. Aşağıdaki sözlük, incelemede kullanılabilecek ölçüleri ve hesap sınırlarını verir. PBIX dosyasındaki gözlenen görseller Bölüm 10.3’te belirtilmiştir.

| KPI | Hesap ve birim | Kullanım ve yorum koşulu |
| --- | --- | --- |
| Toplam satış tutarı | Kalem bazında miktar × tarihsel birim fiyat toplamı, TL | Kategori ve tarih kesitinde satış hacmi. Ürün fiyatının sonradan değişmesi eski kalem tutarını etkilemez. |
| Satılan adet | Kalem miktarları toplamı, adet | Parasal satıştan bağımsız ürün hareketini gösterir. Ürünler arasında adet düzeyinde yorumlanır. |
| Satış sayısı | Benzersiz `sale_id` sayısı, işlem | Çok kalemli işlemlerin tekrarlı sayımını engeller. Kategori filtresinde seçilen kategoriden kalemi olan işlem sayılır. |
| Tahmini brüt kâr marjı | Tahmini brüt kâr toplamı ÷ satış tutarı toplamı, yüzde | Kâr, miktar × (satış fiyatı − güncel maliyet) ile hesaplanır. Sıfır satış tabanında oran boş kalır. |
| Aylık kategori satış büyümesi | (Seçili tam ay − önceki tam ay) ÷ önceki ay satış tutarı, yüzde | Tek ay bağlamı, iki tam ay ve sıfırdan farklı önceki ay toplamı gerekir. |
| Kritik stoktaki ürün oranı | Stoku kendi kritik eşiğine eşit veya altında olan ürün sayısı ÷ filtrelenen ürün sayısı, yüzde | Fiziksel stok eşiğine odaklanır. Filtreyle değişen paydayla birlikte okunur. |
| Yüksek riskli ürün sayısı | `Critical` ürün satırı adedi | Tedarik süresi nedeniyle kritikleşen ve kritik eşikten gelen ürünleri birlikte kapsar. |
| Ortalama tahmini tükenme süresi | Boş olmayan kalan günlerin ortalaması, gün | Talep sıfırsa boş süre dışarıda kalır. Pozitif talepte sıfır stok, sıfır gün olarak ortalamaya girer. |
| Toplam stok değeri | Ürün bazında stok × güncel maliyet toplamı, TL | Dışa aktarım anındaki maliyet bazlı stok büyüklüğü. |
| Önerilen sipariş maliyeti | Önerilen adet × güncel maliyet toplamı, TL | Model önerisinin tahmini maliyetini verir. Tedarikçinin son teklifi, nakliye ve diğer giderleri içermez. |
| Yaklaşık stok devir hızı | Seçili dönemde tahmini satılan mal maliyeti ÷ güncel stok değeri, oran | Klasik dönem ortalama stoğu ölçülemediği için güncel stok değeri kullanılır. Dönem uzunluğu karşılaştırmada sabit tutulmalıdır. |

Kritik stok oranı ile yüksek riskli ürün sayısının pay ve kapsamı farklıdır. Stoğu eşik üstünde olan bir ürün, tedarik süresi içinde tükenebileceği için risk ölçüsünde kritik sayılabilir. Tükenme süresinin ortalaması ise hesaplanamayan ürünleri dışarıda bıraktığından her ürünün stok sağlığını tek başına özetlemez. Bu yüzden KPI kartları ürün detay tablosu ve risk dağılımıyla birlikte okunmalıdır. [KPI tanımları ve DAX](../bi-dashboard/README.md#kpi-tanımları)

Tahmini kâr marjında her kategori için ürün marjlarının basit ortalaması yerine tutar ağırlıklı bölüm kullanılır. Kategori bazlı aylık büyüme ölçüsü, başlangıç ve bitişteki kısmi ayları dışarıda bırakır. Bu kontrol, gözlem aralığının bir ayın ortasında başlaması veya güncel ayın henüz tamamlanmaması nedeniyle ortaya çıkabilecek yapay düşüşleri sınırlar. Hesap kuralları rapor rehberindeki DAX ölçüleriyle izlenebilir. Gerçek kârlılık ve devir değerlendirmesi için tarihsel maliyet ve dönemsel stok ortalaması gereklidir.

### 10.3. Pano sayfaları ve gözlenen teslim kapsamı

**Satış ve Kârlılık.** Günlük satış çizgisi parasal satış akışını, kategori/ay matrisi ise satışların ürün grupları arasında dağılımını gösterir. Rehber, satış, satılan adet, satış işlemi sayısı ve tahmini marj için kartlar ile tarih, kategori, ürün ve tedarikçi seçicilerini tarif eder. Bir ayda satış düşüşü gözlendiğinde stok bulunabilirliği, eksik ay ve ürün karması birlikte değerlendirilmelidir. Kârlılık ifadesi, eldeki maliyet bilgisiyle tahmini brüt düzeyde yorumlanır.

**Stok ve Tedarik.** Risk grafiği ve ürün tablosu, yöneticiye hangi ürünlerin incelenmesi gerektiğini gösterir. Stok değeri ve sipariş maliyeti miktar önerisini bütçe bağlamına taşır. Ürün satırındaki stok, tedarik süresi, kalan gün, risk ve önerilen adet birlikte okunabilir. Rehberde stok sayfasının aktif ürünlerle başlatılması, satış geçmişinde ise geçmişi olan pasif ürünlerin de baştan kapsanması önerilir.

Power BI Desktop’ta açılan PBIX yedi KPI kartı içerir. **Satış ve Karlılık** sayfasının çizgisi SalesHistory.sale_date üzerinden günlük satış tutarını, matrisi kategori ve Calendar.YearMonth düzeyinde aylık satış tutarı ile tahmini marjı gösterir. **Stok ve Tedarik** sayfasında kategoriye göre risk dağılımı ve ürün tablosu yer alır. [Power BI dosyası](../bi-dashboard/stockpulse_dashboard.pbix)

| Sayfa | Kart | Hesap ve yorum |
| --- | --- | --- |
| 1 | Toplam Satış Tutarı | Tamamlanmış gözlem günlerinde miktar × kayıtlı birim satış fiyatı toplamı (TL). |
| 1 | Brüt Kâr Marjı (Tahmini) | Güncel maliyetle tahmini brüt kâr ÷ toplam satış tutarı (%). |
| 1 | Yüksek Riskli Ürün Sayısı | Critical riskli ürünler (adet). Stok eşiği veya tedarik süresi kritiklik nedenidir. |
| 2 | Toplam Stok Değeri | Mevcut stok × güncel birim maliyet toplamı (TL). |
| 2 | Ortalama Tahmini Tükenme Süresi | Kalan gün değeri hesaplanabilen ürünlerin ortalaması (gün). |
| 2 | Kritik Stoktaki Ürün Oranı | Mevcut stoğu kritik eşikte veya altında olan ürün sayısı ÷ ürün sayısı (%). |
| 2 | Önerilen Sipariş Maliyeti | Önerilen adet × güncel birim maliyet toplamı (TL). |

Yalıtılmış SQL’den alınan iki CSV ile geçici PBIX kopyası yenilendi. İlk sayfada 1,39 milyon TL satış, %37,68 tahmini brüt marj ve 3 yüksek riskli ürün görüntülendi. İkinci sayfada 566,41 bin TL stok değeri, %17,65 kritik stok oranı, 220,30 gün ortalama tükenme süresi ve 16,10 bin TL önerilen sipariş maliyeti görüldü. Ürün tablosunda Kablosuz Optik Mouse 5, geçici test ürünü 10 adet stokla görüntülendi. [Şekil 12](#sekil-12) ve [Şekil 13](#sekil-13).

![Şekil 12 kanıt önizlemesi](kanitlar/sekil-12.png) ![Şekil 13 kanıt önizlemesi](kanitlar/sekil-13.png)

### 10.4. Satıştan yönetsel yoruma veri yenileme

Satış kaydı yapıldıktan sonra en az üç okuma anı söz konusudur. WinForms ve SQL tablosu işlemin tamamlanmasıyla güncel stoku taşır. FastAPI, sonraki istekte güncel stoğu ve tamamlanmış günlere ait satış geçmişini okur. Power BI ise dışa aktarım ve yenileme ile güncellenir. Bugünkü işlem satış tutarı geçmişinde gün kapanınca görülür. Bu gecikme, tamamlanmamış günlerin talep hesabına girmemesini sağlayan zaman kuralının sonucudur.

Yönetsel bir uygulamada önce stok sayfasından riskli ürün seçilebilir, sonra satış sayfasında aynı ürün veya kategorinin eğilimi karşılaştırılabilir. Uyarı için işlem kararı verilmeden önce `as_of_date`, etkin kaynak ve tedarik süresi kontrol edilmelidir. Rapor tablosunun tarihi, ürünün anlık stok değerinin ne zaman yazıldığından ayrı bir yenileme göstergesidir. Analiz verileri arşivlenirse geçmişte hangi tahminle karar verildiği daha sonra değerlendirilebilir. Bugünkü CSV ve PBIX akışı tek son görünüm üzerinde çalışır.

## 11. AI / Karar Destek Modülü

### 11.1. Gözlem penceresi ve talep tahmini

`ObservationPeriod.six_months_before`, Türkiye yerel referans tarihinden altı takvim ayı geri gider. Başlangıç ayı daha kısa ise günü ayın son gününe sıkıştırır. Dönem başlangıcını dahil eder ve referans gününü hariç tutar. Böylece süre sabit 180 gündür kabulü yerine gerçek takvim farkı kullanılır. Örneğin bir ayın 31. gününden 30 gün çeken bir başlangıç ayına dönülürse başlangıç günü 30 olur. Gece yarısı sınırları Türkiye saatinde belirlenir, SQL filtreleri için UTC’ye çevrilir. `Sales.SaleDate` UTC tutulduğu için gün sınırının şemayla uyumu korunur. [Gözlem dönemi ve UTC dönüşümü](../ai-service/app/data_provider.py)

Bir ürün için dönem içindeki miktarların toplamı `S`, takvim günü sayısı `N`, güncel stok `Q`, kritik eşik `C`, tedarik süresi `L` ile gösterilsin. Günlük talep tahmini `d = S / N` biçimindedir. Kullanılabilir gün yoksa `d = 0` kabul edilir. Satışsız günler paydada kalır. Örneğin 184 tamamlanmış günde toplam 368 adet satıldığı varsayıldığında tahmin 2 adet/gündür. 368 adedi yalnız satış yapılan günlere bölmek, takvim günü kapsamasını hesaplarken sistematik olarak farklı bir hız üretir. Örnek çalışmanın uygulama çıktısı değil, formülün açıklamasıdır.

### 11.2. Stok kapsaması, risk ve sipariş hedefi

| Çıktı | Uygulanan kural | Birim ve yorum |
| --- | --- | --- |
| Tahmini kalan gün | `Q / d` yalnızca `d > 0` ise | Gün. Sıfır talepte `null`. |
| Tahmini tükenme tarihi | Referans gününe `ceil(Q / d)` gün eklenir. | Takvim tarihi. Pozitif talep ve sıfır stokta referans günü. |
| Kritik risk | `Q <= C` veya hesaplanmış kalan gün `<= L` | Kural önceliklidir. Eşik ve tedarik koşulu ayrı tetikleyicidir. |
| Uyarı riski | Kritik koşul yoksa ve hesaplanmış kalan gün `<= L + 7` | Yönetici incelemesi için önerilen yakın dönem kapsaması. |
| Güvenli | Diğer durumlar | Eldeki veriye göre kritik veya uyarı koşulu sağlanmaz. |
| Hedef ve önerilen sipariş | Hedef `ceil(d × (L + 7))`, öneri `max(0, hedef − Q)` | Adet. Tedarik süresi ve sonraki yedi günlük kapsama. |

Python uygulaması `Fraction` ile günlük talep ve kalan günü hesaplar. Bu gösterim tedarik süresine eşitlik, uyarı sınırı ve tavana yuvarlama gibi kararların ondalık kestirim hatasından etkilenmesini önler. Gün ve talep API’ye sayı olarak aktarılır. Riskte yuvarlanmamış süre, tarihte ise yukarı yuvarlanan takvim günü kullanılır. Kritik eşiğin formülde sipariş adedine eklenmemesi, risk ile miktar önerisinin zaman zaman ayrışmasını açıklar. [Tahmin ve risk uygulaması](../ai-service/app/forecaster.py)

| Açıklayıcı durum | Girdiler | Hesaplanan sonuç |
| --- | --- | --- |
| Teslim sınırına eşit | `Q=12, d=2, C=10, L=6` | Kalan 6 gün, kritik, hedef 26, öneri 14 |
| Uyarı aralığı | `Q=18, d=2, C=10, L=6` | Kalan 9 gün, uyarı, hedef 26, öneri 8 |
| Eşik kritik, miktar hedefe eşit | `Q=26, d=2, C=30, L=6` | Kalan 13 gün, eşikten dolayı kritik, öneri 0 |
| Sıfır stok ve pozitif talep | `Q=0, d=2, C=0, L=6` | Kalan 0 gün, referans tarihinde tükenmiş, kritik, öneri 26 |
| Sıfır stok ve sıfır talep | `Q=0, d=0, C=2, L=6` | Kalan gün ve tarih boş, fiziksel stok sıfır, kritik, öneri 0 |
| Kesirli süre | `Q=5, d=2, C=1, L=2` | Kalan 2,5 gün, tarih 3 gün sonrası, uyarı, hedef 18, öneri 13 |

Bu örnekler formülün sınırlarını gösterir. Kritik eşik artırıldığında risk yükselse de hedef miktar aynı kalabilir. Tedarik süresi bir gün artırılırsa günlük talep pozitif olan üründe hedef genellikle artar, ancak tam sayıya yuvarlama nedeniyle bazı durumlarda aynı kalabilir. Stok bir adet azalırsa risk eşiğine yaklaşılır ve koşullar sabitken pozitif öneri bir birim artabilir. Sıfır talep veya yeni açılan ürünlerde ürünün gerçek talebi hakkında ek ticari bilgi gerekir.

### 11.3. Tehlike sıralaması ve Türkçe stok asistanı

Tehlike listesi `Safe` kayıtlarını dışarıda bırakır. Öncelik tahmini kalan günün artan sırasıdır. Hesapsız kalan günler sonda yer alır. Aynı kalan güne sahip ürünler arasında kritik risk önce, ardından ürün kimliği artan sıra uygulanır. Böylece daha az günü kalan bir uyarı kaydı, yalnız kritik eşiğe takılan ve daha uzun kapsaması olan bir ürünün önünde yer alabilir. Yönetici stok eşiği ve tedarik süresi ayrımını ürün satırında okuyarak önceliği yorumlar.

`chat_engine.py` girdiyi normalize eder, desteklenen konu kalıplarını ve ürün adını veya SKU’yu eşleştirir. Stok, satış hızı, tükenme, tehlike ve öneri için şablonlu Türkçe yanıtlar üretir. “PRD-1001 ne zaman tükenir, kaç adet sipariş etmeliyim?” gibi bir soru, ilgili ürün ve birden fazla konu eşleştiğinde kalan süre ve sipariş miktarını aynı hesapla açıklar. Genel sipariş önerisi yalnız pozitif miktarları gösterir. Ürüne özel sıfır önerisi güncel stok, hedef ve risk koşulunu birlikte açıklayabilir. Ürün veya konu bulunmadığında, geçerli metin desteklenen başlıklara yönlendirilir ya da eşleşmeyen SKU belirtilir. [Türkçe stok asistanı](../ai-service/app/chat_engine.py)

Karar desteği istatistiksel ortalama ve belirleyici iş kurallarıyla gerçekleştirilir. Türkçe sohbet arayüzü hesapların açıklama katmanıdır. Harici bir dil modeli servisine istek yapılmaz. Dil esnekliği tanımlı kalıplar ve ürün eşleştirme davranışıyla sınırlıdır. Farklı yazımlar veya ürün adındaki belirsizlikler için kullanıcı SKU ile yeniden sorabilir. Bu tasarım, yanıt içindeki sayının hangi hesap ve üründen geldiğini izlemeyi kolaylaştırır. [Stok sohbeti uygulaması](../ai-service/app/chat_engine.py)

Yöneticinin tahmin, tehlike listesi ve Türkçe sohbet ekranları [Şekil 9](#sekil-9) ile [Şekil 10](#sekil-10) üzerinde görülür.

![Şekil 9 kanıt önizlemesi](kanitlar/sekil-09.png) ![Şekil 10 kanıt önizlemesi](kanitlar/sekil-10.png)

### 11.4. Tahmin geçerliliği ve sonraki değerlendirme

Geçmiş satış, karşılanan talebi gösterir. Ürün stokta yokken satın almak isteyen müşterilerin karşılanamayan talebi satış kalemine yansımaz. Stok kesintisi uzun sürerse model düşük satış ortalamasından daha düşük ikmal önerebilir. Yeni ürün, kampanya, hafta içi ve hafta sonu düzeni, fiyat değişimi ve mevsimsellik de sabit ortalamayı etkiler. Tedarik süresi tedarikçi kartındaki sabit gün sayısıdır. Gecikme veya açık sipariş miktarı hesaba dahil değildir. Bu sınırlamalar, hesap doğru uygulansa bile gerçek stokta yok kalma tarihinin farklı olabileceği durumları tanımlar.

Gerçek veriye erişildiğinde önce ürün-gün bazında satış, stok varlığı, teslimat ve kampanya bilgisi toplanmalıdır. Her tahmin başlangıcında yalnız o tarihte mevcut geçmiş kullanılarak mevcut altı aylık ortalama, daha kısa hareketli ortalama ve yeterli seri varsa uygun üssel düzeltme yaklaşımı karşılaştırılabilir. Aynı ürün ve tahmin ufkunda gerçekleşen talep ile fark, adet cinsinden MAE ile raporlanır. Sıfır satışların yoğun olduğu ürünler ayrı değerlendirilir. İkmal açısından ürün-gün stokta yok kalma, ortalama stok değeri ve tedarik süresi boyunca toplam talep hatası birlikte takip edilmelidir. Böylece düşük tahmin hatasının işletim maliyeti ve bulunabilirliğe etkisi ayrıca gözlenebilir. [1]

## 12. Sistem Testleri

### 12.1. Kullanım durumu, test ve kanıt

8 Aralık 2026’da uygulama SQL Server Express, WinForms, FastAPI ve Power BI Desktop ile çalıştırıldı. İlk kabul testinde 18008 portundaki FastAPI örneği ve geçici PBIX kopyası kullanıldı. Rol güncellemesi, ayrı SQL veritabanına bağlı 18028 portundaki servisle yeniden sınandı. Her iki doğrulamada 8000 portundaki mevcut servisin sağlık yanıtı kontrol edildi. Geçici PBIX kopyası ilk testin CSV’leriyle yenilendi. Derleme 0 hata ve 0 uyarıyla tamamlandı. Canlı StockPulseAI veritabanındaki altı tablonun satır sayıları ve sıralı içeriklerinin SHA-256 özetleri test öncesi ve sonrasında eşleşti. [Çalıştırma kaydı](kanitlar/calistirma-kaydi.txt)

| Kullanım durumu | Sınanan davranış | 8 Aralık sonucu | Kanıt |
| --- | --- | --- | --- |
| UC-01 | Giriş, rol ekranı ve çıkış | Geçti. Admin ve User oturumları SQL ile doğrulandı. Hatalı parola reddedildi, iki rol de çıkış yapabildi. Standart menüde üç sekme görüldü ve `MainForm` standart oturumu reddetti. | Şekil 6–7, Ek D |
| UC-02 | Hesap kaydı | Geçti. rubrik_test User olarak açıldı. Yinelenen kullanıcı adı reddedildi. | Ek D |
| UC-03 | Rol bazlı katalog | Geçti. Standart katalog aktif ürün, fiyat ve stok gösterdi. Maliyet ve eşik yönetici ekranında görüldü. | Şekil 6–7 |
| UC-04 | Ürün ekleme ve ikmal | Geçti. QA-1208 eklendi. Altı adet ikmalle stok 4 → 10 oldu. | Ek D, Şekil 13 |
| UC-05 | Satış ve geri alma | Geçti. Satış 367, 3 adet ve 1.350,00 TL, stok 8 → 5. İkinci üründe yetersiz stok ve fiyat uyuşmazlığı ayrı ayrı reddedildi. Stok ve satış sayısı korundu. | Şekil 7–8, Ek D |
| UC-06 | Satış geçmişi | Geçti. 367 yönetici raporunda ve satis1 geçmişinde bulundu, satis2 geçmişinde görünmedi. | Şekil 8, Ek D |
| UC-07 | Tahmin, risk sırası ve geri test | Geçti. Yönetici Panelinde 17 tahmin, doğru sırada 4 risk kaydı. MAE değerlendirmesi 448 ürün-gününü kapsadı. | Şekil 9, 11 ve 14, §12.3 |
| UC-08 | Türkçe sohbet | Geçti. Yönetici sohbetinde PRD-1001 için 5 adet hedef ve 5 adet stok üzerinden sıfır sipariş açıklandı. Boş istek HTTP 422 döndü. | Şekil 10, Ek D |
| UC-09 | Rol geçişi | Geçti. User → Admin → User geçişi yeni oturumlarda doğrulandı. Kendi rolünü düşürme ve standart yönetim talepleri reddedildi. | Ek D |
| UC-10 | Power BI yenilemesi | Geçti. 17 ürünün beş tahmin alanı eşleşti. 575 satış kalemi SQL–CSV eşleşti. PBIX’te yeni stok ve test ürünü görüldü. | Şekil 12–14, Ek D |

### 12.2. Satış bütünlüğü bulgusunun incelenmesi

Ahmet Yılmaz, alışveriş sepetinden PRD-1001 için üç adet satın aldı. 367 numaralı satış sonrasında stok 8’den 5’e düştü. Satın alma geçmişi 3 adet ve 1.350,00 TL gösterdi. Stok yetersizliği testinde ilk kalemi geçerli, ikinci kalemi yetersiz olan bir satın alma denendi. Ayrıca eski fiyatla ayrı bir olumsuz test uygulandı. Her iki ret sonrasında ürünün stoğu ve toplam satış sayısı başlangıç değerinde kaldı. [Şekil 8](#sekil-8)

### 12.3. Karar desteği, MAE ve veri mutabakatı

SQL ve CSV’de tamamlanmış 575 kalem kimlik, tarih, ürün, miktar, birim fiyat ve satır tutarı bazında karşılaştırıldı. SQL stok ve dönem satışlarından risk kuralları yeniden hesaplandı. CSV ve API’deki 17 ürün, günlük talep, kalan gün, tarih, risk ve öneride eşleşti. PRD-1001 için stok 5, kritik eşik 15, tahmini kalan süre 10,17 gün, risk Critical ve öneri 0 adetti. Satış 367 stok anlık görüntüsüne yansıdı. İşlem günü henüz tamamlanmadığı için dönem satışlarına eklenmedi. Power BI aynı CSV’lerle yenilendi. [Şekil 14](#sekil-14)

Geri testte 8 Haziran–7 Aralık 2026 arasındaki temsili SQL geçmişi kullanıldı. 10 Kasım–7 Aralık arasındaki 28 gün sırayla bir gün ileri tahmin edildi. Her tahminde yalnız önceki günler eğitimde yer aldı. Satışsız günler sıfır sayıldı. Örnek verideki 16 ürün × 28 gün üzerinden 448 mutlak hata eşit ağırlıkla ortalandı. İlk tahmin gününde tam altı aylık geçmiş bulunmadığından mevcut uzun pencere kuralı, 8 Haziran’da başlayan genişleyen pencereyle temsil edildi. Geçici QA ürünü geri teste alınmadı.

| Yöntem | Bir günlük MAE (adet/ürün-gün) |
| --- | --- |
| Mevcut geçmiş ortalaması, genişleyen pencere | 0,6822 |
| Son 28 tamamlanmış gün ortalaması | 0,6865 |
| Her gün sıfır satış tahmini | 0,5223 |

Sıfır tahmini bu seyrek, temsili veri kümesinde en düşük günlük MAE’yi verdi. Mevcut yöntemin ikmal kararına etkisi için birikimli tedarik ufku hatası ve stokta yok kalma gerçek işletme verisiyle ayrıca ölçülmelidir.

![Şekil 14 kanıt önizlemesi](kanitlar/sekil-14.png)

### 12.4. Kapsam boşlukları ve ileri kontroller

| Kontrol alanı | Önerilen doğrulama | Kabul ölçütü |
| --- | --- | --- |
| Arıza davranışı | İzole testte kontrollü veri yolu ve beklenmeyen hata durumlarını denetleme | Sözleşmeye uygun `503` ve `500`, Türkçe metin ve istemcide okunabilir durum |
| Eşzamanlı satış | Aynı SKU’da toplam istek miktarı stoktan fazla olan satışlar | Tamamlanan satışların miktarı eldeki adedi aşmaz, reddedilen işlem kısmi kayıt bırakmaz. |
| Takvim sınırı | Türkiye gece yarısı ve ay sonu yakınında satışlar | Stok hemen doğru, satış geçmişi ve günlük talep doğru yerel güne dahil olur. |
| Power BI görsel mutabakat | Güncel iki CSV ile prototip satışını panoya izleme | Stok kartı yeni miktarı, satış sayfası tamamlanmış gün koşulunu gösterir. |
| Pilot etki ve doğruluk | Gerçek ürün-gün verisiyle ileri doğrulama ve stok ölçümü | MAE, stokta yok kalma ve stok değeri aynı ürün kümesi ve süreyle raporlanır. |

## 13. Bilgi Güvenliği, KVKK ve Etik Değerlendirme

### 13.1. Bilgi güvenliği ve erişim sınırları

WinForms parola doğrulamasını `Users` tablosundaki özet üzerinden yapar. Uygulama rolü, ayrı yönetici formlarının açılması ve SQL hizmetinin yönetim işlemleri için `EnsureAdmin` çağırmasıyla uygulanır. Standart geçmiş oturumdaki kullanıcı kimliğine göre sorgulanır. Kullanıcı listesi yöneticiye ad, kullanıcı adı ve rolü gösterir, parola özeti yönetim raporuna taşınmaz. Parametreli SQL kullanımı veri alanlarının sorgu metninden ayrılmasını sağlar. Doğrudan SQL hesabının erişim yetkilerini veritabanı ve Windows yapılandırması belirler.

| Varlık | Prototipteki durum | Pilot veya üretim gereksinimi |
| --- | --- | --- |
| Parolalar | UTF-8 paroladan tuzsuz SHA-256 özeti üretilir. | Kullanıcı başına benzersiz tuz ve uygun maliyet parametreli parola türetme, örnek hesapların devre dışı bırakılması |
| SQL bağlantısı | Windows kimlik doğrulaması varsayılanı ve yerel sertifika güven ayarı kullanılır. | İşlem ve analitik için asgari yetkili ayrı hesaplar, sertifika doğrulaması, yapılandırma ve yedeklerin korunması |
| FastAPI | Loopback adresi, HTTP ve uygulama oturum belirtecinden bağımsız okuma | Ağ veya paylaşımlı kullanımda kimlik doğrulaması, rol kapsamı ve TLS |
| PBIX ve CSV | Ürün, stok, maliyet ve satış kalemleri yerel dosyada tutulur. | Dosya erişim grupları, sürüm, paylaşım, saklama süresi ve silme sorumluluğu |
| Yönetim işlemleri | Stok ve rol değişikliği uygulama hizmetiyle yapılır. | Kimin, ne zaman ve hangi gerekçeyle değişiklik yaptığının denetlenebilirliği |

Loopback servis erişimini aynı makineyle sınırlar, API çağrısına WinForms oturum rolü eklemez. WinForms’ta analiz ekranları yalnızca yöneticiye açıktır. Yerel API’ye erişebilen süreçler ürün bazlı sohbet yanıtındaki kritik eşiği okuyabilir. Kurum pilotunda servis erişimi için ayrıca kimlik doğrulama ve rol denetimi gerekir. Güvenli parola saklama açısından OWASP, hızlı SHA-256 yerine Argon2id gibi amaç için tasarlanmış ve tuz kullanan parola türetme yöntemlerini önerir. Mevcut kodda geçişin uygulandığına veya sistemin sızma testiyle doğrulandığına dair kanıt yoktur. [5] · [Yerel API erişim kapsamı](../ai-service/README.md#yerel-api-ve-winforms-oturumu)

### 13.2. Kişisel veri ve KVKK değerlendirmesi

Uygulama oturum açma ve işlem sahipliği için kullanıcı adı, ad soyad, rol ve parola özeti işler. Satış başlığındaki `UserId` satışın kullanıcıyla eşleştirilmesini sağlar. BI CSV şemasında kullanıcı kimliği, adı ve parola özeti bulunmaz. Satış kimliği ayrı tutulur. İlgili SQL kaynağına erişen bir kişi bu kimlik üzerinden kullanıcı ilişkisini yeniden kurabileceğinden dosyaların kişisel veri durumuna ilişkin değerlendirme paylaşım bağlamını da dikkate almalıdır. Birim maliyet ve risk verileri ayrıca ticari gizlilik açısından incelenmelidir.

| KVKK konusu | Gerçek işletme pilotunda ele alınacak karar |
| --- | --- |
| Genel ilkeler, md. 4 | İşlenen alanlar amacıyla ilişkili ve ölçülü tutulur. Saklama süreleri amaç ve yükümlülüklerle ilişkilendirilir. |
| İşleme şartı, md. 5 | Her veri işleme amacı için uygun hukuki sebebi veri sorumlusu belirler. |
| Silme, yok etme veya anonimleştirme, md. 7 | İşleme sebebi sona erdiğinde uygun yöntem, veri tabanını, rapor kopyalarını ve yedekleri kapsayan süreçle belirlenir. |
| Aydınlatma ve ilgili kişi hakları, md. 10–11 | İlgili kişiye amaç, yöntem, hukuki sebep ve aktarım bağlamı açıklanır. Başvurular için kayıtlı süreç tanımlanır. |
| Veri güvenliği, md. 12 | Yetkisiz erişim ve işleme riskine karşı teknik ve idari tedbirler, denetim ve olay yönetimi belirlenir. |

Gerçek veriyle kullanım veya panonun kurum dışına paylaşılması halinde veri sorumlusu, alıcı grupları ve ilgili mevzuat yükümlülükleri somut kurulum üzerinden değerlendirilmelidir. Akademik sunum için örnek hesaplar ve ticari sır içermeyen veri kullanılır. Ekran kanıtında parola veya parola özeti görünmemeli, gerçek hesap veya şirket verisi varsa paylaşım öncesi maskelenmelidir. Bu bölüm prototipin veri akışını ve pilot yükümlülüklerini inceler. Mevzuata uyum tespiti, gerçek işletme organizasyonu ve işleme amaçlarının ayrıca değerlendirilmesini gerektirir. [6] · [7]

### 13.3. Etik karar ilkeleri

Satış geçmişi, stokta bulundurulan ve satılabilen ürünlerle sınırlı bir gözlem sunar. Uzun süre bulunmayan ürünün hiç satmaması, ürüne talep olmadığı yönünde eksik bir sonuç doğurabilir. Sıfır talep tahminiyle sıfır öneri oluştuğunda yönetici ürünün yeni olup olmadığını, kesinti geçmişini ve fiilî talebi inceleyebilir. Benzer biçimde modellerin promosyona veya tedarik gecikmesine tepki vermesi için bu olayların kaydedilmesi gerekir.

Önerilerin nasıl hesaplandığının sohbet üzerinden gösterilmesi, yöneticinin gerekçeyi inceleyebilmesini sağlar. Pilot uygulamada hangi önerinin kabul edildiği, değiştirildiği veya ertelendiği ve karar gerekçesi kayda alınabilir. Bu kayıt iş gücü performansını otomatik puanlamak için kullanılmadan önce amaç ve gereklilik açısından incelenmelidir. Tedarik kararı üzerindeki sorumluluk, doğrulama ve onay adımları işletme sahibinde kalır.

## 14. Sistemin İşletmeye Sağladığı Katkılar

### 14.1. Prototipte gösterilen operasyonel katkılar

Stok azalışının satış başlığı ve satış kalemleriyle aynı SQL işlemi içinde tamamlanması, aynı uygulama üzerinden gerçekleşen satışlarda araya elle stok güncellemesi koyma ihtiyacını kaldırır. Olumsuz işlemde kalıcı stok değişimi oluşmadığı test kaydında görülmüştür. Böylece sistemdeki stokun hangi satışla değiştiğini incelemek daha kolay olur. Fiziksel kayıp, sayım hatası, iade ve işletme dışında yürüyen hareketler için ayrı kayıtlar ve kontrol süreçleri hâlâ gereklidir.

Güncel stok, satış hızı ve tedarik süresi bir arada sunulduğunda yönetici ürünleri değerlendirmek için farklı kaynaklardan elle bilgi toplama ihtiyacını azaltabilir. Tehlike listesinin sıralaması öncelik tanımlar, sohbet aynı sayılara dayalı gerekçe sunar ve Power BI kategori düzeyinde risk ile maliyet görünümü sağlar. Teknik test, bu aşamaların çalıştığını ve aynı kaynak anında tahminlerin eşleştiğini göstermiştir. İşlem süresindeki değişim veya sermaye tasarrufu gerçek işletmede ölçülmelidir.

### 14.2. Pilot göstergeleri ve karşılaştırma tasarımı

| Beklenen yönetsel katkı | Önerilen ölçü | Veri kaynağı ve yorum |
| --- | --- | --- |
| Stok kayıt doğruluğunun artması | Fark çıkan SKU ÷ sayılan SKU ve mutlak adet farkı | Aynı ürün kümesiyle fiziksel sayım ve sistem stok kaydı |
| Ürün bulunabilirliği | Stokta yok ürün-gün ÷ gözlenen ürün-gün | Günlük ürün anlık görüntüsü, aktif ürün listesi ve doğrulanmış kesinti kayıtları |
| İkmal önceliğinin hızlanması | Uyarıdan yönetici kararına geçen sürenin medyanı | Risk anı ve karar zaman damgası, açık sipariş kontrolü |
| Stokta bağlı sermaye | Dönem ortalama stok değeri ve kategori payı | Düzenli stok anlık görüntüsü ve ilgili dönemin maliyeti |
| Öneri kullanımının anlaşılması | Kabul, değişiklik ve erteleme oranları ile karar gerekçeleri | Ürün ve referans gününe bağlı yönetici karar kaydı |
| Tahmin kalitesi | Ürün ve ufuk bazında MAE, satışsız veya stoksuz dönem payı | Günlük gerçekleşen satış, stok varlığı ve kampanya kayıtları |
| İş akışı süresi | Satış kaydından stok görünümüne veya rapor yenilemesine kadar süre | İşlem zamanı, veri aktarımı ve yenileme kayıtları |

Pilotun başlangıç ve değerlendirme dönemlerinde gözlenen ürün kümesi ve süre karşılaştırılabilir tutulmalıdır. Kategori karması, kampanyalar, tedarik kesintileri ve stok politikası değişimleri ayrıca kaydedilirse sonuçların yorumlanması kolaylaşır. Kısa bir pilotta satışa yansımayan mevsimsel etkiler için güçlü bir nedensel sonuç kurulamaz. Göstergelerin aynı yönde hareket edeceği de varsayılmamalıdır. Örneğin stokta yok kalma azalırken stok değeri yükselebilir. Bu durumda hedef hizmet düzeyi ve sermaye bütçesi birlikte değerlendirilir.

### 14.3. İşletim maliyeti ve riskler

Maliyet kalemleri Windows istemcisi ve SQL işletimi, veri yedekleme, katalog ve tedarik süresi bakımı, kullanıcı eğitimi, fiziksel sayım ve BI paylaşımına ilişkin işletim kararlarıdır. Prototipte harici sohbet modeli kullanım bedeli yoktur. Saha ölçeğinde lisans ve paylaşım tercihi, gerçek işletme koşullarına göre belirlenmelidir. Otomatik sipariş bulunmadığı için öneri değerlendirme süresi devam eder. Temsili veri ve yerel çalışma kaydı üzerinden parasal geri dönüş veya belirli bir tasarruf oranı hesaplanmamıştır.

Başlıca işletim riskleri hatalı tedarik süresi, kaynağın örnek moda geçmesi, eski Power BI verisi ve satış ile gerçek talep arasındaki farktır. Yönetici öneriyi fiziksel stok, açık sipariş ve güncel tedarik koşuluyla doğrulayabilir. Operatör dışa aktarım tarihini ve `data_source` alanını kontrol ederek eski veya temsili veriyle karar alma olasılığını azaltabilir. Saha pilotunda bu kontrollerin kimin sorumluluğunda olduğu ve hangi sıklıkla yapılacağı tanımlanmalıdır.

## 15. Sonuç ve Öneriler

### 15.1. Araştırma sonuçları

Proje, küçük bir perakendecinin satış kaydını stok güncellemesine, ürün riskine ve yönetsel analize bağlayan bir prototip ortaya koymuştur. Test veritabanındaki başarılı ve başarısız satışlar, sınanan koşullarda stok ile satış kayıtlarının birlikte tamamlandığını veya geri alındığını göstermiştir. WinForms oturum akışı yönetici ve standart kullanıcı için ayrı işlevler sunar. Standart kullanıcı katalog, sepet ve kendi satın alma geçmişini kullanır. Stok Tahmini, Tehlike Listesi ve Stok Sohbeti yalnızca Yönetici Panelinde açılır. Bu rol ayrımının API ve dosya paylaşımı sınırları Bölüm 13’te açıklanmıştır.

Altı aylık tamamlanmış gün ortalaması, ürün riski ve önerinin yeniden hesaplanabilmesi için ortak bir temel sağlar. API ve BI dışa aktarımı aynı fonksiyonu kullandığında, aynı SQL verisi ve referans gününde test edilen 17 ürünün tahmini eşleşmiştir. Kritik stokta olup önerisi sıfır kalan ürün, riskin ayrı tetikleyicilerinin anlaşılması açısından açıklayıcıdır. Power BI’ın iki sayfası satış ve stok verisini farklı filtre bağlamlarında sunar. Bu kanıtlar tasarlanan teknik zinciri destekler. Gerçek işletmede tahmin kalitesi ve stok maliyetine etkisi saha pilotuyla değerlendirilebilir.

### 15.2. Geliştirme öncelikleri

1. **Pilot izleme.** Ürün-gün stoku, stokta yok kalma, teslimat ve yönetici öneri kararı kaydedilmelidir. Başlangıç ölçümü ile prototip kullanım dönemi aynı ürün kümesi üzerinde karşılaştırılmalıdır.
2. **Tarihsel veri.** Satış anındaki maliyet ve dönemsel stok görüntüleri eklenirse geçmiş brüt kâr tahmini ve stok devir hızı daha kapsamlı hesaplanabilir.
3. **Tedarik durumu.** Açık sipariş, beklenen teslim tarihi, gerçekleşen teslimat ve asgari sipariş miktarı kayıtları eklenirse ikmal önerisi eldeki stok kadar planlanan girişleri de dikkate alabilir.
4. **Model karşılaştırması.** Geçmiş satış yeterli olduğunda mevcut ortalama, kısa pencere ve uygun mevsimsel yöntemler zaman sıralı, ortak tahmin ufuklarında karşılaştırılmalıdır.
5. **Ortam güvenliği ve işletim.** Parola saklama, servis kimliği, SQL yetkileri, bağlantı güvenliği ve rapor paylaşımı gerçek kurulum bağlamında iyileştirilmeli; arıza, yedek geri yükleme ve eşzamanlı işlem kontrolleri tamamlanmalıdır.

Pilot kararı için en güçlü başlangıç, az sayıda temsilî SKU’nun stok doğruluğunu ve uyarıdan ikmal kararına kadar geçen süreyi ölçmektir. Bu kayıtlar doğrulanmış teknik özellikleri iş sonuçlarıyla ilişkilendirmeye ve daha gelişmiş tahmin ya da tedarik modülüne yatırım gerekip gerekmediğini değerlendirmeye olanak verir.

## Kaynakça

1. Hyndman, R. J. ve Athanasopoulos, G. (2021). *Forecasting: Principles and Practice* (3. baskı). OTexts. Bölüm 5, basit tahmin yöntemleri, tahmin doğruluğu ve zaman serisinde çapraz doğrulama. [Çevrimiçi bölüm](https://otexts.com/fpp3/toolbox.html)
2. Oracle. (t.y.). *Oracle Inventory User’s Guide, Release 12.2*. Planning and Replenishment, Reorder Point Planning. [Kılavuz](https://docs.oracle.com/cd/E26401_01/doc.122/e48820/T291651T292324.htm)
3. Odoo. (t.y.). *Reordering rules*. Inventory and MRP, SaaS 19.1 belgeleri. [Ürün belgeleri](https://www.odoo.com/documentation/saas-19.1/applications/inventory_and_mrp/inventory/management/products/reordering_rules.html)
4. Microsoft. (t.y.). *Understand star schema and the importance for Power BI*. Microsoft Learn. [Modelleme rehberi](https://learn.microsoft.com/en-us/power-bi/guidance/star-schema)
5. OWASP Foundation. (t.y.). *Password Storage Cheat Sheet*. OWASP Cheat Sheet Series. [Güvenlik rehberi](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
6. Türkiye Cumhuriyeti. (2016). *6698 sayılı Kişisel Verilerin Korunması Kanunu*. Resmî Gazete, 7 Nisan 2016, sayı 29677. Özellikle md. 4, 5, 7, 10, 11 ve 12. [Bakanlık mevzuat sayfası](https://www.aile.gov.tr/kvkk/mevzuat)
7. Kişisel Verileri Koruma Kurumu. (2017). *Kişisel Verilerin Silinmesi, Yok Edilmesi veya Anonim Hale Getirilmesi Hakkında Yönetmelik*. Resmî Gazete, 28 Ekim 2017, sayı 30224. [Kurum mevzuat sayfası](https://www.kvkk.gov.tr/Icerik/5441/KISISEL-VERILERIN-SILINMESI-YOK-EDILMESI-VEYA-ANONIM-HALE-GETIRILMESI-HAKKINDA-YONETMELIK)
8. Yönetim Bilişim Sistemleri Bölümü. (t.y.). *Bitirme Projesi Dersi – Proje Yönergesi*. Sağlanan `bitirme projesi.docx`, özellikle Bölüm 3, 5 ve 6.
9. StockPulse-AI. (2026). *Stok tahmin servisi ve sohbet kuralları*. [Servis kılavuzu](../ai-service/README.md) · [Stok sohbeti](../ai-service/app/chat_engine.py)
10. StockPulse-AI. (2026). *Sistem tasarımı, süreç ve değerlendirme kayıtları*. [AS-IS / TO-BE](is-surecleri-as-is-to-be.md) · [Use Case ve mimari](sistem-tasarimi-ve-use-case.md) · [ER ve veri sözlüğü](veritabani-modeli-ve-sozluk.md) · [Test kaydı](test-ve-degerlendirme.md)
11. StockPulse-AI. (2026). *Uygulama ve pano kaynakları*. [WinForms](../winforms-app/StockPulseApp/Program.cs) · [SQL şeması](../sql/01_schema.sql) · [FastAPI](../ai-service/app/main.py) · [Power BI ve DAX rehberi](../bi-dashboard/README.md)

## Ekler

### Ek A. Süreç diyagramları

Şekil 1’de satışın kaydedilmesi, ayrı stok güncellemesi, sayım ve ikmal kararı ile mevcut süreç varsayımı incelenir. Şekil 2 aynı akışın satış işlemi, geri alma dalı, tahmin ve yönetici kararı üzerinden nasıl yürütüldüğünü gösterir. Diyagramlar Bölüm 6’daki karar noktalarını destekler. [Mevcut Mermaid diyagramları](is-surecleri-as-is-to-be.md)

### Ek B. Use Case ve sistem mimarisi

Şekil 3’te WinForms, SQL Server, FastAPI, ortak tahmin hesabı ve Power BI arasındaki veri akışı yer alır. Şekil 4 `Admin` ve `User` ilişkilerini, UC-01–UC-10 kabul koşullarıyla birlikte okumaya imkân verir. [Mimari ve kullanım durumları](sistem-tasarimi-ve-use-case.md)

### Ek C. ER modeli, veri sözlüğü ve SQL

Şekil 5, StockPulseAI varlıklarını ve kardinalitelerini gösterir. Altı tablonun tüm sütunları NOT NULL, tüm birincil anahtarlar INT IDENTITY(1,1) biçimindedir. PK birincil anahtar, FK yabancı anahtar, UQ benzersizlik kısıtıdır.

#### Sütunlar ve kurallar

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

#### Bütünlük ve analitik alanlar

- `Username` ve `Sku` benzersizdir. Yabancı anahtarlar geçerli kayıt gerektirir. Şema `Products.CategoryId`, `Products.SupplierId`, `Sales.SaleDate`, `Sales.UserId`, `SaleItems.SaleId` ve `SaleItems.ProductId` üzerinde sorguları destekleyen indeksler tanımlar.
- WinForms aynı ürüne ait kalemleri stok güncellemesi için toplar. `StockQty >= toplam miktar` ve ürünün aktif olması koşulları stok düşümüyle aynı SQL komutunda denetlenir. Fiyat değişimi veya stok yetersizliği tüm satış işlemini geri alır. Başlık toplamı `SUM(Quantity × UnitPrice)` olarak uygulama işlemi içinde hesaplanır.
- Türkiye takvimine göre `observation_start` dahil, `as_of_date` hariç olmak üzere tamamlanmış altı aylık dönem kullanılır. `estimated_daily_demand`, `estimated_days_left`, `estimated_stockout_date`, `risk_level` ve `recommended_order_qty` AI ve BI tarafından hesaplanır. Sıfır talepte kalan gün ve tarih API'de `null`, CSV'de boş olur. Pasif ürünler tahmin veri kümesinde bulunur ve BI'da `is_active` ile filtrelenebilir.
- BI satış verisi kalem düzeyindedir. `total_sales_amount` tarihsel satış fiyatıyla, `estimated_gross_profit` güncel ürün maliyetiyle hesaplanır. Bu kâr, tahmini bir yönetim ölçüsüdür. Sipariş önerisi ve risk, analiz çıktısı olarak API ve CSV'de görünür.
- Kimlik doğrulama, örnek hesaplar dahil, mevcut tuzsuz SHA-256 özetleriyle uyumludur. Üretim için hesap başına rastgele tuz ve parola türetme algoritmasına geçiş [SQL güvenlik notunda](../sql/README.md#parola-saklama) açıklanır.

#### SQL’den örnek satırlar

Aşağıdaki altı tablo satırı 8 Aralık 2026 test veritabanından alınmıştır. Parola özeti maskelenmiştir. Ürün satırı satış sonrası stoğu gösterir. Satış zamanı UTC’dir.

| Tablo | Örnek satır |
| --- | --- |
| Users | UserId = 1, Username = admin, PasswordHash = [özet maskelendi], Role = Admin, FullName = Sistem Yöneticisi |
| Categories | CategoryId = 1, CategoryName = Bilgisayar Çevre Birimleri |
| Suppliers | SupplierId = 1, SupplierName = Anadolu Teknoloji Dağıtım, LeadTimeDays = 3 |
| Products | ProductId = 1, Sku = PRD-1001, ProductName = Kablosuz Optik Mouse, CategoryId = 1, SupplierId = 1, UnitPrice = 450.00, UnitCost = 260.00, StockQty = 5, CriticalStock = 15, IsActive = True |
| Sales | SaleId = 1, SaleDate = 2026-06-08 13:44:00, UserId = 2, TotalAmount = 6610.00 |
| SaleItems | SaleItemId = 1, SaleId = 1, ProductId = 5, Quantity = 1, UnitPrice = 160.00 |

### Ek D. Test, API ve demo kayıtları

**UC-01.** Admin ve User SQL oturumları, hatalı parola reddi, iki rolde çıkış ve standart kullanıcı menüsünde üç sekme.

**UC-02.** User kaydı ve yinelenen ad reddi.

**UC-03.** Aktif ürün, yönetici ve standart alan ayrımı.

**UC-04.** QA-1208 ürün kaydı ve 6 adet ikmal, stok 4 → 10.

**UC-05.** PRD-1001 stok 8 → 5, satış 367, 3 adet, 1.350,00 TL; stok ve fiyat hataları geri alındı.

**UC-06.** Satış 367 yönetici ve satis1 geçmişinde var; satis2 geçmişinde yok.

**UC-07.** Yönetici Panelinde 17 tahmin, 4 risk kaydı. Standart oturum, yönetici formu girişinde reddedildi.

**UC-09.** User → Admin → User; yeniden oturum, kendi rolünü düşürme ve standart yetki reddi.

**UC-08.** Yönetici Panelinde Türkçe sohbet. Geçerli istek HTTP 200, boş istek HTTP 422. PRD-1001 için 5 adet hedef ve 5 adet mevcut stok nedeniyle öneri 0.

**UC-10.** 17 ürünün tahmin çıktıları ve 575 dönem satış kalemi eşleşti. PBIX yenilendi. Sayfa 2’de PRD-1001 stoku 5, QA-1208 stoku 10.

**Geri test.** 448 ürün-günü. Genişleyen pencere MAE 0,6822, kısa pencere 0,6865, sıfır tahmini 0,5223 adet/ürün-gün.

[Çalıştırma kaydı](kanitlar/calistirma-kaydi.txt)

### Ek E. Canlı sistem ekran görüntüleri

Görüntüler 8 Aralık 2026’daki kabul testlerinden alınmıştır. Şekil 6–10 giriş, standart kullanıcı satın alma akışı ve yönetici analiz ekranlarının ilgili bölümlerini gösterir. Şekil 11 ve 14, ölçülen HTTP ve SQL doğrulama çıktılarının yerel görünümüdür. Şekil 12 ve 13, yenilenen Power BI Desktop kopyasından alınmıştır.

<a id="sekil-6"></a>

![Giriş ve Yönetici Paneli. Giriş formu ve genişletilmiş Ürün ve Stok tablosuyla yönetici paneli.](kanitlar/sekil-06.png)

**Şekil 6. Giriş ve Yönetici Paneli. Giriş formu ve genişletilmiş Ürün ve Stok tablosuyla yönetici paneli.**

<a id="sekil-7"></a>

![Ahmet Yılmaz’ın Ürün Kataloğu ve Alışveriş Sepeti. PRD-1001 için 3 adet, 1.350,00 TL.](kanitlar/sekil-07.png)

**Şekil 7. Ahmet Yılmaz’ın Ürün Kataloğu ve Alışveriş Sepeti. PRD-1001 için 3 adet, 1.350,00 TL.**

<a id="sekil-8"></a>

![PRD-1001 satış zinciri. Önce 8, sonra 5 adet stok. Satın Almalarım kaydı 367, 3 adet ve 1.350,00 TL.](kanitlar/sekil-08.png)

**Şekil 8. PRD-1001 satış zinciri. Önce 8, sonra 5 adet stok. Satın Almalarım kaydı 367, 3 adet ve 1.350,00 TL.**

<a id="sekil-9"></a>

![Yönetici Panelinde Stok Tahmini ve Tehlike Listesi. 17 tahmin ve 4 risk kaydı.](kanitlar/sekil-09.png)

**Şekil 9. Yönetici Panelinde Stok Tahmini ve Tehlike Listesi. 17 tahmin ve 4 risk kaydı.**

<a id="sekil-10"></a>

![Yönetici Panelinde Stok Sohbeti. Türkçe sorgu PRD-1001 için stok hedefini ve sıfır sipariş önerisini açıklar.](kanitlar/sekil-10.png)

**Şekil 10. Yönetici Panelinde Stok Sohbeti. Türkçe sorgu PRD-1001 için stok hedefini ve sıfır sipariş önerisini açıklar.**

<a id="sekil-11"></a>

![FastAPI sağlık yanıtları ve SQL kaynağı. 8000 sağlık kontrolü, 18008 yalıtılmış tahmin ve SQL kaydı.](kanitlar/sekil-11.png)

**Şekil 11. FastAPI sağlık yanıtları ve SQL kaynağı. 8000 sağlık kontrolü, 18008 yalıtılmış tahmin ve SQL kaydı.**

<a id="sekil-12"></a>

![Power BI Sayfa 1. Günlük satış çizgisi, aylık kategori matrisi ve üç satış, marj ve risk kartı.](kanitlar/sekil-12.png)

**Şekil 12. Power BI Sayfa 1. Günlük satış çizgisi, aylık kategori matrisi ve üç satış, marj ve risk kartı.**

<a id="sekil-13"></a>

![Power BI Sayfa 2. Dört stok ve tedarik kartı, risk dağılımı ve yenilenen ürün tablosu.](kanitlar/sekil-13.png)

**Şekil 13. Power BI Sayfa 2. Dört stok ve tedarik kartı, risk dağılımı ve yenilenen ürün tablosu.**

<a id="sekil-14"></a>

![SQL, FastAPI, CSV ve Power BI veri mutabakatı. 17 ürün, 575 dönem kalemi ve PRD-1001 örneği.](kanitlar/sekil-14.png)

**Şekil 14. SQL, FastAPI, CSV ve Power BI veri mutabakatı. 17 ürün, 575 dönem kalemi ve PRD-1001 örneği.**

### Ek F. Yönerge teslim izlenebilirliği

| Yönerge çıktısı | Rapor dayanağı | Proje kanıtı |
| --- | --- | --- |
| İşletme problemi ve gereksinimler | Bölüm 1–5 | İş süreçleri ve UC-01–UC-10 |
| Süreç, sistem tasarımı ve veri modeli | Bölüm 6–8 | AS-IS/TO-BE, Use Case, mimari, ER ve veri sözlüğü |
| Çalışan prototip ve ilişkisel veritabanı | Bölüm 8, 9 ve 12 | SQL, WinForms ve kayıtlı yerel kabul sonuçları |
| Veri analitiği ve karar desteği | Bölüm 10–11 | PBIX, DAX rehberi, CSV dışa aktarımı ve ortak tahmin kodu |
| Test, güvenlik ve yönetsel değerlendirme | Bölüm 12–15 | Test kaydı, pilot ölçüleri ve demo rehberi |
