namespace StockPulseApp.Forms
{
    partial class SalesReportForm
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
            pnlSummary = new Panel();
            lblSummary = new Label();
            pnlBody = new Panel();
            dgvSales = new DataGridView();
            pnlFooter = new Panel();
            btnClose = new Button();
            pnlHeader.SuspendLayout();
            pnlSummary.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            pnlFooter.SuspendLayout();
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
            pnlHeader.Size = new Size(840, 76);
            pnlHeader.TabIndex = 0;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(37, 99, 235);
            pnlAccent.Dock = DockStyle.Top;
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(840, 4);
            pnlAccent.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(131, 28);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Satış Raporu";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(26, 46);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(317, 15);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Tüm kullanıcıların gerçekleştirdiği satış kayıtları (Yönetici görünümü)";
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.FromArgb(241, 245, 249);
            pnlSummary.Controls.Add(lblSummary);
            pnlSummary.Dock = DockStyle.Top;
            pnlSummary.Location = new Point(0, 76);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Padding = new Padding(24, 10, 24, 10);
            pnlSummary.Size = new Size(840, 48);
            pnlSummary.TabIndex = 1;
            // 
            // lblSummary
            // 
            lblSummary.Dock = DockStyle.Fill;
            lblSummary.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblSummary.ForeColor = Color.FromArgb(30, 41, 59);
            lblSummary.Location = new Point(24, 10);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(792, 28);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "Yükleniyor…";
            lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(248, 250, 252);
            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 484);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(840, 56);
            pnlFooter.TabIndex = 3;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(30, 41, 59);
            btnClose.Cursor = Cursors.Hand;
            btnClose.DialogResult = DialogResult.OK;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(706, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 36);
            btnClose.TabIndex = 0;
            btnClose.Text = "Kapat";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.White;
            pnlBody.Controls.Add(dgvSales);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 124);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(16);
            pnlBody.Size = new Size(840, 360);
            pnlBody.TabIndex = 2;
            // 
            // dgvSales
            // 
            dgvSales.Dock = DockStyle.Fill;
            dgvSales.Location = new Point(16, 16);
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.Size = new Size(808, 328);
            dgvSales.TabIndex = 0;
            // 
            // SalesReportForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(840, 540);
            Controls.Add(pnlBody);
            Controls.Add(pnlSummary);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            MinimizeBox = false;
            MinimumSize = new Size(680, 440);
            Name = "SalesReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "StockPulse AI - Satış Raporu";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSummary.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlAccent;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlSummary;
        private Label lblSummary;
        private Panel pnlBody;
        private DataGridView dgvSales;
        private Panel pnlFooter;
        private Button btnClose;
    }
}
