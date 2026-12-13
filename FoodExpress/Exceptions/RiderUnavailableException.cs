namespace FoodExpress.Exceptions;

public class RiderUnavailableException : Exception
{
    public RiderUnavailableException()
        : base("Rider is currently unavailable.")
    {
    }

    public RiderUnavailableException(string message)
        : base(message)
    {
    }
}