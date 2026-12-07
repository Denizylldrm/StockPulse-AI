using StockPulseApp.Services;

namespace StockPulseApp.Forms;

public partial class RegisterForm : Form
{
    private readonly DatabaseService _dbService;

    public string? CreatedUsername { get; private set; }

    public RegisterForm(DatabaseService dbService)
    {
        InitializeComponent();
        _dbService = dbService;

        AcceptButton = btnRegister;
        btnRegister.Click += BtnRegister_Click;
        chkShowPassword.CheckedChanged += (_, _) =>
        {
            bool hide = !chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = hide;
            txtPasswordConfirm.UseSystemPasswordChar = hide;
        };
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        lblError.Text = string.Empty;

        string fullName = txtFullName.Text.Trim();
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;
        string confirm = txtPasswordConfirm.Text;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            lblError.Text = "Lütfen ad ve soyadınızı girin.";
            txtFullName.Focus();
            return;
        }

        if (username.Length < 3 || username.Any(char.IsWhiteSpace))
        {
            lblError.Text = "Kullanıcı adı en az 3 karakter olmalı ve boşluk içermemelidir.";
            txtUsername.Focus();
            return;
        }

        if (password.Length < 6)
        {
            lblError.Text = "Parola en az 6 karakter olmalıdır.";
            txtPassword.Focus();
            return;
        }

        if (password != confirm)
        {
            lblError.Text = "Parolalar birbiriyle eşleşmiyor.";
            txtPasswordConfirm.Focus();
            return;
        }

        try
        {
            _dbService.RegisterUser(fullName, username, password);
            CreatedUsername = username;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (InvalidOperationException ex)
        {
            lblError.Text = ex.Message;
        }
        catch (Microsoft.Data.SqlClient.SqlException)
        {
            MessageBox.Show(
                this,
                "StockPulseAI veritabanına erişilemiyor. (local)\\SQLEXPRESS servisinin çalıştığını kontrol edin.",
                "Bağlantı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
