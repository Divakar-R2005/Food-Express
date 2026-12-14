
using FoodExpress.Dao;
using FoodExpress.Entity;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FoodExpress.DaoImpl;

public class PaymentService : IPaymentService
{
    private readonly IOrderService _orderService;

    public PaymentService(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public int AddPaymentAttempt(int orderID, decimal amount)
    {
        if (orderID <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (amount < 0)
            throw new ArgumentException("Payment amount cannot be negative.");

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new("dbo.AddPaymentAttempt", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;

        SqlParameter amountParameter =
            command.Parameters.Add("@Amount", SqlDbType.Decimal);

        amountParameter.Precision = 10;
        amountParameter.Scale = 2;
        amountParameter.Value = amount;

        connection.Open();

        object? result = command.ExecuteScalar();

        if (result == null || result == DBNull.Value)
            throw new InvalidOperationException("Payment attempt could not be created.");

        return Convert.ToInt32(result);
    }

    public Payment ProcessPayment(int paymentID, bool isSuccessful)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new("dbo.ProcessPayment", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;
        command.Parameters.Add("@IsSuccessful", SqlDbType.Bit).Value = isSuccessful;

        connection.Open();
        command.ExecuteNonQuery();

        return GetPaymentById(paymentID);
    }

    public Payment RefundPayment(int paymentID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new("dbo.RefundPayment", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;

        connection.Open();
        command.ExecuteNonQuery();

        return GetPaymentById(paymentID);
    }

    public Payment GetPaymentById(int paymentID)
    {
        int orderID;
        decimal amount;
        string status;
        DateTime paymentDate;
        DateTime? refundDate;

        using (SqlConnection connection = DBConnection.GetConnection())
        using (SqlCommand command = new("dbo.GetPaymentById", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
                throw new InvalidOperationException(
                    $"Payment with ID {paymentID} was not found.");

            orderID = reader.GetInt32(reader.GetOrdinal("OrderID"));
            amount = reader.GetDecimal(reader.GetOrdinal("Amount"));
            status = reader.GetString(reader.GetOrdinal("Status"));
            paymentDate = reader.GetDateTime(reader.GetOrdinal("PaymentDate"));

            int refundDateOrdinal = reader.GetOrdinal("RefundDate");

            refundDate = reader.IsDBNull(refundDateOrdinal)
                ? null
                : reader.GetDateTime(refundDateOrdinal);
        }

        Order order = _orderService.GetOrderById(orderID);

        return new Payment(
            paymentID,
            order,
            amount,
            ParsePaymentStatus(status),
            paymentDate,
            refundDate
        );
    }

    public List<Payment> GetPaymentsByOrderId(int orderID)
    {
        var paymentRecords = new List<(
            int PaymentID,
            decimal Amount,
            string Status,
            DateTime PaymentDate,
            DateTime? RefundDate
        )>();

        using (SqlConnection connection = DBConnection.GetConnection())
        using (SqlCommand command = new("dbo.GetPaymentsByOrderId", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int refundDateOrdinal = reader.GetOrdinal("RefundDate");

                DateTime? refundDate = reader.IsDBNull(refundDateOrdinal)
                    ? null
                    : reader.GetDateTime(refundDateOrdinal);

                paymentRecords.Add((
                    reader.GetInt32(reader.GetOrdinal("PaymentID")),
                    reader.GetDecimal(reader.GetOrdinal("Amount")),
                    reader.GetString(reader.GetOrdinal("Status")),
                    reader.GetDateTime(reader.GetOrdinal("PaymentDate")),
                    refundDate
                ));
            }
        }

        if (paymentRecords.Count == 0)
            return new List<Payment>();

        Order order = _orderService.GetOrderById(orderID);

        return paymentRecords.Select(record =>
            new Payment(
                record.PaymentID,
                order,
                record.Amount,
                ParsePaymentStatus(record.Status),
                record.PaymentDate,
                record.RefundDate
            )
        ).ToList();
    }

    private static PaymentStatus ParsePaymentStatus(string status)
    {
        return status.Trim().ToUpperInvariant() switch
        {
            "PENDING" => PaymentStatus.PENDING,
            "SUCCESS" => PaymentStatus.SUCCESS,
            "FAILED" => PaymentStatus.FAILED,
            "REFUNDED" => PaymentStatus.REFUNDED,
            _ => throw new InvalidOperationException(
                $"Unknown payment status: {status}")
        };
    }
}
