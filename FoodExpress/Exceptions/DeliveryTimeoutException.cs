namespace FoodExpress.Exceptions;

public class DeliveryTimeoutException : Exception
{
    public DeliveryTimeoutException()
        : base("Delivery exceeded the maximum allowed time.")
    {
    }

    public DeliveryTimeoutException(string message)
        : base(message)
    {
    }
}