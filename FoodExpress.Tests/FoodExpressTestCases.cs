using System.Data;
using FoodExpress.Main;
using Moq;
using FoodExpress.Dao;
using FoodExpress.DaoImpl;
using FoodExpress.Entity;
using FoodExpress.Exceptions;

namespace FoodExpress.Tests;

public class FoodExpressTestCases
{


    [TestCase(-1, false)]
    [TestCase(0, false)]
    [TestCase(1, true)]
    [TestCase(5, true)]
    public void QuantityBoundary_ShouldValidateCorrectly(
        int quantity, bool isValid)
    {
        MenuItem menuItem = new(1, "Test Item", 100);

        if (isValid)
        {
            Assert.DoesNotThrow(
                () => new OrderItem(0, menuItem, quantity));
        }
        else
        {
            Assert.Throws<ArgumentException>(
                () => new OrderItem(0, menuItem, quantity));
        }
    }


    // TC01: Place an order with zero items.
    [Test]
    public void TC01_EmptyOrder_ShouldThrowCorrectException()
    {
        Customer customer = new(
            "Test", "Customer", "9876543210", "Test Address");

        Restaurant restaurant = new(
            1, "Test Restaurant", "Indian", "Coimbatore", 10);

        Order order = new(0, customer, restaurant);

        OrderService service = new();

        EmptyOrderException exception =
            Assert.Throws<EmptyOrderException>(
                () => service.AddOrder(order))!;

        Assert.That(
            exception.Message,
            Is.EqualTo("An order must contain at least one item."));
    }

    [Test]
    public void TC01_ValidOrder_ShouldNotThrowEmptyOrderException()
    {
        Customer customer = new(
            "Test", "Customer", "9876543210", "Test Address");

        Restaurant restaurant = new(
            1, "Test Restaurant", "Indian", "Coimbatore", 10);

        MenuItem menuItem = new(1, "Test Item", 100);

        Order order = new(0, customer, restaurant);

        order.AddItem(new OrderItem(0, menuItem, 1));

        Assert.DoesNotThrow(() => order.CalculateTotal());
    }


    // TC02: Place an order when the restaurant is at capacity.
    [Test]
    public void TC02_RestaurantAtCapacity_ShouldThrowException()
    {
        CustomerService customerService = new();
        RestaurantService restaurantService = new();
        MenuItemService menuItemService = new();
        OrderService orderService = new();

        int customerID = 0;
        int restaurantID = 0;
        int itemID = 0;
        int orderID = 0;

        try
        {
            customerID = customerService.AddCustomer(
                new Customer(
                    "Test", "Customer",
                    "9876543210", "Test Address"));

            restaurantID = restaurantService.AddRestaurant(
                new Restaurant(
                    "Capacity Test Restaurant",
                    "Indian", "Coimbatore", 1));

            itemID = menuItemService.AddMenuItem(
                new MenuItem(
                    restaurantID, "Test Item", 100));

            Customer customer =
                customerService.GetCustomerById(customerID);

            Restaurant restaurant =
                restaurantService.GetRestaurantById(restaurantID);

            MenuItem menuItem =
                menuItemService.GetMenuItemById(itemID);

            Order firstOrder = new(0, customer, restaurant);
            firstOrder.AddItem(new OrderItem(0, menuItem, 1));

            orderService.AddOrder(firstOrder);
            orderID = firstOrder.OrderID;

            Order secondOrder = new(0, customer, restaurant);
            secondOrder.AddItem(new OrderItem(0, menuItem, 1));

            Assert.Throws<RestaurantAtCapacityException>(
                () => orderService.AddOrder(secondOrder));
        }
        finally
        {
            if (orderID > 0)
                orderService.DeleteOrder(orderID);

            if (itemID > 0)
                menuItemService.DeleteMenuItem(itemID);

            if (restaurantID > 0)
                restaurantService.DeleteRestaurant(restaurantID);

            if (customerID > 0)
                customerService.DeleteCustomer(customerID);
        }
    }

    // TC03: Assign a busy rider to an order.
    [Test]
    public void TC03_BusyRider_ShouldThrowRiderUnavailableException()
    {
        CustomerService customerService = new();
        RestaurantService restaurantService = new();
        MenuItemService menuItemService = new();
        RiderService riderService = new();
        OrderService orderService = new();

        int customerID = 0;
        int restaurantID = 0;
        int itemID = 0;
        int riderID = 0;
        int orderID = 0;

        try
        {
            customerID = customerService.AddCustomer(
                new Customer(
                    "Test", "Customer",
                    "9876543288", "Test Address"));

            restaurantID = restaurantService.AddRestaurant(
                new Restaurant(
                    "TC03 Test Restaurant",
                    "Indian", "Coimbatore", 10));

            itemID = menuItemService.AddMenuItem(
                new MenuItem(
                    restaurantID, "Test Item", 100));

            riderID = riderService.AddRider(
                new Rider("Busy", "Rider", "Bike", "Busy"));

            Customer customer =
                customerService.GetCustomerById(customerID);

            Restaurant restaurant =
                restaurantService.GetRestaurantById(restaurantID);

            MenuItem menuItem =
                menuItemService.GetMenuItemById(itemID);

            Order order = new(0, customer, restaurant);
            order.AddItem(new OrderItem(0, menuItem, 1));

            orderService.AddOrder(order);
            orderID = order.OrderID;

            order.StartPreparing();
            orderService.UpdateOrder(order);

            Assert.Throws<RiderUnavailableException>(
                () => orderService.AssignRiderToOrder(
                    orderID, riderID));
        }
        finally
        {
            if (orderID > 0)
                orderService.DeleteOrder(orderID);

            if (itemID > 0)
                menuItemService.DeleteMenuItem(itemID);

            if (riderID > 0)
                riderService.DeleteRider(riderID);

            if (restaurantID > 0)
                restaurantService.DeleteRestaurant(restaurantID);

            if (customerID > 0)
                customerService.DeleteCustomer(customerID);
        }
    }

    [Test]
    public void TC03_AvailableRider_ShouldNotThrowException()
    {
        Rider rider = new("Test", "Rider", "Bike", "Available");

        Order order = new();

        Assert.DoesNotThrow(() => rider.AcceptOrder(order));

        Assert.That(rider.Status, Is.EqualTo("Busy"));
    }
    
    // TC04: Add an item to an order that does not belong to the restaurant.    
    [Test]
    public void TC04_InvalidMenuItem_ShouldThrowException()
    {
        Restaurant restaurant1 = new(
            1, "Restaurant One", "Indian", "Coimbatore", 10);

        Restaurant restaurant2 = new(
            2, "Restaurant Two", "Chinese", "Coimbatore", 10);

        Customer customer = new(
            "Test", "Customer", "9876543277", "Test Address");

        MenuItem menuItem = new(
            2, "Test Item", 100);

        Order order = new(0, customer, restaurant1);

        Assert.Throws<InvalidMenuItemException>(
            () => order.AddItem(new OrderItem(0, menuItem, 1)));
    }

    [Test]
    public void TC04_CorrectRestaurantItem_ShouldNotThrowException()
    {
        Customer customer = new(
            "Test", "Customer", "9876543266", "Test Address");

        Restaurant restaurant = new(
            1, "Test Restaurant", "Indian", "Coimbatore", 10);

        MenuItem menuItem = new(1, "Test Item", 100);

        Order order = new(0, customer, restaurant);

        Assert.DoesNotThrow(
            () => order.AddItem(new OrderItem(0, menuItem, 1)));

        Assert.That(order.Items.Count, Is.EqualTo(1));
    }

    // TC05: Payment Failed
    [Test]
    public void TC05_FailedPayment_ShouldThrowExceptionAndNotConfirmOrder()
    {
        Customer customer = new(
            "Test", "Customer", "9876543255", "Test Address");

        Restaurant restaurant = new(
            1, "Test Restaurant", "Indian", "Coimbatore", 10);

        MenuItem item = new(1, "Test Item", 100);

        Order order = new(1, customer, restaurant);
        order.AddItem(new OrderItem(0, item, 1));

        var orderMock = new Mock<IOrderService>();
        var paymentMock = new Mock<IPaymentService>();

        orderMock.Setup(x => x.GetOrderById(1))
            .Returns(order);

        paymentMock.Setup(x => x.GetPaymentsByOrderId(1))
            .Returns(new List<Payment>());

        paymentMock.Setup(x => x.AddPaymentAttempt(1, 100))
            .Returns(1);

        Payment failedPayment = new(order);
        failedPayment.ProcessPayment(false);

        paymentMock.Setup(x => x.ProcessPayment(1, false))
            .Returns(failedPayment);

        PaymentProcessor processor = new(
            orderMock.Object, paymentMock.Object);

        PaymentDeclinedException exception =
            Assert.Throws<PaymentDeclinedException>(
                () => processor.ProcessPayment(1, false))!;

        Assert.That(
            exception.Message,
            Is.EqualTo("Payment was declined. Please try again."));

        Assert.That(order.Status, Is.EqualTo("Placed"));

        paymentMock.Verify(
            x => x.ProcessPayment(1, false), Times.Once);
    }

    [Test]
    public void TC05_SuccessfulPayment_ShouldNotThrowException()
    {
        Customer customer = new(
            "Test", "Customer", "9876543244", "Test Address");

        Restaurant restaurant = new(
            1, "Test Restaurant", "Indian", "Coimbatore", 10);

        MenuItem item = new(1, "Test Item", 100);

        Order order = new(1, customer, restaurant);
        order.AddItem(new OrderItem(0, item, 1));

        var orderMock = new Mock<IOrderService>();
        var paymentMock = new Mock<IPaymentService>();

        orderMock.Setup(x => x.GetOrderById(1))
            .Returns(order);

        paymentMock.Setup(x => x.GetPaymentsByOrderId(1))
            .Returns(new List<Payment>());

        paymentMock.Setup(x => x.AddPaymentAttempt(1, 100))
            .Returns(1);

        Payment successfulPayment = new(order);
        successfulPayment.ProcessPayment(true);

        paymentMock.Setup(x => x.ProcessPayment(1, true))
            .Returns(successfulPayment);

        PaymentProcessor processor = new(
            orderMock.Object, paymentMock.Object);

        Assert.DoesNotThrow(
            () => processor.ProcessPayment(1, true));

        Assert.That(
            successfulPayment.Status,
            Is.EqualTo(PaymentStatus.SUCCESS));

        Assert.That(order.Status, Is.EqualTo("Placed"));
    }

    // TC06: Order delivery timeout (more than 40 minutes).
    [Test]
    public void TC06_OrderPast40Minutes_ShouldThrowDeliveryTimeoutException()
    {
        Customer customer = new(
            "Test", "Customer", "9876543233", "Test Address");

        Restaurant restaurant = new(
            1, "Test Restaurant", "Indian", "Coimbatore", 10);

        Order order = new(
            1, customer, restaurant, null,
            "Preparing", DateTime.Now.AddMinutes(-41), 0);

        DeliveryTimeoutException exception =
            Assert.Throws<DeliveryTimeoutException>(
                () => order.CheckDeliveryTimeout(DateTime.Now))!;

        Assert.That(
            exception.Message,
            Is.EqualTo(
                "Delivery exceeded the maximum allowed time of 40 minutes."));
    }

    [Test]
    public void TC06_OrderWithin40Minutes_ShouldNotThrowException()
    {
        Customer customer = new(
            "Test", "Customer", "9876543232", "Test Address");

        Restaurant restaurant = new(
            1, "Test Restaurant", "Indian", "Coimbatore", 10);

        Order order = new(
            1, customer, restaurant, null,
            "Preparing", DateTime.Now.AddMinutes(-39), 0);

        Assert.DoesNotThrow(
            () => order.CheckDeliveryTimeout(DateTime.Now));
    }

    [Test]
    public void TC06_DeliveredOrder_ShouldNotThrowException()
    {
        Customer customer = new(
            "Test", "Customer", "9876543231", "Test Address");

        Restaurant restaurant = new(
            1, "Test Restaurant", "Indian", "Coimbatore", 10);

        Order order = new(
            1, customer, restaurant, null,
            "Delivered", DateTime.Now.AddMinutes(-60), 100);

        Assert.DoesNotThrow(
            () => order.CheckDeliveryTimeout(DateTime.Now));
    }

    // TC07: Retrieve an order that does not exist in the database.
    [Test]
    public void TC07_NonexistentOrder_ShouldThrowOrderNotFoundException()
    {
        OrderService orderService = new();

        OrderNotFoundException exception =
            Assert.Throws<OrderNotFoundException>(
                () => orderService.GetOrderById(int.MaxValue))!;

        Assert.That(
            exception.Message,
            Is.EqualTo($"Order with ID {int.MaxValue} was not found."));
    }

    [Test]
    public void TC07_ExistingOrder_ShouldNotThrowOrderNotFoundException()
    {
        CustomerService customerService = new();
        RestaurantService restaurantService = new();
        MenuItemService menuItemService = new();
        OrderService orderService = new();

        int customerID = 0;
        int restaurantID = 0;
        int itemID = 0;
        int orderID = 0;

        try
        {
            string phone = "9" + Guid.NewGuid().ToString("N")[..9];

            customerID = customerService.AddCustomer(
                new Customer("Test", "Customer", phone, "Test Address"));

            restaurantID = restaurantService.AddRestaurant(
                new Restaurant("TC07 Restaurant", "Indian", "Coimbatore", 10));

            itemID = menuItemService.AddMenuItem(
                new MenuItem(restaurantID, "Test Item", 100));

            Customer customer =
                customerService.GetCustomerById(customerID);

            Restaurant restaurant =
                restaurantService.GetRestaurantById(restaurantID);

            MenuItem item =
                menuItemService.GetMenuItemById(itemID);

            Order order = new(0, customer, restaurant);
            order.AddItem(new OrderItem(0, item, 1));

            orderService.AddOrder(order);
            orderID = order.OrderID;

            Order retrievedOrder = orderService.GetOrderById(orderID);

            Assert.That(retrievedOrder.OrderID, Is.EqualTo(orderID));
        }
        finally
        {
            if (orderID > 0)
                orderService.DeleteOrder(orderID);

            if (itemID > 0)
                menuItemService.DeleteMenuItem(itemID);

            if (restaurantID > 0)
                restaurantService.DeleteRestaurant(restaurantID);

            if (customerID > 0)
                customerService.DeleteCustomer(customerID);
        }
    }

    // TC08: Generate reports for idle riders and frequent customers.
    [Test]
    public void TC08_AvailableRider_ShouldAppearInIdleRiderReport()
    {
        RiderService riderService = new();
        ReportService reportService = new();

        int riderID = 0;

        try
        {
            riderID = riderService.AddRider(
                new Rider("TC08", "IdleTest", "Bike", "Available"));

            DataTable result = reportService.GetIdleRiders(0);

            bool found = result.AsEnumerable().Any(
                row => row.Field<int>("RiderID") == riderID);

            Assert.That(found, Is.True);
        }
        finally
        {
            if (riderID > 0)
                riderService.DeleteRider(riderID);
        }
    }

    [Test]
    public void TC08_BusyRider_ShouldNotAppearInIdleRiderReport()
    {
        RiderService riderService = new();
        ReportService reportService = new();

        int riderID = 0;

        try
        {
            riderID = riderService.AddRider(
                new Rider("TC08", "BusyTest", "Bike", "Busy"));

            DataTable result = reportService.GetIdleRiders(0);

            bool found = result.AsEnumerable().Any(
                row => row.Field<int>("RiderID") == riderID);

            Assert.That(found, Is.False);
        }
        finally
        {
            if (riderID > 0)
                riderService.DeleteRider(riderID);
        }
    }

    [Test]
    public void TC08_FrequentCustomers_ShouldReturnOnlyQualifyingCustomers()
    {
        CustomerService customerService = new();
        RestaurantService restaurantService = new();
        MenuItemService menuItemService = new();
        OrderService orderService = new();
        ReportService reportService = new();

        int frequentCustomerID = 0;
        int regularCustomerID = 0;
        int restaurantID = 0;
        int itemID = 0;
        List<int> orderIDs = new();

        try
        {
            frequentCustomerID = customerService.AddCustomer(
                new Customer("Frequent", "Test",
                    "9" + Guid.NewGuid().ToString("N")[..9], "Address"));

            regularCustomerID = customerService.AddCustomer(
                new Customer("Regular", "Test",
                    "9" + Guid.NewGuid().ToString("N")[..9], "Address"));

            restaurantID = restaurantService.AddRestaurant(
                new Restaurant("TC08 Restaurant", "Indian", "Coimbatore", 100));

            itemID = menuItemService.AddMenuItem(
                new MenuItem(restaurantID, "Test Item", 100));

            Customer frequentCustomer =
                customerService.GetCustomerById(frequentCustomerID);

            Customer regularCustomer =
                customerService.GetCustomerById(regularCustomerID);

            Restaurant restaurant =
                restaurantService.GetRestaurantById(restaurantID);

            MenuItem item =
                menuItemService.GetMenuItemById(itemID);

            for (int i = 0; i < 2; i++)
            {
                Order order = new(0, frequentCustomer, restaurant);
                order.AddItem(new OrderItem(0, item, 1));
                orderService.AddOrder(order);
                orderIDs.Add(order.OrderID);
            }

            Order regularOrder = new(0, regularCustomer, restaurant);
            regularOrder.AddItem(new OrderItem(0, item, 1));
            orderService.AddOrder(regularOrder);
            orderIDs.Add(regularOrder.OrderID);

            DataTable result = reportService.GetFrequentCustomers(1);

            Assert.That(
                result.AsEnumerable().Any(
                    row => row.Field<int>("CustomerID") == frequentCustomerID),
                Is.True);

            Assert.That(
                result.AsEnumerable().Any(
                    row => row.Field<int>("CustomerID") == regularCustomerID),
                Is.False);
        }
        finally
        {
            foreach (int id in orderIDs)
                orderService.DeleteOrder(id);

            if (itemID > 0)
                menuItemService.DeleteMenuItem(itemID);

            if (restaurantID > 0)
                restaurantService.DeleteRestaurant(restaurantID);

            if (frequentCustomerID > 0)
                customerService.DeleteCustomer(frequentCustomerID);

            if (regularCustomerID > 0)
                customerService.DeleteCustomer(regularCustomerID);
        }
    }

    [Test]
    public void TC08_NoIdleRiders_ShouldReturnEmptyResult()
    {
        ReportService reportService = new();

        DataTable result = reportService.GetIdleRiders(50000000);

        Assert.That(result.Rows.Count, Is.EqualTo(0));
    }

    [Test]
    public void TC08_NoFrequentCustomers_ShouldReturnEmptyResult()
    {
        ReportService reportService = new();

        DataTable result =
            reportService.GetFrequentCustomers(int.MaxValue);

        Assert.That(result.Rows.Count, Is.EqualTo(0));
    }

    // TC09: Generate reports for top-selling items, revenue by restaurant, and average delivery time.
    [Test]
    public void TC09_TopSellingItems_ShouldReturnCorrectRanking()
    {
        CustomerService customerService = new();
        RestaurantService restaurantService = new();
        MenuItemService menuItemService = new();
        OrderService orderService = new();
        ReportService reportService = new();

        int customerID = 0;
        int restaurantID = 0;
        int itemAID = 0;
        int itemBID = 0;
        int orderID = 0;

        try
        {
            string phone = "9" + Guid.NewGuid().ToString("N")[..9];

            customerID = customerService.AddCustomer(
                new Customer("TC09", "Customer", phone, "Address"));

            restaurantID = restaurantService.AddRestaurant(
                new Restaurant("TC09 Restaurant", "Indian",
                    "Coimbatore", 100));

            itemAID = menuItemService.AddMenuItem(
                new MenuItem(restaurantID, "TC09 Item A", 100));

            itemBID = menuItemService.AddMenuItem(
                new MenuItem(restaurantID, "TC09 Item B", 50));

            Customer customer =
                customerService.GetCustomerById(customerID);

            Restaurant restaurant =
                restaurantService.GetRestaurantById(restaurantID);

            MenuItem itemA =
                menuItemService.GetMenuItemById(itemAID);

            MenuItem itemB =
                menuItemService.GetMenuItemById(itemBID);

            Order order = new(0, customer, restaurant);

            order.AddItem(new OrderItem(0, itemA, 3));
            order.AddItem(new OrderItem(0, itemB, 1));

            orderService.AddOrder(order);
            orderID = order.OrderID;

            DataTable result = reportService.GetTopSellingItems(int.MaxValue);

            DataRow rowA = result.AsEnumerable()
                .First(row => row.Field<int>("ItemID") == itemAID);

            DataRow rowB = result.AsEnumerable()
                .First(row => row.Field<int>("ItemID") == itemBID);

            Assert.That(
                rowA.Field<int>("TotalQuantitySold"), Is.EqualTo(3));

            Assert.That(
                rowB.Field<int>("TotalQuantitySold"), Is.EqualTo(1));

            Assert.That(
                result.Rows.IndexOf(rowA),
                Is.LessThan(result.Rows.IndexOf(rowB)));
        }
        finally
        {
            if (orderID > 0)
                orderService.DeleteOrder(orderID);

            if (itemAID > 0)
                menuItemService.DeleteMenuItem(itemAID);

            if (itemBID > 0)
                menuItemService.DeleteMenuItem(itemBID);

            if (restaurantID > 0)
                restaurantService.DeleteRestaurant(restaurantID);

            if (customerID > 0)
                customerService.DeleteCustomer(customerID);
        }
    }

    [Test]
    public void TC09_RevenueByRestaurant_ShouldReturnCorrectTotal()
    {
        CustomerService customerService = new();
        RestaurantService restaurantService = new();
        MenuItemService menuItemService = new();
        OrderService orderService = new();
        ReportService reportService = new();

        int customerID = 0;
        int restaurantID = 0;
        int itemID = 0;
        List<int> orderIDs = new();

        try
        {
            string phone = "9" + Guid.NewGuid().ToString("N")[..9];

            customerID = customerService.AddCustomer(
                new Customer("TC09", "Customer", phone, "Address"));

            restaurantID = restaurantService.AddRestaurant(
                new Restaurant("TC09 Revenue Restaurant",
                    "Indian", "Coimbatore", 100));

            itemID = menuItemService.AddMenuItem(
                new MenuItem(restaurantID, "Revenue Item", 100));

            Customer customer =
                customerService.GetCustomerById(customerID);

            Restaurant restaurant =
                restaurantService.GetRestaurantById(restaurantID);

            MenuItem item =
                menuItemService.GetMenuItemById(itemID);

            int[] quantities = { 2, 3 };

            foreach (int quantity in quantities)
            {
                Order order = new(0, customer, restaurant);
                order.AddItem(new OrderItem(0, item, quantity));

                orderService.AddOrder(order);
                orderIDs.Add(order.OrderID);
            }

            DataTable result = reportService.GetRevenueByRestaurant();

            DataRow row = result.AsEnumerable().First(
                r => r.Field<int>("RestaurantID") == restaurantID);

            Assert.That(
                row.Field<decimal>("TotalRevenue"),
                Is.EqualTo(500m));
        }
        finally
        {
            foreach (int id in orderIDs)
                orderService.DeleteOrder(id);

            if (itemID > 0)
                menuItemService.DeleteMenuItem(itemID);

            if (restaurantID > 0)
                restaurantService.DeleteRestaurant(restaurantID);

            if (customerID > 0)
                customerService.DeleteCustomer(customerID);
        }
    }

    [Test]
    public void TC09_AverageDeliveryTime_ShouldHandleDeliveredAndUndeliveredRestaurants()
    {
        CustomerService customerService = new();
        RestaurantService restaurantService = new();
        MenuItemService menuItemService = new();
        RiderService riderService = new();
        OrderService orderService = new();
        ReportService reportService = new();

        int customerID = 0;
        int deliveredRestaurantID = 0;
        int undeliveredRestaurantID = 0;
        int itemID = 0;
        int riderID = 0;
        int orderID = 0;

        try
        {
            string phone = "9" + Guid.NewGuid().ToString("N")[..9];

            customerID = customerService.AddCustomer(
                new Customer("TC09", "Customer", phone, "Address"));

            deliveredRestaurantID = restaurantService.AddRestaurant(
                new Restaurant("TC09 Delivered Restaurant",
                    "Indian", "Coimbatore", 100));

            undeliveredRestaurantID = restaurantService.AddRestaurant(
                new Restaurant("TC09 Undelivered Restaurant",
                    "Chinese", "Coimbatore", 100));

            itemID = menuItemService.AddMenuItem(
                new MenuItem(deliveredRestaurantID, "Delivery Item", 100));

            riderID = riderService.AddRider(
                new Rider("TC09", "Rider", "Bike", "Available"));

            Customer customer =
                customerService.GetCustomerById(customerID);

            Restaurant restaurant =
                restaurantService.GetRestaurantById(deliveredRestaurantID);

            MenuItem item =
                menuItemService.GetMenuItemById(itemID);

            Order order = new(0, customer, restaurant);
            order.AddItem(new OrderItem(0, item, 1));

            orderService.AddOrder(order);
            orderID = order.OrderID;

            order.StartPreparing();
            orderService.UpdateOrder(order);

            orderService.AssignRiderToOrder(orderID, riderID);
            orderService.MarkOrderPickedUp(orderID);
            orderService.MarkOrderDelivered(orderID);

            DataTable result =
                reportService.GetAverageDeliveryTimeByRestaurant();

            DataRow deliveredRow = result.AsEnumerable().First(
                row => row.Field<int>("RestaurantID") == deliveredRestaurantID);

            Assert.That(
                deliveredRow.Field<int>("DeliveredOrders"),
                Is.EqualTo(1));

            Assert.That(
                deliveredRow.Field<decimal>("AverageDeliveryTimeMinutes"),
                Is.GreaterThanOrEqualTo(0));

            Assert.That(
                result.AsEnumerable().Any(
                    row => row.Field<int>("RestaurantID") == undeliveredRestaurantID),
                Is.False);
        }
        finally
        {
            if (orderID > 0)
                orderService.DeleteOrder(orderID);

            if (riderID > 0)
                riderService.DeleteRider(riderID);

            if (itemID > 0)
                menuItemService.DeleteMenuItem(itemID);

            if (deliveredRestaurantID > 0)
                restaurantService.DeleteRestaurant(deliveredRestaurantID);

            if (undeliveredRestaurantID > 0)
                restaurantService.DeleteRestaurant(undeliveredRestaurantID);

            if (customerID > 0)
                customerService.DeleteCustomer(customerID);
        }
    }

    // TC10: Place an order and verify that the mocked DAO is called exactly once.
    [Test]
    public void TC10_PlaceOrder_ShouldCallMockedDaoExactlyOnce()
    {
        var orderDaoMock = new Mock<IOrderService>();

        Customer customer = new(
            "Test", "Customer", "9876543211", "Test Address");

        Restaurant restaurant = new(
            1, "Test Restaurant", "Indian", "Coimbatore", 10);

        MenuItem item = new(1, "Test Item", 100);

        Order order = new(0, customer, restaurant);
        order.AddItem(new OrderItem(0, item, 2));

        OrderProcessor processor =
            new(orderDaoMock.Object);

        processor.PlaceOrder(order);

        orderDaoMock.Verify(
            dao => dao.AddOrder(order),
            Times.Once);
    }

    [Test]
    public void TC10_EmptyOrder_ShouldNotCallMockedDao()
    {
        var orderDaoMock = new Mock<IOrderService>();

        Customer customer = new(
            "Test", "Customer", "9876543212", "Test Address");

        Restaurant restaurant = new(
            1, "Test Restaurant", "Indian", "Coimbatore", 10);

        Order order = new(0, customer, restaurant);

        OrderProcessor processor =
            new(orderDaoMock.Object);

        Assert.Throws<EmptyOrderException>(
            () => processor.PlaceOrder(order));

        orderDaoMock.Verify(
            dao => dao.AddOrder(It.IsAny<Order>()),
            Times.Never);
    }

}