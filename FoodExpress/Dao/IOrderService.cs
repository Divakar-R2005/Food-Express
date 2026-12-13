using FoodExpress.Entity;

namespace FoodExpress.Dao;

public interface IOrderService
{
    Order GetOrderById(int orderID);
    List<Order> GetAllOrders();
    void AddOrder(Order order);
    void UpdateOrder(Order order);
    void DeleteOrder(int orderID);
    void AssignRiderToOrder(int orderID, int riderID);
    void MarkOrderPickedUp(int orderID);
    void MarkOrderDelivered(int orderID);
    void CancelOrder(int orderID);
}