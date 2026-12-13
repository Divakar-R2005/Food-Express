
namespace FoodExpress.Entity;

public class OrderItem
{
    private int _orderItemID;
    private int _orderID;
    private MenuItem _menuItem = null!;
    private int _quantity;

    public int OrderItemID
    {
        get => _orderItemID;
        set => _orderItemID = value >= 0
            ? value
            : throw new ArgumentException(
                "Order item ID cannot be negative.");
    }

    public int OrderID
    {
        get => _orderID;
        set => _orderID = value >= 0
            ? value
            : throw new ArgumentException(
                "Order ID cannot be negative.");
    }

    public MenuItem MenuItem
    {
        get => _menuItem;
        set => _menuItem = value ??
            throw new ArgumentNullException(nameof(value));
    }

    public int Quantity
    {
        get => _quantity;
        set => _quantity = value > 0
            ? value
            : throw new ArgumentException(
                "Quantity must be greater than zero.");
    }

    public decimal Subtotal()
    {
        return MenuItem.Price * Quantity;
    }

    public OrderItem()
    {
        _orderItemID = 0;
        _orderID = 0;
        _menuItem = new MenuItem();
        _quantity = 1;
    }

    // New unsaved order item
    public OrderItem(int orderID, MenuItem menuItem, int quantity)
    {
        OrderItemID = 0;
        OrderID = orderID;
        MenuItem = menuItem;
        Quantity = quantity;
    }

    // Existing order item loaded from database
    public OrderItem(
        int orderItemID,
        int orderID,
        MenuItem menuItem,
        int quantity)
    {
        OrderItemID = orderItemID;
        OrderID = orderID;
        MenuItem = menuItem;
        Quantity = quantity;
    }
}
