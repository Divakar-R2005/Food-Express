using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace FoodExpress.Util;

public static class DBConnection
{
    private static readonly IConfiguration Configuration;

    static DBConnection()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
    }

    public static SqlConnection GetConnection()
    {
        string? connectionString =
            Configuration.GetConnectionString("FoodExpressDB");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "FoodExpressDB connection string is missing.");
        }

        return new SqlConnection(connectionString);
    }
}
