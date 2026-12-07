using System.ComponentModel;
using StockPulseApp.Models;
using StockPulseApp.Services;

namespace StockPulseApp.Forms;

/// <summary>
/// Standart kullanıcı panelini ve yöneticiler için satış kaydı ekranını sunar.
/// </summary>
public partial class UserPanelForm : Form
{
    private readonly UserSession _session;
    private readonly DatabaseService _dbService;

    private List<ProductView> _activeProducts = new();
    private readonly BindingList<CartItem> _cart = new();
    private readonly Button[] _navButtons;

    public bool IsLogoutRequested { get; private set; }

    public UserPanelForm(UserSession session, DatabaseService dbService)
    {
        if (!session.HasApplicationAccess)
            throw new UnauthorizedAccessException("Hesabınıza geçerli bir rol atanmadı.");

        InitializeComponent();

        _session = session;
        _dbService = dbService;
        _navButtons = new[] { btnNavCatalog, btnNavCart, btnNavOrders };

        Text = $"StockPulse AI — Kullanıcı Paneli ({_session.FullName})";
        lblUserInfo.Text = $"{_session.FullName} (Kullanıcı)";

        if (_session.IsAdmin)
        {
            Text = $"StockPulse AI — Satış Kaydı ({_session.FullName})";
            lblUserInfo.Text = $"{_session.FullName} (Yönetici)";
            lblSidebarSection.Text = "SATIŞ MENÜSÜ";
            lblSidebarFooter.Visible = false;
            btnLogout.Text = "Kapat";
            btnNavOrders.Text = "Satışlarım";
            lblOrdersTitle.Text = "Satış Geçmişim";
            btnCompletePurchase.Text = "Satışı Kaydet";
        }

        UiTheme.HideTabHeaders(tabControlUser);
        UiTheme.StyleSidebarButtons(_navButtons, btnNavCatalog, UiTheme.UserActive);

        ConfigureGrids();
        cmbCartProduct.DisplayMember = nameof(ProductView.ProductName);
        cmbCartProduct.ValueMember = nameof(ProductView.ProductId);

        BindEvents();
    }

    private void BindEvents()
    {
        Load += (_, _) =>
        {
            LoadCatalog();
            LoadMyOrders();
        };

        btnLogout.Click += (_, _) => { IsLogoutRequested = !_session.IsAdmin; Close(); };

        // Sol menü navigasyonu
        btnNavCatalog.Click += (_, _) => SwitchSection(tabCatalog, btnNavCatalog);
        btnNavCart.Click += (_, _) => SwitchSection(tabCart, btnNavCart);
        btnNavOrders.Click += (_, _) =>
        {
            SwitchSection(tabOrders, btnNavOrders);
            LoadMyOrders();
        };

        // Katalog
        txtCatalogSearch.TextChanged += (_, _) => FilterCatalog();
        btnRefreshCatalog.Click += (_, _) => LoadCatalog();
        btnQuickAddToCart.Click += BtnQuickAddToCart_Click;

        // Sepet / Satın Alma
        cmbCartProduct.SelectedIndexChanged += (_, _) => UpdateSelectedProductPreview();
        nudCartQuantity.ValueChanged += (_, _) => UpdateSelectedProductPreview();
        btnAddToCart.Click += BtnAddToCart_Click;
        btnRemoveItem.Click += BtnRemoveItem_Click;
        btnClearCart.Click += (_, _) => { _cart.Clear(); UpdateCartSummary(); };
        btnCompletePurchase.Click += BtnCompletePurchase_Click;

        // Siparişlerim
        btnRefreshOrders.Click += (_, _) => LoadMyOrders();
    }

    private void SwitchSection(TabPage page, Button navButton)
    {
        tabControlUser.SelectedTab = page;
        UiTheme.StyleSidebarButtons(_navButtons, navButton, UiTheme.UserActive);
    }

    private void LoadCatalog()
    {
        try
        {
            _activeProducts = _dbService.GetProducts(_session.UserId, onlyActive: true);
            FilterCatalog();

            int? selectedId = (cmbCartProduct.SelectedItem as ProductView)?.ProductId;
            cmbCartProduct.DataSource = _activeProducts.Where(p => p.StockQty > 0).ToList();
            if (selectedId.HasValue && _activeProducts.Any(p => p.ProductId == selectedId && p.StockQty > 0))
                cmbCartProduct.SelectedValue = selectedId.Value;

            UpdateSelectedProductPreview();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Ürün kataloğu yüklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FilterCatalog()
    {
        string term = txtCatalogSearch.Text.Trim();
        dgvCatalog.DataSource = string.IsNullOrWhiteSpace(term)
            ? _activeProducts
            : _activeProducts.Where(p =>
                p.Sku.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.ProductName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.CategoryName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private void BtnQuickAddToCart_Click(object? sender, EventArgs e)
    {
        if (dgvCatalog.CurrentRow?.DataBoundItem is not ProductView product)
        {
            MessageBox.Show(this, "Lütfen katalogdan bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (product.StockQty <= 0)
        {
            MessageBox.Show(this, $"'{product.ProductName}' şu anda stokta bulunmuyor.", "Stok Yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int qty = (int)nudCatalogQty.Value;
        AddProductToCart(product, qty);
        nudCatalogQty.Value = 1;

        MessageBox.Show(
            this,
            $"'{product.ProductName}' ({qty} adet) sepetinize eklendi.",
            "Sepete Eklendi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void UpdateSelectedProductPreview()
    {
        if (cmbCartProduct.SelectedItem is ProductView p)
        {
            int qty = (int)nudCartQuantity.Value;
            lblCartUnitPrice.Text = $"Birim Fiyat: {p.UnitPrice:N2} ₺\r\nMevcut Stok: {p.StockQty:N0} adet";
            lblCartLineTotal.Text = $"Kalem Tutarı:\r\n{p.UnitPrice * qty:N2} ₺";
        }
        else
        {
            lblCartUnitPrice.Text = "Birim Fiyat: 0,00 ₺\r\nMevcut Stok: 0 adet";
            lblCartLineTotal.Text = "Kalem Tutarı:\r\n0,00 ₺";
        }
    }

    private void BtnAddToCart_Click(object? sender, EventArgs e)
    {
        if (cmbCartProduct.SelectedItem is not ProductView p)
        {
            MessageBox.Show(this, "Lütfen bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        AddProductToCart(p, (int)nudCartQuantity.Value);
        nudCartQuantity.Value = 1;
    }

    private void AddProductToCart(ProductView product, int quantity)
    {
        _cart.Add(new CartItem
        {
            ProductId = product.ProductId,
            Sku = product.Sku,
            ProductName = product.ProductName,
            Quantity = quantity,
            UnitPrice = product.UnitPrice
        });

        UpdateCartSummary();
    }

    private void BtnRemoveItem_Click(object? sender, EventArgs e)
    {
        if (dgvCart.CurrentRow?.DataBoundItem is CartItem item)
        {
            _cart.Remove(item);
            UpdateCartSummary();
        }
    }

    private void UpdateCartSummary()
    {
        lblCartTotal.Text = $"Sepet Toplamı: {_cart.Sum(i => i.LineTotal):N2} ₺";
        btnNavCart.Text = _cart.Count > 0 ? $"Alışveriş Sepeti ({_cart.Count})" : "Alışveriş Sepeti";
    }

    private void BtnCompletePurchase_Click(object? sender, EventArgs e)
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show(this, "Sepetiniz boş. Önce ürün ekleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            int saleId = _dbService.CreateSale(_session.UserId, _cart.ToList());
            _cart.Clear();
            UpdateCartSummary();
            LoadCatalog();
            LoadMyOrders();

            MessageBox.Show(
                this,
                _session.IsAdmin ? $"Satış #{saleId} kaydedildi." : $"Satın alma işleminiz (#{saleId}) başarıyla tamamlandı!",
                _session.IsAdmin ? "Satış Kaydedildi" : "Satın Alma Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, _session.IsAdmin ? "Satış Kaydedilemedi" : "Satın Alma Gerçekleştirilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            LoadCatalog();
        }
    }

    private void LoadMyOrders()
    {
        try
        {
            var orders = _dbService.GetUserSales(_session.UserId);
            dgvOrders.DataSource = orders;
            string recordType = _session.IsAdmin ? "Satış" : "Sipariş";
            lblOrdersSummary.Text = orders.Count == 0
                ? $"{recordType} kaydınız bulunmuyor."
                : $"Toplam {recordType}: {orders.Count:N0}    •    Toplam Ürün Adedi: {orders.Sum(o => o.Quantity):N0}    •    Toplam Tutar: {orders.Sum(o => o.TotalAmount):N2} ₺";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Sipariş geçmişi yüklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConfigureGrids()
    {
        // Katalog: Yalnızca müşterinin görmesi gereken sütunlar (Maliyet ve Kritik Eşik YOK)
        UiTheme.StyleGrid(dgvCatalog);
        dgvCatalog.ReadOnly = true;
        dgvCatalog.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "SKU", DataPropertyName = nameof(ProductView.Sku), Width = 110 },
            new DataGridViewTextBoxColumn { HeaderText = "Ürün Adı", DataPropertyName = nameof(ProductView.ProductName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn { HeaderText = "Kategori", DataPropertyName = nameof(ProductView.CategoryName), Width = 200 },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Satış Fiyatı (₺)",
                DataPropertyName = nameof(ProductView.UnitPrice),
                Width = 140,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Mevcut Stok",
                DataPropertyName = nameof(ProductView.StockQty),
                Width = 120,
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        });

        dgvCatalog.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || dgvCatalog.Columns[e.ColumnIndex].DataPropertyName != nameof(ProductView.StockQty))
                return;

            if (e.Value is int qty && qty <= 0)
            {
                e.Value = "Tükendi";
                e.CellStyle!.ForeColor = UiTheme.TextSecondary;
                e.FormattingApplied = true;
            }
        };

        // Sepet
        UiTheme.StyleGrid(dgvCart);
        dgvCart.ReadOnly = true;
        dgvCart.DataSource = _cart;
        dgvCart.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "SKU", DataPropertyName = nameof(CartItem.Sku), Width = 110 },
            new DataGridViewTextBoxColumn { HeaderText = "Ürün Adı", DataPropertyName = nameof(CartItem.ProductName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Miktar",
                DataPropertyName = nameof(CartItem.Quantity),
                Width = 90,
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Birim Fiyat (₺)",
                DataPropertyName = nameof(CartItem.UnitPrice),
                Width = 130,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Kalem Tutarı (₺)",
                DataPropertyName = nameof(CartItem.LineTotal),
                Width = 140,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        });

        // Kişisel Satın Almalar
        UiTheme.StyleGrid(dgvOrders);
        dgvOrders.ReadOnly = true;
        dgvOrders.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = _session.IsAdmin ? "Satış No" : "Sipariş No", DataPropertyName = nameof(SaleReportRow.SaleId), Width = 110 },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Tarih / Saat",
                DataPropertyName = nameof(SaleReportRow.SaleDate),
                Width = 180,
                DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Kullanıcı",
                DataPropertyName = nameof(SaleReportRow.Seller),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Toplam Adet",
                DataPropertyName = nameof(SaleReportRow.Quantity),
                Width = 130,
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Toplam Tutar (₺)",
                DataPropertyName = nameof(SaleReportRow.TotalAmount),
                Width = 150,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        });
    }
}
