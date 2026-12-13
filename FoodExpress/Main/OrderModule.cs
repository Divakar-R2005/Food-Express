
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.Main;

public class OrderModule
{
    private readonly DatabaseContext _database;

    public OrderModule(DatabaseContext database)
    {
        _database = database;
    }

    // ==================== ORDER MENU ====================

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== ORDER OPERATIONS =====");
            Console.WriteLine("1. Create Order");
            Console.WriteLine("2. View Order by ID");
            Console.WriteLine("3. View All Orders");
            Console.WriteLine("4. Update Order Status");
            Console.WriteLine("5. Delete Order");
            Console.WriteLine("0. Back to Main Menu");

            int choice = ReadInt("\nEnter choice: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        AddOrder();
                        break;

                    case 2:
                        ViewOrderById();
                        break;

                    case 3:
                        ViewAllOrders();
                        break;

                    case 4:
                        UpdateOrderStatus();
                        break;

                    case 5:
                        DeleteOrder();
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

    // ==================== CREATE ORDER ====================

    private void AddOrder()
    {
        Console.Clear();
        Console.WriteLine("===== CREATE ORDER =====");

        List<Customer> customers =
            _database.CustomerService.GetAllCustomers();

        if (customers.Count == 0)
            throw new InvalidOperationException("No customers available.");

        Console.WriteLine("\nCUSTOMERS");

        foreach (Customer customer in customers)
        {
            Console.WriteLine(
                $"{customer.CustomerID}. {customer.GetFullName()}");
        }

        int customerID = ReadPositiveInt("\nEnter Customer ID: ");

        Customer selectedCustomer =
            _database.CustomerService.GetCustomerById(customerID);

        List<Restaurant> restaurants =
            _database.RestaurantService.GetAllRestaurants();

        if (restaurants.Count == 0)
            throw new InvalidOperationException("No restaurants available.");

        Console.WriteLine("\nRESTAURANTS");

        foreach (Restaurant restaurant in restaurants)
        {
            Console.WriteLine(
                $"{restaurant.RestaurantID}. {restaurant.Name}");
        }

        int restaurantID = ReadPositiveInt("\nEnter Restaurant ID: ");

        Restaurant selectedRestaurant =
            _database.RestaurantService.GetRestaurantById(restaurantID);

        List<MenuItem> menuItems =
            _database.MenuItemService.GetMenuItemsByRestaurant(restaurantID);

        if (menuItems.Count == 0)
            throw new InvalidOperationException(
                "This restaurant has no menu items.");

        List<OrderItem> selectedItems = new();

        while (true)
        {
            Console.WriteLine("\n===== RESTAURANT MENU =====");

            foreach (MenuItem item in menuItems)
            {
                Console.WriteLine(
                    $"{item.ItemID}. {item.ItemName} - {item.Price:C}");
            }

            Console.WriteLine("\nEnter 0 when finished selecting items.");

            int itemID = ReadInt("Enter Item ID: ");

            if (itemID == 0)
                break;

            MenuItem? selectedItem =
                menuItems.FirstOrDefault(item => item.ItemID == itemID);

            if (selectedItem is null)
            {
                Console.WriteLine("Invalid menu item.");
                continue;
            }

            if (selectedItems.Any(
                item => item.MenuItem.ItemID == itemID))
            {
                Console.WriteLine("This item has already been selected.");
                continue;
            }

            int quantity = ReadPositiveInt("Enter Quantity: ");

            selectedItems.Add(
                new OrderItem(0, selectedItem, quantity));

            Console.WriteLine("Item added to order.");
        }

        if (selectedItems.Count == 0)
            throw new InvalidOperationException(
                "An order must contain at least one item.");

        Order order = new(
            0,
            selectedCustomer,
            selectedRestaurant,
            null,
            "Placed",
            DateTime.Now,
            0
        );

        order.LoadItems(selectedItems);

        Console.WriteLine("\n===== ORDER SUMMARY =====");

        foreach (OrderItem item in selectedItems)
        {
            decimal subtotal = item.MenuItem.Price * item.Quantity;

            Console.WriteLine(
                $"{item.MenuItem.ItemName} x {item.Quantity} = {subtotal:C}");
        }

        Console.WriteLine($"Total: {order.CalculateTotal():C}");

        Console.Write("\nConfirm order? (Y/N): ");

        if (!IsConfirmed())
        {
            Console.WriteLine("Order creation cancelled.");
            Pause();
            return;
        }

        _database.OrderService.AddOrder(order);

        Console.WriteLine($"\nOrder created successfully! Order ID: {order.OrderID}");

        Pause();
    }

    // ==================== VIEW ORDER BY ID ====================

    private void ViewOrderById()
    {
        Console.Clear();
        Console.WriteLine("===== VIEW ORDER =====");

        int orderID = ReadPositiveInt("Enter Order ID: ");

        Order order =
            _database.OrderService.GetOrderById(orderID);

        DisplayOrder(order);

        Pause();
    }

    // ==================== VIEW ALL ORDERS ====================

    private void ViewAllOrders()
    {
        Console.Clear();
        Console.WriteLine("===== ALL ORDERS =====");

        List<Order> orders =
            _database.OrderService.GetAllOrders();

        if (orders.Count == 0)
        {
            Console.WriteLine("No orders found.");
        }
        else
        {
            foreach (Order order in orders)
            {
                DisplayOrder(order);
                Console.WriteLine("-----------------------------");
            }
        }

        Pause();
    }

    // ==================== UPDATE ORDER STATUS ====================

    private void UpdateOrderStatus()
    {
        Console.Clear();
        Console.WriteLine("===== UPDATE ORDER STATUS =====");

        int orderID = ReadPositiveInt("Enter Order ID: ");

        Order existingOrder =
            _database.OrderService.GetOrderById(orderID);

        DisplayOrder(existingOrder);

        Console.WriteLine("\nSelect New Status:");
        Console.WriteLine("1. Placed");
        Console.WriteLine("2. Preparing");
        Console.WriteLine("3. Picked Up");
        Console.WriteLine("4. Delivered");
        Console.WriteLine("5. Cancelled");

        int statusChoice = ReadInt("Enter choice: ");

        string status = statusChoice switch
        {
            1 => "Placed",
            2 => "Preparing",
            3 => "Picked Up",
            4 => "Delivered",
            5 => "Cancelled",
            _ => throw new ArgumentException("Invalid status choice.")
        };

        Order updatedOrder = new(
            existingOrder.OrderID,
            existingOrder.Customer,
            existingOrder.Restaurant,
            existingOrder.Rider,
            status,
            existingOrder.OrderDate,
            existingOrder.TotalAmount
        );

        updatedOrder.LoadItems(existingOrder.Items);

        _database.OrderService.UpdateOrder(updatedOrder);

        Console.WriteLine("\nOrder status updated successfully!");

        Pause();
    }

    // ==================== DELETE ORDER ====================

    private void DeleteOrder()
    {
        Console.Clear();
        Console.WriteLine("===== DELETE ORDER =====");

        int orderID = ReadPositiveInt("Enter Order ID: ");

        Order order =
            _database.OrderService.GetOrderById(orderID);

        DisplayOrder(order);

        Console.Write("\nAre you sure you want to delete this order? (Y/N): ");

        if (!IsConfirmed())
        {
            Console.WriteLine("Deletion cancelled.");
            Pause();
            return;
        }

        _database.OrderService.DeleteOrder(orderID);

        Console.WriteLine("\nOrder deleted successfully!");

        Pause();
    }

    // ==================== DISPLAY ORDER ====================

    private static void DisplayOrder(Order order)
    {
        Console.WriteLine($"\nOrder ID: {order.OrderID}");
        Console.WriteLine($"Customer: {order.Customer.GetFullName()}");
        Console.WriteLine($"Restaurant: {order.Restaurant.Name}");
        Console.WriteLine($"Order Date: {order.OrderDate}");
        Console.WriteLine($"Status: {order.Status}");

        Console.WriteLine(
            $"Rider: {order.Rider?.GetFullName() ?? "Not Assigned"}");

        Console.WriteLine("\nORDER ITEMS");

        foreach (OrderItem item in order.Items)
        {
            decimal subtotal = item.MenuItem.Price * item.Quantity;

            Console.WriteLine(
                $"{item.MenuItem.ItemName} x {item.Quantity} = {subtotal:C}");
        }

        Console.WriteLine($"Total Amount: {order.CalculateTotal():C}");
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

    private static bool IsConfirmed()
    {
        return Console.ReadLine()?.Trim().Equals(
            "Y", StringComparison.OrdinalIgnoreCase) == true;
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}
