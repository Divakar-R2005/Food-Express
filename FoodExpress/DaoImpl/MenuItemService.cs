
using System.Data;
using Microsoft.Data.SqlClient;
using FoodExpress.Dao;
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.DaoImpl;

public class MenuItemService : IMenuItemService
{
    public MenuItem GetMenuItemById(int itemID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.GetMenuItemById", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@ItemID", SqlDbType.Int).Value = itemID;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
        {
            throw new KeyNotFoundException(
                $"Menu item with ID {itemID} was not found.");
        }

        return MapMenuItem(reader);
    }

    public List<MenuItem> GetAllMenuItems()
    {
        List<MenuItem> menuItems = new();

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.GetAllMenuItems", connection);

        command.CommandType = CommandType.StoredProcedure;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            menuItems.Add(MapMenuItem(reader));
        }

        return menuItems;
    }

    public List<MenuItem> GetMenuItemsByRestaurant(int restaurantID)
    {
        List<MenuItem> menuItems = new();

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.GetMenuItemsByRestaurant", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@RestaurantID", SqlDbType.Int)
            .Value = restaurantID;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            menuItems.Add(MapMenuItem(reader));
        }

        return menuItems;
    }

    public int AddMenuItem(MenuItem menuItem)
    {
        ArgumentNullException.ThrowIfNull(menuItem);

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.AddMenuItem", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@RestaurantID", SqlDbType.Int)
            .Value = menuItem.RestaurantID;

        command.Parameters.Add("@ItemName", SqlDbType.NVarChar, 100)
            .Value = menuItem.ItemName;

        SqlParameter priceParameter =
            command.Parameters.Add("@Price", SqlDbType.Decimal);

        priceParameter.Precision = 10;
        priceParameter.Scale = 2;
        priceParameter.Value = menuItem.Price;

        connection.Open();

        object? result = command.ExecuteScalar();

        if (result == null || result == DBNull.Value)
        {
            throw new InvalidOperationException(
                "Menu item was added, but no ItemID was returned.");
        }

        return Convert.ToInt32(result);
    }

    public void UpdateMenuItem(MenuItem menuItem)
    {
        ArgumentNullException.ThrowIfNull(menuItem);

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.UpdateMenuItem", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@ItemID", SqlDbType.Int)
            .Value = menuItem.ItemID;

        command.Parameters.Add("@RestaurantID", SqlDbType.Int)
            .Value = menuItem.RestaurantID;

        command.Parameters.Add("@ItemName", SqlDbType.NVarChar, 100)
            .Value = menuItem.ItemName;

        SqlParameter priceParameter =
            command.Parameters.Add("@Price", SqlDbType.Decimal);

        priceParameter.Precision = 10;
        priceParameter.Scale = 2;
        priceParameter.Value = menuItem.Price;

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void DeleteMenuItem(int itemID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.DeleteMenuItem", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@ItemID", SqlDbType.Int).Value = itemID;

        connection.Open();
        command.ExecuteNonQuery();
    }

    private static MenuItem MapMenuItem(SqlDataReader reader)
    {
        return new MenuItem(
            reader.GetInt32(reader.GetOrdinal("ItemID")),
            reader.GetInt32(reader.GetOrdinal("RestaurantID")),
            reader.GetString(reader.GetOrdinal("ItemName")),
            reader.GetDecimal(reader.GetOrdinal("Price"))
        );
    }
}
