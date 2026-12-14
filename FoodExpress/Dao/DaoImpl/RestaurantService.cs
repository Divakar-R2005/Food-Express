
using System.Data;
using Microsoft.Data.SqlClient;
using FoodExpress.Dao;
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.DaoImpl;

public class RestaurantService : IRestaurantService
{
    public Restaurant GetRestaurantById(int restaurantID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.GetRestaurantById", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@RestaurantID", SqlDbType.Int).Value =
            restaurantID;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
        {
            throw new KeyNotFoundException(
                $"Restaurant with ID {restaurantID} was not found.");
        }

        return MapRestaurant(reader);
    }

    public List<Restaurant> GetAllRestaurants()
    {
        List<Restaurant> restaurants = new();

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.GetAllRestaurants", connection);

        command.CommandType = CommandType.StoredProcedure;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            restaurants.Add(MapRestaurant(reader));
        }

        return restaurants;
    }

    public int AddRestaurant(Restaurant restaurant)
    {
        ArgumentNullException.ThrowIfNull(restaurant);

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.AddRestaurant", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
            .Value = restaurant.Name;

        command.Parameters.Add("@Cuisine", SqlDbType.NVarChar, 50)
            .Value = restaurant.Cuisine;

        command.Parameters.Add("@City", SqlDbType.NVarChar, 50)
            .Value = restaurant.City;

        command.Parameters.Add("@CapacityPerHour", SqlDbType.Int)
            .Value = restaurant.CapacityPerHour;

        connection.Open();

        object? result = command.ExecuteScalar();

        if (result == null || result == DBNull.Value)
        {
            throw new InvalidOperationException(
                "Restaurant was added, but no RestaurantID was returned.");
        }

        return Convert.ToInt32(result);
    }

    public void UpdateRestaurant(Restaurant restaurant)
    {
        ArgumentNullException.ThrowIfNull(restaurant);

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.UpdateRestaurant", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@RestaurantID", SqlDbType.Int)
            .Value = restaurant.RestaurantID;

        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
            .Value = restaurant.Name;

        command.Parameters.Add("@Cuisine", SqlDbType.NVarChar, 50)
            .Value = restaurant.Cuisine;

        command.Parameters.Add("@City", SqlDbType.NVarChar, 50)
            .Value = restaurant.City;

        command.Parameters.Add("@CapacityPerHour", SqlDbType.Int)
            .Value = restaurant.CapacityPerHour;

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void DeleteRestaurant(int restaurantID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.DeleteRestaurant", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@RestaurantID", SqlDbType.Int)
            .Value = restaurantID;

        connection.Open();
        command.ExecuteNonQuery();
    }

    private static Restaurant MapRestaurant(SqlDataReader reader)
    {
        return new Restaurant(
            reader.GetInt32(reader.GetOrdinal("RestaurantID")),
            reader.GetString(reader.GetOrdinal("Name")),
            reader.GetString(reader.GetOrdinal("Cuisine")),
            reader.GetString(reader.GetOrdinal("City")),
            reader.GetInt32(reader.GetOrdinal("CapacityPerHour"))
        );
    }
}
