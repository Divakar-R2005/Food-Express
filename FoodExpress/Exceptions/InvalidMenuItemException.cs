namespace FoodExpress.Exceptions;

public class InvalidMenuItemException : Exception
{
    public InvalidMenuItemException()
        : base("Menu item does not belong to this restaurant.")
    {
    }

    public InvalidMenuItemException(string message)
        : base(message)
    {
    }
}