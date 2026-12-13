
using FoodExpress.Exceptions;

namespace FoodExpress.Entity;

public class Order
{
    private int _orderID;
    private Customer _customer = null!;
    private Restaurant _restaurant = null!;
    private Rider? _rider;
    private string _status = "Placed";
    private DateTime _orderDate;

    public const int DefaultMaxDeliveryMinutes = 60;

    public Order(
        int orderID,
        Customer customer,
        Restaurant restaurant,
        Rider? rider,
        string status,
        DateTime orderDate,
        decimal totalAmount)
    {
        OrderID = orderID;
        Customer = customer;
        Restaurant = restaurant;
        Rider = rider;
        Status = NormalizeStatus(status);
        OrderDate = orderDate;
        TotalAmount = totalAmount;
        Items = new List<OrderItem>();
    }

    public Order()
    {
        _orderID = 0;
        _customer = new Customer();
        _restaurant = new Restaurant();
        _status = "Placed";
        _orderDate = DateTime.Now;
        _rider = null;

        Items = new List<OrderItem>();
        TotalAmount = 0;
    }

    public Order(int orderID, Customer customer, Restaurant restaurant)
    {
        OrderID = orderID;
        Customer = customer;
        Restaurant = restaurant;

        _status = "Placed";
        _orderDate = DateTime.Now;
        _rider = null;

        Items = new List<OrderItem>();
        TotalAmount = 0;
    }

    public int OrderID
    {
        get => _orderID;
        set => _orderID = value >= 0
            ? value
            : throw new ArgumentException("Order ID cannot be negative.");
    }

    public Customer Customer
    {
        get => _customer;
        set => _customer = value
            ?? throw new ArgumentNullException(nameof(value));
    }

    public Restaurant Restaurant
    {
        get => _restaurant;
        set => _restaurant = value
            ?? throw new ArgumentNullException(nameof(value));
    }

    public Rider? Rider
    {
        get => _rider;
        private set => _rider = value;
    }

    public List<OrderItem> Items { get; private set; }

    public string Status
    {
        get => _status;
        private set => _status = NormalizeStatus(value);
    }

    public DateTime OrderDate
    {
        get => _orderDate;
        private set => _orderDate = value;
    }

    public decimal TotalAmount { get; private set; }

    public DateTime? DeliveredAt { get; private set; }

    private static string NormalizeStatus(string status)
    {
        return status.Trim().ToUpperInvariant() switch
        {
            "PLACED" => "Placed",
            "PREPARING" => "Preparing",
            "PICKED UP" => "Picked Up",
            "DELIVERED" => "Delivered",
            "CANCELLED" => "Cancelled",
            _ => throw new ArgumentException("Invalid order status.")
        };
    }

    // Add an item before restaurant preparation begins.
    public void AddItem(OrderItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (Status != "Placed")
            throw new InvalidOperationException(
                "Items cannot be added after preparation begins.");

        if (item.MenuItem.RestaurantID != Restaurant.RestaurantID)
            throw new InvalidMenuItemException();

        if (Items.Any(existing =>
            existing.MenuItem.ItemID == item.MenuItem.ItemID))
            throw new InvalidOperationException(
                "This item already exists in the order.");

        Items.Add(item);
        CalculateTotal();
    }

    public decimal CalculateTotal()
    {
        if (Items.Count == 0)
            throw new InvalidOperationException(
                "An order must contain at least one item.");

        TotalAmount = Items.Sum(item => item.Subtotal());
        return TotalAmount;
    }

    // Restaurant accepts the order and starts preparation.
    public void StartPreparing()
    {
        if (Status != "Placed")
            throw new InvalidOperationException(
                "Only placed orders can enter preparation.");

        if (Items.Count == 0)
            throw new InvalidOperationException(
                "Cannot prepare an empty order.");

        Status = "Preparing";
    }

    // Assign an available rider while the restaurant prepares the order.
    public void AssignRider(Rider rider)
    {
        ArgumentNullException.ThrowIfNull(rider);

        if (Status != "Preparing")
            throw new InvalidOperationException(
                "A rider can only be assigned to an order being prepared.");

        if (Items.Count == 0)
            throw new InvalidOperationException(
                "Cannot assign a rider to an empty order.");

        if (Rider is not null)
            throw new InvalidOperationException(
                "A rider is already assigned to this order.");

        if (!string.Equals(
            rider.Status,
            "Available",
            StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "Rider is not available.");

        rider.AcceptOrder(this);
        Rider = rider;
    }

    // Rider collects the prepared order.
    public void MarkPickedUp()
    {
        if (Status != "Preparing")
            throw new InvalidOperationException(
                "Only orders being prepared can be picked up.");

        if (Rider is null)
            throw new InvalidOperationException(
                "A rider must be assigned before pickup.");

        Status = "Picked Up";
    }

    // Delivery completion. Rider availability is coordinated separately
    // by the domain/service layer.
    public void MarkDelivered()
    {
        if (Status != "Picked Up")
            throw new InvalidOperationException(
                "Only picked-up orders can be delivered.");

        Status = "Delivered";
        DeliveredAt = DateTime.Now;
    }

    public void CancelOrder()
    {
        if (Status == "Delivered" || Status == "Cancelled")
            throw new InvalidOperationException(
                "This order cannot be cancelled.");

        if (Rider is not null &&
            string.Equals(
                Rider.Status,
                "Busy",
                StringComparison.OrdinalIgnoreCase))
        {
            Rider.CancelOrder();
            Rider = null;
        }

        Status = "Cancelled";
    }

    public void LoadItems(IEnumerable<OrderItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        Items = items.ToList();

        if (Items.Count > 0)
            TotalAmount = Items.Sum(item => item.Subtotal());
    }

    public void SetDeliveredAt(DateTime? deliveredAt)
    {
        DeliveredAt = deliveredAt;
    }

    public void CheckDeliveryTimeout(
        DateTime currentTime,
        int maxDeliveryMinutes = DefaultMaxDeliveryMinutes)
    {
        if (Status == "Delivered" || Status == "Cancelled")
            return;

        if (currentTime - OrderDate > TimeSpan.FromMinutes(maxDeliveryMinutes))
        {
            throw new DeliveryTimeoutException(
                $"Delivery exceeded the maximum allowed time of {maxDeliveryMinutes} minutes.");
        }
    }

}
