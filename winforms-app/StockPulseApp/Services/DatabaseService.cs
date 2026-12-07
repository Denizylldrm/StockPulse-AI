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
        _connectionString = connectionString ?? new SqlConnectionStringBuilder
        {
            DataSource = Environment.GetEnvironmentVariable("SQL_SERVER") ?? @"(local)\SQLEXPRESS",
            InitialCatalog = Environment.GetEnvironmentVariable("SQL_DATABASE") ?? "StockPulseAI",
            IntegratedSecurity = true,
            TrustServerCertificate = true
        }.ConnectionString;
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

    /// <summary>
    /// Yeni standart kullanıcı (Role = 'User') kaydı oluşturur.
    /// </summary>
    public void RegisterUser(string fullName, string username, string password)
    {
        string cleanFullName = (fullName ?? string.Empty).Trim();
        string cleanUsername = (username ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(cleanFullName))
            throw new InvalidOperationException("Ad soyad alanı boş bırakılamaz.");

        if (cleanFullName.Length > 150)
            throw new InvalidOperationException("Ad soyad en fazla 150 karakter olabilir.");

        if (cleanUsername.Length < 3 || cleanUsername.Length > 100)
            throw new InvalidOperationException("Kullanıcı adı 3 ile 100 karakter arasında olmalıdır.");

        if (cleanUsername.Any(char.IsWhiteSpace))
            throw new InvalidOperationException("Kullanıcı adı boşluk içeremez.");

        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            throw new InvalidOperationException("Parola en az 6 karakter olmalıdır.");

        string passwordHash = ComputeSha256(password);

        const string sql = @"
            INSERT INTO dbo.Users (Username, PasswordHash, Role, FullName)
            VALUES (@Username, @PasswordHash, N'User', @FullName);";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Username", cleanUsername);
        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
        cmd.Parameters.AddWithValue("@FullName", cleanFullName);

        conn.Open();
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Bu kullanıcı adı zaten kullanılıyor. Lütfen başka bir kullanıcı adı seçin.", ex);
        }
    }

    public List<ProductView> GetProducts(int userId, bool onlyActive = false)
    {
        var list = new List<ProductView>();

        string sql = @"
            SELECT
                p.ProductId, p.Sku, p.ProductName,
                c.CategoryName, s.SupplierName,
                p.UnitPrice,
                CASE WHEN u.Role COLLATE Latin1_General_100_BIN2 = N'Admin' THEN p.UnitCost END,
                p.StockQty,
                CASE WHEN u.Role COLLATE Latin1_General_100_BIN2 = N'Admin' THEN p.CriticalStock END,
                p.IsActive
            FROM dbo.Products p
            INNER JOIN dbo.Categories c ON c.CategoryId = p.CategoryId
            INNER JOIN dbo.Suppliers  s ON s.SupplierId = p.SupplierId
            INNER JOIN dbo.Users u ON u.UserId = @UserId AND u.Role COLLATE Latin1_General_100_BIN2 IN (N'Admin', N'User')
            " + (onlyActive ? "WHERE p.IsActive = 1 " : "") + @"
            ORDER BY p.ProductId;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserId", userId);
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
                UnitCost = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                StockQty = reader.GetInt32(7),
                CriticalStock = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                IsActive = reader.GetBoolean(9)
            });
        }

        return list;
    }

    public (List<LookupItem> Categories, List<LookupItem> Suppliers) GetProductLookups(int userId)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        EnsureAdmin(conn, userId);

        return (
            ReadLookup(conn, "SELECT CategoryId, CategoryName FROM dbo.Categories ORDER BY CategoryName;"),
            ReadLookup(conn, "SELECT SupplierId, SupplierName FROM dbo.Suppliers ORDER BY SupplierName;"));
    }

    private static List<LookupItem> ReadLookup(SqlConnection conn, string sql)
    {
        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        var items = new List<LookupItem>();
        while (reader.Read())
            items.Add(new LookupItem(reader.GetInt32(0), reader.GetString(1)));
        return items;
    }

    public void CreateProduct(int userId, NewProduct product)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        EnsureAdmin(conn, userId);

        const string sql = @"
            INSERT INTO dbo.Products
                (Sku, ProductName, CategoryId, SupplierId, UnitPrice, UnitCost, StockQty, CriticalStock, IsActive)
            VALUES (@Sku, @Name, @CategoryId, @SupplierId, @UnitPrice, @UnitCost, @StockQty, @CriticalStock, 1);";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Sku", product.Sku);
        cmd.Parameters.AddWithValue("@Name", product.Name);
        cmd.Parameters.AddWithValue("@CategoryId", product.CategoryId);
        cmd.Parameters.AddWithValue("@SupplierId", product.SupplierId);
        cmd.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
        cmd.Parameters.AddWithValue("@UnitCost", product.UnitCost);
        cmd.Parameters.AddWithValue("@StockQty", product.StockQty);
        cmd.Parameters.AddWithValue("@CriticalStock", product.CriticalStock);

        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Bu SKU ile kayıtlı bir ürün zaten var.", ex);
        }
    }

    public List<SaleReportRow> GetSalesReport(int userId)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        EnsureAdmin(conn, userId);

        const string sql = @"
            SELECT s.SaleId, s.SaleDate, u.FullName, SUM(CAST(i.Quantity AS bigint)), s.TotalAmount
            FROM dbo.Sales s
            INNER JOIN dbo.Users u ON u.UserId = s.UserId
            INNER JOIN dbo.SaleItems i ON i.SaleId = s.SaleId
            GROUP BY s.SaleId, s.SaleDate, u.FullName, s.TotalAmount
            ORDER BY s.SaleDate DESC, s.SaleId DESC;";
        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        var report = new List<SaleReportRow>();
        while (reader.Read())
        {
            var saleDate = DateTime.SpecifyKind(reader.GetDateTime(1), DateTimeKind.Utc);
            report.Add(new SaleReportRow(reader.GetInt32(0), saleDate.ToLocalTime(),
                reader.GetString(2), reader.GetInt64(3), reader.GetDecimal(4)));
        }
        return report;
    }

    /// <summary>
    /// Yalnızca oturumdaki kullanıcının kendi yaptığı satın almaları döndürür.
    /// </summary>
    public List<SaleReportRow> GetUserSales(int userId)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        const string sql = @"
            SELECT s.SaleId, s.SaleDate, u.FullName, SUM(CAST(i.Quantity AS bigint)), s.TotalAmount
            FROM dbo.Sales s
            INNER JOIN dbo.Users u ON u.UserId = s.UserId
            INNER JOIN dbo.SaleItems i ON i.SaleId = s.SaleId
            WHERE s.UserId = @UserId
            GROUP BY s.SaleId, s.SaleDate, u.FullName, s.TotalAmount
            ORDER BY s.SaleDate DESC, s.SaleId DESC;";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserId", userId);
        using var reader = cmd.ExecuteReader();
        var report = new List<SaleReportRow>();
        while (reader.Read())
        {
            var saleDate = DateTime.SpecifyKind(reader.GetDateTime(1), DateTimeKind.Utc);
            report.Add(new SaleReportRow(reader.GetInt32(0), saleDate.ToLocalTime(),
                reader.GetString(2), reader.GetInt64(3), reader.GetDecimal(4)));
        }
        return report;
    }

    private static void EnsureAdmin(SqlConnection conn, int userId, SqlTransaction? tx = null)
    {
        using var cmd = new SqlCommand(
            "SELECT Role FROM dbo.Users WHERE UserId = @UserId;", conn, tx);
        cmd.Parameters.AddWithValue("@UserId", userId);
        if (cmd.ExecuteScalar() is not "Admin")
            throw new InvalidOperationException("Bu işlem için yönetici yetkisi gerekir.");
    }

    /// <summary>
    /// Yönetici tarafından maliyet fiyatından alınan ürünleri atomik olarak mevcut stoklara ekler.
    /// </summary>
    public void RestockProducts(int adminUserId, List<RestockItem> items)
    {
        if (items == null || items.Count == 0)
            throw new InvalidOperationException("Stok yenilemek için listeye en az bir ürün eklemelisiniz.");

        if (items.Any(i => i.Quantity <= 0))
            throw new InvalidOperationException("Tüm yenileme miktarları sıfırdan büyük olmalıdır.");

        var groupedQuantities = items
            .GroupBy(i => i.ProductId)
            .OrderBy(g => g.Key)
            .Select(g => new
            {
                ProductId = g.Key,
                ProductName = g.First().ProductName,
                TotalQty = g.Sum(x => (long)x.Quantity)
            })
            .ToList();

        if (groupedQuantities.Any(g => g.TotalQty > int.MaxValue))
            throw new InvalidOperationException("Tek işlemde eklenebilecek stok miktarı sınırı aşıldı.");

        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            EnsureAdmin(conn, adminUserId, tx);

            const string updateStockSql = @"
                UPDATE dbo.Products
                SET StockQty = StockQty + @Qty
                WHERE ProductId = @ProductId;";

            foreach (var req in groupedQuantities)
            {
                using var cmd = new SqlCommand(updateStockSql, conn, tx);
                cmd.Parameters.AddWithValue("@ProductId", req.ProductId);
                cmd.Parameters.AddWithValue("@Qty", (int)req.TotalQty);

                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException($"'{req.ProductName}' ürünü bulunamadı. Stok yenileme işlemi geri alındı.");
            }

            tx.Commit();
        }
        catch (SqlException ex) when (ex.Number == 8115)
        {
            if (tx.Connection is not null)
                tx.Rollback();
            throw new InvalidOperationException("Stok miktarı izin verilen üst sınırı aşıyor. İşlem geri alındı.", ex);
        }
        catch
        {
            if (tx.Connection is not null)
                tx.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Kayıtlı kullanıcıları parola özeti olmadan yönetici görünümü için döndürür.
    /// </summary>
    public List<UserManagementRow> GetUsers(int adminUserId)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        EnsureAdmin(conn, adminUserId);

        const string sql = @"
            SELECT UserId, Username, FullName, Role
            FROM dbo.Users
            ORDER BY CASE WHEN Role COLLATE Latin1_General_100_BIN2 = N'Admin' THEN 0 ELSE 1 END, UserId;";

        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        var users = new List<UserManagementRow>();
        while (reader.Read())
        {
            users.Add(new UserManagementRow(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3)));
        }
        return users;
    }

    /// <summary>
    /// Seçili kullanıcının rolünü 'Admin' veya 'User' olarak günceller.
    /// </summary>
    public void UpdateUserRole(int adminUserId, int targetUserId, string newRole)
    {
        if (newRole is not ("Admin" or "User"))
            throw new InvalidOperationException("Geçersiz rol değeri. Yalnızca 'Admin' veya 'User' atanabilir.");

        if (adminUserId == targetUserId && newRole != "Admin")
            throw new InvalidOperationException("Kendi yönetici yetkinizi kaldıramazsınız.");

        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        EnsureAdmin(conn, adminUserId);

        const string sql = @"
            UPDATE dbo.Users
            SET Role = @Role
            WHERE UserId = @TargetUserId;";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Role", newRole);
        cmd.Parameters.AddWithValue("@TargetUserId", targetUserId);

        if (cmd.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Güncellenecek kullanıcı bulunamadı.");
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
                TotalQty = g.Sum(x => (long)x.Quantity)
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
                OUTPUT INSERTED.UnitPrice
                WHERE ProductId = @ProductId AND IsActive = 1 AND StockQty >= @Qty;";

            var currentPrices = new Dictionary<int, decimal>();
            foreach (var req in groupedQuantities)
            {
                using var stockCmd = new SqlCommand(updateStockSql, conn, tx);
                stockCmd.Parameters.AddWithValue("@ProductId", req.ProductId);
                stockCmd.Parameters.AddWithValue("@Qty", req.TotalQty);

                if (stockCmd.ExecuteScalar() is not decimal currentPrice)
                {
                    throw new InvalidOperationException(
                        $"'{req.ProductName}' satışa kapalı veya stoğu yetersiz (istenen toplam: {req.TotalQty} adet). Satış işlemi geri alındı.");
                }
                currentPrices.Add(req.ProductId, currentPrice);
            }

            if (items.Any(item => item.UnitPrice != currentPrices[item.ProductId]))
                throw new InvalidOperationException("Sepetteki bir ürünün fiyatı değişti. Ürünü sepetten çıkarıp güncel fiyatıyla yeniden ekleyin.");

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
            if (tx.Connection is not null)
                tx.Rollback();
            throw;
        }
    }
}
