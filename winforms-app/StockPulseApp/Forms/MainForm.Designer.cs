namespace StockPulseApp.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControlMain = new TabControl();
            tabPage1 = new TabPage();
            dgvProducts = new DataGridView();
            btnRefreshProducts = new Button();
            btnAddProduct = new Button();
            btnSalesReport = new Button();
            txtProductSearch = new TextBox();
            tabPage2 = new TabPage();
            btnCompleteSale = new Button();
            lblSaleTotal = new Label();
            btnClearCart = new Button();
            btnRemoveItem = new Button();
            dgvCart = new DataGridView();
            btnAddToCart = new Button();
            lblLineTotal = new Label();
            lblUnitPrice = new Label();
            nudQuantity = new NumericUpDown();
            cmbSaleProduct = new ComboBox();
            tabPage3 = new TabPage();
            dgvForecasts = new DataGridView();
            lblForecastStatus = new Label();
            btnRefreshForecasts = new Button();
            tabPage4 = new TabPage();
            dgvDangerList = new DataGridView();
            lblDangerStatus = new Label();
            btnRefreshDanger = new Button();
            tabPage5 = new TabPage();
            btnSendChat = new Button();
            txtChatInput = new TextBox();
            rtbChatHistory = new RichTextBox();
            lblUserInfo = new Label();
            lblApiStatus = new Label();
            btnLogout = new Button();
            tabControlMain.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvForecasts).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDangerList).BeginInit();
            tabPage5.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPage1);
            tabControlMain.Controls.Add(tabPage2);
            tabControlMain.Controls.Add(tabPage3);
            tabControlMain.Controls.Add(tabPage4);
            tabControlMain.Controls.Add(tabPage5);
            tabControlMain.Location = new Point(12, 64);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(776, 374);
            tabControlMain.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgvProducts);
            tabPage1.Controls.Add(btnRefreshProducts);
            tabPage1.Controls.Add(btnAddProduct);
            tabPage1.Controls.Add(btnSalesReport);
            tabPage1.Controls.Add(txtProductSearch);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(768, 346);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Ürün ve Stok";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(6, 65);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Size = new Size(756, 275);
            dgvProducts.TabIndex = 2;
            // 
            // btnRefreshProducts
            // 
            btnRefreshProducts.Location = new Point(155, 19);
            btnRefreshProducts.Name = "btnRefreshProducts";
            btnRefreshProducts.Size = new Size(75, 23);
            btnRefreshProducts.TabIndex = 1;
            btnRefreshProducts.Text = "Yenile";
            btnRefreshProducts.UseVisualStyleBackColor = true;
            //
            // btnAddProduct
            //
            btnAddProduct.Location = new Point(240, 19);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(95, 23);
            btnAddProduct.TabIndex = 3;
            btnAddProduct.Text = "Ürün Ekle";
            btnAddProduct.UseVisualStyleBackColor = true;
            //
            // btnSalesReport
            //
            btnSalesReport.Location = new Point(345, 19);
            btnSalesReport.Name = "btnSalesReport";
            btnSalesReport.Size = new Size(100, 23);
            btnSalesReport.TabIndex = 4;
            btnSalesReport.Text = "Satış Raporu";
            btnSalesReport.UseVisualStyleBackColor = true;
            // 
            // txtProductSearch
            // 
            txtProductSearch.Location = new Point(24, 19);
            txtProductSearch.Name = "txtProductSearch";
            txtProductSearch.PlaceholderText = "Ürün ara";
            txtProductSearch.Size = new Size(100, 23);
            txtProductSearch.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnCompleteSale);
            tabPage2.Controls.Add(lblSaleTotal);
            tabPage2.Controls.Add(btnClearCart);
            tabPage2.Controls.Add(btnRemoveItem);
            tabPage2.Controls.Add(dgvCart);
            tabPage2.Controls.Add(btnAddToCart);
            tabPage2.Controls.Add(lblLineTotal);
            tabPage2.Controls.Add(lblUnitPrice);
            tabPage2.Controls.Add(nudQuantity);
            tabPage2.Controls.Add(cmbSaleProduct);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(768, 346);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Satış";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnCompleteSale
            // 
            btnCompleteSale.Location = new Point(441, 221);
            btnCompleteSale.Name = "btnCompleteSale";
            btnCompleteSale.Size = new Size(75, 44);
            btnCompleteSale.TabIndex = 9;
            btnCompleteSale.Text = "Satışı Tamamla";
            btnCompleteSale.UseVisualStyleBackColor = true;
            // 
            // lblSaleTotal
            // 
            lblSaleTotal.AutoSize = true;
            lblSaleTotal.Location = new Point(272, 236);
            lblSaleTotal.Name = "lblSaleTotal";
            lblSaleTotal.Size = new Size(76, 15);
            lblSaleTotal.TabIndex = 8;
            lblSaleTotal.Text = "Satış Toplamı: 0,00 ₺";
            // 
            // btnClearCart
            // 
            btnClearCart.Location = new Point(6, 271);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(75, 44);
            btnClearCart.TabIndex = 7;
            btnClearCart.Text = "Sepeti Temizle";
            btnClearCart.UseVisualStyleBackColor = true;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.Location = new Point(6, 221);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(75, 44);
            btnRemoveItem.TabIndex = 6;
            btnRemoveItem.Text = "Seçili Kalemi Sil";
            btnRemoveItem.UseVisualStyleBackColor = true;
            // 
            // dgvCart
            // 
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(6, 75);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.Size = new Size(510, 139);
            dgvCart.TabIndex = 5;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(512, 18);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(75, 23);
            btnAddToCart.TabIndex = 4;
            btnAddToCart.Text = "Sepete Ekle";
            btnAddToCart.UseVisualStyleBackColor = true;
            // 
            // lblLineTotal
            // 
            lblLineTotal.AutoSize = true;
            lblLineTotal.Location = new Point(387, 22);
            lblLineTotal.Name = "lblLineTotal";
            lblLineTotal.Size = new Size(38, 15);
            lblLineTotal.TabIndex = 3;
            lblLineTotal.Text = "Tutar: 0,00 ₺";
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Location = new Point(273, 22);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(38, 15);
            lblUnitPrice.TabIndex = 2;
            lblUnitPrice.Text = "Fiyat: 0,00 ₺";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(147, 23);
            nudQuantity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(120, 23);
            nudQuantity.TabIndex = 1;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbSaleProduct
            // 
            cmbSaleProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSaleProduct.FormattingEnabled = true;
            cmbSaleProduct.Location = new Point(6, 22);
            cmbSaleProduct.Name = "cmbSaleProduct";
            cmbSaleProduct.Size = new Size(121, 23);
            cmbSaleProduct.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvForecasts);
            tabPage3.Controls.Add(lblForecastStatus);
            tabPage3.Controls.Add(btnRefreshForecasts);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(768, 346);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Stok Tahmini";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvForecasts
            // 
            dgvForecasts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvForecasts.Location = new Point(6, 75);
            dgvForecasts.Name = "dgvForecasts";
            dgvForecasts.ReadOnly = true;
            dgvForecasts.Size = new Size(756, 265);
            dgvForecasts.TabIndex = 2;
            // 
            // lblForecastStatus
            // 
            lblForecastStatus.AutoSize = true;
            lblForecastStatus.Location = new Point(451, 39);
            lblForecastStatus.Name = "lblForecastStatus";
            lblForecastStatus.Size = new Size(80, 15);
            lblForecastStatus.TabIndex = 1;
            lblForecastStatus.Text = "";
            // 
            // btnRefreshForecasts
            // 
            btnRefreshForecasts.Location = new Point(674, 24);
            btnRefreshForecasts.Name = "btnRefreshForecasts";
            btnRefreshForecasts.Size = new Size(75, 45);
            btnRefreshForecasts.TabIndex = 0;
            btnRefreshForecasts.Text = "Tahminleri Yenile";
            btnRefreshForecasts.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(dgvDangerList);
            tabPage4.Controls.Add(lblDangerStatus);
            tabPage4.Controls.Add(btnRefreshDanger);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(768, 346);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Tehlike Listesi";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // dgvDangerList
            // 
            dgvDangerList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDangerList.Location = new Point(6, 78);
            dgvDangerList.Name = "dgvDangerList";
            dgvDangerList.Size = new Size(756, 241);
            dgvDangerList.TabIndex = 2;
            // 
            // lblDangerStatus
            // 
            lblDangerStatus.AutoSize = true;
            lblDangerStatus.Location = new Point(409, 23);
            lblDangerStatus.Name = "lblDangerStatus";
            lblDangerStatus.Size = new Size(135, 15);
            lblDangerStatus.TabIndex = 1;
            lblDangerStatus.Text = "";
            // 
            // btnRefreshDanger
            // 
            btnRefreshDanger.Location = new Point(658, 6);
            btnRefreshDanger.Name = "btnRefreshDanger";
            btnRefreshDanger.Size = new Size(104, 48);
            btnRefreshDanger.TabIndex = 0;
            btnRefreshDanger.Text = "Listeyi Yenile";
            btnRefreshDanger.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(btnSendChat);
            tabPage5.Controls.Add(txtChatInput);
            tabPage5.Controls.Add(rtbChatHistory);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(768, 346);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Stok Sohbeti";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // btnSendChat
            // 
            btnSendChat.Location = new Point(654, 244);
            btnSendChat.Name = "btnSendChat";
            btnSendChat.Size = new Size(75, 23);
            btnSendChat.TabIndex = 2;
            btnSendChat.Text = "Gönder";
            btnSendChat.UseVisualStyleBackColor = true;
            // 
            // txtChatInput
            // 
            txtChatInput.Location = new Point(466, 244);
            txtChatInput.Name = "txtChatInput";
            txtChatInput.Size = new Size(152, 23);
            txtChatInput.TabIndex = 1;
            txtChatInput.PlaceholderText = "Stok sorunuzu yazın";
            // 
            // rtbChatHistory
            // 
            rtbChatHistory.Location = new Point(466, 25);
            rtbChatHistory.Name = "rtbChatHistory";
            rtbChatHistory.ReadOnly = true;
            rtbChatHistory.Size = new Size(263, 194);
            rtbChatHistory.TabIndex = 0;
            rtbChatHistory.Text = "";
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoEllipsis = true;
            lblUserInfo.Location = new Point(342, 26);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(182, 15);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "";
            // 
            // lblApiStatus
            // 
            lblApiStatus.AutoSize = true;
            lblApiStatus.Location = new Point(534, 26);
            lblApiStatus.Name = "lblApiStatus";
            lblApiStatus.Size = new Size(38, 15);
            lblApiStatus.TabIndex = 2;
            lblApiStatus.Text = "API: Kontrol ediliyor…";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(713, 22);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(75, 23);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Çıkış Yap";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(lblApiStatus);
            Controls.Add(lblUserInfo);
            Controls.Add(tabControlMain);
            Name = "MainForm";
            Text = "StockPulse AI";
            tabControlMain.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvForecasts).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDangerList).EndInit();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControlMain;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private Label lblUserInfo;
        private Label lblApiStatus;
        private Button btnLogout;
        private Button btnRefreshProducts;
        private Button btnAddProduct;
        private Button btnSalesReport;
        private TextBox txtProductSearch;
        private DataGridView dgvProducts;
        private NumericUpDown nudQuantity;
        private ComboBox cmbSaleProduct;
        private Label lblLineTotal;
        private Label lblUnitPrice;
        private Button btnAddToCart;
        private DataGridView dgvCart;
        private Button btnClearCart;
        private Button btnRemoveItem;
        private Button btnCompleteSale;
        private Label lblSaleTotal;
        private Button btnRefreshForecasts;
        private DataGridView dgvForecasts;
        private Label lblForecastStatus;
        private Button btnRefreshDanger;
        private DataGridView dgvDangerList;
        private Label lblDangerStatus;
        private RichTextBox rtbChatHistory;
        private Button btnSendChat;
        private TextBox txtChatInput;
    }
}
