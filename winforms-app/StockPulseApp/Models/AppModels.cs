using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace StockPulseApp.Models
{
    public class UserSession
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // Admin veya User
        public string FullName { get; set; } = string.Empty;
    }

    public class ProductView
    {
        public int ProductId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal UnitCost { get; set; }
        public int StockQty { get; set; }
        public int CriticalStock { get; set; }
        public bool IsActive { get; set; }
    }

    public class CartItem
    {
        public int ProductId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } 
        public decimal LineTotal => Quantity * UnitPrice;

    }

    public class ForecastItem
    {
        [JsonPropertyName("product_id")]
        public int ProductId { get; set; }
        [JsonPropertyName("product_name")]
        public string ProductName { get; set; } = string.Empty;
        [JsonPropertyName("estimated_daily_demand")]
        public decimal EstimateDailyDemand { get; set; }
        [JsonPropertyName("estimated_stockout_date")]
        public string? EstimateStockoutDate { get; set; }
        [JsonPropertyName("estimated_days_left")]
        public decimal? EstimatedDaysLeft { get; set; }
        [JsonPropertyName("recommended_order_qty")]
        public int RecommendedOrderQty { get; set; }
        [JsonPropertyName("risk_level")]
        public string RiskLevel { get; set; } = string.Empty;

        //talep sıfırsa kalan gün ve tarih için "-" göster
        public string DaysLeftDisplay => EstimatedDaysLeft.HasValue ? EstimatedDaysLeft.Value.ToString("N1") : "-";

        public string StockoutDateDisplay => string.IsNullOrWhiteSpace(EstimateStockoutDate) ? "-" : EstimateStockoutDate;

    }
    
    public class ChatRequest
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
    }

    public class ChatResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;
    }

    public class ApiErrorResponse
    {
        [JsonPropertyName("detail")]
        public object? Detail {  get; set; }
    }
}
