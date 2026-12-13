using Microsoft.Data.SqlClient;
using System.Data;
using FoodExpress.Dao;
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.DaoImpl;

public class OrderItemService : IOrderItemService
{
    public OrderItem GetOrderItemById(int orderItemID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new(
            "dbo.GetOrderItemById", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@OrderItemID", SqlDbType.Int).Value =
            orderItemID;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            throw new InvalidOperationException(
                $"Order item with ID {orderItemID} was not found.");

        return MapOrderItem(reader);
    }

    public List<OrderItem> GetAllOrderItems()
    {
        List<OrderItem> orderItems = new();

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new(
            "dbo.GetAllOrderItems", connection);

        command.CommandType = CommandType.StoredProcedure;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            orderItems.Add(MapOrderItem(reader));
        }

        return orderItems;
    }

    public List<OrderItem> GetOrderItemsByOrderId(int orderID)
    {
        List<OrderItem> orderItems = new();

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new(
            "dbo.GetOrderItemsByOrderId", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            orderItems.Add(MapOrderItem(reader));
        }

        return orderItems;
    }

    public void AddOrderItem(OrderItem orderItem)
    {
        ArgumentNullException.ThrowIfNull(orderItem);

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new(
            "dbo.AddOrderItem", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value =
            orderItem.OrderID;

        command.Parameters.Add("@ItemID", SqlDbType.Int).Value =
            orderItem.MenuItem.ItemID;

        command.Parameters.Add("@Quantity", SqlDbType.Int).Value =
            orderItem.Quantity;

        connection.Open();

        object? result = command.ExecuteScalar();

        if (result is null || result == DBNull.Value)
            throw new InvalidOperationException(
                "Could not retrieve the generated OrderItemID.");

        orderItem.OrderItemID = Convert.ToInt32(result);
    }

    public void UpdateOrderItem(OrderItem orderItem)
    {
        ArgumentNullException.ThrowIfNull(orderItem);

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new(
            "dbo.UpdateOrderItem", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderItemID", SqlDbType.Int).Value =
            orderItem.OrderItemID;

        command.Parameters.Add("@Quantity", SqlDbType.Int).Value =
            orderItem.Quantity;

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void DeleteOrderItem(int orderItemID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new(
            "dbo.DeleteOrderItem", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderItemID", SqlDbType.Int).Value =
            orderItemID;

        connection.Open();
        command.ExecuteNonQuery();
    }

    private static OrderItem MapOrderItem(SqlDataReader reader)
    {
        int orderItemID = reader.GetInt32(
            reader.GetOrdinal("OrderItemID"));

        int orderID = reader.GetInt32(
            reader.GetOrdinal("OrderID"));

        int itemID = reader.GetInt32(
            reader.GetOrdinal("ItemID"));

        int restaurantID = reader.GetInt32(
            reader.GetOrdinal("RestaurantID"));

        string itemName = reader.GetString(
            reader.GetOrdinal("ItemName"));

        decimal price = reader.GetDecimal(
            reader.GetOrdinal("Price"));

        int quantity = reader.GetInt32(
            reader.GetOrdinal("Quantity"));

        MenuItem menuItem = new(
            itemID,
            restaurantID,
            itemName,
            price);

        return new OrderItem(
            orderItemID,
            orderID,
            menuItem,
            quantity);
    }
}