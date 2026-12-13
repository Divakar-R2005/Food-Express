
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.Main;

public class MenuItemModule
{
    private readonly DatabaseContext _database;

    public MenuItemModule(DatabaseContext database)
    {
        _database = database;
    }

    // ==================== MENU ITEM MENU ====================

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== MENU ITEM OPERATIONS =====");
            Console.WriteLine("1. Add Menu Item");
            Console.WriteLine("2. View Menu Item by ID");
            Console.WriteLine("3. View All Menu Items");
            Console.WriteLine("4. View Menu Items by Restaurant");
            Console.WriteLine("5. Update Menu Item");
            Console.WriteLine("6. Delete Menu Item");
            Console.WriteLine("0. Back to Main Menu");

            int choice = ReadInt("\nEnter choice: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        AddMenuItem();
                        break;

                    case 2:
                        ViewMenuItemById();
                        break;

                    case 3:
                        ViewAllMenuItems();
                        break;

                    case 4:
                        ViewMenuItemsByRestaurant();
                        break;

                    case 5:
                        UpdateMenuItem();
                        break;

                    case 6:
                        DeleteMenuItem();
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

    // ==================== ADD MENU ITEM ====================

    private void AddMenuItem()
    {
        Console.Clear();
        Console.WriteLine("===== ADD MENU ITEM =====");

        List<Restaurant> restaurants =
            _database.RestaurantService.GetAllRestaurants();

        if (restaurants.Count == 0)
            throw new InvalidOperationException("No restaurants available.");

        Console.WriteLine("\nAVAILABLE RESTAURANTS");

        foreach (Restaurant restaurant in restaurants)
        {
            Console.WriteLine(
                $"{restaurant.RestaurantID}. {restaurant.Name}");
        }

        int restaurantID = ReadPositiveInt("\nEnter Restaurant ID: ");

        // Validate that the restaurant exists.
        Restaurant selectedRestaurant =
            _database.RestaurantService.GetRestaurantById(restaurantID);

        string itemName = ReadRequired("Item Name: ");
        decimal price = ReadPositiveDecimal("Price: ");

        MenuItem menuItem = new(
            restaurantID,
            itemName,
            price
        );

        int itemID =
            _database.MenuItemService.AddMenuItem(menuItem);

        Console.WriteLine(
            $"\nMenu item added successfully! Item ID: {itemID}");

        Pause();
    }

    // ==================== VIEW MENU ITEM BY ID ====================

    private void ViewMenuItemById()
    {
        Console.Clear();
        Console.WriteLine("===== VIEW MENU ITEM =====");

        int itemID = ReadPositiveInt("Enter Item ID: ");

        MenuItem menuItem =
            _database.MenuItemService.GetMenuItemById(itemID);

        DisplayMenuItem(menuItem);

        Pause();
    }

    // ==================== VIEW ALL MENU ITEMS ====================

    private void ViewAllMenuItems()
    {
        Console.Clear();
        Console.WriteLine("===== ALL MENU ITEMS =====");

        List<MenuItem> menuItems =
            _database.MenuItemService.GetAllMenuItems();

        if (menuItems.Count == 0)
        {
            Console.WriteLine("No menu items found.");
        }
        else
        {
            foreach (MenuItem item in menuItems)
            {
                DisplayMenuItem(item);
                Console.WriteLine("-----------------------------");
            }
        }

        Pause();
    }

    // ==================== VIEW ITEMS BY RESTAURANT ====================

    private void ViewMenuItemsByRestaurant()
    {
        Console.Clear();
        Console.WriteLine("===== MENU ITEMS BY RESTAURANT =====");

        int restaurantID =
            ReadPositiveInt("Enter Restaurant ID: ");

        Restaurant restaurant =
            _database.RestaurantService.GetRestaurantById(restaurantID);

        Console.WriteLine($"\nRestaurant: {restaurant.Name}");

        List<MenuItem> menuItems =
            _database.MenuItemService.GetMenuItemsByRestaurant(restaurantID);

        if (menuItems.Count == 0)
        {
            Console.WriteLine("No menu items found for this restaurant.");
        }
        else
        {
            foreach (MenuItem item in menuItems)
            {
                DisplayMenuItem(item);
                Console.WriteLine("-----------------------------");
            }
        }

        Pause();
    }

    // ==================== UPDATE MENU ITEM ====================

    private void UpdateMenuItem()
    {
        Console.Clear();
        Console.WriteLine("===== UPDATE MENU ITEM =====");

        int itemID = ReadPositiveInt("Enter Item ID: ");

        MenuItem existingItem =
            _database.MenuItemService.GetMenuItemById(itemID);

        Console.WriteLine("\nCurrent Menu Item Details:");
        DisplayMenuItem(existingItem);

        Console.WriteLine("\nEnter Updated Details:");

        string itemName = ReadRequired("Item Name: ");
        decimal price = ReadPositiveDecimal("Price: ");

        MenuItem updatedItem = new(
            itemID,
            existingItem.RestaurantID,
            itemName,
            price
        );

        _database.MenuItemService.UpdateMenuItem(updatedItem);

        Console.WriteLine("\nMenu item updated successfully!");

        Pause();
    }

    // ==================== DELETE MENU ITEM ====================

    private void DeleteMenuItem()
    {
        Console.Clear();
        Console.WriteLine("===== DELETE MENU ITEM =====");

        int itemID = ReadPositiveInt("Enter Item ID: ");

        MenuItem menuItem =
            _database.MenuItemService.GetMenuItemById(itemID);

        DisplayMenuItem(menuItem);

        Console.Write("\nAre you sure you want to delete this menu item? (Y/N): ");

        if (Console.ReadLine()?.Trim().Equals(
            "Y", StringComparison.OrdinalIgnoreCase) != true)
        {
            Console.WriteLine("Deletion cancelled.");
            Pause();
            return;
        }

        _database.MenuItemService.DeleteMenuItem(itemID);

        Console.WriteLine("\nMenu item deleted successfully!");

        Pause();
    }

    // ==================== DISPLAY MENU ITEM ====================

    private static void DisplayMenuItem(MenuItem item)
    {
        Console.WriteLine($"\nItem ID: {item.ItemID}");
        Console.WriteLine($"Restaurant ID: {item.RestaurantID}");
        Console.WriteLine($"Item Name: {item.ItemName}");
        Console.WriteLine($"Price: {item.Price:C}");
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
                return value;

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

    private static decimal ReadPositiveDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out decimal value) &&
                value > 0)
                return value;

            Console.WriteLine("Please enter a valid positive price.");
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}
