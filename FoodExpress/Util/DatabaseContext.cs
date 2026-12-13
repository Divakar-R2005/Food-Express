using FoodExpress.Dao;
using FoodExpress.DaoImpl;

namespace FoodExpress.Util;

public class DatabaseContext
{
    public ICustomerService CustomerService { get; }
    public IRestaurantService RestaurantService { get; }
    public IMenuItemService MenuItemService { get; }
    public IRiderService RiderService { get; }
    public IOrderService OrderService { get; }
    public IOrderItemService OrderItemService { get; }
    public IPaymentService PaymentService { get; }
    public IReportService ReportService { get; }
    public IPayoutService PayoutService { get; }

    public DatabaseContext()
    {
        CustomerService = new CustomerService();
        RestaurantService = new RestaurantService();
        MenuItemService = new MenuItemService();
        RiderService = new RiderService();
        OrderService = new OrderService();
        OrderItemService = new OrderItemService();
        PaymentService = new PaymentService(OrderService);
        ReportService = new ReportService();
        PayoutService = new PayoutService();
    }
}