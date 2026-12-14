
using System.Data;
using FoodExpress.Dao;
using FoodExpress.Entity;
using FoodExpress.Exceptions;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;

namespace FoodExpress.DaoImpl;

public class OrderService : IOrderService
{
    // 1. Get order by ID
    public Order GetOrderById(int orderID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        connection.Open();

        using SqlCommand command = new(
            "dbo.GetOrderById", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value =
            orderID;

        Order order;

        using (SqlDataReader reader = command.ExecuteReader())
        {
            if (!reader.Read())
                throw new OrderNotFoundException(
                    $"Order with ID {orderID} was not found.");

            Customer customer = new(
                reader.GetInt32(5),
                reader.GetString(6),
                reader.GetString(7),
                reader.GetString(8),
                reader.GetString(9)
            );

            Restaurant restaurant = new(
                reader.GetInt32(10),
                reader.GetString(11),
                reader.GetString(12),
                reader.GetString(13),
                reader.GetInt32(14)
            );

            Rider? rider = reader.IsDBNull(15) ? null : new Rider(
                reader.GetInt32(15),
                reader.GetString(16),
                reader.GetString(17),
                reader.GetString(18),
                reader.GetString(19),
                reader.IsDBNull(20)
                    ? DateTime.Now
                    : reader.GetDateTime(20)
            );

            order = new Order(
                reader.GetInt32(0),
                customer,
                restaurant,
                rider,
                reader.GetString(2),
                reader.GetDateTime(1),
                reader.GetDecimal(3)
            );

            // Preserve delivery timestamp.
            order.SetDeliveredAt(
                reader.IsDBNull(4)
                    ? null
                    : reader.GetDateTime(4)
            );
        }

        order.LoadItems(GetOrderItems(connection, orderID));

        return order;
    }

    // 2. Get all orders
    public List<Order> GetAllOrders()
    {
        List<int> orderIDs = new();

        using (SqlConnection connection = DBConnection.GetConnection())
        {
            connection.Open();

            using SqlCommand command = new(
                "dbo.GetAllOrders", connection);

            command.CommandType = CommandType.StoredProcedure;

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
                orderIDs.Add(reader.GetInt32(0));
        }

        List<Order> orders = new();

        foreach (int orderID in orderIDs)
            orders.Add(GetOrderById(orderID));

        return orders;
    }

    // 3. Add order
    public void AddOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (order.Items.Count == 0)
            throw new EmptyOrderException();

        decimal totalAmount = order.CalculateTotal();

        using SqlConnection connection = DBConnection.GetConnection();
        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            using SqlCommand command = new(
                "dbo.AddOrder", connection, transaction);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@CustomerID", SqlDbType.Int).Value =
                order.Customer.CustomerID;

            command.Parameters.Add("@RestaurantID", SqlDbType.Int).Value =
                order.Restaurant.RestaurantID;

            command.Parameters.Add("@RiderID", SqlDbType.Int).Value =
                (object?)order.Rider?.RiderID ?? DBNull.Value;

            command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value =
                order.Status;

            SqlParameter totalParameter =
                command.Parameters.Add("@TotalAmount", SqlDbType.Decimal);

            totalParameter.Precision = 10;
            totalParameter.Scale = 2;
            totalParameter.Value = totalAmount;

            int orderID = Convert.ToInt32(command.ExecuteScalar());

            order.OrderID = orderID;

            // Insert order items with the generated OrderID.
            foreach (OrderItem item in order.Items)
            {
                item.OrderID = orderID;

                using SqlCommand itemCommand = new(
                    "dbo.AddOrderItem", connection, transaction);

                itemCommand.CommandType = CommandType.StoredProcedure;

                itemCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value =
                    item.OrderID;

                itemCommand.Parameters.Add("@ItemID", SqlDbType.Int).Value =
                    item.MenuItem.ItemID;

                itemCommand.Parameters.Add("@Quantity", SqlDbType.Int).Value =
                    item.Quantity;

                // Capture the generated OrderItemID.
                item.OrderItemID =
                    Convert.ToInt32(itemCommand.ExecuteScalar());
            }

            transaction.Commit();
        }
        catch (SqlException ex) when (ex.Number == 50012)
        {
            throw new RestaurantAtCapacityException(
                "Restaurant has reached its hourly order capacity.", ex);
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // 4. Update order
    public void UpdateOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (order.Items.Count == 0)
            throw new InvalidOperationException(
                "An order must contain at least one item.");

        decimal totalAmount = order.CalculateTotal();

        using SqlConnection connection = DBConnection.GetConnection();
        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            using SqlCommand command = new(
                "dbo.UpdateOrder", connection, transaction);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@OrderID", SqlDbType.Int).Value =
                order.OrderID;

            command.Parameters.Add("@CustomerID", SqlDbType.Int).Value =
                order.Customer.CustomerID;

            command.Parameters.Add("@RestaurantID", SqlDbType.Int).Value =
                order.Restaurant.RestaurantID;

            command.Parameters.Add("@RiderID", SqlDbType.Int).Value =
                (object?)order.Rider?.RiderID ?? DBNull.Value;

            command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value =
                order.Status;

            SqlParameter totalParameter =
                command.Parameters.Add("@TotalAmount", SqlDbType.Decimal);

            totalParameter.Precision = 10;
            totalParameter.Scale = 2;
            totalParameter.Value = totalAmount;

            SqlParameter deliveredParameter =
                command.Parameters.Add("@DeliveredAt", SqlDbType.DateTime2);

            deliveredParameter.Value =
                (object?)order.DeliveredAt ?? DBNull.Value;

            command.ExecuteNonQuery();

            // Remove existing order items.
            using SqlCommand deleteCommand = new(
                "dbo.DeleteOrderItemsByOrderId",
                connection,
                transaction);

            deleteCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value =
                order.OrderID;

            deleteCommand.CommandType = CommandType.StoredProcedure;

            deleteCommand.ExecuteNonQuery();

            // Reinsert updated order items.
            foreach (OrderItem item in order.Items)
            {
                item.OrderID = order.OrderID;

                using SqlCommand itemCommand = new(
                    "dbo.AddOrderItem", connection, transaction);

                itemCommand.CommandType = CommandType.StoredProcedure;

                itemCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value =
                    item.OrderID;

                itemCommand.Parameters.Add("@ItemID", SqlDbType.Int).Value =
                    item.MenuItem.ItemID;

                itemCommand.Parameters.Add("@Quantity", SqlDbType.Int).Value =
                    item.Quantity;

                item.OrderItemID =
                    Convert.ToInt32(itemCommand.ExecuteScalar());
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // 5. Delete order
    public void DeleteOrder(int orderID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            using SqlCommand deleteItemsCommand = new(
                "dbo.DeleteOrderItemsByOrderId",
                connection,
                transaction);

            deleteItemsCommand.CommandType = CommandType.StoredProcedure;

            deleteItemsCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value =
                orderID;

            deleteItemsCommand.ExecuteNonQuery();

            using SqlCommand deleteOrderCommand = new(
                "dbo.DeleteOrder", connection, transaction);

            deleteOrderCommand.CommandType = CommandType.StoredProcedure;

            deleteOrderCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value =
                orderID;

            deleteOrderCommand.ExecuteNonQuery();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // 6. Retrieve order items
    private List<OrderItem> GetOrderItems(
        SqlConnection connection,
        int orderID)
    {
        List<OrderItem> items = new();

        using SqlCommand command = new(
            "dbo.GetOrderItemsByOrderId", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value =
            orderID;

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            MenuItem menuItem = new(
                reader.GetInt32(2), // ItemID
                reader.GetInt32(4), // RestaurantID
                reader.GetString(5), // ItemName
                reader.GetDecimal(6) // Price
            );

            OrderItem orderItem = new(
                reader.GetInt32(0), // OrderItemID
                reader.GetInt32(1), // OrderID
                menuItem,
                reader.GetInt32(3)  // Quantity
            );

            items.Add(orderItem);
        }

        return items;
    }

    
    public void AssignRiderToOrder(int orderID, int riderID)
    {
        using SqlConnection connection = DBConnection.GetConnection();

        using SqlCommand command = new(
            "dbo.AssignRiderToOrder", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;
        command.Parameters.Add("@RiderID", SqlDbType.Int).Value = riderID;

        connection.Open();

        try
        {
            command.ExecuteNonQuery();
        }
        catch (SqlException ex) when (ex.Number == 50024)
        {
            throw new RiderUnavailableException(
                "Rider is currently unavailable.");
        }
    }

    public void MarkOrderPickedUp(int orderID)
    {
        using SqlConnection connection = DBConnection.GetConnection();

        using SqlCommand command = new(
            "dbo.MarkOrderPickedUp", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void MarkOrderDelivered(int orderID)
    {
        using SqlConnection connection = DBConnection.GetConnection();

        using SqlCommand command = new(
            "dbo.MarkOrderDelivered", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void CancelOrder(int orderID)
    {
        using SqlConnection connection = DBConnection.GetConnection();

        using SqlCommand command = new(
            "dbo.CancelOrder", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;

        connection.Open();
        command.ExecuteNonQuery();
    }

}
