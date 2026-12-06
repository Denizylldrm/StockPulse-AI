using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using StockPulseApp.Models;

namespace StockPulseApp.Services;
public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string? connectionString = null)
    {
        _connectionString = connectionString
            ?? @"Server=(local)\SQLEXPRESS;Database=StockPulseAI;Integrated Security=True;TrustServerCertificate=True;";
    }

    public static string ComputeSha256(string input)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public UserSession? Authenticate(string username, string password)
    {
        string passwordHash = ComputeSha256(password);

        const string sql = @"
            SELECT UserId, Username, Role, FullName
            FROM dbo.Users
            WHERE Username = @Username AND PasswordHash = @PasswordHash;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Username", username.Trim());
        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return new UserSession
        {
            UserId = reader.GetInt32(0),
            UserName = reader.GetString(1),
            Role = reader.GetString(2),
            FullName = reader.GetString(3)
        };
    }

    public List<ProductView> GetProducts(bool onlyActive = false)
    {
        var list = new List<ProductView>();

        string sql = @"
            SELECT
                p.ProductId, p.Sku, p.ProductName,
                c.CategoryName, s.SupplierName,
                p.UnitPrice, p.UnitCost,
                p.StockQty, p.CriticalStock, p.IsActive
            FROM dbo.Products p
            INNER JOIN dbo.Categories c ON c.CategoryId = p.CategoryId
            INNER JOIN dbo.Suppliers  s ON s.SupplierId = p.SupplierId
            " + (onlyActive ? "WHERE p.IsActive = 1 " : "") + @"
            ORDER BY p.ProductId;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new ProductView
            {
                ProductId = reader.GetInt32(0),
                Sku = reader.GetString(1),
                ProductName = reader.GetString(2),
                CategoryName = reader.GetString(3),
                SupplierName = reader.GetString(4),
                UnitPrice = reader.GetDecimal(5),
                UnitCost = reader.GetDecimal(6),
                StockQty = reader.GetInt32(7),
                CriticalStock = reader.GetInt32(8),
                IsActive = reader.GetBoolean(9)
            });
        }

        return list;
    }

    /// <summary>
    /// Aynı ürüne ait kalemlerin miktarlarını toplar, her ürünün stoğunu
    /// StockQty >= toplam miktar koşuluyla atomik olarak düşer.
    /// Herhangi bir üründe stok yetersizse tüm işlemi geri alır.
    /// </summary>
    public int CreateSale(int userId, List<CartItem> items)
    {
        if (items == null || items.Count == 0)
            throw new InvalidOperationException("Satış yapmak için sepete en az bir ürün eklemelisiniz.");

        if (items.Any(i => i.Quantity <= 0))
            throw new InvalidOperationException("Tüm ürün miktarları sıfırdan büyük olmalıdır.");

        // Aynı ürüne ait kalemlerin miktarlarını ProductId bazında topla
        var groupedQuantities = items
            .GroupBy(i => i.ProductId)
            .OrderBy(g => g.Key)
            .Select(g => new
            {
                ProductId = g.Key,
                ProductName = g.First().ProductName,
                TotalQty = g.Sum(x => x.Quantity)
            })
            .ToList();

        decimal totalAmount = items.Sum(i => i.Quantity * i.UnitPrice);

        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            // 1. Stokları atomik olarak kontrol et ve düş
            const string updateStockSql = @"
                UPDATE dbo.Products
                SET StockQty = StockQty - @Qty
                WHERE ProductId = @ProductId AND StockQty >= @Qty;";

            foreach (var req in groupedQuantities)
            {
                using var stockCmd = new SqlCommand(updateStockSql, conn, tx);
                stockCmd.Parameters.AddWithValue("@ProductId", req.ProductId);
                stockCmd.Parameters.AddWithValue("@Qty", req.TotalQty);

                int affected = stockCmd.ExecuteNonQuery();
                if (affected == 0)
                {
                    throw new InvalidOperationException(
                        $"'{req.ProductName}' ürünü için stok yetersiz (istenen toplam: {req.TotalQty} adet). Satış işlemi geri alındı.");
                }
            }

            // 2. Satış başlığını UTC tarihle ekle
            const string insertSaleSql = @"
                INSERT INTO dbo.Sales (SaleDate, UserId, TotalAmount)
                OUTPUT INSERTED.SaleId
                VALUES (SYSUTCDATETIME(), @UserId, @TotalAmount);";

            int saleId;
            using (var saleCmd = new SqlCommand(insertSaleSql, conn, tx))
            {
                saleCmd.Parameters.AddWithValue("@UserId", userId);
                saleCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                saleId = Convert.ToInt32(saleCmd.ExecuteScalar());
            }

            // 3. Satış kalemlerini ekle
            const string insertItemSql = @"
                INSERT INTO dbo.SaleItems (SaleId, ProductId, Quantity, UnitPrice)
                VALUES (@SaleId, @ProductId, @Quantity, @UnitPrice);";

            foreach (var item in items)
            {
                using var itemCmd = new SqlCommand(insertItemSql, conn, tx);
                itemCmd.Parameters.AddWithValue("@SaleId", saleId);
                itemCmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                itemCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                itemCmd.ExecuteNonQuery();
            }

            tx.Commit();
            return saleId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}

