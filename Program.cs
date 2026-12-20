using System;
using System.Windows.Forms;
using BugHunter.Database;
using BugHunter.Forms;
using BugHunter.Services;

namespace BugHunter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                var dbManager = new DatabaseManager();
                dbManager.InitializeDatabase();

                var authService = new AuthenticationService(dbManager);
                var scoreManager = new ScoreManager(dbManager);
                var achievementManager = new AchievementManager(dbManager);
                var gameService = new GameService(dbManager, scoreManager, achievementManager);
                var statisticsService = new StatisticsService(dbManager);
                var fileManager = new FileManager();

                Application.Run(new LoginForm(
                    authService,
                    gameService,
                    scoreManager,
                    achievementManager,
                    statisticsService,
                    fileManager));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Uygulama başlatılırken kritik bir hata oluştu:\n\n" + ex.Message,
                    "BUG HUNTER - Başlatma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
