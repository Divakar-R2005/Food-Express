
namespace FoodExpress.Entity;

public class Restaurant
{
    private int _restaurantID;
    private string _name = string.Empty;
    private string _cuisine = string.Empty;
    private string _city = string.Empty;
    private int _capacityPerHour;
    private int _currentQueueSize;


    public Restaurant()
    {
        _restaurantID = 0;
        _name = "Not specified";
        _cuisine = "Not specified";
        _city = "Not specified";
        _capacityPerHour = 10;
        _currentQueueSize = 0;
        Menu = new List<MenuItem>();
    }

    public Restaurant(
        int restaurantID,
        string name,
        string cuisine,
        string city,
        int capacityPerHour
    )
    {
        RestaurantID = restaurantID;
        Name = name;
        Cuisine = cuisine;
        City = city;
        CapacityPerHour = capacityPerHour;

        CurrentQueueSize = 0;
        Menu = new List<MenuItem>();
    }

    // Used when creating a new restaurant
    public Restaurant(
        string name,
        string cuisine,
        string city,
        int capacityPerHour)
    {
        RestaurantID = 0;
        Name = name;
        Cuisine = cuisine;
        City = city;
        CapacityPerHour = capacityPerHour;

        CurrentQueueSize = 0;
        Menu = new List<MenuItem>();
    }

    
    public int RestaurantID
    {
        get => _restaurantID;
        set
        {
            if (value < 0)
                throw new ArgumentException("Restaurant ID cannot be negative.");

            _restaurantID = value;
        }
    }

    public string Name
    {
        get => _name;
        set => _name = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Restaurant name cannot be empty.");
    }

    public string Cuisine
    {
        get => _cuisine;
        set => _cuisine = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Cuisine cannot be empty.");
    }

    public string City
    {
        get => _city;
        set => _city = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("City cannot be empty.");
    }

    public int CapacityPerHour
    {
        get => _capacityPerHour;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Capacity must be positive.");

            if (value < _currentQueueSize)
                throw new ArgumentException(
                    "Capacity cannot be less than the current queue size.");

            _capacityPerHour = value;
        }
    }

    public int CurrentQueueSize
    {
        get => _currentQueueSize;
        private set => _currentQueueSize = value;
    }

    public List<MenuItem> Menu { get; private set; }

    public bool IsAtCapacity()
    {
        return CurrentQueueSize >= CapacityPerHour;
    }

    public void AcceptOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (IsAtCapacity())
        {
            throw new InvalidOperationException(
                "Restaurant has reached its order capacity.");
        }

        CurrentQueueSize++;
    }

    public void CompleteOrder()
    {
        if (CurrentQueueSize <= 0)
        {
            throw new InvalidOperationException(
                "Restaurant queue is already empty.");
        }

        CurrentQueueSize--;
    }

    public void AddMenuItem(MenuItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (item.RestaurantID != RestaurantID)
        {
            throw new InvalidOperationException(
                "Menu item belongs to a different restaurant.");
        }

        if (Menu.Any(existing => existing.ItemID == item.ItemID))
        {
            throw new InvalidOperationException(
                "Menu item already exists in this restaurant.");
        }

        Menu.Add(item);
    }

    public void RemoveMenuItem(int itemID)
    {
        MenuItem? item = Menu.FirstOrDefault(
            item => item.ItemID == itemID);

        if (item is null)
        {
            throw new InvalidOperationException(
                "Menu item not found.");
        }

        Menu.Remove(item);
    }
}
