using System.Diagnostics;
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.Main;

public class ConcurrencyModule
{
    private readonly DatabaseContext _database;

    public ConcurrencyModule(DatabaseContext database)
    {
        _database = database;
    }

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("========== CONCURRENCY DEMO ==========");
            Console.WriteLine("1. Parallel Rider Matching");
            Console.WriteLine("2. Multi-Restaurant Order Fan-Out");
            Console.WriteLine("3. Delivery ETA Recalculation");
            Console.WriteLine("4. Restaurant Live Dashboard Load");
            Console.WriteLine("0. Back to Main Menu");

            Console.Write("Enter your choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    await ParallelRiderMatchingAsync();
                    break;

                case "2":
                    await MultiRestaurantOrderFanOutAsync();
                    break;

                case "3":
                    await DeliveryEtaRecalculationAsync();
                    break;

                case "4":
                    await RestaurantDashboardLoadAsync();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Pause();
        }
    }

    // Scenario 1: Parallel Rider Matching
    private async Task ParallelRiderMatchingAsync()
    {
        Console.Clear();
        Console.WriteLine("===== SCENARIO 1: PARALLEL RIDER MATCHING =====");

        try
        {
            List<Rider> availableRiders =
                _database.RiderService.GetAvailableRiders();

            if (availableRiders.Count == 0)
            {
                Console.WriteLine("No available riders found for matching.");
                return;
            }

            DateTime startTime = DateTime.Now;
            Stopwatch sw = Stopwatch.StartNew();

            Console.WriteLine($"Before Timestamp : {startTime:HH:mm:ss.fff}");
            Console.WriteLine($"Evaluating {availableRiders.Count} available riders concurrently...\n");

            var evaluationTasks = availableRiders.Select(async rider =>
            {
                // Simulate I/O-bound GPS proximity & current load check per rider
                await Task.Delay(150);

                double estimatedDistanceKm =
                    Math.Round(1.2 + (rider.RiderID * 0.7 % 5.0), 2);
                int idleMinutes =
                    Math.Max(1, (int)(DateTime.Now - rider.AvailableSince).TotalMinutes);

                // Lower score = better match (closer distance + longer idle priority)
                double matchScore =
                    Math.Round((estimatedDistanceKm * 10) - Math.Min(idleMinutes, 30), 2);

                return new
                {
                    Rider = rider,
                    DistanceKm = estimatedDistanceKm,
                    IdleMinutes = idleMinutes,
                    Score = matchScore
                };
            });

            var results = await Task.WhenAll(evaluationTasks);

            sw.Stop();
            DateTime endTime = DateTime.Now;

            foreach (var r in results.OrderBy(x => x.Score))
            {
                Console.WriteLine(
                    $"Rider #{r.Rider.RiderID} ({r.Rider.GetFullName()} - {r.Rider.VehicleType}) | " +
                    $"Distance: {r.DistanceKm} km | Idle: {r.IdleMinutes} min | Score: {r.Score}");
            }

            var bestMatch = results.OrderBy(x => x.Score).First();

            Console.WriteLine(
                $"\nBest Match Selected: Rider #{bestMatch.Rider.RiderID} ({bestMatch.Rider.GetFullName()})");
            Console.WriteLine($"After Timestamp  : {endTime:HH:mm:ss.fff}");
            Console.WriteLine($"Total Elapsed    : {sw.ElapsedMilliseconds} ms");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during parallel rider matching: {ex.Message}");
        }
    }

    // Scenario 2: Multi-Restaurant Order Fan-Out
    private async Task MultiRestaurantOrderFanOutAsync()
    {
        Console.Clear();
        Console.WriteLine("===== SCENARIO 2: MULTI-RESTAURANT ORDER FAN-OUT =====");

        try
        {
            List<Restaurant> restaurants =
                _database.RestaurantService.GetAllRestaurants();

            if (restaurants.Count < 2)
            {
                Console.WriteLine("At least 2 restaurants are required to demonstrate multi-restaurant fan-out.");
                return;
            }

            List<Restaurant> targetRestaurants = restaurants.Take(3).ToList();
            List<Order> allOrders = _database.OrderService.GetAllOrders();

            DateTime startTime = DateTime.Now;
            Stopwatch sw = Stopwatch.StartNew();

            Console.WriteLine($"Before Timestamp : {startTime:HH:mm:ss.fff}");
            Console.WriteLine(
                $"Dispatching sub-orders concurrently to {targetRestaurants.Count} restaurants...\n");

            var subOrderTasks = targetRestaurants.Select(async restaurant =>
            {
                // Run independent I/O checks (menu lookup + current hourly queue check) concurrently
                List<MenuItem> menu = await Task.Run(
                    () => _database.MenuItemService.GetMenuItemsByRestaurant(restaurant.RestaurantID));

                await Task.Delay(150);

                int activeCount = allOrders.Count(o =>
                    o.Restaurant.RestaurantID == restaurant.RestaurantID &&
                    o.Status is "Placed" or "Preparing" or "Picked Up");

                bool withinCapacity = activeCount < restaurant.CapacityPerHour;
                MenuItem? sampleItem = menu.FirstOrDefault();
                decimal subTotal = sampleItem?.Price ?? 0m;

                return new
                {
                    RestaurantName = restaurant.Name,
                    ItemName = sampleItem?.ItemName ?? "Combo Meal",
                    SubTotal = subTotal,
                    Confirmed = withinCapacity && sampleItem is not null,
                    QueueLoad = $"{activeCount}/{restaurant.CapacityPerHour}"
                };
            });

            var confirmations = await Task.WhenAll(subOrderTasks);

            sw.Stop();
            DateTime endTime = DateTime.Now;

            foreach (var c in confirmations)
            {
                string statusLabel = c.Confirmed ? "CONFIRMED" : "DELAYED (At Capacity / No Menu)";
                Console.WriteLine(
                    $"[{statusLabel}] {c.RestaurantName} | Item: {c.ItemName} | " +
                    $"Subtotal: {c.SubTotal:C} | Hourly Load: {c.QueueLoad}");
            }

            decimal aggregatedTotal = confirmations
                .Where(c => c.Confirmed)
                .Sum(c => c.SubTotal);

            Console.WriteLine(
                $"\nAggregated Cart Confirmation: {confirmations.Count(c => c.Confirmed)}/{confirmations.Length} sub-orders confirmed | Total: {aggregatedTotal:C}");
            Console.WriteLine($"After Timestamp  : {endTime:HH:mm:ss.fff}");
            Console.WriteLine($"Total Elapsed    : {sw.ElapsedMilliseconds} ms");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during multi-restaurant order fan-out: {ex.Message}");
        }
    }

    // Scenario 3: Delivery ETA Recalculation (Bounded Worker Pool)
    private async Task DeliveryEtaRecalculationAsync()
    {
        Console.Clear();
        Console.WriteLine("===== SCENARIO 3: DELIVERY ETA RECALCULATION =====");

        try
        {
            List<Order> activeOrders = _database.OrderService.GetAllOrders()
                .Where(o => o.Status is "Placed" or "Preparing" or "Picked Up")
                .ToList();

            if (activeOrders.Count == 0)
            {
                Console.WriteLine("No active orders found to recalculate ETAs.");
                return;
            }

            DateTime startTime = DateTime.Now;
            Stopwatch sw = Stopwatch.StartNew();

            Console.WriteLine($"Before Timestamp : {startTime:HH:mm:ss.fff}");
            Console.WriteLine(
                $"Recalculating ETAs for {activeOrders.Count} active orders using a 4-worker pool...\n");

            using SemaphoreSlim workerPool = new(4);

            var etaTasks = activeOrders.Select(async order =>
            {
                await workerPool.WaitAsync();
                try
                {
                    // Simulate I/O-bound traffic & route telemetry lookup
                    await Task.Delay(120);

                    int remainingMinutes = order.Status switch
                    {
                        "Placed" => 35,
                        "Preparing" => 22,
                        "Picked Up" => 12,
                        _ => 0
                    };

                    DateTime updatedEta = DateTime.Now.AddMinutes(remainingMinutes);

                    return new
                    {
                        order.OrderID,
                        Customer = order.Customer.GetFullName(),
                        order.Status,
                        RemainingMinutes = remainingMinutes,
                        Eta = updatedEta
                    };
                }
                finally
                {
                    workerPool.Release();
                }
            });

            var etaResults = await Task.WhenAll(etaTasks);

            sw.Stop();
            DateTime endTime = DateTime.Now;

            foreach (var item in etaResults.OrderBy(x => x.OrderID))
            {
                Console.WriteLine(
                    $"Order #{item.OrderID} ({item.Customer}) | Status: {item.Status,-10} | " +
                    $"Remaining: {item.RemainingMinutes} min | ETA: {item.Eta:hh:mm tt}");
            }

            Console.WriteLine($"\nAfter Timestamp  : {endTime:HH:mm:ss.fff}");
            Console.WriteLine($"Total Elapsed    : {sw.ElapsedMilliseconds} ms");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during ETA recalculation: {ex.Message}");
        }
    }

    // Scenario 4: Restaurant Live Dashboard Load
    private async Task RestaurantDashboardLoadAsync()
    {
        Console.Clear();
        Console.WriteLine("===== SCENARIO 4: RESTAURANT LIVE DASHBOARD LOAD =====");

        try
        {
            List<Restaurant> restaurants =
                _database.RestaurantService.GetAllRestaurants();

            if (restaurants.Count == 0)
            {
                Console.WriteLine("No restaurants available.");
                return;
            }

            foreach (Restaurant r in restaurants)
            {
                Console.WriteLine($"ID: {r.RestaurantID} | {r.Name} ({r.City})");
            }

            Console.Write("\nEnter Restaurant ID: ");
            if (!int.TryParse(Console.ReadLine(), out int restaurantID) || restaurantID <= 0)
            {
                Console.WriteLine("Invalid Restaurant ID.");
                return;
            }

            Restaurant restaurant =
                _database.RestaurantService.GetRestaurantById(restaurantID);

            DateTime startTime = DateTime.Now;
            Stopwatch sw = Stopwatch.StartNew();

            Console.WriteLine($"\nBefore Timestamp : {startTime:HH:mm:ss.fff}");

            // Run three independent dashboard queries concurrently
            Task<List<Order>> ordersTask =
                Task.Run(() => _database.OrderService.GetAllOrders());

            Task<List<Rider>> ridersTask =
                Task.Run(() => _database.RiderService.GetAvailableRiders());

            Task<List<MenuItem>> menuTask =
                Task.Run(() => _database.MenuItemService.GetMenuItemsByRestaurant(restaurantID));

            await Task.WhenAll(ordersTask, ridersTask, menuTask);

            sw.Stop();
            DateTime endTime = DateTime.Now;

            List<Order> restaurantOrders = ordersTask.Result
                .Where(o => o.Restaurant.RestaurantID == restaurantID)
                .ToList();

            int activeQueueCount = restaurantOrders.Count(
                o => o.Status is "Placed" or "Preparing" or "Picked Up");

            decimal totalRevenue = restaurantOrders
                .Where(o => o.Status != "Cancelled")
                .Sum(o => o.TotalAmount);

            Console.WriteLine($"\n--- Live Dashboard: {restaurant.Name} ---");
            Console.WriteLine($"Active Order Queue : {activeQueueCount} / {restaurant.CapacityPerHour} per hour");
            Console.WriteLine($"Available Riders   : {ridersTask.Result.Count}");
            Console.WriteLine($"Active Menu Items  : {menuTask.Result.Count}");
            Console.WriteLine($"Gross Revenue      : {totalRevenue:C}");
            Console.WriteLine($"After Timestamp    : {endTime:HH:mm:ss.fff}");
            Console.WriteLine($"Total Elapsed      : {sw.ElapsedMilliseconds} ms");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading dashboard: {ex.Message}");
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}