namespace StockPulseApp.Forms
{
    partial class RegisterForm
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
            pnlHeaderAccent = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblPasswordConfirm = new Label();
            txtPasswordConfirm = new TextBox();
            chkShowPassword = new CheckBox();
            lblRoleInfo = new Label();
            lblError = new Label();
            btnCancel = new Button();
            btnRegister = new Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(pnlHeaderAccent);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(480, 86);
            pnlHeader.TabIndex = 0;
            // 
            // pnlHeaderAccent
            // 
            pnlHeaderAccent.BackColor = Color.FromArgb(5, 150, 105);
            pnlHeaderAccent.Dock = DockStyle.Top;
            pnlHeaderAccent.Location = new Point(0, 0);
            pnlHeaderAccent.Name = "pnlHeaderAccent";
            pnlHeaderAccent.Size = new Size(480, 4);
            pnlHeaderAccent.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(32, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(202, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Yeni Hesap Oluştur";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(34, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(277, 15);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "StockPulse AI standart kullanıcı hesabı oluşturun.";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(51, 65, 85);
            lblFullName.Location = new Point(36, 106);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(69, 17);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Ad Soyad";
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 10.5F);
            txtFullName.Location = new Point(36, 128);
            txtFullName.MaxLength = 150;
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Örn: Mehmet Kaya";
            txtFullName.Size = new Size(408, 26);
            txtFullName.TabIndex = 2;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(51, 65, 85);
            lblUsername.Location = new Point(36, 170);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(92, 17);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Kullanıcı Adı";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Location = new Point(36, 192);
            txtUsername.MaxLength = 100;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "En az 3 karakter, boşluksuz";
            txtUsername.Size = new Size(408, 26);
            txtUsername.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblPassword.Location = new Point(36, 234);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(49, 17);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Parola";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(36, 256);
            txtPassword.MaxLength = 128;
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "En az 6 karakter";
            txtPassword.Size = new Size(408, 26);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPasswordConfirm
            // 
            lblPasswordConfirm.AutoSize = true;
            lblPasswordConfirm.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPasswordConfirm.ForeColor = Color.FromArgb(51, 65, 85);
            lblPasswordConfirm.Location = new Point(36, 298);
            lblPasswordConfirm.Name = "lblPasswordConfirm";
            lblPasswordConfirm.Size = new Size(97, 17);
            lblPasswordConfirm.TabIndex = 7;
            lblPasswordConfirm.Text = "Parola (Tekrar)";
            // 
            // txtPasswordConfirm
            // 
            txtPasswordConfirm.BorderStyle = BorderStyle.FixedSingle;
            txtPasswordConfirm.Font = new Font("Segoe UI", 10.5F);
            txtPasswordConfirm.Location = new Point(36, 320);
            txtPasswordConfirm.MaxLength = 128;
            txtPasswordConfirm.Name = "txtPasswordConfirm";
            txtPasswordConfirm.PlaceholderText = "Parolanızı tekrar girin";
            txtPasswordConfirm.Size = new Size(408, 26);
            txtPasswordConfirm.TabIndex = 8;
            txtPasswordConfirm.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.ForeColor = Color.FromArgb(100, 116, 139);
            chkShowPassword.Location = new Point(36, 356);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(118, 19);
            chkShowPassword.TabIndex = 9;
            chkShowPassword.Text = "Parolaları göster";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // lblRoleInfo
            // 
            lblRoleInfo.BackColor = Color.FromArgb(241, 245, 249);
            lblRoleInfo.Font = new Font("Segoe UI", 8.5F);
            lblRoleInfo.ForeColor = Color.FromArgb(71, 85, 105);
            lblRoleInfo.Location = new Point(36, 388);
            lblRoleInfo.Name = "lblRoleInfo";
            lblRoleInfo.Padding = new Padding(10, 0, 10, 0);
            lblRoleInfo.Size = new Size(408, 34);
            lblRoleInfo.TabIndex = 10;
            lblRoleInfo.Text = "Yeni hesaplar standart Kullanıcı (Satın Alma) rolüyle oluşturulur.";
            lblRoleInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(36, 430);
            lblError.Name = "lblError";
            lblError.Size = new Size(408, 38);
            lblError.TabIndex = 11;
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(248, 250, 252);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.Location = new Point(36, 480);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(136, 42);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Vazgeç";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(5, 150, 105);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 95, 70);
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(184, 480);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(260, 42);
            btnRegister.TabIndex = 12;
            btnRegister.Text = "Kayıt Ol";
            btnRegister.UseVisualStyleBackColor = false;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(480, 548);
            Controls.Add(btnRegister);
            Controls.Add(btnCancel);
            Controls.Add(lblError);
            Controls.Add(lblRoleInfo);
            Controls.Add(chkShowPassword);
            Controls.Add(txtPasswordConfirm);
            Controls.Add(lblPasswordConfirm);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "StockPulse AI - Yeni Hesap Oluştur";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlHeaderAccent;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblPasswordConfirm;
        private TextBox txtPasswordConfirm;
        private CheckBox chkShowPassword;
        private Label lblRoleInfo;
        private Label lblError;
        private Button btnCancel;
        private Button btnRegister;
    }
}
