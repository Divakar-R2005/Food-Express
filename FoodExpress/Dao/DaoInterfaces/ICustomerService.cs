
using FoodExpress.Entity;

namespace FoodExpress.Dao;

public interface ICustomerService
{
    Customer GetCustomerById(int customerID);
    List<Customer> GetAllCustomers();
    int AddCustomer(Customer customer);
    void UpdateCustomer(Customer customer);
    void DeleteCustomer(int customerID);
}