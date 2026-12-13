
using FoodExpress.Util;
using System.Data;
using System.Globalization;

namespace FoodExpress.Main;

public class PayoutModule
{
    private readonly DatabaseContext _database;

    public PayoutModule(DatabaseContext database)
    {
        _database = database;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("\n========== WEEKLY PAYOUTS ==========");
            Console.WriteLine("1. Generate Weekly Payout");
            Console.WriteLine("2. Mark Payout as Paid");
            Console.WriteLine("3. View All Payouts");
            Console.WriteLine("4. View Payouts by Restaurant");
            Console.WriteLine("0. Back");
            Console.Write("\nEnter choice: ");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1":
                        GeneratePayout();
                        break;

                    case "2":
                        MarkPayoutPaid();
                        break;

                    case "3":
                        Display(_database.PayoutService.GetPayouts());
                        break;

                    case "4":
                        ViewRestaurantPayouts();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nOperation failed: {ex.Message}");
            }

            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }

    private void GeneratePayout()
    {
        Console.WriteLine("\n========== RESTAURANTS ==========");

        var restaurants = _database.RestaurantService.GetAllRestaurants();

        if (restaurants.Count == 0)
        {
            Console.WriteLine("No restaurants available.");
            return;
        }

        foreach (var restaurant in restaurants)
        {
            Console.WriteLine(
                $"{restaurant.RestaurantID} | {restaurant.Name}");
        }

        Console.Write("\nEnter Restaurant ID: ");
        int restaurantID = ReadPositiveInt();

        Console.Write("Enter week start date (yyyy-MM-dd): ");
        DateTime weekStart = ReadDate();

        Console.Write("Enter week end date (yyyy-MM-dd, exclusive): ");
        DateTime weekEnd = ReadDate();

        if (weekEnd <= weekStart)
        {
            Console.WriteLine("End date must be after start date.");
            return;
        }

        Console.WriteLine("\nGenerating payout...");

        DataTable result = _database.PayoutService.CreateWeeklyPayout(
            restaurantID,
            weekStart,
            weekEnd);

        Display(result);
    }

    private void MarkPayoutPaid()
    {
        Console.Write("\nEnter Payout ID: ");
        int payoutID = ReadPositiveInt();

        Console.Write("\nConfirm payment? (Y/N): ");

        if (!string.Equals(
            Console.ReadLine(),
            "Y",
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Operation cancelled.");
            return;
        }

        DataTable result =
            _database.PayoutService.MarkPayoutPaid(payoutID);

        Console.WriteLine("\nPayout marked as paid!");
        Display(result);
    }

    private void ViewRestaurantPayouts()
    {
        Console.Write("\nEnter Restaurant ID: ");
        int restaurantID = ReadPositiveInt();

        Display(
            _database.PayoutService.GetPayouts(restaurantID));
    }

    private static void Display(DataTable table)
    {
        Console.WriteLine("\n========== PAYOUT RECORDS ==========");

        if (table.Rows.Count == 0)
        {
            Console.WriteLine("No records found.");
            return;
        }

        foreach (DataColumn column in table.Columns)
        {
            Console.Write($"{column.ColumnName,-22}");
        }

        Console.WriteLine();
        Console.WriteLine(new string('-', table.Columns.Count * 22));

        foreach (DataRow row in table.Rows)
        {
            foreach (DataColumn column in table.Columns)
            {
                object value = row[column];

                string displayValue = value switch
                {
                    DBNull => "NULL",
                    DateTime date => date.ToString("yyyy-MM-dd HH:mm"),
                    decimal number => number.ToString("N2"),
                    _ => Convert.ToString(value) ?? ""
                };

                Console.Write($"{displayValue,-22}");
            }

            Console.WriteLine();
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

    private static DateTime ReadDate()
    {
        while (true)
        {
            string? input = Console.ReadLine();

            if (DateTime.TryParseExact(
                input,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                return date.Date;
            }

            Console.Write("Invalid date. Use yyyy-MM-dd: ");
        }
    }
}
