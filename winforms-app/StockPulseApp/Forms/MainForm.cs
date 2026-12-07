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
    private readonly ToolTip _toolTip;
    private int _inventoryVersion;

    public bool IsLogoutRequested { get; private set; }

    public MainForm(UserSession session, DatabaseService dbService, ApiService apiService)
    {
        if (!session.HasApplicationAccess)
            throw new UnauthorizedAccessException("Hesabınıza geçerli bir rol atanmadı.");

        InitializeComponent();

        _session = session;
        _dbService = dbService;
        _apiService = apiService;
        _toolTip = new ToolTip(components ??= new Container());

        string roleName = _session.IsAdmin ? "Yönetici" : "Satış";
        Text = $"StockPulse AI - {_session.FullName} ({roleName})";
        lblUserInfo.Text = $"{_session.FullName} ({roleName})";

        // Uygulama erişimi olan iki rol de tüm sekmeleri kullanabilir.
        btnAddProduct.Visible = btnAddProduct.Enabled = _session.IsAdmin;
        btnSalesReport.Visible = btnSalesReport.Enabled = _session.IsAdmin;

        ConfigureGrids();
        cmbSaleProduct.DisplayMember = nameof(ProductView.ProductName);
        cmbSaleProduct.ValueMember = nameof(ProductView.ProductId);
        BindEvents();
    }

    private void BindEvents()
    {
        Load += MainForm_Load;
        btnLogout.Click += (_, _) => { IsLogoutRequested = true; Close(); };

        // Sekme geçişinde AI verilerini otomatik yükle
        tabControlMain.SelectedIndexChanged += async (_, _) =>
        {
            if (tabControlMain.SelectedTab == tabPage3)
                await LoadForecastsAsync();
            else if (tabControlMain.SelectedTab == tabPage4)
                await LoadDangerListAsync();
        };

        // Ürün ve Stok
        txtProductSearch.TextChanged += (_, _) => FilterProducts();
        btnRefreshProducts.Click += (_, _) => LoadProducts();
        btnAddProduct.Click += (_, _) => AddProduct();
        btnSalesReport.Click += (_, _) => ShowSalesReport();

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
        AppendChatLine("Sistem", "Genel özet için stok durumu, satış hızı, tükenme tarihi veya tehlike listesi yazabilirsiniz. Belirli bir ürün için ürün adını ya da SKU kodunu kullanın.", Color.DimGray);
        bool online = await _apiService.CheckHealthAsync();
        if (!IsDisposed && lblApiStatus.Text == "API: Kontrol ediliyor…")
            SetApiStatus(online, online ? null : "Yapay zekâ servisini 127.0.0.1:8000 adresinde başlatıp tekrar deneyin.");
    }

    // -------------------------------------------------------------------------
    // 1. ÜRÜN VE STOK
    // -------------------------------------------------------------------------
    private void LoadProducts()
    {
        try
        {
            _allProducts = _dbService.GetProducts(_session.UserId);
            FilterProducts();

            int? selectedId = (cmbSaleProduct.SelectedItem as ProductView)?.ProductId;
            cmbSaleProduct.DataSource = _allProducts.Where(p => p.IsActive).ToList();
            if (selectedId.HasValue && _allProducts.Any(p => p.ProductId == selectedId && p.IsActive))
                cmbSaleProduct.SelectedValue = selectedId.Value;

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

    private void AddProduct()
    {
        if (!RequireAdminAccess("Ürün Ekle", "Ürün eklemek için yönetici yetkisi gerekir."))
            return;

        try
        {
            var (categories, suppliers) = _dbService.GetProductLookups(_session.UserId);
            if (categories.Count == 0 || suppliers.Count == 0)
            {
                MessageBox.Show("Ürün eklemek için en az bir kategori ve tedarikçi kaydı gerekir.", "Ürün Ekle");
                return;
            }

            using var dialog = new Form
            {
                Text = "Ürün Ekle", StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimizeBox = false, MaximizeBox = false
            };
            var fields = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Padding = new Padding(12) };
            dialog.Controls.Add(fields);

            var sku = new TextBox { MaxLength = 50, Width = 230 };
            var name = new TextBox { MaxLength = 150, Width = 230 };
            var category = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 230,
                DisplayMember = nameof(LookupItem.Name), DataSource = categories };
            var supplier = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 230,
                DisplayMember = nameof(LookupItem.Name), DataSource = suppliers };
            const decimal maxPrice = 9999999999999999.99m;
            var price = new NumericUpDown { Maximum = maxPrice, DecimalPlaces = 2, Width = 230 };
            var cost = new NumericUpDown { Maximum = maxPrice, DecimalPlaces = 2, Width = 230 };
            var stock = new NumericUpDown { Maximum = int.MaxValue, Width = 230 };
            var critical = new NumericUpDown { Maximum = int.MaxValue, Width = 230 };
            (string Title, Control Input)[] inputs =
            {
                ("SKU", sku), ("Ürün adı", name), ("Kategori", category), ("Tedarikçi", supplier),
                ("Satış fiyatı (₺)", price), ("Birim maliyet (₺)", cost), ("Mevcut stok", stock), ("Kritik stok eşiği", critical)
            };
            foreach (var (title, input) in inputs)
            {
                fields.Controls.Add(new Label { Text = title, AutoSize = true, Anchor = AnchorStyles.Left });
                fields.Controls.Add(input);
            }

            var save = new Button { Text = "Kaydet", Anchor = AnchorStyles.Right };
            fields.Controls.Add(save, 1, inputs.Length);
            dialog.AcceptButton = save;
            save.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(sku.Text) || string.IsNullOrWhiteSpace(name.Text))
                {
                    MessageBox.Show(dialog, "SKU ve ürün adını girin.", "Eksik Bilgi");
                    return;
                }

                var product = new NewProduct(sku.Text.Trim(), name.Text.Trim(),
                    ((LookupItem)category.SelectedItem!).Id, ((LookupItem)supplier.SelectedItem!).Id,
                    decimal.Round(price.Value, 2), decimal.Round(cost.Value, 2), (int)stock.Value, (int)critical.Value);
                try
                {
                    _dbService.CreateProduct(_session.UserId, product);
                    dialog.DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(dialog, ex.Message, "Ürün Kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                _inventoryVersion++;
                txtProductSearch.Clear();
                LoadProducts();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ürün Ekleme Açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ShowSalesReport()
    {
        if (!RequireAdminAccess("Satış Raporu", "Satış raporunu görüntülemek için yönetici yetkisi gerekir."))
            return;

        try
        {
            var sales = _dbService.GetSalesReport(_session.UserId);
            using var dialog = new Form { Text = "Satış Raporu", StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(680, 370), MinimizeBox = false };
            var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false };
            grid.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "Satış No", DataPropertyName = nameof(SaleReportRow.SaleId) },
                new DataGridViewTextBoxColumn { HeaderText = "Tarih", DataPropertyName = nameof(SaleReportRow.SaleDate),
                    Width = 145, DefaultCellStyle = { Format = "g" } },
                new DataGridViewTextBoxColumn { HeaderText = "Satışı Yapan", DataPropertyName = nameof(SaleReportRow.Seller),
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Adet", DataPropertyName = nameof(SaleReportRow.Quantity) },
                new DataGridViewTextBoxColumn { HeaderText = "Tutar (₺)", DataPropertyName = nameof(SaleReportRow.TotalAmount),
                    DefaultCellStyle = { Format = "N2" } });
            grid.DataSource = sales;
            dialog.Controls.Add(grid);
            dialog.Controls.Add(new Label { Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.MiddleLeft,
                Text = sales.Count == 0 ? "Satış kaydı bulunamadı."
                    : $"Satış sayısı: {sales.Count:N0}   Toplam adet: {sales.Sum(s => s.Quantity):N0}   Toplam tutar: {sales.Sum(s => s.TotalAmount):N2} ₺" });
            dialog.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Satış Raporu Açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private bool RequireAdminAccess(string title, string message)
    {
        if (_session.IsAdmin)
            return true;

        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    // -------------------------------------------------------------------------
    // 2. SATIŞ
    // -------------------------------------------------------------------------
    private void UpdateSelectedProductPreview()
    {
        if (cmbSaleProduct.SelectedItem is ProductView p)
        {
            int qty = (int)nudQuantity.Value;
            lblUnitPrice.Text = $"Fiyat: {p.UnitPrice:N2} ₺\nStok: {p.StockQty}";
            lblLineTotal.Text = $"Tutar: {p.UnitPrice * qty:N2} ₺";
        }
        else
        {
            lblUnitPrice.Text = "Fiyat: 0,00 ₺";
            lblLineTotal.Text = "Tutar: 0,00 ₺";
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
            _inventoryVersion++;
            _cart.Clear();
            UpdateCartTotal();
            LoadProducts();
            MessageBox.Show($"Satış #{saleId} başarıyla kaydedildi ve stoklar güncellendi.", "Satış Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Satış Gerçekleştirilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            LoadProducts();
        }
    }

    // -------------------------------------------------------------------------
    // 3. STOK TAHMİNİ & 4. TEHLİKE LİSTESİ
    // -------------------------------------------------------------------------
    private void SetApiStatus(bool online, string? detail = null)
    {
        lblApiStatus.Text = online ? "API: Çevrimiçi" : "API: Servis sorunu";
        lblApiStatus.ForeColor = online ? Color.ForestGreen : Color.DarkOrange;
        _toolTip.SetToolTip(lblApiStatus, detail);
    }

    private Task LoadForecastsAsync() => LoadAnalysisAsync(tabPage3, dgvForecasts, btnRefreshForecasts,
        lblForecastStatus, _apiService.GetForecastsAsync, "Ürün tahmini bulunamadı.", "{0} ürün için tahmin yüklendi.");

    private Task LoadDangerListAsync() => LoadAnalysisAsync(tabPage4, dgvDangerList, btnRefreshDanger,
        lblDangerStatus, _apiService.GetDangerListAsync, "Kritik veya riskli ürün yok.", "{0} ürün kritik veya uyarı düzeyinde.");

    private async Task LoadAnalysisAsync(TabPage tab, DataGridView grid, Button refresh, Label status,
        Func<Task<List<ForecastItem>>> getRows, string emptyMessage, string countMessage)
    {
        if (!refresh.Enabled)
            return;

        refresh.Enabled = false;
        status.Text = "Yükleniyor…";
        _toolTip.SetToolTip(status, null);
        try
        {
            while (true)
            {
                int version = _inventoryVersion;
                var data = await getRows();
                if (IsDisposed)
                    return;
                if (version == _inventoryVersion)
                {
                    grid.DataSource = data;
                    status.Text = data.Count == 0 ? emptyMessage : string.Format(countMessage, data.Count);
                    SetApiStatus(true);
                    return;
                }
                if (tabControlMain.SelectedTab != tab)
                    return;
            }
        }
        catch (InvalidOperationException ex)
        {
            if (!IsDisposed)
            {
                grid.DataSource = null;
                status.Text = "Veri alınamadı. Tekrar yenileyin.";
                _toolTip.SetToolTip(status, ex.Message);
                SetApiStatus(false, ex.Message);
            }
        }
        finally
        {
            if (!IsDisposed)
                refresh.Enabled = true;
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
            if (!IsDisposed)
            {
                AppendChatLine("StockPulse AI", answer, Color.DarkGreen);
                SetApiStatus(true);
            }
        }
        catch (InvalidOperationException ex)
        {
            if (!IsDisposed)
            {
                AppendChatLine("Sistem", ex.Message, Color.Firebrick);
                txtChatInput.Text = question;
                SetApiStatus(false, ex.Message);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                btnSendChat.Enabled = true;
                txtChatInput.Enabled = true;
                if (tabControlMain.SelectedTab == tabPage5)
                    txtChatInput.Focus();
            }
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
        dgvProducts.ReadOnly = true;
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dgvProducts.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "SKU", DataPropertyName = "Sku" },
            new DataGridViewTextBoxColumn { HeaderText = "Ürün Adı", DataPropertyName = "ProductName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn { HeaderText = "Kategori", DataPropertyName = "CategoryName" },
            new DataGridViewTextBoxColumn { HeaderText = "Tedarikçi", DataPropertyName = "SupplierName" },
            new DataGridViewTextBoxColumn { HeaderText = "Fiyat (₺)", DataPropertyName = "UnitPrice", DefaultCellStyle = { Format = "N2" } },
            new DataGridViewTextBoxColumn { HeaderText = "Stok", DataPropertyName = "StockQty" },
            new DataGridViewTextBoxColumn { HeaderText = "Kritik Eşik", DataPropertyName = "CriticalStock" },
            new DataGridViewCheckBoxColumn { HeaderText = "Aktif", DataPropertyName = "IsActive" }
        });

        if (_session.IsAdmin)
        {
            dgvProducts.Columns.Insert(5, new DataGridViewTextBoxColumn
            {
                HeaderText = "Maliyet (₺)",
                DataPropertyName = nameof(ProductView.UnitCost),
                DefaultCellStyle = { Format = "N2" }
            });
        }

        dgvCart.AutoGenerateColumns = false;
        dgvCart.AllowUserToAddRows = false;
        dgvCart.AllowUserToDeleteRows = false;
        dgvCart.DataSource = _cart;
        dgvCart.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "SKU", DataPropertyName = "Sku" },
            new DataGridViewTextBoxColumn { HeaderText = "Ürün Adı", DataPropertyName = "ProductName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn { HeaderText = "Miktar", DataPropertyName = "Quantity" },
            new DataGridViewTextBoxColumn { HeaderText = "Birim Fiyat (₺)", DataPropertyName = "UnitPrice", DefaultCellStyle = { Format = "N2" } },
            new DataGridViewTextBoxColumn { HeaderText = "Kalem Tutarı (₺)", DataPropertyName = "LineTotal", DefaultCellStyle = { Format = "N2" } }
        });

        SetupForecastColumns(dgvForecasts);
        SetupForecastColumns(dgvDangerList);
    }

    private static void SetupForecastColumns(DataGridView grid)
    {
        grid.AutoGenerateColumns = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "Ürün ID", DataPropertyName = nameof(ForecastItem.ProductId) },
            new DataGridViewTextBoxColumn { HeaderText = "Ürün Adı", DataPropertyName = nameof(ForecastItem.ProductName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn { HeaderText = "Günlük Talep", DataPropertyName = nameof(ForecastItem.EstimatedDailyDemand), DefaultCellStyle = { Format = "N2" } },
            new DataGridViewTextBoxColumn { HeaderText = "Kalan Gün", DataPropertyName = nameof(ForecastItem.EstimatedDaysLeft), DefaultCellStyle = { Format = "N1", NullValue = "—" } },
            new DataGridViewTextBoxColumn { HeaderText = "Tükenme Tarihi", DataPropertyName = nameof(ForecastItem.EstimatedStockoutDate), DefaultCellStyle = { Format = "dd.MM.yyyy", NullValue = "—" } },
            new DataGridViewTextBoxColumn { HeaderText = "Risk Düzeyi", DataPropertyName = nameof(ForecastItem.RiskLevel) },
            new DataGridViewTextBoxColumn { HeaderText = "Önerilen Sipariş", DataPropertyName = nameof(ForecastItem.RecommendedOrderQty) }
        });

        foreach (DataGridViewColumn column in grid.Columns)
            column.SortMode = DataGridViewColumnSortMode.NotSortable;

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
