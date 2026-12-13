namespace FoodExpress.Exceptions;

public class PaymentDeclinedException : Exception
{
    public PaymentDeclinedException()
        : base("Payment was declined.")
    {
    }

    public PaymentDeclinedException(string message)
        : base(message)
    {
    }
}