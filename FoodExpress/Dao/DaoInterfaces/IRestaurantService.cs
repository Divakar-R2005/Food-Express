
using FoodExpress.Entity;

namespace FoodExpress.Dao;

public interface IRestaurantService
{
    Restaurant GetRestaurantById(int restaurantID);
    List<Restaurant> GetAllRestaurants();
    int AddRestaurant(Restaurant restaurant);
    void UpdateRestaurant(Restaurant restaurant);
    void DeleteRestaurant(int restaurantID);
}
