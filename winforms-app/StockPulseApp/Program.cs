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

            bool isLogoutRequested;
            if (loginForm.AuthenticatedUser.IsAdmin)
            {
                using var adminForm = new MainForm(loginForm.AuthenticatedUser, dbService, apiService);
                Application.Run(adminForm);
                isLogoutRequested = adminForm.IsLogoutRequested;
            }
            else
            {
                using var userForm = new UserPanelForm(loginForm.AuthenticatedUser, dbService);
                Application.Run(userForm);
                isLogoutRequested = userForm.IsLogoutRequested;
            }

            if (!isLogoutRequested)
                break;
        }
    }
}
