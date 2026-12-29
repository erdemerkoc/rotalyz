using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace rotalyz.Data
{
    public enum DatabaseConnectionMode
    {
        Local = 1,
        Remote = 2
    }

    public static class DbConnection
    {
        public const string RemotePlaceholderMarker = "YOUR_MYSQL_HOST";
        public const string GoogleRoutesPlaceholderMarker = "YOUR_GOOGLE_ROUTES_API_KEY";

        public const string DefaultLocalSqlServerConnectionString =
            @"Data Source=localhost;
            Initial Catalog=RotalyzDB;
            Integrated Security=True;
            Persist Security Info=False;
            Pooling=False;MultipleActiveResultSets=False;
            Encrypt=True;TrustServerCertificate=True;
            Application Name=""SQL Server Management Studio"";
            Command Timeout=0";

        public const string DefaultRemoteMySqlConnectionString =
            "Server=YOUR_MYSQL_HOST;Port=3306;Database=rotalyz;Uid=YOUR_MYSQL_USER;Pwd=YOUR_MYSQL_PASSWORD;SslMode=Preferred;CharSet=utf8mb4;";

        public static DatabaseConnectionMode ActiveMode { get; private set; } = DatabaseConnectionMode.Local;

        public static string ActiveConnectionString { get; private set; } = LoadConnectionString(DatabaseConnectionMode.Local);

        // Mevcut tasarım zamanı (Design-Time) ve eski referanslarla geriye dönük uyumluluk için korunur.
        public static string connectionString => ActiveConnectionString;

        public static void SetConnectionMode(DatabaseConnectionMode mode)
        {
            ActiveMode = mode;
            ActiveConnectionString = LoadConnectionString(mode);
        }

        public static string GetLocalConnectionString()
        {
            return LoadConnectionString(DatabaseConnectionMode.Local);
        }

        public static string GetRemoteConnectionString()
        {
            return LoadConnectionString(DatabaseConnectionMode.Remote);
        }

        public static string GetGoogleRoutesApiKey()
        {
            IConfigurationRoot configuration = BuildConfiguration();
            string? configuredKey = configuration["GoogleRoutes:ApiKey"];

            if (!string.IsNullOrWhiteSpace(configuredKey) &&
                !configuredKey.Contains(GoogleRoutesPlaceholderMarker, StringComparison.OrdinalIgnoreCase))
            {
                return configuredKey.Trim();
            }

            string? envKey = Environment.GetEnvironmentVariable("GOOGLE_ROUTES_API_KEY");
            if (!string.IsNullOrWhiteSpace(envKey))
            {
                return envKey.Trim();
            }

            return string.Empty;
        }

        public static bool IsRemotePlaceholderConfigured(out string currentRemoteConnectionString)
        {
            currentRemoteConnectionString = GetRemoteConnectionString();
            return string.IsNullOrWhiteSpace(currentRemoteConnectionString) ||
                   currentRemoteConnectionString.Contains(RemotePlaceholderMarker, StringComparison.OrdinalIgnoreCase);
        }

        public static void ConfigureDbContext(DbContextOptionsBuilder optionsBuilder)
        {
            ConfigureDbContext(optionsBuilder, ActiveMode, ActiveConnectionString);
        }

        public static void ConfigureDbContext(
            DbContextOptionsBuilder optionsBuilder,
            DatabaseConnectionMode mode,
            string targetConnectionString)
        {
            if (mode == DatabaseConnectionMode.Remote)
            {
                optionsBuilder.UseMySQL(targetConnectionString);
            }
            else
            {
                optionsBuilder.UseSqlServer(targetConnectionString);
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetLocalConnectionString());
        }

        public static System.Data.Common.DbConnection CreateActiveDbConnection()
        {
            return ActiveMode == DatabaseConnectionMode.Remote
                ? new MySqlConnection(ActiveConnectionString)
                : new SqlConnection(ActiveConnectionString);
        }

        private static string LoadConnectionString(DatabaseConnectionMode mode)
        {
            IConfigurationRoot configuration = BuildConfiguration();

            if (mode == DatabaseConnectionMode.Remote)
            {
                string? configuredRemote = configuration.GetConnectionString("RemoteMySql");

                if (!string.IsNullOrWhiteSpace(configuredRemote) &&
                    !configuredRemote.Contains(RemotePlaceholderMarker, StringComparison.OrdinalIgnoreCase))
                {
                    return configuredRemote;
                }

                if (!DefaultRemoteMySqlConnectionString.Contains(RemotePlaceholderMarker, StringComparison.OrdinalIgnoreCase))
                {
                    return DefaultRemoteMySqlConnectionString;
                }

                return !string.IsNullOrWhiteSpace(configuredRemote)
                    ? configuredRemote
                    : DefaultRemoteMySqlConnectionString;
            }

            string? configuredLocal = configuration.GetConnectionString("LocalSqlServer");
            return !string.IsNullOrWhiteSpace(configuredLocal)
                ? configuredLocal
                : DefaultLocalSqlServerConnectionString;
        }

        private static IConfigurationRoot BuildConfiguration()
        {
            var builder = new ConfigurationBuilder();

            var assembly = typeof(DbConnection).Assembly;
            string[] manifestNames = assembly.GetManifestResourceNames();

            string? embeddedBaseName = manifestNames
                .FirstOrDefault(name => name.EndsWith(".appsettings.json", StringComparison.OrdinalIgnoreCase) ||
                                        name.Equals("appsettings.json", StringComparison.OrdinalIgnoreCase));

            string? embeddedLocalName = manifestNames
                .FirstOrDefault(name => name.EndsWith("appsettings.Local.json", StringComparison.OrdinalIgnoreCase));

            using Stream? embeddedBaseStream = embeddedBaseName != null
                ? assembly.GetManifestResourceStream(embeddedBaseName)
                : null;

            using Stream? embeddedLocalStream = embeddedLocalName != null
                ? assembly.GetManifestResourceStream(embeddedLocalName)
                : null;

            if (embeddedBaseStream != null)
            {
                builder.AddJsonStream(embeddedBaseStream);
            }

            if (embeddedLocalStream != null)
            {
                // Yerel/gizli appsettings.Local.json gömülüyse şablon ayarların üzerine yazar.
                builder.AddJsonStream(embeddedLocalStream);
            }

            string baseDir = AppContext.BaseDirectory;
            if (!string.IsNullOrWhiteSpace(baseDir) && Directory.Exists(baseDir))
            {
                AddJsonFilesIfPresent(builder, baseDir);

                // Geliştirme ortamında proje dizinindeki güncel ayar dosyalarını kontrol et.
                string projectSettingsDir = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
                if (File.Exists(Path.Combine(projectSettingsDir, "rotalyz.csproj")))
                {
                    AddJsonFilesIfPresent(builder, projectSettingsDir);
                }
            }

            builder.AddUserSecrets(assembly, optional: true);

            return builder.Build();
        }

        private static void AddJsonFilesIfPresent(IConfigurationBuilder builder, string directoryPath)
        {
            var fileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(directoryPath);

            if (File.Exists(Path.Combine(directoryPath, "appsettings.json")))
            {
                builder.AddJsonFile(fileProvider, "appsettings.json", optional: true, reloadOnChange: false);
            }

            if (File.Exists(Path.Combine(directoryPath, "appsettings.Local.json")))
            {
                builder.AddJsonFile(fileProvider, "appsettings.Local.json", optional: true, reloadOnChange: false);
            }
        }
    }
}
