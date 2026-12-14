
using FoodExpress.Entity;

namespace FoodExpress.Dao;

public interface IMenuItemService
{
    MenuItem GetMenuItemById(int itemID);
    List<MenuItem> GetAllMenuItems();
    List<MenuItem> GetMenuItemsByRestaurant(int restaurantID);
    int AddMenuItem(MenuItem menuItem);
    void UpdateMenuItem(MenuItem menuItem);
    void DeleteMenuItem(int itemID);
}
