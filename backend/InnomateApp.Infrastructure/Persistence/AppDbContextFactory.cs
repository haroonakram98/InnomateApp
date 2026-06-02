using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace InnomateApp.Infrastructure.Persistence
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        private const string UserSecretsId = "innomate-app-api-dev";

        public AppDbContext CreateDbContext(string[] args)
        {
            var apiPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "InnomateApp.API");
            if (!Directory.Exists(apiPath))
            {
                apiPath = Path.Combine(Directory.GetCurrentDirectory(), "InnomateApp.API");
            }

            var configBuilder = new ConfigurationBuilder()
                .SetBasePath(apiPath)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables();

            var secretsFile = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Microsoft",
                "UserSecrets",
                UserSecretsId,
                "secrets.json");
            if (File.Exists(secretsFile))
            {
                configBuilder.AddJsonFile(secretsFile, optional: true);
            }

            var envLocalOverrides = new Dictionary<string, string?>();
            var envLocalPath = Path.Combine(apiPath, "..", "..", ".env.local");
            if (File.Exists(envLocalPath))
            {
                foreach (var line in File.ReadAllLines(envLocalPath))
                {
                    var trimmed = line.Trim();
                    if (trimmed.Length == 0 || trimmed.StartsWith('#'))
                        continue;
                    var parts = trimmed.Split('=', 2);
                    if (parts.Length != 2)
                        continue;
                    var key = parts[0].Trim();
                    var value = parts[1].Trim();
                    if (key == "LOCAL_DB_SERVER")
                        envLocalOverrides["__LOCAL_DB_SERVER"] = value;
                    if (key == "LOCAL_DB_PASSWORD")
                        envLocalOverrides["__LOCAL_DB_PASSWORD"] = value;
                }
            }

            if (envLocalOverrides.Count > 0)
                configBuilder.AddInMemoryCollection(envLocalOverrides);

            var config = configBuilder.Build();

            var connectionString = config.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                var server = config["__LOCAL_DB_SERVER"] ?? "localhost";
                var password = config["__LOCAL_DB_PASSWORD"];
                if (!string.IsNullOrWhiteSpace(password))
                {
                    connectionString =
                        $"Server={server};Database=SmartOps;User Id=sa;Password={password};TrustServerCertificate=True;MultipleActiveResultSets=True;";
                }
            }

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "No database connection string found. Run .\\scripts\\setup-local.ps1 or set ConnectionStrings:DefaultConnection in user-secrets.");
            }

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
