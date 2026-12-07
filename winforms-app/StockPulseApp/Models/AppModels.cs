using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace StockPulseApp.Models
{
    public class UserSession
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool IsAdmin => Role == "Admin";
        public bool HasApplicationAccess => IsAdmin || Role == "User";
    }

    public record LookupItem(int Id, string Name);

    public record NewProduct(string Sku, string Name, int CategoryId, int SupplierId,
        decimal UnitPrice, decimal UnitCost, int StockQty, int CriticalStock);

    public record SaleReportRow(int SaleId, DateTime SaleDate, string Seller, long Quantity, decimal TotalAmount);

    public record UserManagementRow(int UserId, string Username, string FullName, string Role);

    public class RestockItem
    {
        public int ProductId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal LineTotal => Quantity * UnitCost;
    }

    public class ProductView
    {
        public int ProductId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal? UnitCost { get; set; }
        public int StockQty { get; set; }
        public int? CriticalStock { get; set; }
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
        public required int ProductId { get; set; }
        [JsonPropertyName("product_name")]
        public required string ProductName { get; set; }
        [JsonPropertyName("estimated_daily_demand")]
        public required double EstimatedDailyDemand { get; set; }
        [JsonPropertyName("estimated_stockout_date")]
        public required DateOnly? EstimatedStockoutDate { get; set; }
        [JsonPropertyName("estimated_days_left")]
        public required double? EstimatedDaysLeft { get; set; }
        [JsonPropertyName("recommended_order_qty")]
        public required int RecommendedOrderQty { get; set; }
        [JsonPropertyName("risk_level")]
        public required string RiskLevel { get; set; }
    }

    public class HealthResponse
    {
        [JsonPropertyName("status")]
        public required string Status { get; set; }
    }
    
    public class ChatRequest
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
    }

    public class ChatResponse
    {
        [JsonPropertyName("answer")]
        public required string Answer { get; set; }
    }

    public class ApiErrorResponse
    {
        [JsonPropertyName("detail")]
        public required string Detail { get; set; }
    }
}
