using StockPulseApp.Models;
using StockPulseApp.Services;

namespace StockPulseApp.Forms;

public partial class LoginForm : Form
{
    private readonly DatabaseService _dbService;
    public UserSession? AuthenticatedUser { get; private set; }

    public LoginForm(DatabaseService dbService)
    {
        InitializeComponent();
        _dbService = dbService;

        AcceptButton = btnLogin;
        btnLogin.Click += BtnLogin_Click;
        btnRegister.Click += BtnRegister_Click;
        chkShowPassword.CheckedChanged += (_, _) =>
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        ShowStatus(string.Empty, isError: true);

        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            ShowStatus("Kullanıcı adı ve parola boş bırakılamaz.", isError: true);
            return;
        }

        try
        {
            var user = _dbService.Authenticate(username, password);
            if (user == null)
            {
                ShowStatus("Kullanıcı adı veya parola hatalı.", isError: true);
                return;
            }

            if (!user.HasApplicationAccess)
            {
                ShowStatus("Hesabınıza geçerli bir rol atanmadı.", isError: true);
                return;
            }

            AuthenticatedUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Microsoft.Data.SqlClient.SqlException)
        {
            MessageBox.Show(
                this,
                "StockPulseAI veritabanına erişilemiyor. (local)\\SQLEXPRESS servisinin çalıştığını ve Windows hesabınızın erişimi olduğunu kontrol edin.",
                "Bağlantı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        using var registerForm = new RegisterForm(_dbService);
        if (registerForm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(registerForm.CreatedUsername))
        {
            txtUsername.Text = registerForm.CreatedUsername;
            txtPassword.Clear();
            ShowStatus("Hesabınız oluşturuldu! Parolanızı girerek giriş yapabilirsiniz.", isError: false);
            txtPassword.Focus();
        }
    }

    private void ShowStatus(string message, bool isError)
    {
        lblError.ForeColor = isError ? UiTheme.AccentRed : UiTheme.AccentEmerald;
        lblError.Text = message;
    }
}
