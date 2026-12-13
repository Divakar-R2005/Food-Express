
namespace FoodExpress.Entity;

public class Rider : Person
{
    private int _riderID;
    private string _vehicleType = string.Empty;
    private string _status = "Offline";

    public Rider() : base()
    {
        _riderID = 0;
        _vehicleType = "Not specified";
        _status = "Offline";
        AvailableSince = DateTime.Now;
    }

    // Creating a new rider
    public Rider(
        string firstName,
        string lastName,
        string vehicleType,
        string status = "Offline"
    ) : base(firstName, lastName)
    {
        RiderID = 0;
        VehicleType = vehicleType;
        Status = ValidateStatus(status);
        AvailableSince = DateTime.Now;
    }

    // Loading an existing rider from the database
    public Rider(
        int riderID,
        string firstName,
        string lastName,
        string vehicleType,
        string status,
        DateTime statusUpdatedAt
    ) : base(firstName, lastName)
    {
        RiderID = riderID;
        VehicleType = vehicleType;
        Status = ValidateStatus(status);
        AvailableSince = statusUpdatedAt;
    }

    public int RiderID
    {
        get => _riderID;
        set => _riderID = value >= 0
            ? value
            : throw new ArgumentException("Rider ID cannot be negative.");
    }

    public string VehicleType
    {
        get => _vehicleType;
        set => _vehicleType = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Vehicle type cannot be empty.");
    }

    public string Status
    {
        get => _status;
        private set => _status = ValidateStatus(value);
    }

    // Represents the time the rider's status was last updated.
    public DateTime AvailableSince { get; private set; }

    public Order? CurrentOrder { get; private set; }

    private static string ValidateStatus(string status)
    {
        string normalized = status.Trim().ToUpperInvariant();

        return normalized switch
        {
            "AVAILABLE" => "Available",
            "BUSY" => "Busy",
            "OFFLINE" => "Offline",
            _ => throw new ArgumentException("Invalid rider status.")
        };
    }

    public void AcceptOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (Status != "Available")
            throw new InvalidOperationException(
                "Rider is not available for a new order.");

        if (CurrentOrder is not null)
            throw new InvalidOperationException(
                "Rider already has an active order.");

        CurrentOrder = order;
        Status = "Busy";
        AvailableSince = DateTime.Now;
    }

    public void CompleteDelivery()
    {
        if (Status != "Busy" || CurrentOrder is null)
            throw new InvalidOperationException(
                "Rider has no active delivery.");

        CurrentOrder.MarkDelivered();

        CurrentOrder = null;
        Status = "Available";
        AvailableSince = DateTime.Now;
    }

    public void CancelOrder()
    {
        if (Status != "Busy" || CurrentOrder is null)
            throw new InvalidOperationException(
                "Rider has no active order to cancel.");

        CurrentOrder = null;
        Status = "Available";
        AvailableSince = DateTime.Now;
    }

    public override string GetRoleSummary()
    {
        return $"[Rider #{RiderID}] {GetFullName()} | Vehicle: {VehicleType} | Status: {Status}";
    }
}
