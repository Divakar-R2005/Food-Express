
using FoodExpress.Entity;
using FoodExpress.Util;
using System.Data;

namespace FoodExpress.Main;

public class ConcurrencyModule
{
    private readonly DatabaseContext _database;

    public ConcurrencyModule(DatabaseContext database)
    {
        _database = database;
    }

    public async Task RunAsync()
    {
        Console.Clear();
        Console.WriteLine("========== CONCURRENCY DEMO ==========");

        try
        {
            await ParallelRiderMatching();

            await RestaurantMenuFanOut();

            await RecalculateETAs();

            await LoadDashboard();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nConcurrency demo failed: {ex.Message}");
        }

        Console.WriteLine("\nConcurrency demo completed.");
    }

    // 1. Fetch orders and available riders concurrently.
    private async Task ParallelRiderMatching()
    {
        Console.WriteLine("\n--- PARALLEL RIDER MATCHING ---");

        Task<List<Order>> ordersTask = Task.Run(
            () => _database.OrderService.GetAllOrders());

        Task<List<Rider>> ridersTask = Task.Run(
            () => _database.RiderService.GetAvailableRiders());

        await Task.WhenAll(ordersTask, ridersTask);

        List<Order> pendingOrders = ordersTask.Result
            .Where(o => o.Status == "Preparing" && o.Rider is null)
            .ToList();

        List<Rider> availableRiders = ridersTask.Result;

        if (pendingOrders.Count == 0 || availableRiders.Count == 0)
        {
            Console.WriteLine("No matching orders or available riders.");
            return;
        }

        var matchingTasks = pendingOrders.Select((order, index) =>
            Task.Run(() =>
            {
                Rider candidate = availableRiders[index % availableRiders.Count];

                return (
                    OrderID: order.OrderID,
                    Customer: order.Customer.GetFullName(),
                    Rider: candidate.GetFullName()
                );
            }));

        var matches = await Task.WhenAll(matchingTasks);

        foreach (var match in matches)
        {
            Console.WriteLine(
                $"Order {match.OrderID} | {match.Customer} | " +
                $"Candidate Rider: {match.Rider}");
        }

        Console.WriteLine(
            "Matching simulated only. No rider assignments were saved.");
    }

    // 2. Fetch menus from multiple restaurants concurrently.
    private async Task RestaurantMenuFanOut()
    {
        Console.WriteLine("\n--- RESTAURANT MENU FAN-OUT ---");

        List<Restaurant> restaurants =
            await Task.Run(
                () => _database.RestaurantService.GetAllRestaurants());

        var menuTasks = restaurants.Select(restaurant =>
            Task.Run(() =>
            {
                List<MenuItem> menu =
                    _database.MenuItemService.GetMenuItemsByRestaurant(
                        restaurant.RestaurantID);

                return (
                    Restaurant: restaurant.Name,
                    Count: menu.Count
                );
            }));

        var results = await Task.WhenAll(menuTasks);

        foreach (var result in results)
        {
            Console.WriteLine(
                $"{result.Restaurant}: {result.Count} menu items loaded.");
        }
    }

    // 3. Retrieve historical delivery averages for ETA calculation.
    private async Task RecalculateETAs()
    {
        Console.WriteLine("\n--- DELIVERY ETA RECALCULATION ---");

        DateTime startTime = DateTime.Now;

        Console.WriteLine($"Started: {startTime:HH:mm:ss.fff}");

        DataTable report = await Task.Run(
            () => _database.ReportService
                .GetAverageDeliveryTimeByRestaurant());

        foreach (DataRow row in report.Rows)
        {
            Console.WriteLine(
                $"{row["RestaurantName"]} | " +
                $"Average delivery: {row["AverageDeliveryTimeMinutes"]} minutes");
        }

        Console.WriteLine(
            $"Completed: {DateTime.Now:HH:mm:ss.fff}");
    }

    // 4. Load multiple dashboard reports concurrently.
    private async Task LoadDashboard()
    {
        Console.WriteLine("\n--- PARALLEL DASHBOARD LOADING ---");

        Task<DataTable> topItemsTask = Task.Run(
            () => _database.ReportService.GetTopSellingItems(5));

        Task<DataTable> revenueTask = Task.Run(
            () => _database.ReportService.GetRevenueByRestaurant());

        Task<DataTable> busiestTask = Task.Run(
            () => _database.ReportService.GetBusiestRestaurants(5));

        await Task.WhenAll(
            topItemsTask,
            revenueTask,
            busiestTask);

        Console.WriteLine(
            $"Top-selling items: {topItemsTask.Result.Rows.Count} records");

        Console.WriteLine(
            $"Restaurant revenue: {revenueTask.Result.Rows.Count} records");

        Console.WriteLine(
            $"Busiest restaurants: {busiestTask.Result.Rows.Count} records");

        Console.WriteLine("Dashboard reports loaded concurrently.");
    }
}
