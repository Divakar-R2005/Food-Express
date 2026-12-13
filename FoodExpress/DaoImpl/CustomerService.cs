
using System.Data;
using Microsoft.Data.SqlClient;
using FoodExpress.Dao;
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.DaoImpl;

public class CustomerService : ICustomerService
{
    public Customer GetCustomerById(int customerID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.GetCustomerById", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@CustomerID", SqlDbType.Int).Value =
            customerID;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            throw new KeyNotFoundException(
                $"Customer with ID {customerID} was not found.");

        return MapCustomer(reader);
    }

    public List<Customer> GetAllCustomers()
    {
        List<Customer> customers = new();

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.GetAllCustomers", connection);

        command.CommandType = CommandType.StoredProcedure;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            customers.Add(MapCustomer(reader));
        }

        return customers;
    }

    public int AddCustomer(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.AddCustomer", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50)
            .Value = customer.FirstName;

        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50)
            .Value = customer.LastName;

        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20)
            .Value = customer.Phone;

        command.Parameters.Add("@Address", SqlDbType.NVarChar, 200)
            .Value = customer.Address;

        connection.Open();

        object? result = command.ExecuteScalar();

        if (result == null || result == DBNull.Value)
            throw new InvalidOperationException(
                "Customer was added, but no CustomerID was returned.");

        return Convert.ToInt32(result);
    }

    public void UpdateCustomer(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.UpdateCustomer", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@CustomerID", SqlDbType.Int)
            .Value = customer.CustomerID;

        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50)
            .Value = customer.FirstName;

        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50)
            .Value = customer.LastName;

        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20)
            .Value = customer.Phone;

        command.Parameters.Add("@Address", SqlDbType.NVarChar, 200)
            .Value = customer.Address;

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void DeleteCustomer(int customerID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new SqlCommand(
            "dbo.DeleteCustomer", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@CustomerID", SqlDbType.Int)
            .Value = customerID;

        connection.Open();
        command.ExecuteNonQuery();
    }

    private static Customer MapCustomer(SqlDataReader reader)
    {
        return new Customer(
            reader.GetInt32(reader.GetOrdinal("CustomerID")),
            reader.GetString(reader.GetOrdinal("FirstName")),
            reader.GetString(reader.GetOrdinal("LastName")),
            reader.GetString(reader.GetOrdinal("Phone")),
            reader.GetString(reader.GetOrdinal("Address"))
        );
    }
}
