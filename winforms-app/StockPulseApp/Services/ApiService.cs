using System.Net.Http.Json;
using System.Text.Json;
using StockPulseApp.Models;

namespace StockPulseApp.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public ApiService(string baseUrl = "http://127.0.0.1:8000/")
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(15)
            };
        }

        public async Task<bool> CheckHealthAsync()
        {
            try
            {
                var result = await SendAndReadAsync<HealthResponse>(() => _http.GetAsync("health"));
                return result.Status == "ok";
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        public async Task<List<ForecastItem>> GetForecastsAsync()
        {
            return await GetForecastListAsync("api/v1/forecasts");
        }

        public async Task<List<ForecastItem>> GetDangerListAsync()
        {
            return await GetForecastListAsync("api/v1/forecasts/danger-list");
        }

        private async Task<List<ForecastItem>> GetForecastListAsync(string path)
        {
            var result = await SendAndReadAsync<List<ForecastItem>>(() => _http.GetAsync(path));
            if (result.Any(item => item is null || item.ProductName is null ||
                item.EstimatedDailyDemand < 0 || !double.IsFinite(item.EstimatedDailyDemand) ||
                (item.EstimatedDaysLeft is double days && (days < 0 || !double.IsFinite(days))) ||
                item.RecommendedOrderQty < 0 || item.RiskLevel is not ("Critical" or "Warning" or "Safe")))
                throw new InvalidOperationException("Yapay zekâ servisinden geçersiz tahmin verisi alındı.");

            return result;
        }

        public async Task<string> SendChatAsync(string message)
        {
            string trimmed = message?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(trimmed))
                throw new InvalidOperationException("Lütfen boş olmayan bir soru yazın.");

            var payload = new ChatRequest { Message = trimmed };
            var result = await SendAndReadAsync<ChatResponse>(
                () => _http.PostAsJsonAsync("api/v1/chat", payload));

            return result.Answer ?? throw new InvalidOperationException("Yapay zekâ servisinden geçerli bir yanıt alınamadı.");
        }

        private async Task<T> SendAndReadAsync<T>(Func<Task<HttpResponseMessage>> requestFunc) where T : class
        {
            try
            {
                using var response = await requestFunc();
                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new InvalidOperationException(ExtractErrorDetail(body, (int)response.StatusCode));

                return JsonSerializer.Deserialize<T>(body)
                    ?? throw new JsonException();
            }
            catch (HttpRequestException)
            {
                throw new InvalidOperationException(
                    $"Yapay zekâ servisine ulaşılamıyor. Servisi {_http.BaseAddress} adresinde başlatıp tekrar deneyin.");
            }
            catch (TaskCanceledException)
            {
                throw new InvalidOperationException("Yapay zekâ servisi zamanında yanıt vermedi. Tekrar deneyin.");
            }
            catch (JsonException)
            {
                throw new InvalidOperationException("Yapay zekâ servisinden geçerli bir yanıt alınamadı.");
            }
        }

        private static string ExtractErrorDetail(string body, int statusCode)
        {
            try
            {
                var err = JsonSerializer.Deserialize<ApiErrorResponse>(body);
                if (!string.IsNullOrWhiteSpace(err?.Detail))
                    return $"Servis hatası ({statusCode}): {err.Detail}";
            }
            catch (JsonException)
            {
                // JSON parse edilemezse varsayılan Türkçe mesaja düş
            }

            return statusCode switch
            {
                422 => "Geçersiz istek gönderildi (422). Lütfen giriş alanlarını kontrol edin.",
                503 => "Veri kaynağına şu anda erişilemiyor (503).",
                500 => "Sunucuda beklenmeyen bir hata oluştu (500).",
                _ => $"Servis beklenmeyen bir durum döndürdü (HTTP {statusCode})."
            };
        }
    }
}
