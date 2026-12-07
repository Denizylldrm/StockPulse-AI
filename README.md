# StockPulse-AI

StockPulse-AI, ürün ve stok takibini, satış kaydını ve satış verisine dayalı talep tahminini bir araya getirir. Tedarik süresini hesaba katarak tükenme riski olan ürünleri ve önerilen sipariş miktarlarını gösterir. Proje, MS SQL Server veri modelini, C# WinForms masaüstü istemcisini, Python FastAPI servisini ve Power BI panosunu kapsar.

## Klasör yapısı

| Klasör | İçerik |
| --- | --- |
| [`ai-service/`](ai-service/README.md) | Stok tahmini, tehlike listesi ve Türkçe stok sohbeti sunan FastAPI servisi |
| [`sql/`](sql/README.md) | MS SQL Server şeması ve örnek veri betiklerinin konumu |
| [`winforms-app/`](winforms-app/README.md) | Masaüstü ekranları ve servis entegrasyonu |
| [`bi-dashboard/`](bi-dashboard/README.md) | Power BI panosu için KPI hedefleri |
| [`docs/`](docs/is-surecleri-as-is-to-be.md) | İşletme ve süreç analizi, sistem gereksinimleri ve veritabanı tasarımı |

## Stok tahmin servisini başlatma

Python 3.11 veya üzerini kullanın. Örnek veriyle başlatmak için proje kökünde PowerShell açın ve aşağıdaki komutları çalıştırın.

```powershell
cd ai-service
python -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements.txt
$env:USE_MOCK_DATA = 'true'
.\.venv\Scripts\python.exe -m uvicorn app.main:app --host 127.0.0.1 --port 8000
```

Servis durumunu [sağlık uç noktasından](http://127.0.0.1:8000/health) kontrol edin. İstekleri [etkileşimli API belgelerinde](http://127.0.0.1:8000/docs) deneyebilirsiniz.

MS SQL Server ile çalıştırmak için Microsoft ODBC Driver for SQL Server sürücüsünü kurun, `USE_MOCK_DATA=false` kullanın ve `SQL_*` bağlantı ayarlarını yapılandırın. PowerShell oturumunda tanımlı ortam değişkenleri `.env` değerlerinden önce gelir. Bağlantı ayrıntıları [servis README’sinde](ai-service/README.md) yer alır.
