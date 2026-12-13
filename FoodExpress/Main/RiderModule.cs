
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.Main;

public class RiderModule
{
    private readonly DatabaseContext _database;

    public RiderModule(DatabaseContext database)
    {
        _database = database;
    }

    // ==================== RIDER MENU ====================

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== RIDER OPERATIONS =====");
            Console.WriteLine("1. Add Rider");
            Console.WriteLine("2. View Rider by ID");
            Console.WriteLine("3. View All Riders");
            Console.WriteLine("4. View Available Riders");
            Console.WriteLine("5. Update Rider");
            Console.WriteLine("6. Delete Rider");
            Console.WriteLine("0. Back to Main Menu");

            int choice = ReadInt("\nEnter choice: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        AddRider();
                        break;

                    case 2:
                        ViewRiderById();
                        break;

                    case 3:
                        ViewAllRiders();
                        break;

                    case 4:
                        ViewAvailableRiders();
                        break;

                    case 5:
                        UpdateRider();
                        break;

                    case 6:
                        DeleteRider();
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

    // ==================== ADD RIDER ====================

    private void AddRider()
    {
        Console.Clear();
        Console.WriteLine("===== ADD RIDER =====");

        string firstName = ReadRequired("First Name: ");
        string lastName = ReadRequired("Last Name: ");
        string vehicleType = ReadRequired("Vehicle Type: ");

        Console.WriteLine("\nSelect Status:");
        Console.WriteLine("1. Available");
        Console.WriteLine("2. Offline");

        int statusChoice = ReadInt("Enter choice: ");

        string status = statusChoice switch
        {
            1 => "Available",
            2 => "Offline",
            _ => throw new ArgumentException("Invalid status choice.")
        };

        Rider rider = new(
            firstName,
            lastName,
            vehicleType,
            status
        );

        int riderID = _database.RiderService.AddRider(rider);

        Console.WriteLine(
            $"\nRider added successfully! Rider ID: {riderID}");

        Pause();
    }

    // ==================== VIEW RIDER BY ID ====================

    private void ViewRiderById()
    {
        Console.Clear();
        Console.WriteLine("===== VIEW RIDER =====");

        int riderID = ReadPositiveInt("Enter Rider ID: ");

        Rider rider =
            _database.RiderService.GetRiderById(riderID);

        DisplayRider(rider);

        Pause();
    }

    // ==================== VIEW ALL RIDERS ====================

    private void ViewAllRiders()
    {
        Console.Clear();
        Console.WriteLine("===== ALL RIDERS =====");

        List<Rider> riders =
            _database.RiderService.GetAllRiders();

        if (riders.Count == 0)
        {
            Console.WriteLine("No riders found.");
        }
        else
        {
            foreach (Rider rider in riders)
            {
                DisplayRider(rider);
                Console.WriteLine("-----------------------------");
            }
        }

        Pause();
    }

    // ==================== VIEW AVAILABLE RIDERS ====================

    private void ViewAvailableRiders()
    {
        Console.Clear();
        Console.WriteLine("===== AVAILABLE RIDERS =====");

        List<Rider> riders =
            _database.RiderService.GetAvailableRiders();

        if (riders.Count == 0)
        {
            Console.WriteLine("No available riders.");
        }
        else
        {
            foreach (Rider rider in riders)
            {
                DisplayRider(rider);
                Console.WriteLine("-----------------------------");
            }
        }

        Pause();
    }

    // ==================== UPDATE RIDER ====================

    private void UpdateRider()
    {
        Console.Clear();
        Console.WriteLine("===== UPDATE RIDER =====");

        int riderID = ReadPositiveInt("Enter Rider ID: ");

        Rider existingRider =
            _database.RiderService.GetRiderById(riderID);

        Console.WriteLine("\nCurrent Rider Details:");
        DisplayRider(existingRider);

        Console.WriteLine("\nEnter Updated Details:");

        string firstName = ReadRequired("First Name: ");
        string lastName = ReadRequired("Last Name: ");
        string vehicleType = ReadRequired("Vehicle Type: ");

        Console.WriteLine("\nSelect New Status:");
        Console.WriteLine("1. Available");
        Console.WriteLine("2. Busy");
        Console.WriteLine("3. Offline");

        int statusChoice = ReadInt("Enter choice: ");

        string status = statusChoice switch
        {
            1 => "Available",
            2 => "Busy",
            3 => "Offline",
            _ => throw new ArgumentException("Invalid status choice.")
        };

        Rider updatedRider = new(
            riderID,
            firstName,
            lastName,
            vehicleType,
            status,
            DateTime.Now
        );

        _database.RiderService.UpdateRider(updatedRider);

        Console.WriteLine("\nRider updated successfully!");

        Pause();
    }

    // ==================== DELETE RIDER ====================

    private void DeleteRider()
    {
        Console.Clear();
        Console.WriteLine("===== DELETE RIDER =====");

        int riderID = ReadPositiveInt("Enter Rider ID: ");

        Rider rider =
            _database.RiderService.GetRiderById(riderID);

        DisplayRider(rider);

        Console.Write("\nAre you sure you want to delete this rider? (Y/N): ");

        if (Console.ReadLine()?.Trim().Equals(
            "Y", StringComparison.OrdinalIgnoreCase) != true)
        {
            Console.WriteLine("Deletion cancelled.");
            Pause();
            return;
        }

        _database.RiderService.DeleteRider(riderID);

        Console.WriteLine("\nRider deleted successfully!");

        Pause();
    }

    // ==================== DISPLAY RIDER ====================

    private static void DisplayRider(Rider rider)
    {
        Console.WriteLine($"\nRider ID: {rider.RiderID}");
        Console.WriteLine($"Name: {rider.GetFullName()}");
        Console.WriteLine($"Vehicle Type: {rider.VehicleType}");
        Console.WriteLine($"Status: {rider.Status}");
        Console.WriteLine($"Status Updated At: {rider.AvailableSince}");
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

    private static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}
