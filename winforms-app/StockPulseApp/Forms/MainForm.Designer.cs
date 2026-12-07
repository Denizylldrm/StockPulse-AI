namespace StockPulseApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblBrand = new Label();
            lblRoleBadge = new Label();
            lblApiStatus = new Label();
            lblUserInfo = new Label();
            btnLogout = new Button();
            pnlSidebar = new Panel();
            lblSidebarSection = new Label();
            btnNavProducts = new Button();
            btnNavRestock = new Button();
            btnNavForecasts = new Button();
            btnNavDanger = new Button();
            btnNavChat = new Button();
            btnNavUsers = new Button();
            lblSidebarFooter = new Label();
            pnlContent = new Panel();
            tabControlMain = new TabControl();
            tabPage1 = new TabPage();
            tlpProductsKpi = new TableLayoutPanel();
            pnlKpiTotal = new Panel();
            pnlKpiTotalAccent = new Panel();
            lblKpiTotalTitle = new Label();
            lblKpiTotalValue = new Label();
            pnlKpiActive = new Panel();
            pnlKpiActiveAccent = new Panel();
            lblKpiActiveTitle = new Label();
            lblKpiActiveValue = new Label();
            pnlKpiCritical = new Panel();
            pnlKpiCriticalAccent = new Panel();
            lblKpiCriticalTitle = new Label();
            lblKpiCriticalValue = new Label();
            pnlKpiStock = new Panel();
            pnlKpiStockAccent = new Panel();
            lblKpiStockTitle = new Label();
            lblKpiStockValue = new Label();
            pnlProductsToolbar = new Panel();
            txtProductSearch = new TextBox();
            btnRefreshProducts = new Button();
            btnAddProduct = new Button();
            btnSalesReport = new Button();
            pnlProductsGridCard = new Panel();
            dgvProducts = new DataGridView();
            tabPage2 = new TabPage();
            pnlRestockInputCard = new Panel();
            lblRestockHeaderTitle = new Label();
            lblRestockProduct = new Label();
            cmbRestockProduct = new ComboBox();
            lblRestockQty = new Label();
            nudRestockQuantity = new NumericUpDown();
            lblUnitCostPreview = new Label();
            lblRestockLineTotal = new Label();
            btnAddToRestock = new Button();
            pnlRestockCard = new Panel();
            dgvRestock = new DataGridView();
            pnlRestockFooter = new Panel();
            btnRemoveRestockItem = new Button();
            btnClearRestock = new Button();
            lblRestockTotal = new Label();
            btnCompleteRestock = new Button();
            tabPage3 = new TabPage();
            pnlForecastHeader = new Panel();
            lblForecastTitle = new Label();
            lblForecastStatus = new Label();
            btnRefreshForecasts = new Button();
            pnlForecastGridCard = new Panel();
            dgvForecasts = new DataGridView();
            tabPage4 = new TabPage();
            pnlDangerHeader = new Panel();
            pnlDangerAccent = new Panel();
            lblDangerTitle = new Label();
            lblDangerStatus = new Label();
            btnRefreshDanger = new Button();
            pnlDangerGridCard = new Panel();
            dgvDangerList = new DataGridView();
            tabPage5 = new TabPage();
            pnlChatHeader = new Panel();
            lblChatTitle = new Label();
            lblChatSubtitle = new Label();
            pnlChatCard = new Panel();
            pnlChatSuggestions = new Panel();
            lblSuggestions = new Label();
            btnPromptDanger = new Button();
            btnPromptSummary = new Button();
            btnPromptOrder = new Button();
            rtbChatHistory = new RichTextBox();
            pnlChatInput = new Panel();
            txtChatInput = new TextBox();
            btnSendChat = new Button();
            tabPage6 = new TabPage();
            pnlUsersHeader = new Panel();
            lblUsersTitle = new Label();
            lblUsersSummary = new Label();
            pnlUsersToolbar = new Panel();
            txtUserSearch = new TextBox();
            btnRefreshUsers = new Button();
            btnMakeAdmin = new Button();
            btnMakeUser = new Button();
            pnlUsersGridCard = new Panel();
            dgvUsers = new DataGridView();

            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            tabControlMain.SuspendLayout();
            tabPage1.SuspendLayout();
            tlpProductsKpi.SuspendLayout();
            pnlKpiTotal.SuspendLayout();
            pnlKpiActive.SuspendLayout();
            pnlKpiCritical.SuspendLayout();
            pnlKpiStock.SuspendLayout();
            pnlProductsToolbar.SuspendLayout();
            pnlProductsGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            tabPage2.SuspendLayout();
            pnlRestockInputCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRestockQuantity).BeginInit();
            pnlRestockCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRestock).BeginInit();
            pnlRestockFooter.SuspendLayout();
            tabPage3.SuspendLayout();
            pnlForecastHeader.SuspendLayout();
            pnlForecastGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvForecasts).BeginInit();
            tabPage4.SuspendLayout();
            pnlDangerHeader.SuspendLayout();
            pnlDangerGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDangerList).BeginInit();
            tabPage5.SuspendLayout();
            pnlChatHeader.SuspendLayout();
            pnlChatCard.SuspendLayout();
            pnlChatSuggestions.SuspendLayout();
            pnlChatInput.SuspendLayout();
            tabPage6.SuspendLayout();
            pnlUsersHeader.SuspendLayout();
            pnlUsersToolbar.SuspendLayout();
            pnlUsersGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblApiStatus);
            pnlHeader.Controls.Add(lblRoleBadge);
            pnlHeader.Controls.Add(lblBrand);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1240, 64);
            pnlHeader.TabIndex = 0;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(20, 17);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(146, 28);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "StockPulse AI";
            // 
            // lblRoleBadge
            // 
            lblRoleBadge.BackColor = Color.FromArgb(37, 99, 235);
            lblRoleBadge.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblRoleBadge.ForeColor = Color.White;
            lblRoleBadge.Location = new Point(176, 20);
            lblRoleBadge.Name = "lblRoleBadge";
            lblRoleBadge.Size = new Size(124, 24);
            lblRoleBadge.TabIndex = 1;
            lblRoleBadge.Text = "YÖNETİCİ PANELİ";
            lblRoleBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblApiStatus
            // 
            lblApiStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblApiStatus.BackColor = Color.FromArgb(30, 41, 59);
            lblApiStatus.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblApiStatus.ForeColor = Color.FromArgb(148, 163, 184);
            lblApiStatus.Location = new Point(714, 18);
            lblApiStatus.Name = "lblApiStatus";
            lblApiStatus.Size = new Size(172, 28);
            lblApiStatus.TabIndex = 2;
            lblApiStatus.Text = "API: Kontrol ediliyor…";
            lblApiStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUserInfo
            // 
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.AutoEllipsis = true;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F);
            lblUserInfo.ForeColor = Color.FromArgb(226, 232, 240);
            lblUserInfo.Location = new Point(898, 22);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(218, 20);
            lblUserInfo.TabIndex = 3;
            lblUserInfo.Text = "Sistem Yöneticisi";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(30, 41, 59);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 38, 38);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1126, 16);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 32);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Çıkış Yap";
            btnLogout.UseVisualStyleBackColor = false;

            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(lblSidebarFooter);
            pnlSidebar.Controls.Add(btnNavUsers);
            pnlSidebar.Controls.Add(btnNavChat);
            pnlSidebar.Controls.Add(btnNavDanger);
            pnlSidebar.Controls.Add(btnNavForecasts);
            pnlSidebar.Controls.Add(btnNavRestock);
            pnlSidebar.Controls.Add(btnNavProducts);
            pnlSidebar.Controls.Add(lblSidebarSection);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 64);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(12, 16, 12, 16);
            pnlSidebar.Size = new Size(232, 696);
            pnlSidebar.TabIndex = 1;
            // 
            // lblSidebarSection
            // 
            lblSidebarSection.AutoSize = true;
            lblSidebarSection.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            lblSidebarSection.ForeColor = Color.FromArgb(100, 116, 139);
            lblSidebarSection.Location = new Point(20, 20);
            lblSidebarSection.Name = "lblSidebarSection";
            lblSidebarSection.Size = new Size(105, 13);
            lblSidebarSection.TabIndex = 0;
            lblSidebarSection.Text = "YÖNETİM MENÜSÜ";
            // 
            // btnNavProducts
            // 
            btnNavProducts.BackColor = Color.FromArgb(37, 99, 235);
            btnNavProducts.Cursor = Cursors.Hand;
            btnNavProducts.FlatAppearance.BorderSize = 0;
            btnNavProducts.FlatStyle = FlatStyle.Flat;
            btnNavProducts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNavProducts.ForeColor = Color.White;
            btnNavProducts.Location = new Point(12, 46);
            btnNavProducts.Name = "btnNavProducts";
            btnNavProducts.Padding = new Padding(14, 0, 0, 0);
            btnNavProducts.Size = new Size(208, 44);
            btnNavProducts.TabIndex = 1;
            btnNavProducts.Text = "Ürün ve Stok";
            btnNavProducts.TextAlign = ContentAlignment.MiddleLeft;
            btnNavProducts.UseVisualStyleBackColor = false;
            // 
            // btnNavRestock
            // 
            btnNavRestock.BackColor = Color.FromArgb(30, 41, 59);
            btnNavRestock.Cursor = Cursors.Hand;
            btnNavRestock.FlatAppearance.BorderSize = 0;
            btnNavRestock.FlatStyle = FlatStyle.Flat;
            btnNavRestock.Font = new Font("Segoe UI", 10F);
            btnNavRestock.ForeColor = Color.FromArgb(148, 163, 184);
            btnNavRestock.Location = new Point(12, 98);
            btnNavRestock.Name = "btnNavRestock";
            btnNavRestock.Padding = new Padding(14, 0, 0, 0);
            btnNavRestock.Size = new Size(208, 44);
            btnNavRestock.TabIndex = 2;
            btnNavRestock.Text = "Stok Yenileme";
            btnNavRestock.TextAlign = ContentAlignment.MiddleLeft;
            btnNavRestock.UseVisualStyleBackColor = false;
            // 
            // btnNavForecasts
            // 
            btnNavForecasts.BackColor = Color.FromArgb(30, 41, 59);
            btnNavForecasts.Cursor = Cursors.Hand;
            btnNavForecasts.FlatAppearance.BorderSize = 0;
            btnNavForecasts.FlatStyle = FlatStyle.Flat;
            btnNavForecasts.Font = new Font("Segoe UI", 10F);
            btnNavForecasts.ForeColor = Color.FromArgb(148, 163, 184);
            btnNavForecasts.Location = new Point(12, 150);
            btnNavForecasts.Name = "btnNavForecasts";
            btnNavForecasts.Padding = new Padding(14, 0, 0, 0);
            btnNavForecasts.Size = new Size(208, 44);
            btnNavForecasts.TabIndex = 3;
            btnNavForecasts.Text = "Stok Tahmini (AI)";
            btnNavForecasts.TextAlign = ContentAlignment.MiddleLeft;
            btnNavForecasts.UseVisualStyleBackColor = false;
            // 
            // btnNavDanger
            // 
            btnNavDanger.BackColor = Color.FromArgb(30, 41, 59);
            btnNavDanger.Cursor = Cursors.Hand;
            btnNavDanger.FlatAppearance.BorderSize = 0;
            btnNavDanger.FlatStyle = FlatStyle.Flat;
            btnNavDanger.Font = new Font("Segoe UI", 10F);
            btnNavDanger.ForeColor = Color.FromArgb(148, 163, 184);
            btnNavDanger.Location = new Point(12, 202);
            btnNavDanger.Name = "btnNavDanger";
            btnNavDanger.Padding = new Padding(14, 0, 0, 0);
            btnNavDanger.Size = new Size(208, 44);
            btnNavDanger.TabIndex = 4;
            btnNavDanger.Text = "Tehlike Listesi";
            btnNavDanger.TextAlign = ContentAlignment.MiddleLeft;
            btnNavDanger.UseVisualStyleBackColor = false;
            // 
            // btnNavChat
            // 
            btnNavChat.BackColor = Color.FromArgb(30, 41, 59);
            btnNavChat.Cursor = Cursors.Hand;
            btnNavChat.FlatAppearance.BorderSize = 0;
            btnNavChat.FlatStyle = FlatStyle.Flat;
            btnNavChat.Font = new Font("Segoe UI", 10F);
            btnNavChat.ForeColor = Color.FromArgb(148, 163, 184);
            btnNavChat.Location = new Point(12, 254);
            btnNavChat.Name = "btnNavChat";
            btnNavChat.Padding = new Padding(14, 0, 0, 0);
            btnNavChat.Size = new Size(208, 44);
            btnNavChat.TabIndex = 5;
            btnNavChat.Text = "Stok Sohbeti (AI)";
            btnNavChat.TextAlign = ContentAlignment.MiddleLeft;
            btnNavChat.UseVisualStyleBackColor = false;
            // 
            // btnNavUsers
            // 
            btnNavUsers.BackColor = Color.FromArgb(30, 41, 59);
            btnNavUsers.Cursor = Cursors.Hand;
            btnNavUsers.FlatAppearance.BorderSize = 0;
            btnNavUsers.FlatStyle = FlatStyle.Flat;
            btnNavUsers.Font = new Font("Segoe UI", 10F);
            btnNavUsers.ForeColor = Color.FromArgb(148, 163, 184);
            btnNavUsers.Location = new Point(12, 306);
            btnNavUsers.Name = "btnNavUsers";
            btnNavUsers.Padding = new Padding(14, 0, 0, 0);
            btnNavUsers.Size = new Size(208, 44);
            btnNavUsers.TabIndex = 6;
            btnNavUsers.Text = "Kullanıcı Yönetimi";
            btnNavUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnNavUsers.UseVisualStyleBackColor = false;
            // 
            // lblSidebarFooter
            // 
            lblSidebarFooter.Dock = DockStyle.Bottom;
            lblSidebarFooter.Font = new Font("Segoe UI", 8.5F);
            lblSidebarFooter.ForeColor = Color.FromArgb(100, 116, 139);
            lblSidebarFooter.Location = new Point(12, 646);
            lblSidebarFooter.Name = "lblSidebarFooter";
            lblSidebarFooter.Size = new Size(208, 34);
            lblSidebarFooter.TabIndex = 7;
            lblSidebarFooter.Text = "Kritik stok ve AI modülleri\nyalnızca yöneticiye açıktır.";
            lblSidebarFooter.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(241, 245, 249);
            pnlContent.Controls.Add(tabControlMain);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(232, 64);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20);
            pnlContent.Size = new Size(1008, 696);
            pnlContent.TabIndex = 2;
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPage1);
            tabControlMain.Controls.Add(tabPage2);
            tabControlMain.Controls.Add(tabPage3);
            tabControlMain.Controls.Add(tabPage4);
            tabControlMain.Controls.Add(tabPage5);
            tabControlMain.Controls.Add(tabPage6);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(20, 20);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(968, 656);
            tabControlMain.TabIndex = 0;

            // =================================================================
            // TAB 1: ÜRÜN VE STOK
            // =================================================================
            tabPage1.BackColor = Color.FromArgb(241, 245, 249);
            tabPage1.Controls.Add(pnlProductsGridCard);
            tabPage1.Controls.Add(pnlProductsToolbar);
            tabPage1.Controls.Add(tlpProductsKpi);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(0);
            tabPage1.Size = new Size(960, 628);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Ürün ve Stok";
            // 
            // tlpProductsKpi
            // 
            tlpProductsKpi.BackColor = Color.FromArgb(241, 245, 249);
            tlpProductsKpi.ColumnCount = 4;
            tlpProductsKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpProductsKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpProductsKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpProductsKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpProductsKpi.Controls.Add(pnlKpiTotal, 0, 0);
            tlpProductsKpi.Controls.Add(pnlKpiActive, 1, 0);
            tlpProductsKpi.Controls.Add(pnlKpiCritical, 2, 0);
            tlpProductsKpi.Controls.Add(pnlKpiStock, 3, 0);
            tlpProductsKpi.Dock = DockStyle.Top;
            tlpProductsKpi.Location = new Point(0, 0);
            tlpProductsKpi.Name = "tlpProductsKpi";
            tlpProductsKpi.Padding = new Padding(0, 0, 0, 12);
            tlpProductsKpi.RowCount = 1;
            tlpProductsKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpProductsKpi.Size = new Size(960, 102);
            tlpProductsKpi.TabIndex = 0;
            // 
            // pnlKpiTotal
            // 
            pnlKpiTotal.BackColor = Color.White;
            pnlKpiTotal.Controls.Add(lblKpiTotalValue);
            pnlKpiTotal.Controls.Add(lblKpiTotalTitle);
            pnlKpiTotal.Controls.Add(pnlKpiTotalAccent);
            pnlKpiTotal.Dock = DockStyle.Fill;
            pnlKpiTotal.Margin = new Padding(0, 0, 10, 0);
            pnlKpiTotal.Name = "pnlKpiTotal";
            pnlKpiTotal.TabIndex = 0;
            pnlKpiTotalAccent.BackColor = Color.FromArgb(37, 99, 235);
            pnlKpiTotalAccent.Dock = DockStyle.Left;
            pnlKpiTotalAccent.Name = "pnlKpiTotalAccent";
            pnlKpiTotalAccent.Size = new Size(5, 90);
            lblKpiTotalTitle.AutoSize = true;
            lblKpiTotalTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblKpiTotalTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiTotalTitle.Location = new Point(18, 14);
            lblKpiTotalTitle.Name = "lblKpiTotalTitle";
            lblKpiTotalTitle.Text = "TOPLAM ÜRÜN";
            lblKpiTotalValue.AutoSize = true;
            lblKpiTotalValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblKpiTotalValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblKpiTotalValue.Location = new Point(16, 38);
            lblKpiTotalValue.Name = "lblKpiTotalValue";
            lblKpiTotalValue.Text = "0";
            // 
            // pnlKpiActive
            // 
            pnlKpiActive.BackColor = Color.White;
            pnlKpiActive.Controls.Add(lblKpiActiveValue);
            pnlKpiActive.Controls.Add(lblKpiActiveTitle);
            pnlKpiActive.Controls.Add(pnlKpiActiveAccent);
            pnlKpiActive.Dock = DockStyle.Fill;
            pnlKpiActive.Margin = new Padding(5, 0, 10, 0);
            pnlKpiActive.Name = "pnlKpiActive";
            pnlKpiActive.TabIndex = 1;
            pnlKpiActiveAccent.BackColor = Color.FromArgb(5, 150, 105);
            pnlKpiActiveAccent.Dock = DockStyle.Left;
            pnlKpiActiveAccent.Name = "pnlKpiActiveAccent";
            pnlKpiActiveAccent.Size = new Size(5, 90);
            lblKpiActiveTitle.AutoSize = true;
            lblKpiActiveTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblKpiActiveTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiActiveTitle.Location = new Point(18, 14);
            lblKpiActiveTitle.Name = "lblKpiActiveTitle";
            lblKpiActiveTitle.Text = "AKTİF ÜRÜN";
            lblKpiActiveValue.AutoSize = true;
            lblKpiActiveValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblKpiActiveValue.ForeColor = Color.FromArgb(5, 150, 105);
            lblKpiActiveValue.Location = new Point(16, 38);
            lblKpiActiveValue.Name = "lblKpiActiveValue";
            lblKpiActiveValue.Text = "0";
            // 
            // pnlKpiCritical
            // 
            pnlKpiCritical.BackColor = Color.White;
            pnlKpiCritical.Controls.Add(lblKpiCriticalValue);
            pnlKpiCritical.Controls.Add(lblKpiCriticalTitle);
            pnlKpiCritical.Controls.Add(pnlKpiCriticalAccent);
            pnlKpiCritical.Dock = DockStyle.Fill;
            pnlKpiCritical.Margin = new Padding(5, 0, 10, 0);
            pnlKpiCritical.Name = "pnlKpiCritical";
            pnlKpiCritical.TabIndex = 2;
            pnlKpiCriticalAccent.BackColor = Color.FromArgb(220, 38, 38);
            pnlKpiCriticalAccent.Dock = DockStyle.Left;
            pnlKpiCriticalAccent.Name = "pnlKpiCriticalAccent";
            pnlKpiCriticalAccent.Size = new Size(5, 90);
            lblKpiCriticalTitle.AutoSize = true;
            lblKpiCriticalTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblKpiCriticalTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiCriticalTitle.Location = new Point(18, 14);
            lblKpiCriticalTitle.Name = "lblKpiCriticalTitle";
            lblKpiCriticalTitle.Text = "KRİTİK STOKTA";
            lblKpiCriticalValue.AutoSize = true;
            lblKpiCriticalValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblKpiCriticalValue.ForeColor = Color.FromArgb(220, 38, 38);
            lblKpiCriticalValue.Location = new Point(16, 38);
            lblKpiCriticalValue.Name = "lblKpiCriticalValue";
            lblKpiCriticalValue.Text = "0";
            // 
            // pnlKpiStock
            // 
            pnlKpiStock.BackColor = Color.White;
            pnlKpiStock.Controls.Add(lblKpiStockValue);
            pnlKpiStock.Controls.Add(lblKpiStockTitle);
            pnlKpiStock.Controls.Add(pnlKpiStockAccent);
            pnlKpiStock.Dock = DockStyle.Fill;
            pnlKpiStock.Margin = new Padding(5, 0, 0, 0);
            pnlKpiStock.Name = "pnlKpiStock";
            pnlKpiStock.TabIndex = 3;
            pnlKpiStockAccent.BackColor = Color.FromArgb(15, 23, 42);
            pnlKpiStockAccent.Dock = DockStyle.Left;
            pnlKpiStockAccent.Name = "pnlKpiStockAccent";
            pnlKpiStockAccent.Size = new Size(5, 90);
            lblKpiStockTitle.AutoSize = true;
            lblKpiStockTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblKpiStockTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiStockTitle.Location = new Point(18, 14);
            lblKpiStockTitle.Name = "lblKpiStockTitle";
            lblKpiStockTitle.Text = "TOPLAM STOK ADEDİ";
            lblKpiStockValue.AutoSize = true;
            lblKpiStockValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblKpiStockValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblKpiStockValue.Location = new Point(16, 38);
            lblKpiStockValue.Name = "lblKpiStockValue";
            lblKpiStockValue.Text = "0";
            // 
            // pnlProductsToolbar
            // 
            pnlProductsToolbar.BackColor = Color.White;
            pnlProductsToolbar.Controls.Add(btnSalesReport);
            pnlProductsToolbar.Controls.Add(btnAddProduct);
            pnlProductsToolbar.Controls.Add(btnRefreshProducts);
            pnlProductsToolbar.Controls.Add(txtProductSearch);
            pnlProductsToolbar.Dock = DockStyle.Top;
            pnlProductsToolbar.Location = new Point(0, 102);
            pnlProductsToolbar.Name = "pnlProductsToolbar";
            pnlProductsToolbar.Size = new Size(960, 62);
            pnlProductsToolbar.TabIndex = 1;
            // 
            // txtProductSearch
            // 
            txtProductSearch.BorderStyle = BorderStyle.FixedSingle;
            txtProductSearch.Font = new Font("Segoe UI", 10F);
            txtProductSearch.Location = new Point(16, 18);
            txtProductSearch.Name = "txtProductSearch";
            txtProductSearch.PlaceholderText = "SKU, ürün adı veya kategori ara…";
            txtProductSearch.Size = new Size(320, 25);
            txtProductSearch.TabIndex = 0;
            // 
            // btnRefreshProducts
            // 
            btnRefreshProducts.BackColor = Color.FromArgb(248, 250, 252);
            btnRefreshProducts.Cursor = Cursors.Hand;
            btnRefreshProducts.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefreshProducts.FlatAppearance.BorderSize = 1;
            btnRefreshProducts.FlatStyle = FlatStyle.Flat;
            btnRefreshProducts.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnRefreshProducts.ForeColor = Color.FromArgb(51, 65, 85);
            btnRefreshProducts.Location = new Point(348, 14);
            btnRefreshProducts.Name = "btnRefreshProducts";
            btnRefreshProducts.Size = new Size(96, 34);
            btnRefreshProducts.TabIndex = 1;
            btnRefreshProducts.Text = "Yenile";
            btnRefreshProducts.UseVisualStyleBackColor = false;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddProduct.BackColor = Color.FromArgb(37, 99, 235);
            btnAddProduct.Cursor = Cursors.Hand;
            btnAddProduct.FlatAppearance.BorderSize = 0;
            btnAddProduct.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnAddProduct.ForeColor = Color.White;
            btnAddProduct.Location = new Point(682, 14);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(124, 34);
            btnAddProduct.TabIndex = 2;
            btnAddProduct.Text = "+ Ürün Ekle";
            btnAddProduct.UseVisualStyleBackColor = false;
            // 
            // btnSalesReport
            // 
            btnSalesReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSalesReport.BackColor = Color.FromArgb(15, 23, 42);
            btnSalesReport.Cursor = Cursors.Hand;
            btnSalesReport.FlatAppearance.BorderSize = 0;
            btnSalesReport.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnSalesReport.FlatStyle = FlatStyle.Flat;
            btnSalesReport.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSalesReport.ForeColor = Color.White;
            btnSalesReport.Location = new Point(818, 14);
            btnSalesReport.Name = "btnSalesReport";
            btnSalesReport.Size = new Size(126, 34);
            btnSalesReport.TabIndex = 3;
            btnSalesReport.Text = "Satış Raporu";
            btnSalesReport.UseVisualStyleBackColor = false;
            // 
            // pnlProductsGridCard
            // 
            pnlProductsGridCard.BackColor = Color.White;
            pnlProductsGridCard.Controls.Add(dgvProducts);
            pnlProductsGridCard.Dock = DockStyle.Fill;
            pnlProductsGridCard.Location = new Point(0, 164);
            pnlProductsGridCard.Name = "pnlProductsGridCard";
            pnlProductsGridCard.Padding = new Padding(12, 8, 12, 12);
            pnlProductsGridCard.Size = new Size(960, 464);
            pnlProductsGridCard.TabIndex = 2;
            // 
            // dgvProducts
            // 
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(12, 8);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.Size = new Size(936, 444);
            dgvProducts.TabIndex = 0;

            // =================================================================
            // TAB 2: STOK YENİLEME (MALİYET FİYATINDAN TEDARİK / ALIM)
            // =================================================================
            tabPage2.BackColor = Color.FromArgb(241, 245, 249);
            tabPage2.Controls.Add(pnlRestockCard);
            tabPage2.Controls.Add(pnlRestockInputCard);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(0);
            tabPage2.Size = new Size(960, 628);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Stok Yenileme";
            // 
            // pnlRestockInputCard
            // 
            pnlRestockInputCard.BackColor = Color.White;
            pnlRestockInputCard.Controls.Add(btnAddToRestock);
            pnlRestockInputCard.Controls.Add(lblRestockLineTotal);
            pnlRestockInputCard.Controls.Add(lblUnitCostPreview);
            pnlRestockInputCard.Controls.Add(nudRestockQuantity);
            pnlRestockInputCard.Controls.Add(lblRestockQty);
            pnlRestockInputCard.Controls.Add(cmbRestockProduct);
            pnlRestockInputCard.Controls.Add(lblRestockProduct);
            pnlRestockInputCard.Controls.Add(lblRestockHeaderTitle);
            pnlRestockInputCard.Dock = DockStyle.Top;
            pnlRestockInputCard.Location = new Point(0, 0);
            pnlRestockInputCard.Name = "pnlRestockInputCard";
            pnlRestockInputCard.Size = new Size(960, 126);
            pnlRestockInputCard.TabIndex = 0;
            // 
            // lblRestockHeaderTitle
            // 
            lblRestockHeaderTitle.AutoSize = true;
            lblRestockHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRestockHeaderTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRestockHeaderTitle.Location = new Point(20, 14);
            lblRestockHeaderTitle.Name = "lblRestockHeaderTitle";
            lblRestockHeaderTitle.Text = "Stok Yenileme (Birim Maliyetten Ürün Alımı)";
            // 
            // lblRestockProduct
            // 
            lblRestockProduct.AutoSize = true;
            lblRestockProduct.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblRestockProduct.ForeColor = Color.FromArgb(100, 116, 139);
            lblRestockProduct.Location = new Point(20, 48);
            lblRestockProduct.Name = "lblRestockProduct";
            lblRestockProduct.Text = "ÜRÜN SEÇİMİ";
            // 
            // cmbRestockProduct
            // 
            cmbRestockProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRestockProduct.Font = new Font("Segoe UI", 10F);
            cmbRestockProduct.FormattingEnabled = true;
            cmbRestockProduct.Location = new Point(20, 70);
            cmbRestockProduct.Name = "cmbRestockProduct";
            cmbRestockProduct.Size = new Size(272, 25);
            cmbRestockProduct.TabIndex = 0;
            // 
            // lblRestockQty
            // 
            lblRestockQty.AutoSize = true;
            lblRestockQty.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblRestockQty.ForeColor = Color.FromArgb(100, 116, 139);
            lblRestockQty.Location = new Point(308, 48);
            lblRestockQty.Name = "lblRestockQty";
            lblRestockQty.Text = "EKLENECEK ADET";
            // 
            // nudRestockQuantity
            // 
            nudRestockQuantity.BorderStyle = BorderStyle.FixedSingle;
            nudRestockQuantity.Font = new Font("Segoe UI", 10F);
            nudRestockQuantity.Location = new Point(308, 70);
            nudRestockQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudRestockQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRestockQuantity.Name = "nudRestockQuantity";
            nudRestockQuantity.Size = new Size(96, 25);
            nudRestockQuantity.TabIndex = 1;
            nudRestockQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblUnitCostPreview
            // 
            lblUnitCostPreview.BackColor = Color.FromArgb(248, 250, 252);
            lblUnitCostPreview.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblUnitCostPreview.ForeColor = Color.FromArgb(51, 65, 85);
            lblUnitCostPreview.Location = new Point(418, 58);
            lblUnitCostPreview.Name = "lblUnitCostPreview";
            lblUnitCostPreview.Padding = new Padding(10, 4, 10, 4);
            lblUnitCostPreview.Size = new Size(204, 46);
            lblUnitCostPreview.TabIndex = 2;
            lblUnitCostPreview.Text = "Birim Maliyet: 0,00 ₺\r\nMevcut Stok: 0 • Eşik: 0";
            lblUnitCostPreview.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRestockLineTotal
            // 
            lblRestockLineTotal.BackColor = Color.FromArgb(239, 246, 255);
            lblRestockLineTotal.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRestockLineTotal.ForeColor = Color.FromArgb(30, 58, 138);
            lblRestockLineTotal.Location = new Point(632, 58);
            lblRestockLineTotal.Name = "lblRestockLineTotal";
            lblRestockLineTotal.Padding = new Padding(10, 4, 10, 4);
            lblRestockLineTotal.Size = new Size(162, 46);
            lblRestockLineTotal.TabIndex = 3;
            lblRestockLineTotal.Text = "Alım Maliyeti:\r\n0,00 ₺";
            lblRestockLineTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAddToRestock
            // 
            btnAddToRestock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddToRestock.BackColor = Color.FromArgb(37, 99, 235);
            btnAddToRestock.Cursor = Cursors.Hand;
            btnAddToRestock.FlatAppearance.BorderSize = 0;
            btnAddToRestock.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnAddToRestock.FlatStyle = FlatStyle.Flat;
            btnAddToRestock.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAddToRestock.ForeColor = Color.White;
            btnAddToRestock.Location = new Point(806, 62);
            btnAddToRestock.Name = "btnAddToRestock";
            btnAddToRestock.Size = new Size(134, 38);
            btnAddToRestock.TabIndex = 4;
            btnAddToRestock.Text = "+ Listeye Ekle";
            btnAddToRestock.UseVisualStyleBackColor = false;
            // 
            // pnlRestockCard
            // 
            pnlRestockCard.BackColor = Color.White;
            pnlRestockCard.Controls.Add(dgvRestock);
            pnlRestockCard.Controls.Add(pnlRestockFooter);
            pnlRestockCard.Dock = DockStyle.Fill;
            pnlRestockCard.Location = new Point(0, 126);
            pnlRestockCard.Name = "pnlRestockCard";
            pnlRestockCard.Padding = new Padding(12, 14, 12, 0);
            pnlRestockCard.Size = new Size(960, 502);
            pnlRestockCard.TabIndex = 1;
            // 
            // dgvRestock
            // 
            dgvRestock.Dock = DockStyle.Fill;
            dgvRestock.Location = new Point(12, 14);
            dgvRestock.Name = "dgvRestock";
            dgvRestock.ReadOnly = true;
            dgvRestock.Size = new Size(936, 412);
            dgvRestock.TabIndex = 0;
            // 
            // pnlRestockFooter
            // 
            pnlRestockFooter.BackColor = Color.FromArgb(248, 250, 252);
            pnlRestockFooter.Controls.Add(btnCompleteRestock);
            pnlRestockFooter.Controls.Add(lblRestockTotal);
            pnlRestockFooter.Controls.Add(btnClearRestock);
            pnlRestockFooter.Controls.Add(btnRemoveRestockItem);
            pnlRestockFooter.Dock = DockStyle.Bottom;
            pnlRestockFooter.Location = new Point(12, 426);
            pnlRestockFooter.Name = "pnlRestockFooter";
            pnlRestockFooter.Size = new Size(936, 76);
            pnlRestockFooter.TabIndex = 1;
            // 
            // btnRemoveRestockItem
            // 
            btnRemoveRestockItem.BackColor = Color.White;
            btnRemoveRestockItem.Cursor = Cursors.Hand;
            btnRemoveRestockItem.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRemoveRestockItem.FlatAppearance.BorderSize = 1;
            btnRemoveRestockItem.FlatStyle = FlatStyle.Flat;
            btnRemoveRestockItem.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnRemoveRestockItem.ForeColor = Color.FromArgb(71, 85, 105);
            btnRemoveRestockItem.Location = new Point(14, 18);
            btnRemoveRestockItem.Name = "btnRemoveRestockItem";
            btnRemoveRestockItem.Size = new Size(138, 38);
            btnRemoveRestockItem.TabIndex = 0;
            btnRemoveRestockItem.Text = "Seçili Kalemi Sil";
            btnRemoveRestockItem.UseVisualStyleBackColor = false;
            // 
            // btnClearRestock
            // 
            btnClearRestock.BackColor = Color.White;
            btnClearRestock.Cursor = Cursors.Hand;
            btnClearRestock.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnClearRestock.FlatAppearance.BorderSize = 1;
            btnClearRestock.FlatStyle = FlatStyle.Flat;
            btnClearRestock.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnClearRestock.ForeColor = Color.FromArgb(185, 28, 28);
            btnClearRestock.Location = new Point(164, 18);
            btnClearRestock.Name = "btnClearRestock";
            btnClearRestock.Size = new Size(128, 38);
            btnClearRestock.TabIndex = 1;
            btnClearRestock.Text = "Listeyi Temizle";
            btnClearRestock.UseVisualStyleBackColor = false;
            // 
            // lblRestockTotal
            // 
            lblRestockTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRestockTotal.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblRestockTotal.ForeColor = Color.FromArgb(15, 23, 42);
            lblRestockTotal.Location = new Point(406, 22);
            lblRestockTotal.Name = "lblRestockTotal";
            lblRestockTotal.Size = new Size(304, 30);
            lblRestockTotal.TabIndex = 2;
            lblRestockTotal.Text = "Toplam Maliyet: 0,00 ₺";
            lblRestockTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCompleteRestock
            // 
            btnCompleteRestock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCompleteRestock.BackColor = Color.FromArgb(5, 150, 105);
            btnCompleteRestock.Cursor = Cursors.Hand;
            btnCompleteRestock.FlatAppearance.BorderSize = 0;
            btnCompleteRestock.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            btnCompleteRestock.FlatStyle = FlatStyle.Flat;
            btnCompleteRestock.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnCompleteRestock.ForeColor = Color.White;
            btnCompleteRestock.Location = new Point(722, 16);
            btnCompleteRestock.Name = "btnCompleteRestock";
            btnCompleteRestock.Size = new Size(200, 42);
            btnCompleteRestock.TabIndex = 3;
            btnCompleteRestock.Text = "Stok Yenilemeyi Tamamla";
            btnCompleteRestock.UseVisualStyleBackColor = false;

            // =================================================================
            // TAB 3: STOK TAHMİNİ (AI)
            // =================================================================
            tabPage3.BackColor = Color.FromArgb(241, 245, 249);
            tabPage3.Controls.Add(pnlForecastGridCard);
            tabPage3.Controls.Add(pnlForecastHeader);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(0);
            tabPage3.Size = new Size(960, 628);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Stok Tahmini";
            // 
            // pnlForecastHeader
            // 
            pnlForecastHeader.BackColor = Color.White;
            pnlForecastHeader.Controls.Add(btnRefreshForecasts);
            pnlForecastHeader.Controls.Add(lblForecastStatus);
            pnlForecastHeader.Controls.Add(lblForecastTitle);
            pnlForecastHeader.Dock = DockStyle.Top;
            pnlForecastHeader.Location = new Point(0, 0);
            pnlForecastHeader.Name = "pnlForecastHeader";
            pnlForecastHeader.Size = new Size(960, 76);
            pnlForecastHeader.TabIndex = 0;
            // 
            // lblForecastTitle
            // 
            lblForecastTitle.AutoSize = true;
            lblForecastTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblForecastTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblForecastTitle.Location = new Point(20, 14);
            lblForecastTitle.Name = "lblForecastTitle";
            lblForecastTitle.Text = "Yapay Zekâ Destekli Talep ve Stok Tahmini";
            // 
            // lblForecastStatus
            // 
            lblForecastStatus.AutoSize = true;
            lblForecastStatus.Font = new Font("Segoe UI", 9.5F);
            lblForecastStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblForecastStatus.Location = new Point(22, 44);
            lblForecastStatus.Name = "lblForecastStatus";
            lblForecastStatus.Text = "Tahmin verisi bekleniyor…";
            // 
            // btnRefreshForecasts
            // 
            btnRefreshForecasts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshForecasts.BackColor = Color.FromArgb(37, 99, 235);
            btnRefreshForecasts.Cursor = Cursors.Hand;
            btnRefreshForecasts.FlatAppearance.BorderSize = 0;
            btnRefreshForecasts.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnRefreshForecasts.FlatStyle = FlatStyle.Flat;
            btnRefreshForecasts.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnRefreshForecasts.ForeColor = Color.White;
            btnRefreshForecasts.Location = new Point(786, 19);
            btnRefreshForecasts.Name = "btnRefreshForecasts";
            btnRefreshForecasts.Size = new Size(154, 38);
            btnRefreshForecasts.TabIndex = 0;
            btnRefreshForecasts.Text = "Tahminleri Yenile";
            btnRefreshForecasts.UseVisualStyleBackColor = false;
            // 
            // pnlForecastGridCard
            // 
            pnlForecastGridCard.BackColor = Color.White;
            pnlForecastGridCard.Controls.Add(dgvForecasts);
            pnlForecastGridCard.Dock = DockStyle.Fill;
            pnlForecastGridCard.Location = new Point(0, 76);
            pnlForecastGridCard.Name = "pnlForecastGridCard";
            pnlForecastGridCard.Padding = new Padding(12, 8, 12, 12);
            pnlForecastGridCard.Size = new Size(960, 552);
            pnlForecastGridCard.TabIndex = 1;
            // 
            // dgvForecasts
            // 
            dgvForecasts.Dock = DockStyle.Fill;
            dgvForecasts.Location = new Point(12, 8);
            dgvForecasts.Name = "dgvForecasts";
            dgvForecasts.ReadOnly = true;
            dgvForecasts.Size = new Size(936, 532);
            dgvForecasts.TabIndex = 0;

            // =================================================================
            // TAB 4: TEHLİKE LİSTESİ
            // =================================================================
            tabPage4.BackColor = Color.FromArgb(241, 245, 249);
            tabPage4.Controls.Add(pnlDangerGridCard);
            tabPage4.Controls.Add(pnlDangerHeader);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(0);
            tabPage4.Size = new Size(960, 628);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Tehlike Listesi";
            // 
            // pnlDangerHeader
            // 
            pnlDangerHeader.BackColor = Color.FromArgb(254, 242, 242);
            pnlDangerHeader.Controls.Add(btnRefreshDanger);
            pnlDangerHeader.Controls.Add(lblDangerStatus);
            pnlDangerHeader.Controls.Add(lblDangerTitle);
            pnlDangerHeader.Controls.Add(pnlDangerAccent);
            pnlDangerHeader.Dock = DockStyle.Top;
            pnlDangerHeader.Location = new Point(0, 0);
            pnlDangerHeader.Name = "pnlDangerHeader";
            pnlDangerHeader.Size = new Size(960, 78);
            pnlDangerHeader.TabIndex = 0;
            // 
            // pnlDangerAccent
            // 
            pnlDangerAccent.BackColor = Color.FromArgb(220, 38, 38);
            pnlDangerAccent.Dock = DockStyle.Left;
            pnlDangerAccent.Location = new Point(0, 0);
            pnlDangerAccent.Name = "pnlDangerAccent";
            pnlDangerAccent.Size = new Size(6, 78);
            // 
            // lblDangerTitle
            // 
            lblDangerTitle.AutoSize = true;
            lblDangerTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDangerTitle.ForeColor = Color.FromArgb(153, 27, 27);
            lblDangerTitle.Location = new Point(22, 14);
            lblDangerTitle.Name = "lblDangerTitle";
            lblDangerTitle.Text = "Kritik Stok ve Sipariş Öncelik Listesi";
            // 
            // lblDangerStatus
            // 
            lblDangerStatus.AutoSize = true;
            lblDangerStatus.Font = new Font("Segoe UI", 9.5F);
            lblDangerStatus.ForeColor = Color.FromArgb(127, 29, 29);
            lblDangerStatus.Location = new Point(24, 44);
            lblDangerStatus.Name = "lblDangerStatus";
            lblDangerStatus.Text = "Tehlike listesi bekleniyor…";
            // 
            // btnRefreshDanger
            // 
            btnRefreshDanger.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshDanger.BackColor = Color.FromArgb(220, 38, 38);
            btnRefreshDanger.Cursor = Cursors.Hand;
            btnRefreshDanger.FlatAppearance.BorderSize = 0;
            btnRefreshDanger.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnRefreshDanger.FlatStyle = FlatStyle.Flat;
            btnRefreshDanger.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnRefreshDanger.ForeColor = Color.White;
            btnRefreshDanger.Location = new Point(798, 20);
            btnRefreshDanger.Name = "btnRefreshDanger";
            btnRefreshDanger.Size = new Size(142, 38);
            btnRefreshDanger.TabIndex = 0;
            btnRefreshDanger.Text = "Listeyi Yenile";
            btnRefreshDanger.UseVisualStyleBackColor = false;
            // 
            // pnlDangerGridCard
            // 
            pnlDangerGridCard.BackColor = Color.White;
            pnlDangerGridCard.Controls.Add(dgvDangerList);
            pnlDangerGridCard.Dock = DockStyle.Fill;
            pnlDangerGridCard.Location = new Point(0, 78);
            pnlDangerGridCard.Name = "pnlDangerGridCard";
            pnlDangerGridCard.Padding = new Padding(12, 8, 12, 12);
            pnlDangerGridCard.Size = new Size(960, 550);
            pnlDangerGridCard.TabIndex = 1;
            // 
            // dgvDangerList
            // 
            dgvDangerList.Dock = DockStyle.Fill;
            dgvDangerList.Location = new Point(12, 8);
            dgvDangerList.Name = "dgvDangerList";
            dgvDangerList.ReadOnly = true;
            dgvDangerList.Size = new Size(936, 530);
            dgvDangerList.TabIndex = 0;

            // =================================================================
            // TAB 5: STOK SOHBETİ (AI)
            // =================================================================
            tabPage5.BackColor = Color.FromArgb(241, 245, 249);
            tabPage5.Controls.Add(pnlChatCard);
            tabPage5.Controls.Add(pnlChatHeader);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(0);
            tabPage5.Size = new Size(960, 628);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Stok Sohbeti";
            // 
            // pnlChatHeader
            // 
            pnlChatHeader.BackColor = Color.White;
            pnlChatHeader.Controls.Add(lblChatSubtitle);
            pnlChatHeader.Controls.Add(lblChatTitle);
            pnlChatHeader.Dock = DockStyle.Top;
            pnlChatHeader.Location = new Point(0, 0);
            pnlChatHeader.Name = "pnlChatHeader";
            pnlChatHeader.Size = new Size(960, 74);
            pnlChatHeader.TabIndex = 0;
            // 
            // lblChatTitle
            // 
            lblChatTitle.AutoSize = true;
            lblChatTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblChatTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblChatTitle.Location = new Point(20, 14);
            lblChatTitle.Name = "lblChatTitle";
            lblChatTitle.Text = "StockPulse AI Stok Asistanı";
            // 
            // lblChatSubtitle
            // 
            lblChatSubtitle.AutoSize = true;
            lblChatSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblChatSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblChatSubtitle.Location = new Point(22, 42);
            lblChatSubtitle.Name = "lblChatSubtitle";
            lblChatSubtitle.Text = "Stok durumu, tükenme tarihi, tehlike listesi ve sipariş önerileri hakkında Türkçe sorular sorun.";
            // 
            // pnlChatCard
            // 
            pnlChatCard.BackColor = Color.White;
            pnlChatCard.Controls.Add(rtbChatHistory);
            pnlChatCard.Controls.Add(pnlChatInput);
            pnlChatCard.Controls.Add(pnlChatSuggestions);
            pnlChatCard.Dock = DockStyle.Fill;
            pnlChatCard.Location = new Point(0, 74);
            pnlChatCard.Name = "pnlChatCard";
            pnlChatCard.Padding = new Padding(16, 8, 16, 16);
            pnlChatCard.Size = new Size(960, 554);
            pnlChatCard.TabIndex = 1;
            // 
            // pnlChatSuggestions
            // 
            pnlChatSuggestions.BackColor = Color.FromArgb(248, 250, 252);
            pnlChatSuggestions.Controls.Add(btnPromptOrder);
            pnlChatSuggestions.Controls.Add(btnPromptSummary);
            pnlChatSuggestions.Controls.Add(btnPromptDanger);
            pnlChatSuggestions.Controls.Add(lblSuggestions);
            pnlChatSuggestions.Dock = DockStyle.Top;
            pnlChatSuggestions.Location = new Point(16, 8);
            pnlChatSuggestions.Name = "pnlChatSuggestions";
            pnlChatSuggestions.Size = new Size(928, 46);
            pnlChatSuggestions.TabIndex = 0;
            // 
            // lblSuggestions
            // 
            lblSuggestions.AutoSize = true;
            lblSuggestions.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblSuggestions.ForeColor = Color.FromArgb(100, 116, 139);
            lblSuggestions.Location = new Point(12, 16);
            lblSuggestions.Name = "lblSuggestions";
            lblSuggestions.Text = "Hızlı Sorular:";
            // 
            // btnPromptDanger
            // 
            btnPromptDanger.BackColor = Color.White;
            btnPromptDanger.Cursor = Cursors.Hand;
            btnPromptDanger.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnPromptDanger.FlatAppearance.BorderSize = 1;
            btnPromptDanger.FlatStyle = FlatStyle.Flat;
            btnPromptDanger.Font = new Font("Segoe UI", 8.5F);
            btnPromptDanger.ForeColor = Color.FromArgb(30, 58, 138);
            btnPromptDanger.Location = new Point(108, 9);
            btnPromptDanger.Name = "btnPromptDanger";
            btnPromptDanger.Size = new Size(168, 28);
            btnPromptDanger.TabIndex = 1;
            btnPromptDanger.Text = "Tehlike listesini göster";
            btnPromptDanger.UseVisualStyleBackColor = false;
            // 
            // btnPromptSummary
            // 
            btnPromptSummary.BackColor = Color.White;
            btnPromptSummary.Cursor = Cursors.Hand;
            btnPromptSummary.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnPromptSummary.FlatAppearance.BorderSize = 1;
            btnPromptSummary.FlatStyle = FlatStyle.Flat;
            btnPromptSummary.Font = new Font("Segoe UI", 8.5F);
            btnPromptSummary.ForeColor = Color.FromArgb(30, 58, 138);
            btnPromptSummary.Location = new Point(286, 9);
            btnPromptSummary.Name = "btnPromptSummary";
            btnPromptSummary.Size = new Size(156, 28);
            btnPromptSummary.TabIndex = 2;
            btnPromptSummary.Text = "Genel stok özeti ver";
            btnPromptSummary.UseVisualStyleBackColor = false;
            // 
            // btnPromptOrder
            // 
            btnPromptOrder.BackColor = Color.White;
            btnPromptOrder.Cursor = Cursors.Hand;
            btnPromptOrder.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnPromptOrder.FlatAppearance.BorderSize = 1;
            btnPromptOrder.FlatStyle = FlatStyle.Flat;
            btnPromptOrder.Font = new Font("Segoe UI", 8.5F);
            btnPromptOrder.ForeColor = Color.FromArgb(30, 58, 138);
            btnPromptOrder.Location = new Point(452, 9);
            btnPromptOrder.Name = "btnPromptOrder";
            btnPromptOrder.Size = new Size(216, 28);
            btnPromptOrder.TabIndex = 3;
            btnPromptOrder.Text = "Hangi ürünlerden sipariş vermeliyim?";
            btnPromptOrder.UseVisualStyleBackColor = false;
            // 
            // rtbChatHistory
            // 
            rtbChatHistory.BackColor = Color.FromArgb(248, 250, 252);
            rtbChatHistory.BorderStyle = BorderStyle.None;
            rtbChatHistory.Dock = DockStyle.Fill;
            rtbChatHistory.Font = new Font("Segoe UI", 10F);
            rtbChatHistory.Location = new Point(16, 54);
            rtbChatHistory.Name = "rtbChatHistory";
            rtbChatHistory.ReadOnly = true;
            rtbChatHistory.Size = new Size(928, 426);
            rtbChatHistory.TabIndex = 1;
            rtbChatHistory.Text = "";
            // 
            // pnlChatInput
            // 
            pnlChatInput.BackColor = Color.White;
            pnlChatInput.Controls.Add(btnSendChat);
            pnlChatInput.Controls.Add(txtChatInput);
            pnlChatInput.Dock = DockStyle.Bottom;
            pnlChatInput.Location = new Point(16, 480);
            pnlChatInput.Name = "pnlChatInput";
            pnlChatInput.Padding = new Padding(0, 12, 0, 0);
            pnlChatInput.Size = new Size(928, 58);
            pnlChatInput.TabIndex = 2;
            // 
            // txtChatInput
            // 
            txtChatInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtChatInput.BorderStyle = BorderStyle.FixedSingle;
            txtChatInput.Font = new Font("Segoe UI", 10.5F);
            txtChatInput.Location = new Point(0, 16);
            txtChatInput.Name = "txtChatInput";
            txtChatInput.PlaceholderText = "Stok sorunuzu yazın ve Enter'a basın…";
            txtChatInput.Size = new Size(786, 26);
            txtChatInput.TabIndex = 0;
            // 
            // btnSendChat
            // 
            btnSendChat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSendChat.BackColor = Color.FromArgb(37, 99, 235);
            btnSendChat.Cursor = Cursors.Hand;
            btnSendChat.FlatAppearance.BorderSize = 0;
            btnSendChat.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSendChat.FlatStyle = FlatStyle.Flat;
            btnSendChat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnSendChat.ForeColor = Color.White;
            btnSendChat.Location = new Point(798, 12);
            btnSendChat.Name = "btnSendChat";
            btnSendChat.Size = new Size(130, 38);
            btnSendChat.TabIndex = 1;
            btnSendChat.Text = "Gönder";
            btnSendChat.UseVisualStyleBackColor = false;

            // =================================================================
            // TAB 6: KULLANICI YÖNETİMİ
            // =================================================================
            tabPage6.BackColor = Color.FromArgb(241, 245, 249);
            tabPage6.Controls.Add(pnlUsersGridCard);
            tabPage6.Controls.Add(pnlUsersToolbar);
            tabPage6.Controls.Add(pnlUsersHeader);
            tabPage6.Location = new Point(4, 24);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(0);
            tabPage6.Size = new Size(960, 628);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "Kullanıcı Yönetimi";
            // 
            // pnlUsersHeader
            // 
            pnlUsersHeader.BackColor = Color.White;
            pnlUsersHeader.Controls.Add(lblUsersSummary);
            pnlUsersHeader.Controls.Add(lblUsersTitle);
            pnlUsersHeader.Dock = DockStyle.Top;
            pnlUsersHeader.Location = new Point(0, 0);
            pnlUsersHeader.Name = "pnlUsersHeader";
            pnlUsersHeader.Size = new Size(960, 74);
            pnlUsersHeader.TabIndex = 0;
            // 
            // lblUsersTitle
            // 
            lblUsersTitle.AutoSize = true;
            lblUsersTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblUsersTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblUsersTitle.Location = new Point(20, 14);
            lblUsersTitle.Name = "lblUsersTitle";
            lblUsersTitle.Text = "Kullanıcı ve Yetki Yönetimi";
            // 
            // lblUsersSummary
            // 
            lblUsersSummary.AutoSize = true;
            lblUsersSummary.Font = new Font("Segoe UI", 9.5F);
            lblUsersSummary.ForeColor = Color.FromArgb(100, 116, 139);
            lblUsersSummary.Location = new Point(22, 42);
            lblUsersSummary.Name = "lblUsersSummary";
            lblUsersSummary.Text = "Kayıtlı kullanıcıların rollerini görüntüleyin ve yönetici yetkisi atayın.";
            // 
            // pnlUsersToolbar
            // 
            pnlUsersToolbar.BackColor = Color.FromArgb(248, 250, 252);
            pnlUsersToolbar.Controls.Add(btnMakeUser);
            pnlUsersToolbar.Controls.Add(btnMakeAdmin);
            pnlUsersToolbar.Controls.Add(btnRefreshUsers);
            pnlUsersToolbar.Controls.Add(txtUserSearch);
            pnlUsersToolbar.Dock = DockStyle.Top;
            pnlUsersToolbar.Location = new Point(0, 74);
            pnlUsersToolbar.Name = "pnlUsersToolbar";
            pnlUsersToolbar.Size = new Size(960, 62);
            pnlUsersToolbar.TabIndex = 1;
            // 
            // txtUserSearch
            // 
            txtUserSearch.BorderStyle = BorderStyle.FixedSingle;
            txtUserSearch.Font = new Font("Segoe UI", 10F);
            txtUserSearch.Location = new Point(20, 18);
            txtUserSearch.Name = "txtUserSearch";
            txtUserSearch.PlaceholderText = "Ad soyad veya kullanıcı adı ara…";
            txtUserSearch.Size = new Size(290, 25);
            txtUserSearch.TabIndex = 0;
            // 
            // btnRefreshUsers
            // 
            btnRefreshUsers.BackColor = Color.White;
            btnRefreshUsers.Cursor = Cursors.Hand;
            btnRefreshUsers.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefreshUsers.FlatAppearance.BorderSize = 1;
            btnRefreshUsers.FlatStyle = FlatStyle.Flat;
            btnRefreshUsers.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnRefreshUsers.ForeColor = Color.FromArgb(51, 65, 85);
            btnRefreshUsers.Location = new Point(322, 14);
            btnRefreshUsers.Name = "btnRefreshUsers";
            btnRefreshUsers.Size = new Size(96, 34);
            btnRefreshUsers.TabIndex = 1;
            btnRefreshUsers.Text = "Yenile";
            btnRefreshUsers.UseVisualStyleBackColor = false;
            // 
            // btnMakeAdmin
            // 
            btnMakeAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMakeAdmin.BackColor = Color.FromArgb(37, 99, 235);
            btnMakeAdmin.Cursor = Cursors.Hand;
            btnMakeAdmin.FlatAppearance.BorderSize = 0;
            btnMakeAdmin.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnMakeAdmin.FlatStyle = FlatStyle.Flat;
            btnMakeAdmin.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnMakeAdmin.ForeColor = Color.White;
            btnMakeAdmin.Location = new Point(576, 14);
            btnMakeAdmin.Name = "btnMakeAdmin";
            btnMakeAdmin.Size = new Size(174, 34);
            btnMakeAdmin.TabIndex = 2;
            btnMakeAdmin.Text = "Yönetici Yap (Admin)";
            btnMakeAdmin.UseVisualStyleBackColor = false;
            // 
            // btnMakeUser
            // 
            btnMakeUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMakeUser.BackColor = Color.White;
            btnMakeUser.Cursor = Cursors.Hand;
            btnMakeUser.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnMakeUser.FlatAppearance.BorderSize = 1;
            btnMakeUser.FlatStyle = FlatStyle.Flat;
            btnMakeUser.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnMakeUser.ForeColor = Color.FromArgb(51, 65, 85);
            btnMakeUser.Location = new Point(762, 14);
            btnMakeUser.Name = "btnMakeUser";
            btnMakeUser.Size = new Size(178, 34);
            btnMakeUser.TabIndex = 3;
            btnMakeUser.Text = "Standart Kullanıcı Yap";
            btnMakeUser.UseVisualStyleBackColor = false;
            // 
            // pnlUsersGridCard
            // 
            pnlUsersGridCard.BackColor = Color.White;
            pnlUsersGridCard.Controls.Add(dgvUsers);
            pnlUsersGridCard.Dock = DockStyle.Fill;
            pnlUsersGridCard.Location = new Point(0, 136);
            pnlUsersGridCard.Name = "pnlUsersGridCard";
            pnlUsersGridCard.Padding = new Padding(12, 8, 12, 12);
            pnlUsersGridCard.Size = new Size(960, 492);
            pnlUsersGridCard.TabIndex = 2;
            // 
            // dgvUsers
            // 
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(12, 8);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.Size = new Size(936, 472);
            dgvUsers.TabIndex = 0;

            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1240, 760);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1040, 660);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StockPulse AI - Yönetici Paneli";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlContent.ResumeLayout(false);
            tabControlMain.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tlpProductsKpi.ResumeLayout(false);
            pnlKpiTotal.ResumeLayout(false);
            pnlKpiTotal.PerformLayout();
            pnlKpiActive.ResumeLayout(false);
            pnlKpiActive.PerformLayout();
            pnlKpiCritical.ResumeLayout(false);
            pnlKpiCritical.PerformLayout();
            pnlKpiStock.ResumeLayout(false);
            pnlKpiStock.PerformLayout();
            pnlProductsToolbar.ResumeLayout(false);
            pnlProductsToolbar.PerformLayout();
            pnlProductsGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            tabPage2.ResumeLayout(false);
            pnlRestockInputCard.ResumeLayout(false);
            pnlRestockInputCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRestockQuantity).EndInit();
            pnlRestockCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRestock).EndInit();
            pnlRestockFooter.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            pnlForecastHeader.ResumeLayout(false);
            pnlForecastHeader.PerformLayout();
            pnlForecastGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvForecasts).EndInit();
            tabPage4.ResumeLayout(false);
            pnlDangerHeader.ResumeLayout(false);
            pnlDangerHeader.PerformLayout();
            pnlDangerGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDangerList).EndInit();
            tabPage5.ResumeLayout(false);
            pnlChatHeader.ResumeLayout(false);
            pnlChatHeader.PerformLayout();
            pnlChatCard.ResumeLayout(false);
            pnlChatSuggestions.ResumeLayout(false);
            pnlChatSuggestions.PerformLayout();
            pnlChatInput.ResumeLayout(false);
            pnlChatInput.PerformLayout();
            tabPage6.ResumeLayout(false);
            pnlUsersHeader.ResumeLayout(false);
            pnlUsersHeader.PerformLayout();
            pnlUsersToolbar.ResumeLayout(false);
            pnlUsersToolbar.PerformLayout();
            pnlUsersGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblBrand;
        private Label lblRoleBadge;
        private Label lblApiStatus;
        private Label lblUserInfo;
        private Button btnLogout;
        private Panel pnlSidebar;
        private Label lblSidebarSection;
        private Button btnNavProducts;
        private Button btnNavRestock;
        private Button btnNavForecasts;
        private Button btnNavDanger;
        private Button btnNavChat;
        private Button btnNavUsers;
        private Label lblSidebarFooter;
        private Panel pnlContent;
        private TabControl tabControlMain;
        private TabPage tabPage1;
        private TableLayoutPanel tlpProductsKpi;
        private Panel pnlKpiTotal;
        private Panel pnlKpiTotalAccent;
        private Label lblKpiTotalTitle;
        private Label lblKpiTotalValue;
        private Panel pnlKpiActive;
        private Panel pnlKpiActiveAccent;
        private Label lblKpiActiveTitle;
        private Label lblKpiActiveValue;
        private Panel pnlKpiCritical;
        private Panel pnlKpiCriticalAccent;
        private Label lblKpiCriticalTitle;
        private Label lblKpiCriticalValue;
        private Panel pnlKpiStock;
        private Panel pnlKpiStockAccent;
        private Label lblKpiStockTitle;
        private Label lblKpiStockValue;
        private Panel pnlProductsToolbar;
        private TextBox txtProductSearch;
        private Button btnRefreshProducts;
        private Button btnAddProduct;
        private Button btnSalesReport;
        private Panel pnlProductsGridCard;
        private DataGridView dgvProducts;
        private TabPage tabPage2;
        private Panel pnlRestockInputCard;
        private Label lblRestockHeaderTitle;
        private Label lblRestockProduct;
        private ComboBox cmbRestockProduct;
        private Label lblRestockQty;
        private NumericUpDown nudRestockQuantity;
        private Label lblUnitCostPreview;
        private Label lblRestockLineTotal;
        private Button btnAddToRestock;
        private Panel pnlRestockCard;
        private DataGridView dgvRestock;
        private Panel pnlRestockFooter;
        private Button btnRemoveRestockItem;
        private Button btnClearRestock;
        private Label lblRestockTotal;
        private Button btnCompleteRestock;
        private TabPage tabPage3;
        private Panel pnlForecastHeader;
        private Label lblForecastTitle;
        private Label lblForecastStatus;
        private Button btnRefreshForecasts;
        private Panel pnlForecastGridCard;
        private DataGridView dgvForecasts;
        private TabPage tabPage4;
        private Panel pnlDangerHeader;
        private Panel pnlDangerAccent;
        private Label lblDangerTitle;
        private Label lblDangerStatus;
        private Button btnRefreshDanger;
        private Panel pnlDangerGridCard;
        private DataGridView dgvDangerList;
        private TabPage tabPage5;
        private Panel pnlChatHeader;
        private Label lblChatTitle;
        private Label lblChatSubtitle;
        private Panel pnlChatCard;
        private Panel pnlChatSuggestions;
        private Label lblSuggestions;
        private Button btnPromptDanger;
        private Button btnPromptSummary;
        private Button btnPromptOrder;
        private RichTextBox rtbChatHistory;
        private Panel pnlChatInput;
        private TextBox txtChatInput;
        private Button btnSendChat;
        private TabPage tabPage6;
        private Panel pnlUsersHeader;
        private Label lblUsersTitle;
        private Label lblUsersSummary;
        private Panel pnlUsersToolbar;
        private TextBox txtUserSearch;
        private Button btnRefreshUsers;
        private Button btnMakeAdmin;
        private Button btnMakeUser;
        private Panel pnlUsersGridCard;
        private DataGridView dgvUsers;
    }
}
