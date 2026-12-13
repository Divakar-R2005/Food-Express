
namespace FoodExpress.Entity;

public enum PaymentStatus
{
    PENDING,
    SUCCESS,
    FAILED,
    REFUNDED
}

public class Payment
{
    public int PaymentID { get; set; }

    public Order Order { get; private set; }

    public decimal Amount { get; private set; }

    public PaymentStatus Status { get; private set; }

    public DateTime PaymentDate { get; private set; }

    public DateTime? RefundDate { get; private set; }

    // Used when creating a new payment.
    public Payment(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        Order = order;
        Amount = order.CalculateTotal();
        Status = PaymentStatus.PENDING;
        PaymentDate = DateTime.Now;
    }

    // Used when loading an existing payment from the database.
    public Payment(
        int paymentID,
        Order order,
        decimal amount,
        PaymentStatus status,
        DateTime paymentDate,
        DateTime? refundDate)
    {
        ArgumentNullException.ThrowIfNull(order);

        PaymentID = paymentID;
        Order = order;
        Amount = amount;
        Status = status;
        PaymentDate = paymentDate;
        RefundDate = refundDate;
    }

    public void ProcessPayment(bool isSuccessful)
    {
        if (Status != PaymentStatus.PENDING)
        {
            throw new InvalidOperationException(
                "Payment has already been processed.");
        }

        Status = isSuccessful
            ? PaymentStatus.SUCCESS
            : PaymentStatus.FAILED;
    }

    public void Refund()
    {
        if (Status != PaymentStatus.SUCCESS)
        {
            throw new InvalidOperationException(
                "Only successful payments can be refunded.");
        }

        Status = PaymentStatus.REFUNDED;
        RefundDate = DateTime.Now;
    }
}
