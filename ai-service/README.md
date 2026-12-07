# StockPulse stok tahmin servisi

Python 3.11 veya üzerini kullanın. Projenin kök dizininden PowerShell ile kurulumu yapın.

```powershell
cd ai-service
python -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements.txt
Copy-Item .env.example .env
.\.venv\Scripts\python.exe -m uvicorn app.main:app --host 127.0.0.1 --port 8000
```

Servis `http://127.0.0.1:8000` adresinde çalışır. İstekleri `http://127.0.0.1:8000/docs` üzerinden deneyebilirsiniz.

## Veri kaynağı

Varsayılan bağlantı, ODBC Driver 18 ve Windows kimlik doğrulamasıyla `(local)\SQLEXPRESS` üzerindeki `StockPulseAI` veritabanını kullanır. Yerel örnekte sertifika zinciri doğrulaması varsayılan olarak kapalıdır. Başka bir sunucu için `SQL_*` ayarlarını güncelleyin ve güvenilir sertifika için `SQL_TRUST_SERVER_CERTIFICATE=no` kullanın. SQL kimlik doğrulaması için `SQL_TRUSTED_CONNECTION=false` ayarlayıp `SQL_USERNAME` ve `SQL_PASSWORD` değerlerini sağlayın. `USE_MOCK_DATA=true` ile servis örnek veriyle çalışır.

İşlem ortamında tanımlanan ayarlar `.env` değerlerinden önceliklidir. SQL kaynağına erişilemezse veya kaynakta ürün kaydı yoksa servis örnek veriye geçer. Etkin kaynak ve örnek veriye geçiş nedeni sunucu logunda görünür.

Günlük talep, Türkiye yerel takvimine göre altı ay önce başlayıp dün sona eren dönemin satışlarından hesaplanır. Satışsız günler ortalamaya dahildir. Yeni satışın stok etkisi sonraki istekte görünür. Satış adedi, yerel gün tamamlandığında talep geçmişine girer. Sipariş hedefi, günlük talebin `LeadTimeDays + 7` ile çarpılıp yukarı yuvarlanmasıdır. `CriticalStock` risk uyarısında kullanılır. Ürün bazında sıfır sipariş önerisi bu farkı stok, talep, hedef ve eşik değerleriyle açıklar. Genel sipariş önerisinde yalnızca pozitif miktarlar gösterilir.

## Yerel API ve WinForms oturumu

WinForms oturumu SQL Server üzerinden doğrulanır. FastAPI istekleri kullanıcı kimliği, oturum belirteci veya rol taşımaz. API hesaplama ve okuma yapar ve yerel MVP'de `127.0.0.1` adresine bağlanır. Aynı makineden API'ye erişebilen süreçler bu çıktıları görebilir. WinForms, Stok Tahmini, Tehlike Listesi ve Stok Sohbeti ekranlarını yalnızca Yönetici Panelinde sunar. Ürüne özel sıfır sipariş açıklaması kritik eşiği içerebilir. Ağ erişimi açılan bir kurulumda API kimlik doğrulaması, rol denetimi ve TLS gerekir.

`/health` API işleminin çalıştığını gösterir. Satıştan tahmine entegrasyon kontrolünde servis logundaki `SQL Server` kaynağını ve BI dışa aktarımındaki `data_source=sql` değerini doğrulayın. WinForms, AI servisi ve BI betiği aynı `SQL_SERVER` ve `SQL_DATABASE` değerlerine bağlanmalıdır.

## Uç noktalar

| Yöntem ve yol | Yanıt |
| --- | --- |
| `GET /health` | Servis durumu |
| `GET /api/v1/forecasts` | Tüm ürünlerin stok tahmini |
| `GET /api/v1/forecasts/danger-list` | Kritik ve uyarı düzeyindeki ürünler |
| `POST /api/v1/chat` | Stok sorusuna Türkçe yanıt |

SQL örnek veri setiyle sohbet isteği

```json
{"message": "PRD-1001 ne zaman tükenir, kaç adet sipariş etmeliyim?"}
```

Demo modunda aynı soruyu `CAY-002` SKU koduyla sorabilirsiniz.
