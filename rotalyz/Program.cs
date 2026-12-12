using Microsoft.Extensions.DependencyInjection;
using rotalyz.Data;
using Rotalyz.Data;

namespace rotalyz
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            ServiceProvider? serviceProvider = null;
            DatabaseConnectionMode selectedMode;

            using (var connectionForm = new FrmConnectionSelect())
            {
                if (connectionForm.ShowDialog() != DialogResult.OK ||
                    connectionForm.InitializedServiceProvider == null)
                {
                    return;
                }

                serviceProvider = connectionForm.InitializedServiceProvider;
                selectedMode = connectionForm.SelectedMode;
            }

            using (serviceProvider)
            {
                var mainForm = new FrmRegister(serviceProvider.GetRequiredService<AppDbContext>())
                {
                    Text = selectedMode == DatabaseConnectionMode.Remote
                        ? "Rotalyz | Giriş (Remote - MySQL)"
                        : "Rotalyz | Giriş (Local - SQL Server)"
                };

                Application.Run(mainForm);
            }
        }
    }
}
