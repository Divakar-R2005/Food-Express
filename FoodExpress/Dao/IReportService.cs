
using System.Data;

namespace FoodExpress.Dao;

public interface IReportService
{
    DataTable GetTopSellingItems(int topN);
    DataTable GetBusiestRestaurants(int topN);
    DataTable GetAverageDeliveryTimeByRestaurant();
    DataTable GetIdleRiders(int idleThresholdMinutes);
    DataTable GetRevenueByRestaurant();
    DataTable GetFrequentCustomers(int minOrders);
}
