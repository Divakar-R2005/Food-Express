namespace FoodExpress.Exceptions;

public class RestaurantAtCapacityException : Exception
{
    public RestaurantAtCapacityException()
        : base("Restaurant has reached its capacity.")
    {
    }

    public RestaurantAtCapacityException(string message)
        : base(message)
    {
    }

    public RestaurantAtCapacityException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}