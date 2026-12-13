
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.Main;

public class RestaurantModule
{
    private readonly DatabaseContext _database;

    public RestaurantModule(DatabaseContext database)
    {
        _database = database;
    }

    // ==================== RESTAURANT MENU ====================

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== RESTAURANT OPERATIONS =====");
            Console.WriteLine("1. Add Restaurant");
            Console.WriteLine("2. View Restaurant by ID");
            Console.WriteLine("3. View All Restaurants");
            Console.WriteLine("4. Update Restaurant");
            Console.WriteLine("5. Delete Restaurant");
            Console.WriteLine("0. Back to Main Menu");

            int choice = ReadInt("\nEnter choice: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        AddRestaurant();
                        break;

                    case 2:
                        ViewRestaurantById();
                        break;

                    case 3:
                        ViewAllRestaurants();
                        break;

                    case 4:
                        UpdateRestaurant();
                        break;

                    case 5:
                        DeleteRestaurant();
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
                Pause();
            }
        }
    }

    // ==================== ADD RESTAURANT ====================

    private void AddRestaurant()
    {
        Console.Clear();
        Console.WriteLine("===== ADD RESTAURANT =====");

        string name = ReadRequired("Restaurant Name: ");
        string cuisine = ReadRequired("Cuisine: ");
        string city = ReadRequired("City: ");
        int capacity = ReadPositiveInt("Capacity Per Hour: ");

        Restaurant restaurant = new(
            name,
            cuisine,
            city,
            capacity
        );

        int restaurantID =
            _database.RestaurantService.AddRestaurant(restaurant);

        Console.WriteLine(
            $"\nRestaurant added successfully! Restaurant ID: {restaurantID}");

        Pause();
    }

    // ==================== VIEW RESTAURANT BY ID ====================

    private void ViewRestaurantById()
    {
        Console.Clear();
        Console.WriteLine("===== VIEW RESTAURANT =====");

        int restaurantID = ReadPositiveInt("Enter Restaurant ID: ");

        Restaurant restaurant =
            _database.RestaurantService.GetRestaurantById(restaurantID);

        DisplayRestaurant(restaurant);

        Pause();
    }

    // ==================== VIEW ALL RESTAURANTS ====================

    private void ViewAllRestaurants()
    {
        Console.Clear();
        Console.WriteLine("===== ALL RESTAURANTS =====");

        List<Restaurant> restaurants =
            _database.RestaurantService.GetAllRestaurants();

        if (restaurants.Count == 0)
        {
            Console.WriteLine("No restaurants found.");
        }
        else
        {
            foreach (Restaurant restaurant in restaurants)
            {
                DisplayRestaurant(restaurant);
                Console.WriteLine("-----------------------------");
            }
        }

        Pause();
    }

    // ==================== UPDATE RESTAURANT ====================

    private void UpdateRestaurant()
    {
        Console.Clear();
        Console.WriteLine("===== UPDATE RESTAURANT =====");

        int restaurantID =
            ReadPositiveInt("Enter Restaurant ID: ");

        Restaurant existingRestaurant =
            _database.RestaurantService.GetRestaurantById(restaurantID);

        Console.WriteLine("\nCurrent Restaurant Details:");
        DisplayRestaurant(existingRestaurant);

        Console.WriteLine("\nEnter Updated Details:");

        string name = ReadRequired("Restaurant Name: ");
        string cuisine = ReadRequired("Cuisine: ");
        string city = ReadRequired("City: ");
        int capacity = ReadPositiveInt("Capacity Per Hour: ");

        Restaurant updatedRestaurant = new(
            restaurantID,
            name,
            cuisine,
            city,
            capacity
        );

        _database.RestaurantService.UpdateRestaurant(updatedRestaurant);

        Console.WriteLine("\nRestaurant updated successfully!");

        Pause();
    }

    // ==================== DELETE RESTAURANT ====================

    private void DeleteRestaurant()
    {
        Console.Clear();
        Console.WriteLine("===== DELETE RESTAURANT =====");

        int restaurantID =
            ReadPositiveInt("Enter Restaurant ID: ");

        Restaurant restaurant =
            _database.RestaurantService.GetRestaurantById(restaurantID);

        DisplayRestaurant(restaurant);

        Console.Write("\nAre you sure you want to delete this restaurant? (Y/N): ");

        if (Console.ReadLine()?.Trim().Equals(
            "Y", StringComparison.OrdinalIgnoreCase) != true)
        {
            Console.WriteLine("Deletion cancelled.");
            Pause();
            return;
        }

        _database.RestaurantService.DeleteRestaurant(restaurantID);

        Console.WriteLine("\nRestaurant deleted successfully!");

        Pause();
    }

    // ==================== DISPLAY RESTAURANT ====================

    private static void DisplayRestaurant(Restaurant restaurant)
    {
        Console.WriteLine($"\nRestaurant ID: {restaurant.RestaurantID}");
        Console.WriteLine($"Name: {restaurant.Name}");
        Console.WriteLine($"Cuisine: {restaurant.Cuisine}");
        Console.WriteLine($"City: {restaurant.City}");
        Console.WriteLine($"Capacity Per Hour: {restaurant.CapacityPerHour}");
    }

    // ==================== INPUT HELPERS ====================

    private static string ReadRequired(string message)
    {
        while (true)
        {
            Console.Write(message);

            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            Console.WriteLine("This field cannot be empty.");
        }
    }

    private static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out int value) &&
                value >= 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a valid non-negative number.");
        }
    }

    private static int ReadPositiveInt(string message)
    {
        while (true)
        {
            int value = ReadInt(message);

            if (value > 0)
                return value;

            Console.WriteLine("Please enter a positive number.");
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}
