using System.ComponentModel;
using StockPulseApp.Models;
using StockPulseApp.Services;

namespace StockPulseApp.Forms;

/// <summary>
/// Yönetici panelini ve stok analizi işlevlerini sunar.
/// </summary>
public partial class MainForm : Form
{
    private readonly UserSession _session;
    private readonly DatabaseService _dbService;
    private readonly ApiService _apiService;

    private List<ProductView> _allProducts = new();
    private List<UserManagementRow> _allUsers = new();
    private readonly BindingList<RestockItem> _restockList = new();
    private readonly ToolTip _toolTip;
    private readonly Button[] _navButtons;
    private int _inventoryVersion;

    public bool IsLogoutRequested { get; private set; }

    public MainForm(UserSession session, DatabaseService dbService, ApiService apiService)
    {
        if (!session.IsAdmin)
            throw new UnauthorizedAccessException("Bu panele yalnızca yöneticiler erişebilir.");

        InitializeComponent();

        var workingArea = Screen.FromPoint(Cursor.Position).WorkingArea;
        MinimumSize = new Size(Math.Min(MinimumSize.Width, workingArea.Width), Math.Min(MinimumSize.Height, workingArea.Height));
        Size = new Size(Math.Min(Width, workingArea.Width), Math.Min(Height, workingArea.Height));

        _session = session;
        _dbService = dbService;
        _apiService = apiService;
        _toolTip = new ToolTip(components ??= new Container());
        _navButtons = [btnNavProducts, btnNavRestock, btnNavForecasts, btnNavDanger, btnNavChat, btnNavUsers];
        Text = $"StockPulse AI — Yönetici Paneli ({_session.FullName})";
        lblRoleBadge.Text = "YÖNETİCİ PANELİ";
        lblUserInfo.Text = $"{_session.FullName} (Yönetici)";
        cmbRestockProduct.DisplayMember = nameof(ProductView.ProductName);
        cmbRestockProduct.ValueMember = nameof(ProductView.ProductId);
        ConfigureManagementGrids();
        BindManagementEvents();

        UiTheme.HideTabHeaders(tabControlMain);
        UiTheme.StyleSidebarButtons(_navButtons, _navButtons[0], UiTheme.SidebarActive);
        SetupForecastColumns(dgvForecasts);
        SetupForecastColumns(dgvDangerList);
        BindAnalysisEvents();
    }

    private void BindAnalysisEvents()
    {
        Load += MainForm_Load;
        btnLogout.Click += (_, _) => { IsLogoutRequested = true; Close(); };

        btnNavForecasts.Click += async (_, _) =>
        {
            SwitchSection(tabPage3, btnNavForecasts);
            await LoadForecastsAsync();
        };
        btnNavDanger.Click += async (_, _) =>
        {
            SwitchSection(tabPage4, btnNavDanger);
            await LoadDangerListAsync();
        };
        btnNavChat.Click += (_, _) =>
        {
            SwitchSection(tabPage5, btnNavChat);
            txtChatInput.Focus();
        };
        // Tahmin ve Tehlike Listesi
        btnRefreshForecasts.Click += async (_, _) => await LoadForecastsAsync();
        btnRefreshDanger.Click += async (_, _) => await LoadDangerListAsync();

        // Stok Sohbeti
        btnSendChat.Click += async (_, _) => await SendChatMessageAsync();
        btnPromptDanger.Click += async (_, _) => await AskPresetPromptAsync(btnPromptDanger.Text);
        btnPromptSummary.Click += async (_, _) => await AskPresetPromptAsync(btnPromptSummary.Text);
        btnPromptOrder.Click += async (_, _) => await AskPresetPromptAsync(btnPromptOrder.Text);
        txtChatInput.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SendChatMessageAsync();
            }
        };
    }

    private void BindManagementEvents()
    {
        btnNavProducts.Click += (_, _) => SwitchSection(tabPage1, btnNavProducts);
        btnNavRestock.Click += (_, _) => SwitchSection(tabPage2, btnNavRestock);
        btnNavUsers.Click += (_, _) =>
        {
            SwitchSection(tabPage6, btnNavUsers);
            LoadUsers();
        };

        txtProductSearch.TextChanged += (_, _) => FilterProducts();
        btnRefreshProducts.Click += (_, _) => LoadProducts();
        btnAddProduct.Click += (_, _) => AddProduct();
        btnSalesReport.Click += (_, _) => ShowSalesReport();

        cmbRestockProduct.SelectedIndexChanged += (_, _) => UpdateSelectedRestockPreview();
        nudRestockQuantity.ValueChanged += (_, _) => UpdateSelectedRestockPreview();
        btnAddToRestock.Click += BtnAddToRestock_Click;
        btnRemoveRestockItem.Click += BtnRemoveRestockItem_Click;
        btnClearRestock.Click += (_, _) => { _restockList.Clear(); UpdateRestockTotal(); };
        btnCompleteRestock.Click += BtnCompleteRestock_Click;

        txtUserSearch.TextChanged += (_, _) => FilterUsers();
        btnRefreshUsers.Click += (_, _) => LoadUsers();
        dgvUsers.SelectionChanged += (_, _) => UpdateUserActionButtons();
        btnMakeAdmin.Click += (_, _) => ChangeSelectedUserRole("Admin");
        btnMakeUser.Click += (_, _) => ChangeSelectedUserRole("User");
    }

    private void SwitchSection(TabPage page, Button navButton)
    {
        tabControlMain.SelectedTab = page;
        UiTheme.StyleSidebarButtons(_navButtons, navButton, UiTheme.SidebarActive);
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        LoadProducts();
        LoadUsers();

        AppendChatLine(
            "Sistem",
            "Genel özet için stok durumu, satış hızı, tükenme tarihi veya tehlike listesi yazabilirsiniz. Belirli bir ürün için ürün adını ya da SKU kodunu kullanın.",
            UiTheme.TextSecondary);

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
            UpdateInventoryKpis();
            FilterProducts();

            int? selectedId = (cmbRestockProduct.SelectedItem as ProductView)?.ProductId;
            cmbRestockProduct.DataSource = _allProducts.ToList();
            if (selectedId.HasValue && _allProducts.Any(p => p.ProductId == selectedId))
                cmbRestockProduct.SelectedValue = selectedId.Value;

            UpdateSelectedRestockPreview();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Ürünler yüklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateInventoryKpis()
    {
        int totalProducts = _allProducts.Count;
        int activeProducts = _allProducts.Count(p => p.IsActive);
        int criticalCount = _allProducts.Count(p => p.CriticalStock.HasValue && p.StockQty <= p.CriticalStock.Value);
        long totalStock = _allProducts.Sum(p => (long)p.StockQty);

        lblKpiTotalValue.Text = totalProducts.ToString("N0");
        lblKpiActiveValue.Text = activeProducts.ToString("N0");
        lblKpiCriticalValue.Text = criticalCount.ToString("N0");
        lblKpiStockValue.Text = totalStock.ToString("N0");
    }

    private void FilterProducts()
    {
        string term = txtProductSearch.Text.Trim();
        dgvProducts.DataSource = string.IsNullOrWhiteSpace(term)
            ? _allProducts
            : _allProducts.Where(p =>
                p.Sku.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.ProductName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.CategoryName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.SupplierName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private void AddProduct()
    {
        try
        {
            var (categories, suppliers) = _dbService.GetProductLookups(_session.UserId);
            if (categories.Count == 0 || suppliers.Count == 0)
            {
                MessageBox.Show(this, "Ürün eklemek için en az bir kategori ve tedarikçi kaydı gerekir.", "Ürün Ekle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new AddProductForm(_dbService, _session.UserId, categories, suppliers);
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
        try
        {
            var sales = _dbService.GetSalesReport(_session.UserId);
            using var dialog = new SalesReportForm(sales);
            dialog.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Satış Raporu Açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------------------------
    // 2. STOK YENİLEME (MALİYET FİYATINDAN ALIM)
    // -------------------------------------------------------------------------
    private void UpdateSelectedRestockPreview()
    {
        if (cmbRestockProduct.SelectedItem is ProductView p)
        {
            int qty = (int)nudRestockQuantity.Value;
            decimal unitCost = p.UnitCost ?? 0m;
            int critical = p.CriticalStock ?? 0;

            lblUnitCostPreview.Text = $"Birim Maliyet: {unitCost:N2} ₺\r\nMevcut Stok: {p.StockQty:N0} • Eşik: {critical:N0}";
            lblRestockLineTotal.Text = $"Alım Maliyeti:\r\n{unitCost * qty:N2} ₺";
        }
        else
        {
            lblUnitCostPreview.Text = "Birim Maliyet: 0,00 ₺\r\nMevcut Stok: 0 • Eşik: 0";
            lblRestockLineTotal.Text = "Alım Maliyeti:\r\n0,00 ₺";
        }
    }

    private void BtnAddToRestock_Click(object? sender, EventArgs e)
    {
        if (cmbRestockProduct.SelectedItem is not ProductView p)
        {
            MessageBox.Show(this, "Lütfen bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _restockList.Add(new RestockItem
        {
            ProductId = p.ProductId,
            Sku = p.Sku,
            ProductName = p.ProductName,
            Quantity = (int)nudRestockQuantity.Value,
            UnitCost = p.UnitCost ?? 0m
        });

        nudRestockQuantity.Value = 1;
        UpdateRestockTotal();
    }

    private void BtnRemoveRestockItem_Click(object? sender, EventArgs e)
    {
        if (dgvRestock.CurrentRow?.DataBoundItem is RestockItem item)
        {
            _restockList.Remove(item);
            UpdateRestockTotal();
        }
    }

    private void UpdateRestockTotal()
    {
        lblRestockTotal.Text = $"Toplam Maliyet: {_restockList.Sum(i => i.LineTotal):N2} ₺";
    }

    private void BtnCompleteRestock_Click(object? sender, EventArgs e)
    {
        if (_restockList.Count == 0)
        {
            MessageBox.Show(this, "Stok yenileme listeniz boş. Önce ürün ekleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        long totalAddedQty = _restockList.Sum(i => (long)i.Quantity);
        decimal totalCost = _restockList.Sum(i => i.LineTotal);

        try
        {
            _dbService.RestockProducts(_session.UserId, _restockList.ToList());
            _inventoryVersion++;
            _restockList.Clear();
            UpdateRestockTotal();
            LoadProducts();

            MessageBox.Show(
                this,
                $"Stok yenileme tamamlandı! Toplam {totalAddedQty:N0} adet ürün (Toplam Maliyet: {totalCost:N2} ₺) stoklara eklendi.",
                "Stok Yenileme Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Stok Yenileme Gerçekleştirilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            LoadProducts();
        }
    }

    // -------------------------------------------------------------------------
    // 3. STOK TAHMİNİ & 4. TEHLİKE LİSTESİ
    // -------------------------------------------------------------------------
    private void SetApiStatus(bool online, string? detail = null)
    {
        lblApiStatus.Text = online ? "● API: Çevrimiçi" : "● API: Servis sorunu";
        lblApiStatus.ForeColor = online ? Color.FromArgb(52, 211, 153) : Color.FromArgb(251, 191, 36);
        _toolTip.SetToolTip(lblApiStatus, detail);
    }

    private Task LoadForecastsAsync() => LoadAnalysisAsync(
        tabPage3,
        dgvForecasts,
        btnRefreshForecasts,
        lblForecastStatus,
        _apiService.GetForecastsAsync,
        "Ürün tahmini bulunamadı.",
        data =>
        {
            int crit = data.Count(x => x.RiskLevel == "Critical");
            int warn = data.Count(x => x.RiskLevel == "Warning");
            int safe = data.Count(x => x.RiskLevel == "Safe");
            return $"{data.Count} ürün yüklendi  •  Kritik: {crit}  •  Uyarı: {warn}  •  Güvenli: {safe}";
        });

    private Task LoadDangerListAsync() => LoadAnalysisAsync(
        tabPage4,
        dgvDangerList,
        btnRefreshDanger,
        lblDangerStatus,
        _apiService.GetDangerListAsync,
        "Kritik veya riskli ürün yok. Tüm stoklar güvenli düzeyde.",
        data => $"{data.Count} ürün kritik veya uyarı düzeyinde (servis öncelik sırasıyla listelenir).");

    private async Task LoadAnalysisAsync(
        TabPage tab,
        DataGridView grid,
        Button refresh,
        Label status,
        Func<Task<List<ForecastItem>>> getRows,
        string emptyMessage,
        Func<List<ForecastItem>, string> summaryFormatter)
    {
        if (!refresh.Enabled)
            return;

        refresh.Enabled = false;
        status.Text = "Veriler yapay zekâ servisinden yükleniyor…";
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
                    status.Text = data.Count == 0 ? emptyMessage : summaryFormatter(data);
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
                status.Text = "Veri alınamadı. Yapay zekâ servisini kontrol edip tekrar yenileyin.";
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
    private async Task AskPresetPromptAsync(string prompt)
    {
        if (!btnSendChat.Enabled)
            return;

        txtChatInput.Text = prompt;
        await SendChatMessageAsync();
    }

    private async Task SendChatMessageAsync()
    {
        string question = txtChatInput.Text.Trim();
        if (string.IsNullOrEmpty(question))
        {
            MessageBox.Show(this, "Lütfen boş olmayan bir soru yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnSendChat.Enabled = false;
        txtChatInput.Enabled = false;
        txtChatInput.Clear();

        AppendChatLine(_session.FullName, question, UiTheme.AccentBlue);

        try
        {
            string answer = await _apiService.SendChatAsync(question);
            if (!IsDisposed)
            {
                AppendChatLine("StockPulse AI", answer, UiTheme.AccentEmerald);
                SetApiStatus(true);
            }
        }
        catch (InvalidOperationException ex)
        {
            if (!IsDisposed)
            {
                AppendChatLine("Sistem", ex.Message, UiTheme.AccentRed);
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

        rtbChatHistory.SelectionColor = UiTheme.TextPrimary;
        rtbChatHistory.SelectionFont = new Font(rtbChatHistory.Font, FontStyle.Regular);
        rtbChatHistory.AppendText(message + Environment.NewLine + Environment.NewLine);
        rtbChatHistory.ScrollToCaret();
    }

    // -------------------------------------------------------------------------
    // 6. KULLANICI VE YETKİ YÖNETİMİ
    // -------------------------------------------------------------------------
    private void LoadUsers()
    {
        try
        {
            int? selectedId = (dgvUsers.CurrentRow?.DataBoundItem as UserManagementRow)?.UserId;
            _allUsers = _dbService.GetUsers(_session.UserId);

            int adminCount = _allUsers.Count(u => u.Role == "Admin");
            int userCount = _allUsers.Count - adminCount;
            lblUsersSummary.Text = $"Toplam {_allUsers.Count:N0} kayıtlı kullanıcı  •  Yönetici (Admin): {adminCount:N0}  •  Standart Kullanıcı (User): {userCount:N0}";

            FilterUsers(selectedId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Kullanıcılar yüklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FilterUsers(int? preserveUserId = null)
    {
        string term = txtUserSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(term)
            ? _allUsers
            : _allUsers.Where(u =>
                u.Username.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                u.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                u.Role.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();

        dgvUsers.DataSource = filtered;

        if (preserveUserId.HasValue)
        {
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.DataBoundItem is UserManagementRow u && u.UserId == preserveUserId.Value)
                {
                    row.Selected = true;
                    dgvUsers.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        UpdateUserActionButtons();
    }

    private void UpdateUserActionButtons()
    {
        if (dgvUsers.CurrentRow?.DataBoundItem is not UserManagementRow selected)
        {
            btnMakeAdmin.Enabled = false;
            btnMakeUser.Enabled = false;
            return;
        }

        btnMakeAdmin.Enabled = selected.Role != "Admin";
        btnMakeUser.Enabled = selected.Role == "Admin" && selected.UserId != _session.UserId;
    }

    private void ChangeSelectedUserRole(string newRole)
    {
        if (dgvUsers.CurrentRow?.DataBoundItem is not UserManagementRow selected)
        {
            MessageBox.Show(this, "Lütfen listeden bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (selected.Role == newRole)
            return;

        string roleLabel = newRole == "Admin" ? "Yönetici (Admin)" : "Standart Kullanıcı (User)";
        var confirm = MessageBox.Show(
            this,
            $"'{selected.FullName}' ({selected.Username}) kullanıcısının rolünü '{roleLabel}' olarak güncellemek istiyor musunuz?",
            "Yetki Güncelleme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            _dbService.UpdateUserRole(_session.UserId, selected.UserId, newRole);
            LoadUsers();
            MessageBox.Show(
                this,
                $"'{selected.FullName}' kullanıcısının rolü '{roleLabel}' olarak güncellendi.",
                "Yetki Güncellendi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Yetki Güncellenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------------------------
    // TABLO KOLON EŞLEŞTİRMELERİ VE BİÇİMLENDİRME
    // -------------------------------------------------------------------------
    private void ConfigureManagementGrids()
    {
        UiTheme.StyleGrid(dgvProducts);
        dgvProducts.ReadOnly = true;
        dgvProducts.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
        dgvProducts.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn
            {
                HeaderText = "SKU", DataPropertyName = nameof(ProductView.Sku), Width = 100,
                DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Ürün Adı", DataPropertyName = nameof(ProductView.ProductName),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 180, FillWeight = 135,
                DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Kategori", DataPropertyName = nameof(ProductView.CategoryName),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 140, FillWeight = 90,
                DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Tedarikçi", DataPropertyName = nameof(ProductView.SupplierName),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 150, FillWeight = 105,
                DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Fiyat (₺)",
                DataPropertyName = nameof(ProductView.UnitPrice),
                Width = 105,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Maliyet (₺)",
                DataPropertyName = nameof(ProductView.UnitCost),
                Width = 110,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Stok",
                DataPropertyName = nameof(ProductView.StockQty),
                Width = 92,
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Kritik Eşik",
                DataPropertyName = nameof(ProductView.CriticalStock),
                Width = 100,
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewCheckBoxColumn { HeaderText = "Aktif", DataPropertyName = nameof(ProductView.IsActive), Width = 75 }
        });

        dgvProducts.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || dgvProducts.Rows[e.RowIndex].DataBoundItem is not ProductView item)
                return;

            if (item.CriticalStock.HasValue && item.StockQty <= item.CriticalStock.Value)
            {
                e.CellStyle!.BackColor = UiTheme.SoftRedBg;
                e.CellStyle.ForeColor = UiTheme.SoftRedFg;
            }
        };

        UiTheme.StyleGrid(dgvRestock);
        dgvRestock.ReadOnly = true;
        dgvRestock.DataSource = _restockList;
        dgvRestock.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "SKU", DataPropertyName = nameof(RestockItem.Sku), Width = 110 },
            new DataGridViewTextBoxColumn { HeaderText = "Ürün Adı", DataPropertyName = nameof(RestockItem.ProductName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Alım Adedi",
                DataPropertyName = nameof(RestockItem.Quantity),
                Width = 105,
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Birim Maliyet (₺)",
                DataPropertyName = nameof(RestockItem.UnitCost),
                Width = 135,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Kalem Maliyeti (₺)",
                DataPropertyName = nameof(RestockItem.LineTotal),
                Width = 145,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        });

        UiTheme.StyleGrid(dgvUsers);
        dgvUsers.ReadOnly = true;
        dgvUsers.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = nameof(UserManagementRow.UserId), Width = 75 },
            new DataGridViewTextBoxColumn { HeaderText = "Kullanıcı Adı", DataPropertyName = nameof(UserManagementRow.Username), Width = 185 },
            new DataGridViewTextBoxColumn { HeaderText = "Ad Soyad", DataPropertyName = nameof(UserManagementRow.FullName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Rol",
                DataPropertyName = nameof(UserManagementRow.Role),
                Width = 175,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            }
        });

        dgvUsers.CellFormatting += (_, e) => UiTheme.ApplyRoleCellFormatting(dgvUsers, e);
    }

    private static void SetupForecastColumns(DataGridView grid)
    {
        UiTheme.StyleGrid(grid);
        grid.ReadOnly = true;
        grid.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { HeaderText = "Ürün ID", DataPropertyName = nameof(ForecastItem.ProductId), Width = 80 },
            new DataGridViewTextBoxColumn { HeaderText = "Ürün Adı", DataPropertyName = nameof(ForecastItem.ProductName), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Günlük Talep",
                DataPropertyName = nameof(ForecastItem.EstimatedDailyDemand),
                Width = 115,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Kalan Gün",
                DataPropertyName = nameof(ForecastItem.EstimatedDaysLeft),
                Width = 105,
                DefaultCellStyle = { Format = "N1", NullValue = "—", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Tükenme Tarihi",
                DataPropertyName = nameof(ForecastItem.EstimatedStockoutDate),
                Width = 128,
                DefaultCellStyle = { Format = "dd.MM.yyyy", NullValue = "—", Alignment = DataGridViewContentAlignment.MiddleCenter }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Risk Düzeyi",
                DataPropertyName = nameof(ForecastItem.RiskLevel),
                Width = 110,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Önerilen Sipariş",
                DataPropertyName = nameof(ForecastItem.RecommendedOrderQty),
                Width = 132,
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        });

        foreach (DataGridViewColumn column in grid.Columns)
            column.SortMode = DataGridViewColumnSortMode.NotSortable;

        grid.CellFormatting += (_, e) => UiTheme.ApplyRiskCellFormatting(grid, e);
    }
}
