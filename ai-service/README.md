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

Varsayılan bağlantı, ODBC Driver 18 ve Windows kimlik doğrulamasıyla `DENIZ\SQLEXPRESS` üzerindeki `StockPulseAI` veritabanını kullanır. Bu yerel örnek için sertifika zinciri doğrulaması varsayılan olarak kapalıdır. Farklı bir sunucu için `.env` dosyasındaki `SQL_*` alanlarını güncelleyin ve güvenilir sertifika kullanıyorsanız `SQL_TRUST_SERVER_CERTIFICATE=no` ayarlayın. SQL kullanıcı adı ve parolasıyla bağlanmak için `SQL_TRUSTED_CONNECTION=false` yapıp `SQL_USERNAME` ve `SQL_PASSWORD` alanlarını doldurun. `USE_MOCK_DATA=true` ile servis SQL bağlantısı kurmadan örnek veriyle çalışır.

İşlem ortamında tanımlanan ayarlar `.env` değerlerinden önceliklidir. SQL kaynağına erişilemezse veya kaynakta ürün kaydı yoksa servis örnek veriye geçer. Etkin kaynak ve örnek veriye geçiş nedeni sunucu logunda görünür.

Günlük talep, Türkiye yerel takvimine göre altı ay önce başlayıp dün sona eren dönemin satışlarından hesaplanır. Satışsız günler ortalamaya dahildir. Sipariş önerisi, tedarik süresini ve izleyen yedi günü kapsar.

## Uç noktalar

| Yöntem ve yol | Yanıt |
| --- | --- |
| `GET /health` | Servis durumu |
| `GET /api/v1/forecasts` | Tüm ürünlerin stok tahmini |
| `GET /api/v1/forecasts/danger-list` | Kritik ve uyarı düzeyindeki ürünler |
| `POST /api/v1/chat` | Stok sorusuna Türkçe yanıt |

Örnek sohbet isteği

```json
{"message": "Siyah Çay ne zaman tükenir, kaç adet sipariş etmeliyim?"}
```
