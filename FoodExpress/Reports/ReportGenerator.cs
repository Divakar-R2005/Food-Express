
using FoodExpress.Dao;
using System.Data;

namespace FoodExpress.Reports;

public class ReportGenerator
{
    private readonly IReportService _reportService;

    public ReportGenerator(IReportService reportService)
    {
        _reportService = reportService;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("\n========== REPORTS ==========");
            Console.WriteLine("1. Top Selling Items");
            Console.WriteLine("2. Busiest Restaurants");
            Console.WriteLine("3. Average Delivery Time");
            Console.WriteLine("4. Idle Riders");
            Console.WriteLine("5. Revenue by Restaurant");
            Console.WriteLine("6. Frequent Customers");
            Console.WriteLine("0. Back");
            Console.Write("\nEnter choice: ");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1":
                        Display(_reportService.GetTopSellingItems(
                            ReadPositiveInt("Enter Top N: ")));
                        break;

                    case "2":
                        Display(_reportService.GetBusiestRestaurants(
                            ReadPositiveInt("Enter Top N: ")));
                        break;

                    case "3":
                        Display(_reportService.GetAverageDeliveryTimeByRestaurant());
                        break;

                    case "4":
                        Display(_reportService.GetIdleRiders(
                            ReadPositiveInt("Idle threshold (minutes): ")));
                        break;

                    case "5":
                        Display(_reportService.GetRevenueByRestaurant());
                        break;

                    case "6":
                        Display(_reportService.GetFrequentCustomers(
                            ReadPositiveInt("Minimum orders: ")));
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
                Console.WriteLine($"\nReport failed: {ex.Message}");
            }

            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }

    private static void Display(DataTable table)
    {
        Console.WriteLine("\n========== REPORT RESULT ==========");

        if (table.Rows.Count == 0)
        {
            Console.WriteLine("No records found.");
            return;
        }

        foreach (DataColumn column in table.Columns)
        {
            Console.Write($"{column.ColumnName,-25}");
        }

        Console.WriteLine();
        Console.WriteLine(new string('-', table.Columns.Count * 25));

        foreach (DataRow row in table.Rows)
        {
            foreach (DataColumn column in table.Columns)
            {
                object value = row[column];

                string displayValue = value switch
                {
                    DBNull => "NULL",
                    DateTime date => date.ToString("dd-MM-yyyy HH:mm"),
                    decimal number => number.ToString("N2"),
                    _ => Convert.ToString(value) ?? ""
                };

                Console.Write($"{displayValue,-25}");
            }

            Console.WriteLine();
        }
    }

    private static int ReadPositiveInt(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out int value) &&
                value > 0)
            {
                return value;
            }

            Console.WriteLine("Enter a valid positive number.");
        }
    }
}
