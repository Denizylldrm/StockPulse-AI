using System.ComponentModel;
using StockPulseApp.Models;
using StockPulseApp.Services;

namespace StockPulseApp.Forms;

public partial class MainForm : Form
{
    private readonly UserSession _session;
    private readonly DatabaseService _dbService;
    private readonly ApiService _apiService;

    private List<ProductView> _allProducts = new();
    private readonly BindingList<CartItem> _cart = new();

    public bool IsLogoutRequested { get; private set; }

    public MainForm(UserSession session, DatabaseService dbService, ApiService apiService)
    {
        InitializeComponent();

        _session = session;
        _dbService = dbService;
        _apiService = apiService;

        Text = $"StockPulse AI - {_session.FullName} ({_session.Role})";
        lblUserInfo.Text = $"Kullanıcı: {_session.FullName} [{_session.Role}]";

        ConfigureGrids();
        BindEvents();
    }

    private void BindEvents()
    {
        Load += MainForm_Load;
        btnLogout.Click += (_, _) => { IsLogoutRequested = true; Close(); };

        // Sekme geçişinde AI verilerini otomatik yükle
        tabControlMain.SelectedIndexChanged += async (_, _) =>
        {
            if (tabControlMain.SelectedIndex == 2 && dgvForecasts.Rows.Count == 0)
                await LoadForecastsAsync();
            else if (tabControlMain.SelectedIndex == 3 && dgvDangerList.Rows.Count == 0)
                await LoadDangerListAsync();
        };

        // Ürün ve Stok
        txtProductSearch.TextChanged += (_, _) => FilterProducts();
        btnRefreshProducts.Click += (_, _) => LoadProducts();

        // Satış
        cmbSaleProduct.SelectedIndexChanged += (_, _) => UpdateSelectedProductPreview();
        nudQuantity.ValueChanged += (_, _) => UpdateSelectedProductPreview();
        btnAddToCart.Click += BtnAddToCart_Click;
        btnRemoveItem.Click += BtnRemoveItem_Click;
        btnClearCart.Click += (_, _) => { _cart.Clear(); UpdateCartTotal(); };
        btnCompleteSale.Click += BtnCompleteSale_Click;

        // Tahmin ve Tehlike Listesi
        btnRefreshForecasts.Click += async (_, _) => await LoadForecastsAsync();
        btnRefreshDanger.Click += async (_, _) => await LoadDangerListAsync();

        // Stok Sohbeti
        btnSendChat.Click += async (_, _) => await SendChatMessageAsync();
        txtChatInput.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SendChatMessageAsync();
            }
        };
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        LoadProducts();
        AppendChatLine("Sistem", "Stok durumu, talep, tükenme tarihi, tehlike listesi ve sipariş önerileri hakkında soru sorabilirsiniz.", Color.DimGray);
        await CheckApiHealthAsync();
    }

    // -------------------------------------------------------------------------
    // 1. ÜRÜN VE STOK
    // -------------------------------------------------------------------------
    private void LoadProducts()
    {
        try
        {
            _allProducts = _dbService.GetProducts(onlyActive: false);
            FilterProducts();

            cmbSaleProduct.DataSource = null;
            cmbSaleProduct.DataSource = _allProducts.Where(p => p.IsActive).ToList();
            cmbSaleProduct.DisplayMember = nameof(ProductView.ProductName);
            cmbSaleProduct.ValueMember = nameof(ProductView.ProductId);

            UpdateSelectedProductPreview();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ürünler yüklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FilterProducts()
    {
        string term = txtProductSearch.Text.Trim();
        dgvProducts.DataSource = string.IsNullOrWhiteSpace(term)
            ? _allProducts
            : _allProducts.Where(p =>
                p.Sku.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.ProductName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.CategoryName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    // -------------------------------------------------------------------------
    // 2. SATIŞ
    // -------------------------------------------------------------------------
    private void UpdateSelectedProductPreview()
    {
        if (cmbSaleProduct.SelectedItem is ProductView p)
        {
            int qty = (int)nudQuantity.Value;
            lblUnitPrice.Text = $"Birim Fiyat: {p.UnitPrice:N2} ₺ (Stok: {p.StockQty})";
            lblLineTotal.Text = $"Kalem Tutarı: {p.UnitPrice * qty:N2} ₺";
        }
        else
        {
            lblUnitPrice.Text = "Birim Fiyat: 0,00 ₺";
            lblLineTotal.Text = "Kalem Tutarı: 0,00 ₺";
        }
    }

    private void BtnAddToCart_Click(object? sender, EventArgs e)
    {
        if (cmbSaleProduct.SelectedItem is not ProductView p)
        {
            MessageBox.Show("Lütfen bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _cart.Add(new CartItem
        {
            ProductId = p.ProductId,
            Sku = p.Sku,
            ProductName = p.ProductName,
            Quantity = (int)nudQuantity.Value,
            UnitPrice = p.UnitPrice
        });

        nudQuantity.Value = 1;
        UpdateCartTotal();
    }

    private void BtnRemoveItem_Click(object? sender, EventArgs e)
    {
        if (dgvCart.CurrentRow?.DataBoundItem is CartItem item)
        {
            _cart.Remove(item);
            UpdateCartTotal();
        }
    }

    private void UpdateCartTotal()
    {
        lblSaleTotal.Text = $"Satış Toplamı: {_cart.Sum(i => i.LineTotal):N2} ₺";
    }

    private void BtnCompleteSale_Click(object? sender, EventArgs e)
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Sepetiniz boş. Önce ürün ekleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            int saleId = _dbService.CreateSale(_session.UserId, _cart.ToList());
            MessageBox.Show($"Satış #{saleId} başarıyla kaydedildi ve stoklar güncellendi.", "Satış Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _cart.Clear();
            UpdateCartTotal();
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Satış Gerçekleştirilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // -------------------------------------------------------------------------
    // 3. STOK TAHMİNİ & 4. TEHLİKE LİSTESİ
    // -------------------------------------------------------------------------
    private async Task CheckApiHealthAsync()
    {
        bool ok = await _apiService.CheckHealthAsync();
        lblApiStatus.Text = ok ? "API: Çevrimiçi" : "API: Bağlantı Yok (127.0.0.1:8000)";
        lblApiStatus.ForeColor = ok ? Color.ForestGreen : Color.DarkOrange;
    }

    private async Task LoadForecastsAsync()
    {
        lblForecastStatus.Text = "Yükleniyor...";
        try
        {
            var data = await _apiService.GetForecastsAsync();
            dgvForecasts.DataSource = data;
            lblForecastStatus.Text = data.Count == 0
                ? "Gösterilecek ürün tahmini bulunamadı."
                : $"Toplam {data.Count} ürün için tahmin yüklendi.";
            await CheckApiHealthAsync();
        }
        catch (Exception ex)
        {
            lblForecastStatus.Text = "Tahminler alınamadı.";
            MessageBox.Show(ex.Message, "API Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task LoadDangerListAsync()
    {
        lblDangerStatus.Text = "Yükleniyor...";
        try
        {
            var data = await _apiService.GetDangerListAsync();
            dgvDangerList.DataSource = data;
            lblDangerStatus.Text = data.Count == 0
                ? "Tehlike listesinde kritik veya uyarı düzeyinde ürün bulunmamaktadır."
                : $"{data.Count} ürün kritik veya uyarı düzeyinde.";
            await CheckApiHealthAsync();
        }
        catch (Exception ex)
        {
            lblDangerStatus.Text = "Tehlike listesi alınamadı.";
            MessageBox.Show(ex.Message, "API Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // -------------------------------------------------------------------------
    // 5. STOK SOHBETİ
    // -------------------------------------------------------------------------
    private async Task SendChatMessageAsync()
    {
        string question = txtChatInput.Text.Trim();
        if (string.IsNullOrEmpty(question))
        {
            MessageBox.Show("Lütfen boş olmayan bir soru yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnSendChat.Enabled = false;
        txtChatInput.Enabled = false;
        txtChatInput.Clear();

        AppendChatLine(_session.FullName, question, Color.Navy);

        try
        {
            string answer = await _apiService.SendChatAsync(question);
            AppendChatLine("StockPulse AI", answer, Color.DarkGreen);
        }
        catch (Exception ex)
        {
            AppendChatLine("Hata", ex.Message, Color.Firebrick);
        }
        finally
        {
            btnSendChat.Enabled = true;
            txtChatInput.Enabled = true;
            txtChatInput.Focus();
        }
    }

    private void AppendChatLine(string senderName, string message, Color headerColor)
    {
        rtbChatHistory.SelectionStart = rtbChatHistory.TextLength;
        rtbChatHistory.SelectionColor = headerColor;
        rtbChatHistory.SelectionFont = new Font(rtbChatHistory.Font, FontStyle.Bold);
        rtbChatHistory.AppendText($"[{DateTime.Now:HH:mm}] {senderName}: ");

        rtbChatHistory.SelectionColor = Color.Black;
        rtbChatHistory.SelectionFont = new Font(rtbChatHistory.Font, FontStyle.Regular);
        rtbChatHistory.AppendText(message + Environment.NewLine + Environment.NewLine);
        rtbChatHistory.ScrollToCaret();
    }

    // -------------------------------------------------------------------------
    // TABLO KOLON EŞLEŞTİRMELERİ
    // -------------------------------------------------------------------------
    private void ConfigureGrids()
    {
        dgvProducts.AutoGenerateColumns = false;
        dgvProducts.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "SKU", DataPropertyName = "Sku" },
            new DataGridViewTextBoxColumn { HeaderText = "Ürün Adı", DataPropertyName = "ProductName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn { HeaderText = "Kategori", DataPropertyName = "CategoryName" },
            new DataGridViewTextBoxColumn { HeaderText = "Tedarikçi", DataPropertyName = "SupplierName" },
            new DataGridViewTextBoxColumn { HeaderText = "Fiyat (₺)", DataPropertyName = "UnitPrice", DefaultCellStyle = { Format = "N2" } },
            new DataGridViewTextBoxColumn { HeaderText = "Maliyet (₺)", DataPropertyName = "UnitCost", DefaultCellStyle = { Format = "N2" } },
            new DataGridViewTextBoxColumn { HeaderText = "Stok", DataPropertyName = "StockQty" },
            new DataGridViewTextBoxColumn { HeaderText = "Kritik Eşik", DataPropertyName = "CriticalStock" },
            new DataGridViewCheckBoxColumn { HeaderText = "Aktif", DataPropertyName = "IsActive" }
        });

        dgvCart.AutoGenerateColumns = false;
        dgvCart.DataSource = _cart;
        dgvCart.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "SKU", DataPropertyName = "Sku" },
            new DataGridViewTextBoxColumn { HeaderText = "Ürün Adı", DataPropertyName = "ProductName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn { HeaderText = "Miktar", DataPropertyName = "Quantity" },
            new DataGridViewTextBoxColumn { HeaderText = "Birim Fiyat (₺)", DataPropertyName = "UnitPrice", DefaultCellStyle = { Format = "N2" } },
            new DataGridViewTextBoxColumn { HeaderText = "Kalem Tutarı (₺)", DataPropertyName = "LineTotal", DefaultCellStyle = { Format = "N2" } }
        });

        SetupForecastColumns(dgvForecasts, allowSort: true);
        SetupForecastColumns(dgvDangerList, allowSort: false);
    }

    private static void SetupForecastColumns(DataGridView grid, bool allowSort)
    {
        var sortMode = allowSort ? DataGridViewColumnSortMode.Automatic : DataGridViewColumnSortMode.NotSortable;
        grid.AutoGenerateColumns = false;
        grid.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "Ürün ID", DataPropertyName = "ProductId", SortMode = sortMode },
            new DataGridViewTextBoxColumn { HeaderText = "Ürün Adı", DataPropertyName = "ProductName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, SortMode = sortMode },
            new DataGridViewTextBoxColumn { HeaderText = "Günlük Talep", DataPropertyName = "EstimatedDailyDemand", SortMode = sortMode, DefaultCellStyle = { Format = "N2" } },
            new DataGridViewTextBoxColumn { HeaderText = "Kalan Gün", DataPropertyName = "DaysLeftDisplay", SortMode = sortMode },
            new DataGridViewTextBoxColumn { HeaderText = "Tükenme Tarihi", DataPropertyName = "StockoutDateDisplay", SortMode = sortMode },
            new DataGridViewTextBoxColumn { HeaderText = "Risk Düzeyi", DataPropertyName = "RiskLevel", SortMode = sortMode },
            new DataGridViewTextBoxColumn { HeaderText = "Önerilen Sipariş", DataPropertyName = "RecommendedOrderQty", SortMode = sortMode }
        });

        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].DataPropertyName != "RiskLevel")
                return;

            e.Value = e.Value?.ToString() switch
            {
                "Critical" => "Kritik",
                "Warning" => "Uyarı",
                "Safe" => "Güvenli",
                _ => e.Value
            };
        };
    }
}