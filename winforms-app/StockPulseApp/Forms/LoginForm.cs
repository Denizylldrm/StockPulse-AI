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
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        lblError.Text = string.Empty;

        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            lblError.Text = "Kullanıcı adı ve parola boş bırakılamaz.";
            return;
        }

        try
        {
            var user = _dbService.Authenticate(username, password);
            if (user == null)
            {
                lblError.Text = "Kullanıcı adı veya parola hatalı.";
                return;
            }

            AuthenticatedUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Veritabanına bağlanırken hata oluştu:\n{ex.Message}",
                "Bağlantı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}