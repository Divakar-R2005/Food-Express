
using FoodExpress.Dao;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FoodExpress.DaoImpl;

public class ReportService : IReportService
{
    public DataTable GetTopSellingItems(int topN)
    {
        return ExecuteReport(
            "dbo.GetTopSellingItems",
            new SqlParameter("@TopN", SqlDbType.Int) { Value = topN }
        );
    }

    public DataTable GetBusiestRestaurants(int topN)
    {
        return ExecuteReport(
            "dbo.GetBusiestRestaurants",
            new SqlParameter("@TopN", SqlDbType.Int) { Value = topN }
        );
    }

    public DataTable GetAverageDeliveryTimeByRestaurant()
    {
        return ExecuteReport("dbo.GetAverageDeliveryTimeByRestaurant");
    }

    public DataTable GetIdleRiders(int idleThresholdMinutes)
    {
        return ExecuteReport(
            "dbo.GetIdleRiders",
            new SqlParameter("@IdleThresholdMinutes", SqlDbType.Int)
            {
                Value = idleThresholdMinutes
            }
        );
    }

    public DataTable GetRevenueByRestaurant()
    {
        return ExecuteReport("dbo.GetRevenueByRestaurant");
    }

    public DataTable GetFrequentCustomers(int minOrders)
    {
        return ExecuteReport(
            "dbo.GetFrequentCustomers",
            new SqlParameter("@MinOrders", SqlDbType.Int)
            {
                Value = minOrders
            }
        );
    }

    private static DataTable ExecuteReport(
        string procedureName,
        params SqlParameter[] parameters)
    {
        DataTable table = new();

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new(procedureName, connection);

        command.CommandType = CommandType.StoredProcedure;

        if (parameters.Length > 0)
            command.Parameters.AddRange(parameters);

        using SqlDataAdapter adapter = new(command);

        adapter.Fill(table);

        return table;
    }
}
