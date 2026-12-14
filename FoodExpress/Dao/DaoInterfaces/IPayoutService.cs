
using System.Data;

namespace FoodExpress.Dao;

public interface IPayoutService
{
    DataTable CreateWeeklyPayout(
        int restaurantID,
        DateTime weekStart,
        DateTime weekEnd);

    DataTable MarkPayoutPaid(int payoutID);

    DataTable GetPayouts(int? restaurantID = null);
}
