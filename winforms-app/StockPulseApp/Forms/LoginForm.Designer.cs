namespace StockPulseApp.Forms
{
    partial class LoginForm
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
            pnlBrand = new Panel();
            pnlBrandAccent = new Panel();
            lblBrandTitle = new Label();
            lblBrandSubtitle = new Label();
            pnlBrandDivider = new Panel();
            lblBrandFeatures = new Label();
            lblBrandFooter = new Label();
            pnlForm = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            lblError = new Label();
            btnLogin = new Button();
            pnlDivider = new Panel();
            lblNoAccount = new Label();
            btnRegister = new Button();
            pnlBrand.SuspendLayout();
            pnlForm.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(15, 23, 42);
            pnlBrand.Controls.Add(lblBrandFooter);
            pnlBrand.Controls.Add(lblBrandFeatures);
            pnlBrand.Controls.Add(pnlBrandDivider);
            pnlBrand.Controls.Add(lblBrandSubtitle);
            pnlBrand.Controls.Add(lblBrandTitle);
            pnlBrand.Controls.Add(pnlBrandAccent);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(320, 500);
            pnlBrand.TabIndex = 0;
            // 
            // pnlBrandAccent
            // 
            pnlBrandAccent.BackColor = Color.FromArgb(37, 99, 235);
            pnlBrandAccent.Dock = DockStyle.Top;
            pnlBrandAccent.Location = new Point(0, 0);
            pnlBrandAccent.Name = "pnlBrandAccent";
            pnlBrandAccent.Size = new Size(320, 5);
            pnlBrandAccent.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(32, 68);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(232, 45);
            lblBrandTitle.TabIndex = 1;
            lblBrandTitle.Text = "StockPulse AI";
            // 
            // lblBrandSubtitle
            // 
            lblBrandSubtitle.AutoSize = true;
            lblBrandSubtitle.Font = new Font("Segoe UI", 11F);
            lblBrandSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblBrandSubtitle.Location = new Point(34, 120);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(189, 40);
            lblBrandSubtitle.TabIndex = 2;
            lblBrandSubtitle.Text = "Akıllı Stok ve Satış\r\nYönetim Bilgi Sistemi";
            // 
            // pnlBrandDivider
            // 
            pnlBrandDivider.BackColor = Color.FromArgb(37, 99, 235);
            pnlBrandDivider.Location = new Point(36, 184);
            pnlBrandDivider.Name = "pnlBrandDivider";
            pnlBrandDivider.Size = new Size(56, 3);
            pnlBrandDivider.TabIndex = 3;
            // 
            // lblBrandFeatures
            // 
            lblBrandFeatures.Font = new Font("Segoe UI", 9.5F);
            lblBrandFeatures.ForeColor = Color.FromArgb(203, 213, 225);
            lblBrandFeatures.Location = new Point(34, 212);
            lblBrandFeatures.Name = "lblBrandFeatures";
            lblBrandFeatures.Size = new Size(256, 185);
            lblBrandFeatures.TabIndex = 4;
            lblBrandFeatures.Text = "• Gerçek zamanlı stok ve satış takibi\r\n\r\n• Yapay zekâ destekli talep tahmini\r\n\r\n• Yönetici ve kullanıcı bazlı erişim\r\n\r\n• Güvenli atomik satış işlemleri";
            // 
            // lblBrandFooter
            // 
            lblBrandFooter.AutoSize = true;
            lblBrandFooter.Font = new Font("Segoe UI", 8.5F);
            lblBrandFooter.ForeColor = Color.FromArgb(100, 116, 139);
            lblBrandFooter.Location = new Point(34, 452);
            lblBrandFooter.Name = "lblBrandFooter";
            lblBrandFooter.Size = new Size(165, 15);
            lblBrandFooter.TabIndex = 5;
            lblBrandFooter.Text = "YBS Bitirme Projesi • StockPulse";
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(btnRegister);
            pnlForm.Controls.Add(lblNoAccount);
            pnlForm.Controls.Add(pnlDivider);
            pnlForm.Controls.Add(btnLogin);
            pnlForm.Controls.Add(lblError);
            pnlForm.Controls.Add(chkShowPassword);
            pnlForm.Controls.Add(txtPassword);
            pnlForm.Controls.Add(lblPassword);
            pnlForm.Controls.Add(txtUsername);
            pnlForm.Controls.Add(lblUsername);
            pnlForm.Controls.Add(lblSubtitle);
            pnlForm.Controls.Add(lblTitle);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(320, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(500, 500);
            pnlForm.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(62, 46);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(182, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Hoş Geldiniz";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(66, 88);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(258, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Devam etmek için hesabınızla giriş yapın.";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(51, 65, 85);
            lblUsername.Location = new Point(66, 132);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(92, 17);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Kullanıcı Adı";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(66, 155);
            txtUsername.MaxLength = 100;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Kullanıcı adınızı girin";
            txtUsername.Size = new Size(368, 27);
            txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblPassword.Location = new Point(66, 202);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(49, 17);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Parola";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(66, 225);
            txtPassword.MaxLength = 128;
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Parolanızı girin";
            txtPassword.Size = new Size(368, 27);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.ForeColor = Color.FromArgb(100, 116, 139);
            chkShowPassword.Location = new Point(66, 262);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(109, 19);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Parolayı göster";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(66, 290);
            lblError.Name = "lblError";
            lblError.Size = new Size(368, 36);
            lblError.TabIndex = 7;
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(66, 334);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(368, 42);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Giriş Yap";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(226, 232, 240);
            pnlDivider.Location = new Point(66, 396);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(368, 1);
            pnlDivider.TabIndex = 9;
            // 
            // lblNoAccount
            // 
            lblNoAccount.AutoSize = true;
            lblNoAccount.Font = new Font("Segoe UI", 9.5F);
            lblNoAccount.ForeColor = Color.FromArgb(100, 116, 139);
            lblNoAccount.Location = new Point(66, 422);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(124, 17);
            lblNoAccount.TabIndex = 10;
            lblNoAccount.Text = "Hesabınız yok mu?";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(248, 250, 252);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRegister.FlatAppearance.BorderSize = 1;
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnRegister.ForeColor = Color.FromArgb(37, 99, 235);
            btnRegister.Location = new Point(226, 412);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(208, 36);
            btnRegister.TabIndex = 11;
            btnRegister.Text = "Yeni Hesap Oluştur";
            btnRegister.UseVisualStyleBackColor = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(820, 500);
            Controls.Add(pnlForm);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StockPulse AI - Giriş";
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBrand;
        private Panel pnlBrandAccent;
        private Label lblBrandTitle;
        private Label lblBrandSubtitle;
        private Panel pnlBrandDivider;
        private Label lblBrandFeatures;
        private Label lblBrandFooter;
        private Panel pnlForm;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Label lblError;
        private Button btnLogin;
        private Panel pnlDivider;
        private Label lblNoAccount;
        private Button btnRegister;
    }
}
