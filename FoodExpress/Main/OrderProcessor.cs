
using FoodExpress.Dao;
using FoodExpress.Entity;
using FoodExpress.Exceptions;

namespace FoodExpress.Main;

public class OrderProcessor
{
    private readonly IOrderService _orderService;

    public OrderProcessor(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public void PlaceOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (order.Items.Count == 0)
            throw new EmptyOrderException();

        order.CalculateTotal();

        _orderService.AddOrder(order);
    }
}
