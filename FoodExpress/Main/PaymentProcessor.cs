
using FoodExpress.Dao;
using FoodExpress.Entity;
using FoodExpress.Exceptions;

namespace FoodExpress.Main;

public class PaymentProcessor
{
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;

    public PaymentProcessor(
        IOrderService orderService,
        IPaymentService paymentService)
    {
        _orderService = orderService;
        _paymentService = paymentService;
    }

    public Payment ProcessPayment(int orderID, bool isSuccessful)
    {
        Order order = _orderService.GetOrderById(orderID);

        if (order.Status != "Placed")
            throw new InvalidOperationException(
                "Payment can only be processed for placed orders.");

        List<Payment> existingPayments =
            _paymentService.GetPaymentsByOrderId(orderID);

        if (existingPayments.Any(
            p => p.Status == PaymentStatus.SUCCESS ||
                 p.Status == PaymentStatus.REFUNDED))
        {
            throw new InvalidOperationException(
                "This order already has a successful or refunded payment.");
        }

        decimal amount = order.CalculateTotal();

        int paymentID =
            _paymentService.AddPaymentAttempt(orderID, amount);

        Payment payment =
            _paymentService.ProcessPayment(paymentID, isSuccessful);

        if (!isSuccessful)
        {
            throw new PaymentDeclinedException(
                "Payment was declined. Please try again.");
        }

        return payment;
    }
}
