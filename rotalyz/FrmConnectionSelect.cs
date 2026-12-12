using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using rotalyz.Data;
using Rotalyz.Data;

namespace rotalyz
{
    public partial class FrmConnectionSelect : Form
    {
        public ServiceProvider? InitializedServiceProvider { get; private set; }

        public DatabaseConnectionMode SelectedMode { get; private set; } = DatabaseConnectionMode.Local;

        public FrmConnectionSelect()
        {
            InitializeComponent();
        }

        private async void btnLocal_Click(object? sender, EventArgs e)
        {
            await TryInitializeConnectionAsync(DatabaseConnectionMode.Local);
        }

        private async void btnRemote_Click(object? sender, EventArgs e)
        {
            if (DbConnection.IsRemotePlaceholderConfigured(out _))
            {
                MessageBox.Show(
                    "Uzak MySQL bağlantı bilgileri henüz girilmemiş.\n\n" +
                    "Lütfen 'appsettings.json' dosyasındaki 'ConnectionStrings -> RemoteMySql' alanına " +
                    "uzak MySQL sunucu (Server), kullanıcı adı (Uid) ve şifre (Pwd) bilgilerinizi girip kaydedin.",
                    "Uzak MySQL Yapılandırması Eksik",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            await TryInitializeConnectionAsync(DatabaseConnectionMode.Remote);
        }

        private async Task TryInitializeConnectionAsync(DatabaseConnectionMode mode)
        {
            SetBusyState(
                isBusy: true,
                statusText: mode == DatabaseConnectionMode.Remote
                    ? "Uzak MySQL (rotalyz) veritabanına bağlanılıyor..."
                    : "Yerel SQL Server (RotalyzDB) veritabanına bağlanılıyor...");

            ServiceProvider? provider = null;

            try
            {
                DbConnection.SetConnectionMode(mode);

                var services = new ServiceCollection();
                services.AddDbContext<AppDbContext>(options =>
                    DbConnection.ConfigureDbContext(options));

                provider = services.BuildServiceProvider();

                await Task.Run(async () =>
                {
                    using var scope = provider.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    if (mode == DatabaseConnectionMode.Remote)
                    {
                        // Uzak MySQL (rotalyz) veritabanında tablolar yoksa oluşturur, varsa mevcut yapıyı korur.
                        await db.Database.EnsureCreatedAsync();
                    }
                    else
                    {
                        // Yerel SQL Server için mevcut EF Core migration geçmişini uygular.
                        await db.Database.MigrateAsync();
                    }
                });

                SelectedMode = mode;
                InitializedServiceProvider = provider;
                provider = null; // Sahiplik Program.cs'ye devredildi.

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                provider?.Dispose();

                string targetName = mode == DatabaseConnectionMode.Remote
                    ? "Uzak MySQL (rotalyz)"
                    : "Yerel SQL Server (RotalyzDB)";

                MessageBox.Show(
                    $"{targetName} bağlantısı kurulamadı:\n\n{ex.GetBaseException().Message}",
                    "Veritabanı Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                SetBusyState(isBusy: false, statusText: string.Empty);
            }
        }

        private void SetBusyState(bool isBusy, string statusText)
        {
            btnLocal.Enabled = !isBusy;
            btnRemote.Enabled = !isBusy;
            UseWaitCursor = isBusy;
            lblStatus.Text = statusText;
        }

        private void FrmConnectionSelect_Load(object sender, EventArgs e)
        {

        }
    }
}
