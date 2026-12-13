
using FoodExpress.Entity;
using FoodExpress.Exceptions;
using FoodExpress.Util;

namespace FoodExpress.Main;

public class DomainModule
{
    private readonly DatabaseContext _database;

    public DomainModule(DatabaseContext database)
    {
        _database = database;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("\n========== DOMAIN OPERATIONS ==========");
            Console.WriteLine("1. Place Order");
            Console.WriteLine("2. Accept Order / Start Preparing");
            Console.WriteLine("3. Assign Rider");
            Console.WriteLine("4. Mark Order as Picked Up");
            Console.WriteLine("5. Mark Order as Delivered");
            Console.WriteLine("6. Cancel Order");
            Console.WriteLine("7. Process Payment");
            Console.WriteLine("8. Refund Payment");
            Console.WriteLine("9. View Platform Participants");
            Console.WriteLine("0. Back to Main Menu");
            Console.Write("\nEnter your choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    PlaceOrder();
                    break;

                case "2":
                    AcceptOrder();
                    break;

                case "3":
                    AssignRider();
                    break;

                case "4":
                    MarkOrderPickedUp();
                    break;

                case "5":
                    MarkOrderDelivered();
                    break;

                case "6":
                    CancelOrder();
                    break;

                case "7":
                    ProcessPayment();
                    break;

                case "8":
                    RefundPayment();
                    break;

                case "9":
                    DisplayPlatformParticipants();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }

    private void PlaceOrder()
    {
        try
        {
            // Step 1: Select customer
            Console.WriteLine("\n========== SELECT CUSTOMER ==========");

            List<Customer> customers =
                _database.CustomerService.GetAllCustomers();

            if (customers.Count == 0)
            {
                Console.WriteLine("No customers available.");
                return;
            }

            foreach (Customer customer in customers)
            {
                Console.WriteLine(
                    $"{customer.CustomerID} | {customer.GetFullName()} | {customer.Phone}");
            }

            Console.Write("\nEnter Customer ID: ");
            int customerID = ReadPositiveInt();

            Customer selectedCustomer =
                _database.CustomerService.GetCustomerById(customerID);

            // Step 2: Select restaurant
            Console.WriteLine("\n========== SELECT RESTAURANT ==========");

            List<Restaurant> restaurants =
                _database.RestaurantService.GetAllRestaurants();

            if (restaurants.Count == 0)
            {
                Console.WriteLine("No restaurants available.");
                return;
            }

            foreach (Restaurant restaurant in restaurants)
            {
                Console.WriteLine(
                    $"{restaurant.RestaurantID} | {restaurant.Name} | " +
                    $"{restaurant.Cuisine} | {restaurant.City} | " +
                    $"Capacity/hour: {restaurant.CapacityPerHour}");
            }

            Console.Write("\nEnter Restaurant ID: ");
            int restaurantID = ReadPositiveInt();

            Restaurant selectedRestaurant =
                _database.RestaurantService.GetRestaurantById(restaurantID);

            // Step 3: Load restaurant menu
            List<MenuItem> menuItems =
                _database.MenuItemService.GetMenuItemsByRestaurant(
                    restaurantID);

            if (menuItems.Count == 0)
            {
                Console.WriteLine("This restaurant has no menu items.");
                return;
            }

            // Step 4: Create order
            Order order = new(
                0,
                selectedCustomer,
                selectedRestaurant);

            Console.WriteLine("\n========== RESTAURANT MENU ==========");

            foreach (MenuItem item in menuItems)
            {
                Console.WriteLine(
                    $"{item.ItemID} | {item.ItemName} | {item.Price:C}");
            }

            // Step 5: Add items
            while (true)
            {
                Console.Write("\nEnter Menu Item ID (0 to finish): ");
                int itemID = ReadNonNegativeInt();

                if (itemID == 0)
                    break;

                MenuItem? selectedItem = menuItems.FirstOrDefault(
                    item => item.ItemID == itemID);

                if (selectedItem is null)
                {
                    Console.WriteLine("Invalid menu item.");
                    continue;
                }

                if (order.Items.Any(
                    item => item.MenuItem.ItemID == itemID))
                {
                    Console.WriteLine(
                        "Item already added. Choose another item.");
                    continue;
                }

                Console.Write("Enter Quantity: ");
                int quantity = ReadPositiveInt();

                OrderItem orderItem = new(
                    0,
                    selectedItem,
                    quantity);

                order.AddItem(orderItem);

                Console.WriteLine(
                    $"{selectedItem.ItemName} added successfully.");
            }

            if (order.Items.Count == 0)
            {
                Console.WriteLine("\nOrder cancelled. No items selected.");
                return;
            }

            // Step 6: Calculate total
            decimal total = order.CalculateTotal();

            // Step 7: Display order summary
            Console.WriteLine("\n========== ORDER SUMMARY ==========");
            Console.WriteLine($"Customer: {selectedCustomer.GetFullName()}");
            Console.WriteLine($"Restaurant: {selectedRestaurant.Name}");

            foreach (OrderItem item in order.Items)
            {
                Console.WriteLine(
                    $"{item.MenuItem.ItemName} x {item.Quantity} = " +
                    $"{item.Subtotal():C}");
            }

            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Total Amount: {total:C}");

            Console.Write("\nConfirm order? (Y/N): ");

            string? confirmation = Console.ReadLine();

            if (!string.Equals(
                confirmation,
                "Y",
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Order creation cancelled.");
                return;
            }

            // Step 8: Save order and its items
            _database.OrderService.AddOrder(order);

            Console.WriteLine("\nOrder placed successfully!");
            Console.WriteLine($"Order ID: {order.OrderID}");
            Console.WriteLine($"Status: {order.Status}");
            Console.WriteLine($"Total: {order.TotalAmount:C}");
        }
        catch (RestaurantAtCapacityException ex)
        {
            Console.WriteLine($"\nOrder rejected: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nUnable to place order: {ex.Message}");
        }
    }
    
    private void AcceptOrder()
    {
        try
        {
            Console.Write("\nEnter Order ID: ");
            int orderID = ReadPositiveInt();

            Order order = _database.OrderService.GetOrderById(orderID);

            if (order.Status != "Placed")
            {
                Console.WriteLine("Only placed orders can be accepted.");
                return;
            }

            List<Payment> payments =
                _database.PaymentService.GetPaymentsByOrderId(orderID);

            Payment? successfulPayment = payments.FirstOrDefault(
                p => p.Status == PaymentStatus.SUCCESS);

            if (successfulPayment is null)
            {
                Console.WriteLine(
                    "Cannot accept this order. Successful payment is required.");
                return;
            }

            order.StartPreparing();

            _database.OrderService.UpdateOrder(order);

            Console.WriteLine("\nOrder accepted successfully!");
            Console.WriteLine($"Order ID: {order.OrderID}");
            Console.WriteLine($"Customer: {order.Customer.GetFullName()}");
            Console.WriteLine($"Restaurant: {order.Restaurant.Name}");
            Console.WriteLine($"Payment Status: {successfulPayment.Status}");
            Console.WriteLine($"Order Status: {order.Status}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nUnable to accept order: {ex.Message}");
        }
    }

    private void AssignRider()
    {
        try
        {
            Console.Write("\nEnter Order ID: ");
            int orderID = ReadPositiveInt();

            // Retrieve the order.
            Order order = _database.OrderService.GetOrderById(orderID);

            if (order.Status != "Preparing")
            {
                Console.WriteLine(
                    "Rider can only be assigned to orders being prepared.");
                return;
            }

            if (order.Rider is not null)
            {
                Console.WriteLine("A rider is already assigned to this order.");
                return;
            }

            // Retrieve available riders.
            List<Rider> availableRiders =
                _database.RiderService.GetAvailableRiders();

            if (availableRiders.Count == 0)
            {
                Console.WriteLine("No available riders at the moment.");
                return;
            }

            Console.WriteLine("\n========== AVAILABLE RIDERS ==========");

            foreach (Rider rider in availableRiders)
            {
                Console.WriteLine(
                    $"{rider.RiderID} | {rider.GetFullName()} | " +
                    $"{rider.VehicleType} | {rider.Status}");
            }

            Console.Write("\nEnter Rider ID: ");
            int riderID = ReadPositiveInt();

            Rider? selectedRider = availableRiders.FirstOrDefault(
                rider => rider.RiderID == riderID);

            if (selectedRider is null)
            {
                Console.WriteLine("Invalid rider or rider is unavailable.");
                return;
            }

            // Perform the atomic database assignment.
            _database.OrderService.AssignRiderToOrder(orderID, riderID);

            // Synchronize the in-memory objects after DB success.
            order.AssignRider(selectedRider);

            Console.WriteLine("\nRider assigned successfully!");
            Console.WriteLine($"Order ID: {order.OrderID}");
            Console.WriteLine($"Rider: {selectedRider.GetFullName()}");
            Console.WriteLine($"Rider ID: {selectedRider.RiderID}");
            Console.WriteLine($"Rider Status: {selectedRider.Status}");
            Console.WriteLine($"Order Status: {order.Status}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nRider assignment failed: {ex.Message}");
        }
    }

    private void MarkOrderPickedUp()
    {
        try
        {
            Console.Write("\nEnter Order ID: ");
            int orderID = ReadPositiveInt();

            Order order = _database.OrderService.GetOrderById(orderID);

            if (order.Status != "Preparing")
            {
                Console.WriteLine(
                    "Only orders in Preparing status can be picked up.");
                return;
            }

            if (order.Rider is null)
            {
                Console.WriteLine("No rider is assigned to this order.");
                return;
            }

            _database.OrderService.MarkOrderPickedUp(orderID);

            Order updatedOrder =
                _database.OrderService.GetOrderById(orderID);

            Console.WriteLine("\nOrder picked up successfully!");
            Console.WriteLine($"Order ID: {updatedOrder.OrderID}");
            Console.WriteLine($"Rider: {updatedOrder.Rider?.GetFullName()}");
            Console.WriteLine($"Status: {updatedOrder.Status}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nPickup failed: {ex.Message}");
        }
    }

    private void MarkOrderDelivered()
    {
        try
        {
            Console.Write("\nEnter Order ID: ");
            int orderID = ReadPositiveInt();

            Order order = _database.OrderService.GetOrderById(orderID);

            if (order.Status != "Picked Up")
            {
                Console.WriteLine(
                    "Only picked-up orders can be marked as delivered.");
                return;
            }

            try
            {
                order.CheckDeliveryTimeout(DateTime.Now);
            }
            catch (DeliveryTimeoutException ex)
            {
                Console.WriteLine(
                    $"\nSLA Warning (Escalated to dispatcher): {ex.Message}");
            }

            int riderID = order.Rider?.RiderID ?? 0;

            _database.OrderService.MarkOrderDelivered(orderID);

            Order updatedOrder =
                _database.OrderService.GetOrderById(orderID);

            Rider updatedRider =
                _database.RiderService.GetRiderById(riderID);

            Console.WriteLine("\nDelivery completed successfully!");
            Console.WriteLine($"Order ID: {updatedOrder.OrderID}");
            Console.WriteLine($"Order Status: {updatedOrder.Status}");
            Console.WriteLine($"Delivered At: {updatedOrder.DeliveredAt}");
            Console.WriteLine($"Rider: {updatedRider.GetFullName()}");
            Console.WriteLine($"Rider Status: {updatedRider.Status}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nDelivery completion failed: {ex.Message}");
        }
    }

    private void CancelOrder()
    {
        try
        {
            Console.Write("\nEnter Order ID: ");
            int orderID = ReadPositiveInt();

            Order order = _database.OrderService.GetOrderById(orderID);

            if (order.Status == "Delivered" ||
                order.Status == "Cancelled")
            {
                Console.WriteLine(
                    "This order cannot be cancelled.");
                return;
            }

            Console.WriteLine("\n========== ORDER DETAILS ==========");
            Console.WriteLine($"Order ID: {order.OrderID}");
            Console.WriteLine($"Customer: {order.Customer.GetFullName()}");
            Console.WriteLine($"Restaurant: {order.Restaurant.Name}");
            Console.WriteLine($"Status: {order.Status}");
            Console.WriteLine($"Total: {order.TotalAmount:C}");

            if (order.Rider is not null)
            {
                Console.WriteLine(
                    $"Assigned Rider: {order.Rider.GetFullName()}");
            }

            Console.Write("\nConfirm cancellation? (Y/N): ");

            string? confirmation = Console.ReadLine();

            if (!string.Equals(
                confirmation,
                "Y",
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Cancellation aborted.");
                return;
            }

            _database.OrderService.CancelOrder(orderID);

            Console.WriteLine("\nOrder cancelled successfully!");

            if (order.Rider is not null)
            {
                Rider updatedRider =
                    _database.RiderService.GetRiderById(
                        order.Rider.RiderID);

                Console.WriteLine(
                    $"Rider {updatedRider.GetFullName()} is now " +
                    $"{updatedRider.Status}.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nCancellation failed: {ex.Message}");
        }
    }

    private void ProcessPayment()
    {
        try
        {
            Console.Write("\nEnter Order ID: ");
            int orderID = ReadPositiveInt();

            Order order = _database.OrderService.GetOrderById(orderID);

            if (order.Status != "Placed")
            {
                Console.WriteLine(
                    "Payment can only be processed for placed orders.");
                return;
            }

            decimal amount = order.CalculateTotal();

            Console.WriteLine("\n========== PAYMENT DETAILS ==========");
            Console.WriteLine($"Order ID: {order.OrderID}");
            Console.WriteLine($"Customer: {order.Customer.GetFullName()}");
            Console.WriteLine($"Amount: {amount:C}");

            Console.Write("\nSimulate successful payment? (Y/N): ");

            bool isSuccessful = string.Equals(
                Console.ReadLine(),
                "Y",
                StringComparison.OrdinalIgnoreCase);

            PaymentProcessor processor = new(
                _database.OrderService,
                _database.PaymentService);

            Payment payment =
                processor.ProcessPayment(orderID, isSuccessful);

            Console.WriteLine("\nPayment successful!");
            Console.WriteLine($"Payment ID: {payment.PaymentID}");
            Console.WriteLine($"Amount Paid: {payment.Amount:C}");
            Console.WriteLine($"Payment Status: {payment.Status}");
        }
        catch (PaymentDeclinedException ex)
        {
            Console.WriteLine($"\n{ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nPayment processing failed: {ex.Message}");
        }
    }

    private void RefundPayment()
    {
        try
        {
            Console.Write("\nEnter Payment ID: ");
            int paymentID = ReadPositiveInt();

            Payment payment =
                _database.PaymentService.GetPaymentById(paymentID);

            Console.WriteLine("\n========== REFUND DETAILS ==========");
            Console.WriteLine($"Payment ID: {payment.PaymentID}");
            Console.WriteLine($"Order ID: {payment.Order.OrderID}");
            Console.WriteLine($"Amount: {payment.Amount:C}");
            Console.WriteLine($"Status: {payment.Status}");

            Console.Write("\nConfirm refund? (Y/N): ");

            string? confirmation = Console.ReadLine();

            if (!string.Equals(
                confirmation,
                "Y",
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Refund cancelled.");
                return;
            }

            Payment refundedPayment =
                _database.PaymentService.RefundPayment(paymentID);

            Console.WriteLine("\nRefund processed successfully!");
            Console.WriteLine($"Payment ID: {refundedPayment.PaymentID}");
            Console.WriteLine($"Refund Amount: {refundedPayment.Amount:C}");
            Console.WriteLine($"Payment Status: {refundedPayment.Status}");
            Console.WriteLine(
                $"Order Status: {refundedPayment.Order.Status}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nRefund failed: {ex.Message}");
        }
    }

    private void DisplayPlatformParticipants()
    {
        try
        {
            List<Person> people = new();
            people.AddRange(_database.CustomerService.GetAllCustomers());
            people.AddRange(_database.RiderService.GetAllRiders());

            if (people.Count == 0)
            {
                Console.WriteLine("\nNo customers or riders found.");
                return;
            }

            Console.WriteLine("\n========== PLATFORM PARTICIPANTS ==========");

            foreach (Person person in people)
            {
                Console.WriteLine(person.GetRoleSummary());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nUnable to load participants: {ex.Message}");
        }
    }

    private static int ReadPositiveInt()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int value) &&
                value > 0)
            {
                return value;
            }

            Console.Write("Enter a valid positive number: ");
        }
    }

    private static int ReadNonNegativeInt()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int value) &&
                value >= 0)
            {
                return value;
            }

            Console.Write("Enter a valid non-negative number: ");
        }
    }
}
