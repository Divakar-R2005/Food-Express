using Microsoft.Data.SqlClient;

namespace FoodExpress.Util;

public static class DBConnection
{
    private static SqlConnection? connection;

    public static SqlConnection GetConnection()
    {
        string connectionString = PropertyUtil.GetPropertyString();
        connection = new SqlConnection(connectionString);
        return connection;
    }
}