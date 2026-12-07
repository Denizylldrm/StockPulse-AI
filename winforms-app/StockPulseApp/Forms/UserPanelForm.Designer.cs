namespace StockPulseApp.Forms
{
    partial class UserPanelForm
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
            lblUserInfo = new Label();
            btnLogout = new Button();
            pnlSidebar = new Panel();
            lblSidebarSection = new Label();
            btnNavCatalog = new Button();
            btnNavCart = new Button();
            btnNavOrders = new Button();
            lblSidebarFooter = new Label();
            pnlContent = new Panel();
            tabControlUser = new TabControl();
            tabCatalog = new TabPage();
            pnlCatalogHeader = new Panel();
            lblCatalogTitle = new Label();
            lblCatalogSubtitle = new Label();
            pnlCatalogToolbar = new Panel();
            txtCatalogSearch = new TextBox();
            btnRefreshCatalog = new Button();
            lblCatalogQty = new Label();
            nudCatalogQty = new NumericUpDown();
            btnQuickAddToCart = new Button();
            pnlCatalogGridCard = new Panel();
            dgvCatalog = new DataGridView();
            tabCart = new TabPage();
            pnlCartInputCard = new Panel();
            lblCartHeaderTitle = new Label();
            lblCartProduct = new Label();
            cmbCartProduct = new ComboBox();
            lblCartQty = new Label();
            nudCartQuantity = new NumericUpDown();
            lblCartUnitPrice = new Label();
            lblCartLineTotal = new Label();
            btnAddToCart = new Button();
            pnlCartGridCard = new Panel();
            dgvCart = new DataGridView();
            pnlCartFooter = new Panel();
            btnRemoveItem = new Button();
            btnClearCart = new Button();
            lblCartTotal = new Label();
            btnCompletePurchase = new Button();
            tabOrders = new TabPage();
            pnlOrdersHeader = new Panel();
            lblOrdersTitle = new Label();
            lblOrdersSummary = new Label();
            btnRefreshOrders = new Button();
            pnlOrdersGridCard = new Panel();
            dgvOrders = new DataGridView();

            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            tabControlUser.SuspendLayout();
            tabCatalog.SuspendLayout();
            pnlCatalogHeader.SuspendLayout();
            pnlCatalogToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCatalogQty).BeginInit();
            pnlCatalogGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCatalog).BeginInit();
            tabCart.SuspendLayout();
            pnlCartInputCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCartQuantity).BeginInit();
            pnlCartGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlCartFooter.SuspendLayout();
            tabOrders.SuspendLayout();
            pnlOrdersHeader.SuspendLayout();
            pnlOrdersGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblRoleBadge);
            pnlHeader.Controls.Add(lblBrand);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1180, 64);
            pnlHeader.TabIndex = 0;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(20, 17);
            lblBrand.Name = "lblBrand";
            lblBrand.Text = "StockPulse AI";
            // 
            // lblRoleBadge
            // 
            lblRoleBadge.BackColor = Color.FromArgb(5, 150, 105);
            lblRoleBadge.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblRoleBadge.ForeColor = Color.White;
            lblRoleBadge.Location = new Point(176, 20);
            lblRoleBadge.Name = "lblRoleBadge";
            lblRoleBadge.Size = new Size(134, 24);
            lblRoleBadge.Text = "KULLANICI PANELİ";
            lblRoleBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUserInfo
            // 
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.AutoEllipsis = true;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F);
            lblUserInfo.ForeColor = Color.FromArgb(226, 232, 240);
            lblUserInfo.Location = new Point(806, 22);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(250, 20);
            lblUserInfo.Text = "Kullanıcı";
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
            btnLogout.Location = new Point(1066, 16);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 32);
            btnLogout.Text = "Çıkış Yap";
            btnLogout.UseVisualStyleBackColor = false;

            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(lblSidebarFooter);
            pnlSidebar.Controls.Add(btnNavOrders);
            pnlSidebar.Controls.Add(btnNavCart);
            pnlSidebar.Controls.Add(btnNavCatalog);
            pnlSidebar.Controls.Add(lblSidebarSection);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 64);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(12, 16, 12, 16);
            pnlSidebar.Size = new Size(224, 656);
            pnlSidebar.TabIndex = 1;
            // 
            // lblSidebarSection
            // 
            lblSidebarSection.AutoSize = true;
            lblSidebarSection.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            lblSidebarSection.ForeColor = Color.FromArgb(100, 116, 139);
            lblSidebarSection.Location = new Point(20, 20);
            lblSidebarSection.Name = "lblSidebarSection";
            lblSidebarSection.Text = "ALIŞVERİŞ MENÜSÜ";
            // 
            // btnNavCatalog
            // 
            btnNavCatalog.BackColor = Color.FromArgb(5, 150, 105);
            btnNavCatalog.Cursor = Cursors.Hand;
            btnNavCatalog.FlatAppearance.BorderSize = 0;
            btnNavCatalog.FlatStyle = FlatStyle.Flat;
            btnNavCatalog.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNavCatalog.ForeColor = Color.White;
            btnNavCatalog.Location = new Point(12, 46);
            btnNavCatalog.Name = "btnNavCatalog";
            btnNavCatalog.Padding = new Padding(14, 0, 0, 0);
            btnNavCatalog.Size = new Size(200, 44);
            btnNavCatalog.TabIndex = 1;
            btnNavCatalog.Text = "Ürün Kataloğu";
            btnNavCatalog.TextAlign = ContentAlignment.MiddleLeft;
            btnNavCatalog.UseVisualStyleBackColor = false;
            // 
            // btnNavCart
            // 
            btnNavCart.BackColor = Color.FromArgb(30, 41, 59);
            btnNavCart.Cursor = Cursors.Hand;
            btnNavCart.FlatAppearance.BorderSize = 0;
            btnNavCart.FlatStyle = FlatStyle.Flat;
            btnNavCart.Font = new Font("Segoe UI", 10F);
            btnNavCart.ForeColor = Color.FromArgb(148, 163, 184);
            btnNavCart.Location = new Point(12, 98);
            btnNavCart.Name = "btnNavCart";
            btnNavCart.Padding = new Padding(14, 0, 0, 0);
            btnNavCart.Size = new Size(200, 44);
            btnNavCart.TabIndex = 2;
            btnNavCart.Text = "Alışveriş Sepeti";
            btnNavCart.TextAlign = ContentAlignment.MiddleLeft;
            btnNavCart.UseVisualStyleBackColor = false;
            // 
            // btnNavOrders
            // 
            btnNavOrders.BackColor = Color.FromArgb(30, 41, 59);
            btnNavOrders.Cursor = Cursors.Hand;
            btnNavOrders.FlatAppearance.BorderSize = 0;
            btnNavOrders.FlatStyle = FlatStyle.Flat;
            btnNavOrders.Font = new Font("Segoe UI", 10F);
            btnNavOrders.ForeColor = Color.FromArgb(148, 163, 184);
            btnNavOrders.Location = new Point(12, 150);
            btnNavOrders.Name = "btnNavOrders";
            btnNavOrders.Padding = new Padding(14, 0, 0, 0);
            btnNavOrders.Size = new Size(200, 44);
            btnNavOrders.TabIndex = 3;
            btnNavOrders.Text = "Satın Almalarım";
            btnNavOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnNavOrders.UseVisualStyleBackColor = false;
            // 
            // lblSidebarFooter
            // 
            lblSidebarFooter.Dock = DockStyle.Bottom;
            lblSidebarFooter.Font = new Font("Segoe UI", 8.5F);
            lblSidebarFooter.ForeColor = Color.FromArgb(100, 116, 139);
            lblSidebarFooter.Location = new Point(12, 606);
            lblSidebarFooter.Name = "lblSidebarFooter";
            lblSidebarFooter.Size = new Size(200, 34);
            lblSidebarFooter.Text = "Standart Kullanıcı Oturumu\nAktif ürünleri inceleyip satın alın.";
            lblSidebarFooter.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(241, 245, 249);
            pnlContent.Controls.Add(tabControlUser);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(224, 64);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20);
            pnlContent.Size = new Size(956, 656);
            pnlContent.TabIndex = 2;
            // 
            // tabControlUser
            // 
            tabControlUser.Controls.Add(tabCatalog);
            tabControlUser.Controls.Add(tabCart);
            tabControlUser.Controls.Add(tabOrders);
            tabControlUser.Dock = DockStyle.Fill;
            tabControlUser.Location = new Point(20, 20);
            tabControlUser.Name = "tabControlUser";
            tabControlUser.SelectedIndex = 0;
            tabControlUser.Size = new Size(916, 616);
            tabControlUser.TabIndex = 0;

            // =================================================================
            // TAB 1: ÜRÜN KATALOĞU
            // =================================================================
            tabCatalog.BackColor = Color.FromArgb(241, 245, 249);
            tabCatalog.Controls.Add(pnlCatalogGridCard);
            tabCatalog.Controls.Add(pnlCatalogToolbar);
            tabCatalog.Controls.Add(pnlCatalogHeader);
            tabCatalog.Location = new Point(4, 24);
            tabCatalog.Name = "tabCatalog";
            tabCatalog.Size = new Size(908, 588);
            tabCatalog.TabIndex = 0;
            tabCatalog.Text = "Ürün Kataloğu";
            // 
            // pnlCatalogHeader
            // 
            pnlCatalogHeader.BackColor = Color.White;
            pnlCatalogHeader.Controls.Add(lblCatalogSubtitle);
            pnlCatalogHeader.Controls.Add(lblCatalogTitle);
            pnlCatalogHeader.Dock = DockStyle.Top;
            pnlCatalogHeader.Location = new Point(0, 0);
            pnlCatalogHeader.Name = "pnlCatalogHeader";
            pnlCatalogHeader.Size = new Size(908, 70);
            // 
            // lblCatalogTitle
            // 
            lblCatalogTitle.AutoSize = true;
            lblCatalogTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblCatalogTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblCatalogTitle.Location = new Point(20, 12);
            lblCatalogTitle.Name = "lblCatalogTitle";
            lblCatalogTitle.Text = "Ürün Kataloğu";
            // 
            // lblCatalogSubtitle
            // 
            lblCatalogSubtitle.AutoSize = true;
            lblCatalogSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblCatalogSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCatalogSubtitle.Location = new Point(22, 40);
            lblCatalogSubtitle.Name = "lblCatalogSubtitle";
            lblCatalogSubtitle.Text = "Satışta olan ürünleri inceleyin ve doğrudan sepetinize ekleyin.";
            // 
            // pnlCatalogToolbar
            // 
            pnlCatalogToolbar.BackColor = Color.FromArgb(248, 250, 252);
            pnlCatalogToolbar.Controls.Add(btnQuickAddToCart);
            pnlCatalogToolbar.Controls.Add(nudCatalogQty);
            pnlCatalogToolbar.Controls.Add(lblCatalogQty);
            pnlCatalogToolbar.Controls.Add(btnRefreshCatalog);
            pnlCatalogToolbar.Controls.Add(txtCatalogSearch);
            pnlCatalogToolbar.Dock = DockStyle.Top;
            pnlCatalogToolbar.Location = new Point(0, 70);
            pnlCatalogToolbar.Name = "pnlCatalogToolbar";
            pnlCatalogToolbar.Size = new Size(908, 60);
            // 
            // txtCatalogSearch
            // 
            txtCatalogSearch.BorderStyle = BorderStyle.FixedSingle;
            txtCatalogSearch.Font = new Font("Segoe UI", 10F);
            txtCatalogSearch.Location = new Point(20, 17);
            txtCatalogSearch.Name = "txtCatalogSearch";
            txtCatalogSearch.PlaceholderText = "Ürün adı, SKU veya kategori ara…";
            txtCatalogSearch.Size = new Size(280, 25);
            txtCatalogSearch.TabIndex = 0;
            // 
            // btnRefreshCatalog
            // 
            btnRefreshCatalog.BackColor = Color.White;
            btnRefreshCatalog.Cursor = Cursors.Hand;
            btnRefreshCatalog.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefreshCatalog.FlatAppearance.BorderSize = 1;
            btnRefreshCatalog.FlatStyle = FlatStyle.Flat;
            btnRefreshCatalog.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnRefreshCatalog.ForeColor = Color.FromArgb(51, 65, 85);
            btnRefreshCatalog.Location = new Point(312, 13);
            btnRefreshCatalog.Name = "btnRefreshCatalog";
            btnRefreshCatalog.Size = new Size(92, 34);
            btnRefreshCatalog.TabIndex = 1;
            btnRefreshCatalog.Text = "Yenile";
            btnRefreshCatalog.UseVisualStyleBackColor = false;
            // 
            // lblCatalogQty
            // 
            lblCatalogQty.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCatalogQty.AutoSize = true;
            lblCatalogQty.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblCatalogQty.ForeColor = Color.FromArgb(51, 65, 85);
            lblCatalogQty.Location = new Point(564, 21);
            lblCatalogQty.Name = "lblCatalogQty";
            lblCatalogQty.Text = "Adet:";
            // 
            // nudCatalogQty
            // 
            nudCatalogQty.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nudCatalogQty.BorderStyle = BorderStyle.FixedSingle;
            nudCatalogQty.Font = new Font("Segoe UI", 10F);
            nudCatalogQty.Location = new Point(608, 17);
            nudCatalogQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudCatalogQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCatalogQty.Name = "nudCatalogQty";
            nudCatalogQty.Size = new Size(76, 25);
            nudCatalogQty.TabIndex = 2;
            nudCatalogQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnQuickAddToCart
            // 
            btnQuickAddToCart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnQuickAddToCart.BackColor = Color.FromArgb(5, 150, 105);
            btnQuickAddToCart.Cursor = Cursors.Hand;
            btnQuickAddToCart.FlatAppearance.BorderSize = 0;
            btnQuickAddToCart.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            btnQuickAddToCart.FlatStyle = FlatStyle.Flat;
            btnQuickAddToCart.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnQuickAddToCart.ForeColor = Color.White;
            btnQuickAddToCart.Location = new Point(696, 13);
            btnQuickAddToCart.Name = "btnQuickAddToCart";
            btnQuickAddToCart.Size = new Size(192, 34);
            btnQuickAddToCart.TabIndex = 3;
            btnQuickAddToCart.Text = "+ Seçili Ürünü Sepete Ekle";
            btnQuickAddToCart.UseVisualStyleBackColor = false;
            // 
            // pnlCatalogGridCard
            // 
            pnlCatalogGridCard.BackColor = Color.White;
            pnlCatalogGridCard.Controls.Add(dgvCatalog);
            pnlCatalogGridCard.Dock = DockStyle.Fill;
            pnlCatalogGridCard.Location = new Point(0, 130);
            pnlCatalogGridCard.Name = "pnlCatalogGridCard";
            pnlCatalogGridCard.Padding = new Padding(12, 8, 12, 12);
            pnlCatalogGridCard.Size = new Size(908, 458);
            // 
            // dgvCatalog
            // 
            dgvCatalog.Dock = DockStyle.Fill;
            dgvCatalog.Location = new Point(12, 8);
            dgvCatalog.Name = "dgvCatalog";
            dgvCatalog.ReadOnly = true;
            dgvCatalog.Size = new Size(884, 438);
            dgvCatalog.TabIndex = 0;

            // =================================================================
            // TAB 2: ALIŞVERİŞ SEPETİ / SATIN AL
            // =================================================================
            tabCart.BackColor = Color.FromArgb(241, 245, 249);
            tabCart.Controls.Add(pnlCartGridCard);
            tabCart.Controls.Add(pnlCartInputCard);
            tabCart.Location = new Point(4, 24);
            tabCart.Name = "tabCart";
            tabCart.Size = new Size(908, 588);
            tabCart.TabIndex = 1;
            tabCart.Text = "Alışveriş Sepeti";
            // 
            // pnlCartInputCard
            // 
            pnlCartInputCard.BackColor = Color.White;
            pnlCartInputCard.Controls.Add(btnAddToCart);
            pnlCartInputCard.Controls.Add(lblCartLineTotal);
            pnlCartInputCard.Controls.Add(lblCartUnitPrice);
            pnlCartInputCard.Controls.Add(nudCartQuantity);
            pnlCartInputCard.Controls.Add(lblCartQty);
            pnlCartInputCard.Controls.Add(cmbCartProduct);
            pnlCartInputCard.Controls.Add(lblCartProduct);
            pnlCartInputCard.Controls.Add(lblCartHeaderTitle);
            pnlCartInputCard.Dock = DockStyle.Top;
            pnlCartInputCard.Location = new Point(0, 0);
            pnlCartInputCard.Name = "pnlCartInputCard";
            pnlCartInputCard.Size = new Size(908, 124);
            // 
            // lblCartHeaderTitle
            // 
            lblCartHeaderTitle.AutoSize = true;
            lblCartHeaderTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblCartHeaderTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblCartHeaderTitle.Location = new Point(20, 14);
            lblCartHeaderTitle.Name = "lblCartHeaderTitle";
            lblCartHeaderTitle.Text = "Sepete Ürün Ekle";
            // 
            // lblCartProduct
            // 
            lblCartProduct.AutoSize = true;
            lblCartProduct.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblCartProduct.ForeColor = Color.FromArgb(100, 116, 139);
            lblCartProduct.Location = new Point(20, 48);
            lblCartProduct.Name = "lblCartProduct";
            lblCartProduct.Text = "ÜRÜN SEÇİMİ";
            // 
            // cmbCartProduct
            // 
            cmbCartProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCartProduct.Font = new Font("Segoe UI", 10F);
            cmbCartProduct.FormattingEnabled = true;
            cmbCartProduct.Location = new Point(20, 70);
            cmbCartProduct.Name = "cmbCartProduct";
            cmbCartProduct.Size = new Size(268, 25);
            cmbCartProduct.TabIndex = 0;
            // 
            // lblCartQty
            // 
            lblCartQty.AutoSize = true;
            lblCartQty.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblCartQty.ForeColor = Color.FromArgb(100, 116, 139);
            lblCartQty.Location = new Point(304, 48);
            lblCartQty.Name = "lblCartQty";
            lblCartQty.Text = "MİKTAR";
            // 
            // nudCartQuantity
            // 
            nudCartQuantity.BorderStyle = BorderStyle.FixedSingle;
            nudCartQuantity.Font = new Font("Segoe UI", 10F);
            nudCartQuantity.Location = new Point(304, 70);
            nudCartQuantity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudCartQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCartQuantity.Name = "nudCartQuantity";
            nudCartQuantity.Size = new Size(88, 25);
            nudCartQuantity.TabIndex = 1;
            nudCartQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCartUnitPrice
            // 
            lblCartUnitPrice.BackColor = Color.FromArgb(248, 250, 252);
            lblCartUnitPrice.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblCartUnitPrice.ForeColor = Color.FromArgb(51, 65, 85);
            lblCartUnitPrice.Location = new Point(408, 56);
            lblCartUnitPrice.Name = "lblCartUnitPrice";
            lblCartUnitPrice.Padding = new Padding(10, 4, 10, 4);
            lblCartUnitPrice.Size = new Size(182, 46);
            lblCartUnitPrice.Text = "Birim Fiyat: 0,00 ₺\r\nMevcut Stok: 0";
            lblCartUnitPrice.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCartLineTotal
            // 
            lblCartLineTotal.BackColor = Color.FromArgb(236, 253, 245);
            lblCartLineTotal.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblCartLineTotal.ForeColor = Color.FromArgb(6, 95, 70);
            lblCartLineTotal.Location = new Point(602, 56);
            lblCartLineTotal.Name = "lblCartLineTotal";
            lblCartLineTotal.Padding = new Padding(10, 4, 10, 4);
            lblCartLineTotal.Size = new Size(154, 46);
            lblCartLineTotal.Text = "Tutar:\r\n0,00 ₺";
            lblCartLineTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddToCart.BackColor = Color.FromArgb(37, 99, 235);
            btnAddToCart.Cursor = Cursors.Hand;
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnAddToCart.FlatStyle = FlatStyle.Flat;
            btnAddToCart.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Location = new Point(768, 60);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(120, 38);
            btnAddToCart.TabIndex = 2;
            btnAddToCart.Text = "+ Sepete Ekle";
            btnAddToCart.UseVisualStyleBackColor = false;
            // 
            // pnlCartGridCard
            // 
            pnlCartGridCard.BackColor = Color.White;
            pnlCartGridCard.Controls.Add(dgvCart);
            pnlCartGridCard.Controls.Add(pnlCartFooter);
            pnlCartGridCard.Dock = DockStyle.Fill;
            pnlCartGridCard.Location = new Point(0, 124);
            pnlCartGridCard.Name = "pnlCartGridCard";
            pnlCartGridCard.Padding = new Padding(12, 14, 12, 0);
            pnlCartGridCard.Size = new Size(908, 464);
            // 
            // dgvCart
            // 
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Location = new Point(12, 14);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.Size = new Size(884, 374);
            dgvCart.TabIndex = 0;
            // 
            // pnlCartFooter
            // 
            pnlCartFooter.BackColor = Color.FromArgb(248, 250, 252);
            pnlCartFooter.Controls.Add(btnCompletePurchase);
            pnlCartFooter.Controls.Add(lblCartTotal);
            pnlCartFooter.Controls.Add(btnClearCart);
            pnlCartFooter.Controls.Add(btnRemoveItem);
            pnlCartFooter.Dock = DockStyle.Bottom;
            pnlCartFooter.Location = new Point(12, 388);
            pnlCartFooter.Name = "pnlCartFooter";
            pnlCartFooter.Size = new Size(884, 76);
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.BackColor = Color.White;
            btnRemoveItem.Cursor = Cursors.Hand;
            btnRemoveItem.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRemoveItem.FlatAppearance.BorderSize = 1;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnRemoveItem.ForeColor = Color.FromArgb(71, 85, 105);
            btnRemoveItem.Location = new Point(14, 18);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(138, 38);
            btnRemoveItem.TabIndex = 0;
            btnRemoveItem.Text = "Seçili Kalemi Sil";
            btnRemoveItem.UseVisualStyleBackColor = false;
            // 
            // btnClearCart
            // 
            btnClearCart.BackColor = Color.White;
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnClearCart.FlatAppearance.BorderSize = 1;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.FromArgb(185, 28, 28);
            btnClearCart.Location = new Point(164, 18);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(128, 38);
            btnClearCart.TabIndex = 1;
            btnClearCart.Text = "Sepeti Temizle";
            btnClearCart.UseVisualStyleBackColor = false;
            // 
            // lblCartTotal
            // 
            lblCartTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCartTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCartTotal.ForeColor = Color.FromArgb(15, 23, 42);
            lblCartTotal.Location = new Point(374, 22);
            lblCartTotal.Name = "lblCartTotal";
            lblCartTotal.Size = new Size(290, 30);
            lblCartTotal.Text = "Sepet Toplamı: 0,00 ₺";
            lblCartTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCompletePurchase
            // 
            btnCompletePurchase.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCompletePurchase.BackColor = Color.FromArgb(5, 150, 105);
            btnCompletePurchase.Cursor = Cursors.Hand;
            btnCompletePurchase.FlatAppearance.BorderSize = 0;
            btnCompletePurchase.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            btnCompletePurchase.FlatStyle = FlatStyle.Flat;
            btnCompletePurchase.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnCompletePurchase.ForeColor = Color.White;
            btnCompletePurchase.Location = new Point(676, 16);
            btnCompletePurchase.Name = "btnCompletePurchase";
            btnCompletePurchase.Size = new Size(194, 42);
            btnCompletePurchase.TabIndex = 2;
            btnCompletePurchase.Text = "Satın Almayı Tamamla";
            btnCompletePurchase.UseVisualStyleBackColor = false;

            // =================================================================
            // TAB 3: SATIN ALMALARIM
            // =================================================================
            tabOrders.BackColor = Color.FromArgb(241, 245, 249);
            tabOrders.Controls.Add(pnlOrdersGridCard);
            tabOrders.Controls.Add(pnlOrdersHeader);
            tabOrders.Location = new Point(4, 24);
            tabOrders.Name = "tabOrders";
            tabOrders.Size = new Size(908, 588);
            tabOrders.TabIndex = 2;
            tabOrders.Text = "Satın Almalarım";
            // 
            // pnlOrdersHeader
            // 
            pnlOrdersHeader.BackColor = Color.White;
            pnlOrdersHeader.Controls.Add(btnRefreshOrders);
            pnlOrdersHeader.Controls.Add(lblOrdersSummary);
            pnlOrdersHeader.Controls.Add(lblOrdersTitle);
            pnlOrdersHeader.Dock = DockStyle.Top;
            pnlOrdersHeader.Location = new Point(0, 0);
            pnlOrdersHeader.Name = "pnlOrdersHeader";
            pnlOrdersHeader.Size = new Size(908, 76);
            // 
            // lblOrdersTitle
            // 
            lblOrdersTitle.AutoSize = true;
            lblOrdersTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblOrdersTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblOrdersTitle.Location = new Point(20, 14);
            lblOrdersTitle.Name = "lblOrdersTitle";
            lblOrdersTitle.Text = "Satın Alma Geçmişim";
            // 
            // lblOrdersSummary
            // 
            lblOrdersSummary.AutoSize = true;
            lblOrdersSummary.Font = new Font("Segoe UI", 9.5F);
            lblOrdersSummary.ForeColor = Color.FromArgb(100, 116, 139);
            lblOrdersSummary.Location = new Point(22, 44);
            lblOrdersSummary.Name = "lblOrdersSummary";
            lblOrdersSummary.Text = "Henüz satın alma kaydınız bulunmuyor.";
            // 
            // btnRefreshOrders
            // 
            btnRefreshOrders.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshOrders.BackColor = Color.FromArgb(248, 250, 252);
            btnRefreshOrders.Cursor = Cursors.Hand;
            btnRefreshOrders.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefreshOrders.FlatAppearance.BorderSize = 1;
            btnRefreshOrders.FlatStyle = FlatStyle.Flat;
            btnRefreshOrders.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnRefreshOrders.ForeColor = Color.FromArgb(51, 65, 85);
            btnRefreshOrders.Location = new Point(772, 19);
            btnRefreshOrders.Name = "btnRefreshOrders";
            btnRefreshOrders.Size = new Size(116, 38);
            btnRefreshOrders.TabIndex = 0;
            btnRefreshOrders.Text = "Yenile";
            btnRefreshOrders.UseVisualStyleBackColor = false;
            // 
            // pnlOrdersGridCard
            // 
            pnlOrdersGridCard.BackColor = Color.White;
            pnlOrdersGridCard.Controls.Add(dgvOrders);
            pnlOrdersGridCard.Dock = DockStyle.Fill;
            pnlOrdersGridCard.Location = new Point(0, 76);
            pnlOrdersGridCard.Name = "pnlOrdersGridCard";
            pnlOrdersGridCard.Padding = new Padding(12, 8, 12, 12);
            pnlOrdersGridCard.Size = new Size(908, 512);
            // 
            // dgvOrders
            // 
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.Location = new Point(12, 8);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.Size = new Size(884, 492);
            dgvOrders.TabIndex = 0;

            // 
            // UserPanelForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1180, 720);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(980, 620);
            Name = "UserPanelForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StockPulse AI - Kullanıcı Paneli";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlContent.ResumeLayout(false);
            tabControlUser.ResumeLayout(false);
            tabCatalog.ResumeLayout(false);
            pnlCatalogHeader.ResumeLayout(false);
            pnlCatalogHeader.PerformLayout();
            pnlCatalogToolbar.ResumeLayout(false);
            pnlCatalogToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCatalogQty).EndInit();
            pnlCatalogGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCatalog).EndInit();
            tabCart.ResumeLayout(false);
            pnlCartInputCard.ResumeLayout(false);
            pnlCartInputCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCartQuantity).EndInit();
            pnlCartGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlCartFooter.ResumeLayout(false);
            tabOrders.ResumeLayout(false);
            pnlOrdersHeader.ResumeLayout(false);
            pnlOrdersHeader.PerformLayout();
            pnlOrdersGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblBrand;
        private Label lblRoleBadge;
        private Label lblUserInfo;
        private Button btnLogout;
        private Panel pnlSidebar;
        private Label lblSidebarSection;
        private Button btnNavCatalog;
        private Button btnNavCart;
        private Button btnNavOrders;
        private Label lblSidebarFooter;
        private Panel pnlContent;
        private TabControl tabControlUser;
        private TabPage tabCatalog;
        private Panel pnlCatalogHeader;
        private Label lblCatalogTitle;
        private Label lblCatalogSubtitle;
        private Panel pnlCatalogToolbar;
        private TextBox txtCatalogSearch;
        private Button btnRefreshCatalog;
        private Label lblCatalogQty;
        private NumericUpDown nudCatalogQty;
        private Button btnQuickAddToCart;
        private Panel pnlCatalogGridCard;
        private DataGridView dgvCatalog;
        private TabPage tabCart;
        private Panel pnlCartInputCard;
        private Label lblCartHeaderTitle;
        private Label lblCartProduct;
        private ComboBox cmbCartProduct;
        private Label lblCartQty;
        private NumericUpDown nudCartQuantity;
        private Label lblCartUnitPrice;
        private Label lblCartLineTotal;
        private Button btnAddToCart;
        private Panel pnlCartGridCard;
        private DataGridView dgvCart;
        private Panel pnlCartFooter;
        private Button btnRemoveItem;
        private Button btnClearCart;
        private Label lblCartTotal;
        private Button btnCompletePurchase;
        private TabPage tabOrders;
        private Panel pnlOrdersHeader;
        private Label lblOrdersTitle;
        private Label lblOrdersSummary;
        private Button btnRefreshOrders;
        private Panel pnlOrdersGridCard;
        private DataGridView dgvOrders;
    }
}
