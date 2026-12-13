
using FoodExpress.Dao;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FoodExpress.DaoImpl;

public class PayoutService : IPayoutService
{
    public DataTable CreateWeeklyPayout(
        int restaurantID,
        DateTime weekStart,
        DateTime weekEnd)
    {
        if (restaurantID <= 0)
            throw new ArgumentException("Invalid restaurant ID.");

        if (weekEnd.Date <= weekStart.Date)
            throw new ArgumentException("Invalid payout period.");

        return ExecuteProcedure(
            "dbo.CreateWeeklyPayout",
            new SqlParameter("@RestaurantID", SqlDbType.Int)
            {
                Value = restaurantID
            },
            new SqlParameter("@WeekStart", SqlDbType.Date)
            {
                Value = weekStart.Date
            },
            new SqlParameter("@WeekEnd", SqlDbType.Date)
            {
                Value = weekEnd.Date
            }
        );
    }

    public DataTable MarkPayoutPaid(int payoutID)
    {
        if (payoutID <= 0)
            throw new ArgumentException("Invalid payout ID.");

        return ExecuteProcedure(
            "dbo.MarkRestaurantPayoutPaid",
            new SqlParameter("@PayoutID", SqlDbType.Int)
            {
                Value = payoutID
            }
        );
    }

    public DataTable GetPayouts(int? restaurantID = null)
    {
        return ExecuteProcedure(
            "dbo.GetRestaurantPayouts",
            new SqlParameter("@RestaurantID", SqlDbType.Int)
            {
                Value = restaurantID.HasValue
                    ? restaurantID.Value
                    : DBNull.Value
            }
        );
    }

    private static DataTable ExecuteProcedure(
        string procedureName,
        params SqlParameter[] parameters)
    {
        DataTable table = new();

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new(procedureName, connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddRange(parameters);

        using SqlDataAdapter adapter = new(command);

        adapter.Fill(table);

        return table;
    }
}
