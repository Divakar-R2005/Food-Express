
namespace FoodExpress.Entity;

public class Customer : Person
{
    private int _customerID;
    private string _address = string.Empty;

    public Customer() : base()
    {
        _customerID = 0;
        _address = "Not provided";
        OrderHistory = new List<Order>();
    }

    public Customer(
        int customerID,
        string firstName,
        string lastName,
        string phone,
        string address
    ) : base(firstName, lastName, phone)
    {
        CustomerID = customerID;
        Address = address;
        OrderHistory = new List<Order>();
    }

    public Customer(string firstName, string lastName, string phone, string address)
    : base(firstName, lastName, phone)
    {
        _customerID = 0;
        Address = address;
        OrderHistory = new List<Order>();
    }

    public int CustomerID
    {
        get => _customerID;
        set => _customerID = value > 0
            ? value
            : throw new ArgumentException("Customer ID must be positive.");
    }

    public string Address
    {
        get => _address;
        set => _address = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Address cannot be empty.");
    }

    public List<Order> OrderHistory { get; private set; }

    public void PlaceOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        OrderHistory.Add(order);
    }

    public override string GetRoleSummary()
    {
        return $"[Customer #{CustomerID}] {GetFullName()} | Phone: {Phone} | Address: {Address}";
    }
}
