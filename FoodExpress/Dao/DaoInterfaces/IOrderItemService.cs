
using FoodExpress.Entity;

namespace FoodExpress.Dao;

public interface IOrderItemService
{
    OrderItem GetOrderItemById(int orderItemID);

    List<OrderItem> GetAllOrderItems();

    List<OrderItem> GetOrderItemsByOrderId(int orderID);

    void AddOrderItem(OrderItem orderItem);

    void UpdateOrderItem(OrderItem orderItem);

    void DeleteOrderItem(int orderItemID);
}
