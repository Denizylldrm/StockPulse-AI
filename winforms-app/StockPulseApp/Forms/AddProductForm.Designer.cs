namespace StockPulseApp.Forms
{
    partial class AddProductForm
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
            pnlAccent = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblSku = new Label();
            txtSku = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblSupplier = new Label();
            cmbSupplier = new ComboBox();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblCost = new Label();
            nudCost = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblCritical = new Label();
            nudCritical = new NumericUpDown();
            lblError = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCost).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCritical).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(pnlAccent);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(540, 82);
            pnlHeader.TabIndex = 0;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(37, 99, 235);
            pnlAccent.Dock = DockStyle.Top;
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(540, 4);
            pnlAccent.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(28, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(146, 28);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Yeni Ürün Ekle";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(30, 48);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(292, 15);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Envantere yeni ürün, maliyet ve kritik stok eşiği tanımlayın.";
            // 
            // lblSku
            // 
            lblSku.AutoSize = true;
            lblSku.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblSku.ForeColor = Color.FromArgb(51, 65, 85);
            lblSku.Location = new Point(30, 102);
            lblSku.Name = "lblSku";
            lblSku.Size = new Size(68, 15);
            lblSku.TabIndex = 1;
            lblSku.Text = "SKU Kodu";
            // 
            // txtSku
            // 
            txtSku.BorderStyle = BorderStyle.FixedSingle;
            txtSku.Font = new Font("Segoe UI", 10F);
            txtSku.Location = new Point(30, 122);
            txtSku.MaxLength = 50;
            txtSku.Name = "txtSku";
            txtSku.PlaceholderText = "Örn: SP-025";
            txtSku.Size = new Size(228, 25);
            txtSku.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(51, 65, 85);
            lblName.Location = new Point(282, 102);
            lblName.Name = "lblName";
            lblName.Size = new Size(62, 15);
            lblName.TabIndex = 3;
            lblName.Text = "Ürün Adı";
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(282, 122);
            txtName.MaxLength = 150;
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Ürün adını girin";
            txtName.Size = new Size(228, 25);
            txtName.TabIndex = 4;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(51, 65, 85);
            lblCategory.Location = new Point(30, 164);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(59, 15);
            lblCategory.TabIndex = 5;
            lblCategory.Text = "Kategori";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 10F);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(30, 184);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(228, 25);
            cmbCategory.TabIndex = 6;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblSupplier.ForeColor = Color.FromArgb(51, 65, 85);
            lblSupplier.Location = new Point(282, 164);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(63, 15);
            lblSupplier.TabIndex = 7;
            lblSupplier.Text = "Tedarikçi";
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.Font = new Font("Segoe UI", 10F);
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(282, 184);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(228, 25);
            cmbSupplier.TabIndex = 8;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(51, 65, 85);
            lblPrice.Location = new Point(30, 228);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(94, 15);
            lblPrice.TabIndex = 9;
            lblPrice.Text = "Satış Fiyatı (₺)";
            // 
            // nudPrice
            // 
            nudPrice.BorderStyle = BorderStyle.FixedSingle;
            nudPrice.DecimalPlaces = 2;
            nudPrice.Font = new Font("Segoe UI", 10F);
            nudPrice.Location = new Point(30, 248);
            nudPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(228, 25);
            nudPrice.TabIndex = 10;
            // 
            // lblCost
            // 
            lblCost.AutoSize = true;
            lblCost.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblCost.ForeColor = Color.FromArgb(51, 65, 85);
            lblCost.Location = new Point(282, 228);
            lblCost.Name = "lblCost";
            lblCost.Size = new Size(106, 15);
            lblCost.TabIndex = 11;
            lblCost.Text = "Birim Maliyet (₺)";
            // 
            // nudCost
            // 
            nudCost.BorderStyle = BorderStyle.FixedSingle;
            nudCost.DecimalPlaces = 2;
            nudCost.Font = new Font("Segoe UI", 10F);
            nudCost.Location = new Point(282, 248);
            nudCost.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudCost.Name = "nudCost";
            nudCost.Size = new Size(228, 25);
            nudCost.TabIndex = 12;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblStock.ForeColor = Color.FromArgb(51, 65, 85);
            lblStock.Location = new Point(30, 292);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(80, 15);
            lblStock.TabIndex = 13;
            lblStock.Text = "Mevcut Stok";
            // 
            // nudStock
            // 
            nudStock.BorderStyle = BorderStyle.FixedSingle;
            nudStock.Font = new Font("Segoe UI", 10F);
            nudStock.Location = new Point(30, 312);
            nudStock.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(228, 25);
            nudStock.TabIndex = 14;
            // 
            // lblCritical
            // 
            lblCritical.AutoSize = true;
            lblCritical.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblCritical.ForeColor = Color.FromArgb(51, 65, 85);
            lblCritical.Location = new Point(282, 292);
            lblCritical.Name = "lblCritical";
            lblCritical.Size = new Size(103, 15);
            lblCritical.TabIndex = 15;
            lblCritical.Text = "Kritik Stok Eşiği";
            // 
            // nudCritical
            // 
            nudCritical.BorderStyle = BorderStyle.FixedSingle;
            nudCritical.Font = new Font("Segoe UI", 10F);
            nudCritical.Location = new Point(282, 312);
            nudCritical.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudCritical.Name = "nudCritical";
            nudCritical.Size = new Size(228, 25);
            nudCritical.TabIndex = 16;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(30, 348);
            lblError.Name = "lblError";
            lblError.Size = new Size(480, 32);
            lblError.TabIndex = 17;
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(248, 250, 252);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.Location = new Point(244, 392);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 40);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "Vazgeç";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(376, 392);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(134, 40);
            btnSave.TabIndex = 18;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // AddProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(540, 456);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(lblError);
            Controls.Add(nudCritical);
            Controls.Add(lblCritical);
            Controls.Add(nudStock);
            Controls.Add(lblStock);
            Controls.Add(nudCost);
            Controls.Add(lblCost);
            Controls.Add(nudPrice);
            Controls.Add(lblPrice);
            Controls.Add(cmbSupplier);
            Controls.Add(lblSupplier);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtSku);
            Controls.Add(lblSku);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddProductForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "StockPulse AI - Ürün Ekle";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCost).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCritical).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlAccent;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblSku;
        private TextBox txtSku;
        private Label lblName;
        private TextBox txtName;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblSupplier;
        private ComboBox cmbSupplier;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblCost;
        private NumericUpDown nudCost;
        private Label lblStock;
        private NumericUpDown nudStock;
        private Label lblCritical;
        private NumericUpDown nudCritical;
        private Label lblError;
        private Button btnCancel;
        private Button btnSave;
    }
}
