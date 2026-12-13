using FoodExpress.Util;
using FoodExpress.Reports;

namespace FoodExpress.Main;

public class MainModule
{
    private readonly DatabaseContext _database;
    private readonly CustomerModule _customerModule;
    private readonly RestaurantModule _restaurantModule;
    private readonly MenuItemModule _menuItemModule;
    private readonly RiderModule _riderModule;
    private readonly OrderModule _orderModule;
    private readonly OrderItemModule _orderItemModule;
    private readonly DomainModule _domainModule;
    private readonly ReportGenerator _reportGenerator;
    private readonly ConcurrencyModule _concurrencyModule;
    private readonly PayoutModule _payoutModule;

    public MainModule()
    {
        _database = new DatabaseContext();

        _customerModule = new CustomerModule(_database);
        _restaurantModule = new RestaurantModule(_database);
        _menuItemModule = new MenuItemModule(_database);
        _riderModule = new RiderModule(_database);
        _orderModule = new OrderModule(_database);
        _orderItemModule = new OrderItemModule(_database);
        _domainModule = new DomainModule(_database);
        _reportGenerator = new ReportGenerator(_database.ReportService);
        _concurrencyModule = new ConcurrencyModule(_database);
        _payoutModule = new PayoutModule(_database);
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("          FOODEXPRESS SYSTEM");
            Console.WriteLine("========================================");

            Console.WriteLine("1. Customer Management");
            Console.WriteLine("2. Restaurant Management");
            Console.WriteLine("3. Menu Item Management");
            Console.WriteLine("4. Rider Management");
            Console.WriteLine("5. Order Management");
            Console.WriteLine("6. Order Item Management");
            Console.WriteLine("7. Domain Operations");
            Console.WriteLine("8. Reports");
            Console.WriteLine("9. Concurrency Demonstration");
            Console.WriteLine("10. Weekly Restaurant Payouts");
            Console.WriteLine("0. Exit");

            Console.Write("\nEnter your choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    _customerModule.Run();
                    break;

                case "2":
                    _restaurantModule.Run();
                    break;

                case "3":
                    _menuItemModule.Run();
                    break;

                case "4":
                    _riderModule.Run();
                    break;

                case "5":
                    _orderModule.Run();
                    break;

                case "6":
                    _orderItemModule.Run();
                    break;

                case "7":
                    _domainModule.Run();
                    break;

                case "8":
                    _reportGenerator.Run();
                    break;

                case "9":
                    _concurrencyModule.RunAsync().GetAwaiter().GetResult();
                    break;

                case "10":
                    _payoutModule.Run();
                    break;

                case "0":
                    Console.WriteLine("Thank you for using FoodExpress!");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}