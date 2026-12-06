using System.Net.Http.Json;
using System.Text.Json;
using StockPulseApp.Models;

namespace StockPulseApp.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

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
                using var res = await _http.GetAsync("health");
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<ForecastItem>> GetForecastsAsync()
        {
            return await SendAndReadAsync<List<ForecastItem>>(
                () => _http.GetAsync("api/v1/forecasts")) ?? new List<ForecastItem>();
        }

        public async Task<List<ForecastItem>> GetDangerListAsync()
        {
            return await SendAndReadAsync<List<ForecastItem>>(
                () => _http.GetAsync("api/v1/forecasts/danger-list")) ?? new List<ForecastItem>();
        }

        public async Task<string> SendChatAsync(string message)
        {
            string trimmed = message?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(trimmed))
                throw new InvalidOperationException("Lütfen boş olmayan bir soru yazın.");

            var payload = new ChatRequest { Message = trimmed };
            var result = await SendAndReadAsync<ChatResponse>(
                () => _http.PostAsJsonAsync("api/v1/chat", payload));

            return result?.Answer ?? "Servisten yanıt alınamadı.";
        }

        private async Task<T?> SendAndReadAsync<T>(Func<Task<HttpResponseMessage>> requestFunc)
        {
            HttpResponseMessage response;
            try
            {
                response = await requestFunc();
            }
            catch (HttpRequestException)
            {
                throw new InvalidOperationException(
                    "Yapay zekâ servisine (http://127.0.0.1:8000) ulaşılamıyor. Python FastAPI servisinin çalıştığından emin olun.");
            }
            catch (TaskCanceledException)
            {
                throw new InvalidOperationException("Yapay zekâ servisi zaman aşımına uğradı.");
            }

            using (response)
            {
                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    string detail = ExtractErrorDetail(body, (int)response.StatusCode);
                    throw new InvalidOperationException(detail);
                }

                return JsonSerializer.Deserialize<T>(body, JsonOptions);
            }
        }

        private static string ExtractErrorDetail(string body, int statusCode)
        {
            try
            {
                var err = JsonSerializer.Deserialize<ApiErrorResponse>(body, JsonOptions);
                if (err?.Detail != null)
                {
                    string text = err.Detail.ToString() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(text))
                        return $"Servis hatası ({statusCode}): {text}";
                }
            }
            catch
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
