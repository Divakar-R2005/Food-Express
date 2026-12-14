
using FoodExpress.Entity;

namespace FoodExpress.Dao;

public interface IPaymentService
{
    int AddPaymentAttempt(int orderID, decimal amount);

    Payment ProcessPayment(int paymentID, bool isSuccessful);

    Payment RefundPayment(int paymentID);

    Payment GetPaymentById(int paymentID);

    List<Payment> GetPaymentsByOrderId(int orderID);
}
