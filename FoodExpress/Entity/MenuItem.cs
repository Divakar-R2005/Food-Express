
namespace FoodExpress.Entity;

public class MenuItem
{
    private int _itemID;
    private string _itemName = string.Empty;
    private decimal _price;
    private int _restaurantID;


    public MenuItem()
    {
        _itemID = 0;
        _itemName = "Not specified";
        _price = 0;
        _restaurantID = 0;
    }

    public MenuItem(int itemID, int restaurantID, string itemName, decimal price)
    {
        ItemID = itemID;
        RestaurantID = restaurantID;
        ItemName = itemName;
        Price = price;
    }

    // Used when creating a new menu item
    public MenuItem(int restaurantID, string itemName, decimal price)
    {
        _itemID = 0;
        RestaurantID = restaurantID;
        ItemName = itemName;
        Price = price;
    }


    public int ItemID
    {
        get => _itemID;
        set => _itemID = value >= 0
            ? value
            : throw new ArgumentException("Item ID cannot be negative.");
    }

    public string ItemName
    {
        get => _itemName;
        set => _itemName = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Item name cannot be empty.");
    }

    public decimal Price
    {
        get => _price;
        set => _price = value >= 0
            ? value
            : throw new ArgumentException("Price cannot be negative.");
    }

    public int RestaurantID
    {
        get => _restaurantID;
        set => _restaurantID = value > 0
            ? value
            : throw new ArgumentException("Restaurant ID must be positive.");
    }

    public void UpdatePrice(decimal newPrice)
    {
        Price = newPrice;
    }
}
