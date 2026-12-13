using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.Main;

public class OrderItemModule
{
    private readonly DatabaseContext _database;

    public OrderItemModule(DatabaseContext database)
    {
        _database = database;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("========== ORDER ITEM MANAGEMENT ==========");
            Console.WriteLine("1. Add Order Item");
            Console.WriteLine("2. View Order Item by ID");
            Console.WriteLine("3. View All Order Items");
            Console.WriteLine("4. View Items by Order ID");
            Console.WriteLine("5. Update Order Item");
            Console.WriteLine("6. Delete Order Item");
            Console.WriteLine("0. Back to Main Menu");

            Console.Write("Enter your choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    AddOrderItem();
                    break;

                case "2":
                    ViewOrderItemById();
                    break;

                case "3":
                    ViewAllOrderItems();
                    break;

                case "4":
                    ViewItemsByOrderId();
                    break;

                case "5":
                    UpdateOrderItem();
                    break;

                case "6":
                    DeleteOrderItem();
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

    private void AddOrderItem()
    {
        Console.Clear();
        Console.WriteLine("===== ADD ORDER ITEM =====");

        try
        {
            Console.Write("Enter Order ID: ");
            int orderID = ReadPositiveInt();

            Order order = _database.OrderService.GetOrderById(orderID);

            if (order.Status != "Placed")
            {
                Console.WriteLine(
                    $"Cannot add items because order status is '{order.Status}'. Only 'Placed' orders can be updated.");
                return;
            }

            List<MenuItem> menuItems =
                _database.MenuItemService.GetMenuItemsByRestaurant(
                    order.Restaurant.RestaurantID);

            if (menuItems.Count == 0)
            {
                Console.WriteLine("No menu items available for this restaurant.");
                return;
            }

            Console.WriteLine("\nAvailable Menu Items:");

            foreach (MenuItem item in menuItems)
            {
                Console.WriteLine(
                    $"ID: {item.ItemID} | {item.ItemName} | Price: {item.Price:C}");
            }

            Console.Write("\nEnter Menu Item ID: ");
            int itemID = ReadPositiveInt();

            MenuItem? selectedItem = menuItems.FirstOrDefault(
                item => item.ItemID == itemID);

            if (selectedItem is null)
            {
                Console.WriteLine(
                    "Invalid item. Select an item belonging to this restaurant.");
                return;
            }

            if (order.Items.Any(item => item.MenuItem.ItemID == itemID))
            {
                Console.WriteLine(
                    "This item already exists in the order. Update its quantity instead.");
                return;
            }

            Console.Write("Enter Quantity: ");
            int quantity = ReadPositiveInt();

            OrderItem orderItem = new(orderID, selectedItem, quantity);

            _database.OrderItemService.AddOrderItem(orderItem);

            Order updatedOrder = _database.OrderService.GetOrderById(orderID);

            Console.WriteLine(
                $"\nOrder item added successfully! Order Item ID: {orderItem.OrderItemID}");

            Console.WriteLine(
                $"Updated Order Total: {updatedOrder.TotalAmount:C}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding order item: {ex.Message}");
        }
    }

    private void ViewOrderItemById()
    {
        Console.Clear();
        Console.WriteLine("===== VIEW ORDER ITEM =====");

        try
        {
            Console.Write("Enter Order Item ID: ");
            int orderItemID = ReadPositiveInt();

            OrderItem item =
                _database.OrderItemService.GetOrderItemById(orderItemID);

            DisplayOrderItem(item);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void ViewAllOrderItems()
    {
        Console.Clear();
        Console.WriteLine("===== ALL ORDER ITEMS =====");

        try
        {
            List<OrderItem> items =
                _database.OrderItemService.GetAllOrderItems();

            if (items.Count == 0)
            {
                Console.WriteLine("No order items found.");
                return;
            }

            foreach (OrderItem item in items)
            {
                DisplayOrderItem(item);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void ViewItemsByOrderId()
    {
        Console.Clear();
        Console.WriteLine("===== VIEW ITEMS BY ORDER ID =====");

        try
        {
            Console.Write("Enter Order ID: ");
            int orderID = ReadPositiveInt();

            List<OrderItem> items =
                _database.OrderItemService.GetOrderItemsByOrderId(orderID);

            if (items.Count == 0)
            {
                Console.WriteLine("No items found for this order.");
                return;
            }

            foreach (OrderItem item in items)
            {
                DisplayOrderItem(item);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void UpdateOrderItem()
    {
        Console.Clear();
        Console.WriteLine("===== UPDATE ORDER ITEM =====");

        try
        {
            Console.Write("Enter Order Item ID: ");
            int orderItemID = ReadPositiveInt();

            OrderItem item =
                _database.OrderItemService.GetOrderItemById(orderItemID);

            Order order =
                _database.OrderService.GetOrderById(item.OrderID);

            if (order.Status != "Placed")
            {
                Console.WriteLine(
                    $"Cannot update items because order status is '{order.Status}'. Only 'Placed' orders can be updated.");
                return;
            }

            Console.WriteLine($"Current Quantity: {item.Quantity}");

            Console.Write("Enter New Quantity: ");
            item.Quantity = ReadPositiveInt();

            _database.OrderItemService.UpdateOrderItem(item);

            Order updatedOrder =
                _database.OrderService.GetOrderById(item.OrderID);

            Console.WriteLine("Order item updated successfully.");
            Console.WriteLine(
                $"Updated Order Total: {updatedOrder.TotalAmount:C}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating order item: {ex.Message}");
        }
    }

    private void DeleteOrderItem()
    {
        Console.Clear();
        Console.WriteLine("===== DELETE ORDER ITEM =====");

        try
        {
            Console.Write("Enter Order Item ID: ");
            int orderItemID = ReadPositiveInt();

            OrderItem item =
                _database.OrderItemService.GetOrderItemById(orderItemID);

            Order order =
                _database.OrderService.GetOrderById(item.OrderID);

            if (order.Status != "Placed")
            {
                Console.WriteLine(
                    $"Cannot delete items because order status is '{order.Status}'. Only 'Placed' orders can be updated.");
                return;
            }

            _database.OrderItemService.DeleteOrderItem(orderItemID);

            Order updatedOrder =
                _database.OrderService.GetOrderById(item.OrderID);

            Console.WriteLine("Order item deleted successfully.");
            Console.WriteLine(
                $"Updated Order Total: {updatedOrder.TotalAmount:C}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting order item: {ex.Message}");
        }
    }

    private static void DisplayOrderItem(OrderItem item)
    {
        Console.WriteLine("\n-----------------------------------");
        Console.WriteLine($"Order Item ID : {item.OrderItemID}");
        Console.WriteLine($"Order ID      : {item.OrderID}");
        Console.WriteLine($"Menu Item ID  : {item.MenuItem.ItemID}");
        Console.WriteLine($"Item Name     : {item.MenuItem.ItemName}");
        Console.WriteLine($"Price         : {item.MenuItem.Price:C}");
        Console.WriteLine($"Quantity      : {item.Quantity}");
        Console.WriteLine($"Subtotal      : {item.Subtotal():C}");
        Console.WriteLine("-----------------------------------");
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }

    private static int ReadPositiveInt()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                return value;

            Console.Write("Enter a valid positive number: ");
        }
    }
}