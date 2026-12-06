using StockPulseApp.Forms;
using StockPulseApp.Services;

namespace StockPulseApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var dbService = new DatabaseService();
        var apiService = new ApiService();

        while (true)
        {
            using var loginForm = new LoginForm(dbService);
            if (loginForm.ShowDialog() != DialogResult.OK || loginForm.AuthenticatedUser == null)
                break;

            using var mainForm = new MainForm(loginForm.AuthenticatedUser, dbService, apiService);
            Application.Run(mainForm);

            if (!mainForm.IsLogoutRequested)
                break;
        }
    }
}