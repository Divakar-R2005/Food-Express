namespace FoodExpress.Entity;

public abstract class Person
{
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _phone = string.Empty;

    public string FirstName
    {
        get => _firstName;
        set => _firstName = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("First name cannot be empty.");
    }

    public string LastName
    {
        get => _lastName;
        set => _lastName = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Last name cannot be empty.");
    }

    // Customer uses this property. Rider does not have a Phone column.
    public string Phone
    {
        get => _phone;
        set => _phone = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Phone cannot be empty.");
    }

    protected Person()
    {
        _firstName = "Unknown";
        _lastName = "Unknown";
        _phone = string.Empty;
    }

    // For subclasses that do not have a phone number.
    protected Person(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
        _phone = string.Empty;
    }

    // For subclasses that require a phone number, such as Customer.
    protected Person(string firstName, string lastName, string phone)
        : this(firstName, lastName)
    {
        Phone = phone;
    }

    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }

    public abstract string GetRoleSummary();
}