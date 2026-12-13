
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.Main;

public class CustomerModule
{
    private readonly DatabaseContext _database;

    public CustomerModule(DatabaseContext database)
    {
        _database = database;
    }

    // ==================== CUSTOMER MENU ====================

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== CUSTOMER OPERATIONS =====");
            Console.WriteLine("1. Add Customer");
            Console.WriteLine("2. View Customer by ID");
            Console.WriteLine("3. View All Customers");
            Console.WriteLine("4. Update Customer");
            Console.WriteLine("5. Delete Customer");
            Console.WriteLine("0. Back to Main Menu");

            int choice = ReadInt("\nEnter choice: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        AddCustomer();
                        break;

                    case 2:
                        ViewCustomerById();
                        break;

                    case 3:
                        ViewAllCustomers();
                        break;

                    case 4:
                        UpdateCustomer();
                        break;

                    case 5:
                        DeleteCustomer();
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

    // ==================== ADD CUSTOMER ====================

    private void AddCustomer()
    {
        Console.Clear();
        Console.WriteLine("===== ADD CUSTOMER =====");

        string firstName = ReadRequired("First Name: ");
        string lastName = ReadRequired("Last Name: ");
        string phone = ReadRequired("Phone: ");
        string address = ReadRequired("Address: ");

        Customer customer = new(
            firstName,
            lastName,
            phone,
            address
        );

        int customerID = _database.CustomerService.AddCustomer(customer);

        Console.WriteLine(
            $"\nCustomer added successfully! Customer ID: {customerID}");

        Pause();
    }

    // ==================== VIEW CUSTOMER BY ID ====================

    private void ViewCustomerById()
    {
        Console.Clear();
        Console.WriteLine("===== VIEW CUSTOMER =====");

        int customerID = ReadPositiveInt("Enter Customer ID: ");

        Customer customer =
            _database.CustomerService.GetCustomerById(customerID);

        DisplayCustomer(customer);

        Pause();
    }

    // ==================== VIEW ALL CUSTOMERS ====================

    private void ViewAllCustomers()
    {
        Console.Clear();
        Console.WriteLine("===== ALL CUSTOMERS =====");

        List<Customer> customers =
            _database.CustomerService.GetAllCustomers();

        if (customers.Count == 0)
        {
            Console.WriteLine("No customers found.");
        }
        else
        {
            foreach (Customer customer in customers)
            {
                DisplayCustomer(customer);
                Console.WriteLine("-----------------------------");
            }
        }

        Pause();
    }

    // ==================== UPDATE CUSTOMER ====================

    private void UpdateCustomer()
    {
        Console.Clear();
        Console.WriteLine("===== UPDATE CUSTOMER =====");

        int customerID = ReadPositiveInt("Enter Customer ID: ");

        Customer existingCustomer =
            _database.CustomerService.GetCustomerById(customerID);

        Console.WriteLine("\nCurrent Customer Details:");
        DisplayCustomer(existingCustomer);

        Console.WriteLine("\nEnter Updated Details:");

        string firstName = ReadRequired("First Name: ");
        string lastName = ReadRequired("Last Name: ");
        string phone = ReadRequired("Phone: ");
        string address = ReadRequired("Address: ");

        Customer updatedCustomer = new(
            customerID,
            firstName,
            lastName,
            phone,
            address
        );

        _database.CustomerService.UpdateCustomer(updatedCustomer);

        Console.WriteLine("\nCustomer updated successfully!");

        Pause();
    }

    // ==================== DELETE CUSTOMER ====================

    private void DeleteCustomer()
    {
        Console.Clear();
        Console.WriteLine("===== DELETE CUSTOMER =====");

        int customerID = ReadPositiveInt("Enter Customer ID: ");

        Customer customer =
            _database.CustomerService.GetCustomerById(customerID);

        DisplayCustomer(customer);

        Console.Write("\nAre you sure you want to delete this customer? (Y/N): ");

        if (Console.ReadLine()?.Trim().Equals(
            "Y", StringComparison.OrdinalIgnoreCase) != true)
        {
            Console.WriteLine("Deletion cancelled.");
            Pause();
            return;
        }

        _database.CustomerService.DeleteCustomer(customerID);

        Console.WriteLine("\nCustomer deleted successfully!");

        Pause();
    }

    // ==================== DISPLAY CUSTOMER ====================

    private static void DisplayCustomer(Customer customer)
    {
        Console.WriteLine($"\nCustomer ID: {customer.CustomerID}");
        Console.WriteLine($"Name: {customer.GetFullName()}");
        Console.WriteLine($"Phone: {customer.Phone}");
        Console.WriteLine($"Address: {customer.Address}");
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
