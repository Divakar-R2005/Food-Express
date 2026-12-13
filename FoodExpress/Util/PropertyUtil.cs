using Microsoft.Extensions.Configuration;

namespace FoodExpress.Util;

public static class PropertyUtil
{
    private static readonly IConfiguration Configuration;

    static PropertyUtil()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
    }

    public static string GetPropertyString()
    {
        string? connectionString =
            Configuration.GetConnectionString("FoodExpressDB");

        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            return connectionString;
        }

        // Fallback: build connection string from individual properties if configured
        string? host = Configuration["Database:Hostname"];
        string? database = Configuration["Database:DatabaseName"];
        string? username = Configuration["Database:Username"];
        string? password = Configuration["Database:Password"];
        string? port = Configuration["Database:Port"];

        if (!string.IsNullOrWhiteSpace(host) && !string.IsNullOrWhiteSpace(database))
        {
            string server = string.IsNullOrWhiteSpace(port)
                ? host
                : $"{host},{port}";

            return string.IsNullOrWhiteSpace(username)
                ? $"Server={server};Database={database};Trusted_Connection=True;TrustServerCertificate=True;"
                : $"Server={server};Database={database};User Id={username};Password={password};TrustServerCertificate=True;";
        }

        throw new InvalidOperationException(
            "FoodExpressDB connection string is missing in appsettings.json.");
    }
}