    -- Create database
CREATE DATABASE FoodExpressDB;
USE FoodExpressDB;

-- 1. Customer Table
CREATE TABLE Customer (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(20) NOT NULL UNIQUE,
    Address NVARCHAR(200) NOT NULL
);

-- 2. Restaurant Table
CREATE TABLE Restaurant (
    RestaurantID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Cuisine NVARCHAR(50) NOT NULL,
    City NVARCHAR(50) NOT NULL,
    CapacityPerHour INT NOT NULL
        CHECK (CapacityPerHour > 0)
);

-- 3. MenuItem Table
CREATE TABLE MenuItem (
    ItemID INT IDENTITY(1,1) PRIMARY KEY,
    RestaurantID INT,
    ItemName NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL
        CHECK (Price >= 0),

    FOREIGN KEY (RestaurantID) REFERENCES Restaurant(RestaurantID)
);

-- 4. Rider Table
CREATE TABLE Rider (
    RiderID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    VehicleType NVARCHAR(20) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Offline'
        CHECK (Status IN ('Available', 'Busy', 'Offline'))
);

-- 5. Order Table
CREATE TABLE [Order] (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT,
    RestaurantID INT,
    RiderID INT,
    OrderDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Placed',
    TotalAmount DECIMAL(10,2) NOT NULL
        CHECK (TotalAmount >= 0),

    FOREIGN KEY (CustomerID) REFERENCES Customer(CustomerID),
    FOREIGN KEY (RestaurantID) REFERENCES Restaurant(RestaurantID),
    FOREIGN KEY (RiderID) REFERENCES Rider(RiderID),

    CHECK (Status IN ('Placed', 'Preparing', 'Picked Up', 'Delivered', 'Cancelled'))
);

-- 6. OrderItem Table
CREATE TABLE OrderItem (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT,
    ItemID INT,
    Quantity INT CHECK (Quantity > 0),

    FOREIGN KEY (OrderID) REFERENCES [Order](OrderID),
    FOREIGN KEY (ItemID) REFERENCES MenuItem(ItemID),

    UNIQUE (OrderID, ItemID)
);

BULK INSERT dbo.OrderItem
FROM '...\FoodExpress\Database\dummy data\Order.csv' -- file location is changed according to the name of the table with the tables being MenuItem, Restaurant, OrderItem, Order, Rider,Customer
WITH (                                                                      
    FORMAT = 'CSV',
    FIRSTROW = 2,
    FIELDQUOTE = '"',
    FIELDTERMINATOR = ',',
    ROWTERMINATOR = '0x0a',
    CODEPAGE = '65001',
    TABLOCK
);

    SELECT * FROM Customer;
    SELECT * FROM Restaurant;
    SELECT * FROM Rider;
    SELECT * FROM MenuItem;
    SELECT * FROM [Order];
    SELECT * FROM OrderItem;

SET IDENTITY_INSERT MenuItem ON;
INSERT INTO MenuItem (ItemID, RestaurantID, ItemName, Price) VALUES
(31, 1, N'Tandoori Wrap', 180.00),
(32, 2, N'Double Stack Burger', 260.00),
(33, 3, N'Alfredo Pasta', 240.00),
(34, 4, N'Quinoa Power Bowl', 210.00),
(35, 5, N'Chilli Garlic Noodles', 190.00),
(36, 6, N'Grilled Salmon', 320.00),
(37, 7, N'Margherita Pizza', 230.00),
(38, 8, N'Falafel Plate', 175.00),
(39, 9, N'Chicken Tikka Roll', 220.00),
(40, 10, N'Classic Brownie', 120.00);
SET IDENTITY_INSERT MenuItem OFF;

INSERT INTO OrderItem (OrderID, ItemID, Quantity) VALUES
(1, 31, 4),
(1, 1, 4),
(1, 3, 2),
(1, 2, 1),
(2, 25, 1),
(2, 39, 1),
(2, 26, 3),
(2, 27, 3),
(3, 34, 1),
(3, 12, 3),
(3, 11, 1),
(3, 10, 4),
(4, 14, 3),
(4, 13, 4),
(4, 35, 4),
(4, 15, 3),
(5, 36, 3),
(5, 17, 3),
(5, 16, 2),
(5, 18, 1),
(6, 27, 2),
(6, 39, 3),
(6, 26, 1),
(6, 25, 4),
(7, 34, 2),
(7, 12, 4),
(7, 11, 4),
(7, 10, 2),
(8, 36, 3),
(8, 18, 1),
(8, 16, 4),
(8, 17, 2),
(9, 21, 3),
(9, 19, 4),
(9, 20, 2),
(9, 37, 4),
(10, 15, 4),
(10, 35, 2),
(10, 13, 1),
(10, 14, 4),
(11, 25, 3),
(11, 39, 1),
(11, 27, 4),
(11, 26, 4),
(12, 5, 2),
(12, 4, 4),
(12, 32, 3),
(12, 6, 3),
(13, 18, 3),
(13, 17, 3),
(13, 16, 2),
(13, 36, 3),
(14, 32, 4),
(14, 6, 1),
(14, 4, 1),
(14, 5, 4),
(15, 28, 3),
(15, 29, 2),
(15, 40, 3),
(15, 30, 4),
(16, 6, 2),
(16, 4, 3),
(16, 32, 1),
(16, 5, 1),
(17, 12, 1),
(17, 10, 4),
(17, 11, 4),
(17, 34, 2),
(18, 24, 2),
(18, 22, 2),
(18, 23, 3),
(18, 38, 2),
(19, 33, 3),
(19, 9, 2),
(19, 7, 4),
(19, 8, 3),
(20, 6, 4),
(20, 5, 4),
(20, 4, 3),
(20, 32, 2),
(21, 28, 1),
(21, 29, 2),
(21, 40, 2),
(21, 30, 1),
(22, 2, 4),
(22, 1, 1),
(22, 31, 2),
(22, 3, 2),
(23, 40, 1),
(23, 30, 1),
(23, 29, 1),
(23, 28, 4),
(24, 40, 3),
(24, 30, 3),
(24, 28, 1),
(24, 29, 1),
(25, 8, 4),
(25, 33, 4),
(25, 7, 2),
(25, 9, 4),
(26, 9, 1),
(26, 7, 4),
(26, 8, 1),
(26, 33, 1),
(27, 30, 2),
(27, 40, 4),
(27, 28, 3),
(27, 29, 2),
(28, 21, 3),
(28, 37, 4),
(28, 20, 3),
(28, 19, 4),
(29, 16, 1),
(29, 36, 4),
(29, 18, 3),
(29, 17, 3),
(30, 16, 4),
(30, 36, 1),
(30, 18, 1),
(30, 17, 1),
(31, 18, 3),
(31, 16, 3),
(31, 17, 3),
(31, 36, 3),
(32, 39, 1),
(32, 26, 4),
(32, 25, 2),
(32, 27, 1),
(33, 28, 2),
(33, 30, 1),
(33, 40, 3),
(33, 29, 2),
(34, 15, 1),
(34, 35, 1),
(34, 14, 1),
(34, 13, 3),
(35, 38, 1),
(35, 23, 1),
(35, 24, 2),
(35, 22, 1),
(36, 32, 2),
(36, 5, 2),
(36, 4, 4),
(36, 6, 1),
(37, 35, 2),
(37, 14, 3),
(37, 15, 1),
(37, 13, 2),
(38, 25, 2),
(38, 26, 2),
(38, 27, 3),
(38, 39, 4),
(39, 21, 2),
(39, 37, 1),
(39, 19, 2),
(39, 20, 1),
(40, 34, 3),
(40, 12, 2),
(40, 11, 2),
(40, 10, 4),
(41, 29, 3),
(41, 28, 2),
(41, 40, 2),
(41, 30, 4),
(42, 18, 4),
(42, 36, 3),
(42, 16, 2),
(42, 17, 4),
(43, 2, 3),
(43, 3, 4),
(43, 1, 1),
(43, 31, 1),
(44, 17, 3),
(44, 16, 2),
(44, 18, 4),
(44, 36, 1),
(45, 10, 2),
(45, 34, 2),
(45, 11, 2),
(45, 12, 2),
(46, 20, 1),
(46, 37, 4),
(46, 19, 1),
(46, 21, 2),
(47, 37, 4),
(47, 21, 1),
(47, 19, 1),
(47, 20, 4),
(48, 24, 4),
(48, 22, 3),
(48, 23, 4),
(48, 38, 1),
(49, 29, 1),
(49, 30, 4),
(49, 40, 4),
(49, 28, 3),
(50, 38, 4),
(50, 24, 2),
(50, 23, 3),
(50, 22, 4);

-- ============================================
-- adding stored procedures for report methods
-- ============================================

-- Record when an order is delivered
ALTER TABLE [Order]
ADD DeliveredAt DATETIME2 NULL;

-- Record when a rider's status was last updated
ALTER TABLE Rider
ADD StatusUpdatedAt DATETIME2 NULL;

-- Set the timestamp automatically for newly inserted riders
ALTER TABLE Rider
ADD CONSTRAINT DF_Rider_StatusUpdatedAt
DEFAULT SYSDATETIME() FOR StatusUpdatedAt;

-- Get top N selling items
CREATE OR ALTER PROCEDURE GetTopSellingItems
    @TopN INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @TopN <= 0
    BEGIN
        THROW 50001, 'TopN must be greater than zero.', 1;
    END;

    SELECT TOP (@TopN)
        MI.ItemID,
        MI.ItemName,
        SUM(OI.Quantity) AS TotalQuantitySold
    FROM OrderItem OI
    INNER JOIN MenuItem MI
        ON OI.ItemID = MI.ItemID
    GROUP BY
        MI.ItemID,
        MI.ItemName
    ORDER BY
        TotalQuantitySold DESC,
        MI.ItemID;
END;

-- Get top N busiest Restaurants
CREATE OR ALTER PROCEDURE GetBusiestRestaurants
    @TopN INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @TopN <= 0
    BEGIN
        THROW 50002, 'TopN must be greater than zero.', 1;
    END;
    SELECT TOP (@TopN)
        R.RestaurantID,
        R.Name AS RestaurantName,
        COUNT(O.OrderID) AS TotalOrders
    FROM Restaurant R
    INNER JOIN [Order] O
        ON R.RestaurantID = O.RestaurantID
    GROUP BY
        R.RestaurantID,
        R.Name
    ORDER BY
        TotalOrders DESC,
        R.RestaurantID;
END;

-- Get avg delivery time by Restaurant
CREATE OR ALTER PROCEDURE GetAverageDeliveryTimeByRestaurant
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        R.RestaurantID,
        R.Name AS RestaurantName,
        COUNT(O.OrderID) AS DeliveredOrders,
        CAST(
            AVG(
                CAST(
                    DATEDIFF(SECOND, O.OrderDate, O.DeliveredAt)
                    AS DECIMAL(18,2)
                )
            ) / 60.0
            AS DECIMAL(10,2)
        ) AS AverageDeliveryTimeMinutes
    FROM Restaurant R
    INNER JOIN [Order] O
        ON R.RestaurantID = O.RestaurantID
    WHERE
        O.Status = 'Delivered'
        AND O.DeliveredAt IS NOT NULL
        AND O.DeliveredAt >= O.OrderDate
    GROUP BY
        R.RestaurantID,
        R.Name
    ORDER BY
        AverageDeliveryTimeMinutes;
END;

-- Find Idle Riders
CREATE OR ALTER PROCEDURE GetIdleRiders
    @IdleThresholdMinutes INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @IdleThresholdMinutes < 0
    BEGIN
        THROW 50003, 'Idle threshold cannot be negative.', 1;
    END;

    SELECT
        RiderID,
        FirstName,
        LastName,
        VehicleType,
        Status,
        StatusUpdatedAt,
        DATEDIFF(
            MINUTE,
            StatusUpdatedAt,
            SYSDATETIME()
        ) AS IdleMinutes
    FROM Rider
    WHERE
        Status = 'Available'
        AND StatusUpdatedAt IS NOT NULL
        AND StatusUpdatedAt <= DATEADD(
            MINUTE,
            -@IdleThresholdMinutes,
            SYSDATETIME()
        )
    ORDER BY StatusUpdatedAt;
END;

-- Get Revenue by Restaurant
CREATE OR ALTER PROCEDURE GetRevenueByRestaurant
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        R.RestaurantID,
        R.Name AS RestaurantName,
        SUM(O.TotalAmount) AS TotalRevenue
    FROM Restaurant R
    INNER JOIN [Order] O
        ON R.RestaurantID = O.RestaurantID
    GROUP BY
        R.RestaurantID,
        R.Name
    ORDER BY
        TotalRevenue DESC;
END;

-- Get frequent customers
CREATE OR ALTER PROCEDURE GetFrequentCustomers
    @MinOrders INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @MinOrders < 0
    BEGIN
        THROW 50004, 'MinOrders cannot be negative.', 1;
    END;

    SELECT
        C.CustomerID,
        C.FirstName,
        C.LastName,
        C.Phone,
        COUNT(O.OrderID) AS TotalOrders
    FROM Customer C
    INNER JOIN [Order] O
        ON C.CustomerID = O.CustomerID
    GROUP BY
        C.CustomerID,
        C.FirstName,
        C.LastName,
        C.Phone
    HAVING COUNT(O.OrderID) > @MinOrders
    ORDER BY
        TotalOrders DESC;
END;

EXEC GetTopSellingItems @TopN = 5;
EXEC GetBusiestRestaurants @TopN = 5;
EXEC GetAverageDeliveryTimeByRestaurant;
EXEC GetIdleRiders @IdleThresholdMinutes = 30;
EXEC GetRevenueByRestaurant;
EXEC GetFrequentCustomers @MinOrders = 3;


-- ============================================
-- CUSTOMER CRUD OPERATIONS
-- ============================================
-- 1. Add Customer
CREATE OR ALTER PROCEDURE dbo.AddCustomer
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Phone NVARCHAR(20),
    @Address NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Customer (FirstName, LastName, Phone, Address)
    VALUES (@FirstName, @LastName, @Phone, @Address);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CustomerID;
END

-- 2. Get Customer by ID
CREATE OR ALTER PROCEDURE dbo.GetCustomerById
    @CustomerID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CustomerID, FirstName, LastName, Phone, Address
    FROM Customer
    WHERE CustomerID = @CustomerID;
END;

-- 3. Get All Customers
CREATE OR ALTER PROCEDURE dbo.GetAllCustomers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CustomerID, FirstName, LastName, Phone, Address
    FROM Customer
    ORDER BY CustomerID;
END;

-- 4. Update Customer
CREATE OR ALTER PROCEDURE dbo.UpdateCustomer
    @CustomerID INT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Phone NVARCHAR(20),
    @Address NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Customer
    SET FirstName = @FirstName,
        LastName = @LastName,
        Phone = @Phone,
        Address = @Address
    WHERE CustomerID = @CustomerID;

    IF @@ROWCOUNT = 0
        THROW 50010, 'Customer not found.', 1;
END;

-- 5. Delete Customer
CREATE OR ALTER PROCEDURE dbo.DeleteCustomer
    @CustomerID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM Customer WHERE CustomerID = @CustomerID
    )
        THROW 50011, 'Customer not found.', 1;

    DELETE FROM Customer
    WHERE CustomerID = @CustomerID;
END;

-- ===================================================
-- END CUSTOMER CRUD OPERATIONS
-- ===================================================

EXEC sp_help 'dbo.AddCustomer';
EXEC sp_help 'dbo.GetCustomerById';
EXEC sp_help 'dbo.GetAllCustomers';
EXEC sp_help 'dbo.UpdateCustomer';
EXEC sp_help 'dbo.DeleteCustomer';

select * from Customer

-- ===================================================
-- RESTAURANT CRUD OPERATIONS
-- ===================================================

-- 1. Add Restaurant
CREATE OR ALTER PROCEDURE dbo.AddRestaurant
    @Name NVARCHAR(100),
    @Cuisine NVARCHAR(50),
    @City NVARCHAR(50),
    @CapacityPerHour INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Restaurant
        (Name, Cuisine, City, CapacityPerHour)
    VALUES
        (@Name, @Cuisine, @City, @CapacityPerHour);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS RestaurantID;
END;

-- 2. Get Restaurant by ID
CREATE OR ALTER PROCEDURE dbo.GetRestaurantById
    @RestaurantID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT RestaurantID, Name, Cuisine, City, CapacityPerHour
    FROM Restaurant
    WHERE RestaurantID = @RestaurantID;
END;

-- 3. Get All Restaurants
CREATE OR ALTER PROCEDURE dbo.GetAllRestaurants
AS
BEGIN
    SET NOCOUNT ON;

    SELECT RestaurantID, Name, Cuisine, City, CapacityPerHour
    FROM Restaurant
    ORDER BY RestaurantID;
END;

-- 4. Update Restaurant
CREATE OR ALTER PROCEDURE dbo.UpdateRestaurant
    @RestaurantID INT,
    @Name NVARCHAR(100),
    @Cuisine NVARCHAR(50),
    @City NVARCHAR(50),
    @CapacityPerHour INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Restaurant
    SET Name = @Name,
        Cuisine = @Cuisine,
        City = @City,
        CapacityPerHour = @CapacityPerHour
    WHERE RestaurantID = @RestaurantID;

    IF @@ROWCOUNT = 0
        THROW 50012, 'Restaurant not found.', 1;
END;

-- 5. Delete Restaurant
CREATE OR ALTER PROCEDURE dbo.DeleteRestaurant
    @RestaurantID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM Restaurant
        WHERE RestaurantID = @RestaurantID
    )
        THROW 50013, 'Restaurant not found.', 1;

    DELETE FROM Restaurant
    WHERE RestaurantID = @RestaurantID;
END;

-- ================================================
-- END RESTAURANT CRUD OPERATIONS
-- ================================================

EXEC sp_help 'dbo.AddRestaurant';
EXEC sp_help 'dbo.GetRestaurantById';
EXEC sp_help 'dbo.GetAllRestaurants';
EXEC sp_help 'dbo.UpdateRestaurant';
EXEC sp_help 'dbo.DeleteRestaurant';

select*from Restaurant;

-- ================================================
-- MENUITEM CRUD OPERATIONS
-- ================================================

-- 1. Add Menu Item
CREATE OR ALTER PROCEDURE dbo.AddMenuItem
    @RestaurantID INT,
    @ItemName NVARCHAR(100),
    @Price DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO MenuItem (RestaurantID, ItemName, Price)
    VALUES (@RestaurantID, @ItemName, @Price);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS ItemID;
END;

-- 2. Get Menu Item by ID
CREATE OR ALTER PROCEDURE dbo.GetMenuItemById
    @ItemID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ItemID, RestaurantID, ItemName, Price
    FROM MenuItem
    WHERE ItemID = @ItemID;
END;

-- 3. Get All Menu Items
CREATE OR ALTER PROCEDURE dbo.GetAllMenuItems
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ItemID, RestaurantID, ItemName, Price
    FROM MenuItem
    ORDER BY ItemID;
END;

-- 4. Get Menu Items by Restaurant
CREATE OR ALTER PROCEDURE dbo.GetMenuItemsByRestaurant
    @RestaurantID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ItemID, RestaurantID, ItemName, Price
    FROM MenuItem
    WHERE RestaurantID = @RestaurantID
    ORDER BY ItemID;
END;

-- 5. Update Menu Item
CREATE OR ALTER PROCEDURE dbo.UpdateMenuItem
    @ItemID INT,
    @RestaurantID INT,
    @ItemName NVARCHAR(100),
    @Price DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE MenuItem
    SET RestaurantID = @RestaurantID,
        ItemName = @ItemName,
        Price = @Price
    WHERE ItemID = @ItemID;

    IF @@ROWCOUNT = 0
        THROW 50014, 'Menu item not found.', 1;
END;

-- 6. Delete Menu Item
CREATE OR ALTER PROCEDURE dbo.DeleteMenuItem
    @ItemID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM MenuItem WHERE ItemID = @ItemID
    )
        THROW 50015, 'Menu item not found.', 1;

    DELETE FROM MenuItem
    WHERE ItemID = @ItemID;
END;

-- ================================================
-- END MENUITEM CRUD OPERATIONS
-- ================================================

EXEC sp_help 'dbo.AddMenuItem';
EXEC sp_help 'dbo.GetMenuItemById';
EXEC sp_help 'dbo.GetAllMenuItems';
EXEC sp_help 'dbo.GetMenuItemsByRestaurant';
EXEC sp_help 'dbo.UpdateMenuItem';
EXEC sp_help 'dbo.DeleteMenuItem';

select*from MenuItem;

-- ================================================
-- RIDER CRUD OPERATIONS
-- ================================================

-- 1. Add Rider
CREATE OR ALTER PROCEDURE dbo.AddRider
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @VehicleType NVARCHAR(20),
    @Status NVARCHAR(20) = 'Offline'
AS
BEGIN
    SET NOCOUNT ON;

    IF @Status NOT IN ('Available', 'Busy', 'Offline')
        THROW 50020, 'Invalid rider status.', 1;

    INSERT INTO Rider
        (FirstName, LastName, VehicleType, Status, StatusUpdatedAt)
    VALUES
        (@FirstName, @LastName, @VehicleType, @Status, SYSDATETIME());

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS RiderID;
END;

-- 2. Get Rider by ID
CREATE OR ALTER PROCEDURE dbo.GetRiderById
    @RiderID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT RiderID, FirstName, LastName, VehicleType,
           Status, StatusUpdatedAt
    FROM Rider
    WHERE RiderID = @RiderID;
END;

-- 3. Get All Riders
CREATE OR ALTER PROCEDURE dbo.GetAllRiders
AS
BEGIN
    SET NOCOUNT ON;

    SELECT RiderID, FirstName, LastName, VehicleType,
           Status, StatusUpdatedAt
    FROM Rider
    ORDER BY RiderID;
END;

-- 4. Get Available Riders
CREATE OR ALTER PROCEDURE dbo.GetAvailableRiders
AS
BEGIN
    SET NOCOUNT ON;

    SELECT RiderID, FirstName, LastName, VehicleType,
           Status, StatusUpdatedAt
    FROM Rider
    WHERE Status = 'Available'
    ORDER BY StatusUpdatedAt, RiderID;
END;

-- 5. Update Rider
CREATE OR ALTER PROCEDURE dbo.UpdateRider
    @RiderID INT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @VehicleType NVARCHAR(20),
    @Status NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Status NOT IN ('Available', 'Busy', 'Offline')
        THROW 50021, 'Invalid rider status.', 1;

    UPDATE Rider
    SET FirstName = @FirstName,
        LastName = @LastName,
        VehicleType = @VehicleType,
        Status = @Status,
        StatusUpdatedAt = SYSDATETIME()
    WHERE RiderID = @RiderID;

    IF @@ROWCOUNT = 0
        THROW 50022, 'Rider not found.', 1;
END;

-- 6. Delete Rider
CREATE OR ALTER PROCEDURE dbo.DeleteRider
    @RiderID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM Rider WHERE RiderID = @RiderID
    )
        THROW 50023, 'Rider not found.', 1;

    DELETE FROM Rider
    WHERE RiderID = @RiderID;
END;

-- ================================================
-- END RIDER CRUD OPERATIONS
-- ================================================

EXEC sp_help 'dbo.AddRider';
EXEC sp_help 'dbo.GetRiderById';
EXEC sp_help 'dbo.GetAllRiders';
EXEC sp_help 'dbo.GetAvailableRiders';
EXEC sp_help 'dbo.UpdateRider';
EXEC sp_help 'dbo.DeleteRider';

select*from Rider;

--=================================================
--ORDER CRUD OPERATIONS
--=================================================

-- 1. Add Order
CREATE OR ALTER PROCEDURE dbo.AddOrder
    @CustomerID INT,
    @RestaurantID INT,
    @RiderID INT = NULL,
    @Status NVARCHAR(20) = 'Placed',
    @TotalAmount DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Capacity INT;
        DECLARE @CurrentHourStart DATETIME2;
        DECLARE @CurrentHourEnd DATETIME2;
        DECLARE @OrderCount INT;

        -- Lock the restaurant row to prevent simultaneous
        -- orders from exceeding its hourly capacity.
        SELECT @Capacity = CapacityPerHour
        FROM dbo.Restaurant WITH (UPDLOCK, HOLDLOCK)
        WHERE RestaurantID = @RestaurantID;

        IF @Capacity IS NULL
            THROW 50010, 'Restaurant not found.', 1;

        -- Validate customer.
        IF NOT EXISTS (
            SELECT 1
            FROM dbo.Customer
            WHERE CustomerID = @CustomerID
        )
            THROW 50011, 'Customer not found.', 1;

        -- Determine the current clock-hour window.
        SET @CurrentHourStart =
            DATEADD(HOUR, DATEDIFF(HOUR, 0, SYSDATETIME()), 0);

        SET @CurrentHourEnd =
            DATEADD(HOUR, 1, @CurrentHourStart);

        -- Count orders placed during this hour.
        -- Cancelled orders are excluded.
        SELECT @OrderCount = COUNT(*)
        FROM dbo.[Order]
        WHERE RestaurantID = @RestaurantID
          AND OrderDate >= @CurrentHourStart
          AND OrderDate < @CurrentHourEnd
          AND Status <> 'Cancelled';

        IF @OrderCount >= @Capacity
            THROW 50012, 'Restaurant has reached its hourly order capacity.', 1;

        INSERT INTO dbo.[Order]
        (
            CustomerID,
            RestaurantID,
            RiderID,
            Status,
            TotalAmount
        )
        VALUES
        (
            @CustomerID,
            @RestaurantID,
            @RiderID,
            @Status,
            @TotalAmount
        );

        DECLARE @NewOrderID INT = SCOPE_IDENTITY();

        COMMIT TRANSACTION;

        SELECT @NewOrderID AS OrderID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;

-- 2. Get Order by ID
CREATE OR ALTER PROCEDURE dbo.GetOrderById
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        o.OrderID, o.OrderDate, o.Status, o.TotalAmount, o.DeliveredAt,
        c.CustomerID, c.FirstName AS CustomerFirstName,
        c.LastName AS CustomerLastName, c.Phone, c.Address,
        r.RestaurantID, r.Name AS RestaurantName,
        r.Cuisine, r.City, r.CapacityPerHour,
        rd.RiderID, rd.FirstName AS RiderFirstName,
        rd.LastName AS RiderLastName, rd.VehicleType,
        rd.Status AS RiderStatus, rd.StatusUpdatedAt
    FROM [Order] o
    INNER JOIN Customer c ON o.CustomerID = c.CustomerID
    INNER JOIN Restaurant r ON o.RestaurantID = r.RestaurantID
    LEFT JOIN Rider rd ON o.RiderID = rd.RiderID
    WHERE o.OrderID = @OrderID;
END;

-- 3. Get All Orders
CREATE OR ALTER PROCEDURE dbo.GetAllOrders
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        o.OrderID, o.OrderDate, o.Status, o.TotalAmount, o.DeliveredAt,
        c.CustomerID, c.FirstName AS CustomerFirstName,
        c.LastName AS CustomerLastName, c.Phone, c.Address,
        r.RestaurantID, r.Name AS RestaurantName,
        r.Cuisine, r.City, r.CapacityPerHour,
        rd.RiderID, rd.FirstName AS RiderFirstName,
        rd.LastName AS RiderLastName, rd.VehicleType,
        rd.Status AS RiderStatus, rd.StatusUpdatedAt
    FROM [Order] o
    INNER JOIN Customer c ON o.CustomerID = c.CustomerID
    INNER JOIN Restaurant r ON o.RestaurantID = r.RestaurantID
    LEFT JOIN Rider rd ON o.RiderID = rd.RiderID
    ORDER BY o.OrderDate DESC;
END;

-- 4. Update Order
CREATE OR ALTER PROCEDURE dbo.UpdateOrder
    @OrderID INT,
    @CustomerID INT,
    @RestaurantID INT,
    @RiderID INT = NULL,
    @Status NVARCHAR(20),
    @TotalAmount DECIMAL(10,2),
    @DeliveredAt DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [Order]
    SET
        CustomerID = @CustomerID,
        RestaurantID = @RestaurantID,
        RiderID = @RiderID,
        Status = @Status,
        TotalAmount = @TotalAmount,
        DeliveredAt = @DeliveredAt
    WHERE OrderID = @OrderID;

    IF @@ROWCOUNT = 0
        THROW 50001, 'Order not found.', 1;
END;

-- 5. Delete Order
CREATE OR ALTER PROCEDURE dbo.DeleteOrder
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [Order]
    WHERE OrderID = @OrderID;

    IF @@ROWCOUNT = 0
        THROW 50002, 'Order not found.', 1;
END;

-- 6. Get Order Items
CREATE OR ALTER PROCEDURE dbo.GetOrderItemsByOrderId
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        oi.OrderItemID,
        oi.OrderID,
        oi.ItemID,
        oi.Quantity,
        mi.RestaurantID,
        mi.ItemName,
        mi.Price,
        (mi.Price * oi.Quantity) AS Subtotal
    FROM OrderItem oi
    INNER JOIN MenuItem mi ON oi.ItemID = mi.ItemID
    WHERE oi.OrderID = @OrderID;
END;

-- 7. Add Order Item
CREATE OR ALTER PROCEDURE dbo.AddOrderItem
    @OrderID INT,
    @ItemID INT,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Quantity <= 0
        THROW 50003, 'Quantity must be greater than zero.', 1;

    INSERT INTO OrderItem (OrderID, ItemID, Quantity)
    VALUES (@OrderID, @ItemID, @Quantity);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS OrderItemID;
END;

-- 8. Update Order Item
CREATE OR ALTER PROCEDURE dbo.UpdateOrderItem
    @OrderItemID INT,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Quantity <= 0
        THROW 50004, 'Quantity must be greater than zero.', 1;

    UPDATE OrderItem
    SET Quantity = @Quantity
    WHERE OrderItemID = @OrderItemID;

    IF @@ROWCOUNT = 0
        THROW 50005, 'Order item not found.', 1;
END;

-- 9. Delete Order Item
CREATE OR ALTER PROCEDURE dbo.DeleteOrderItem
    @OrderItemID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM OrderItem
    WHERE OrderItemID = @OrderItemID;

    IF @@ROWCOUNT = 0
        THROW 50006, 'Order item not found.', 1;
END;

-- 9. Delete Order Item by Id
CREATE OR ALTER PROCEDURE dbo.DeleteOrderItemsByOrderId
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM OrderItem
    WHERE OrderID = @OrderID;
END;

--===============================================
-- END ORDER CRUD OPERATIONS
--===============================================

SELECT name
FROM sys.procedures
WHERE name IN (
    'AddOrder',
    'GetOrderById',
    'GetAllOrders',
    'UpdateOrder',
    'DeleteOrder',
    'GetOrderItemsByOrderId',
    'AddOrderItem',
    'UpdateOrderItem',
    'DeleteOrderItem'
)
ORDER BY name;

select*from [Order];

--====================================
-- ORDERITEM
--====================================

CREATE OR ALTER PROCEDURE dbo.GetOrderItemById
    @OrderItemID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        oi.OrderItemID,
        oi.OrderID,
        oi.Quantity,
        m.ItemID,
        m.RestaurantID,
        m.ItemName,
        m.Price
    FROM dbo.OrderItem oi
    INNER JOIN dbo.MenuItem m ON oi.ItemID = m.ItemID
    WHERE oi.OrderItemID = @OrderItemID;
END;

CREATE OR ALTER PROCEDURE dbo.GetAllOrderItems
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        oi.OrderItemID,
        oi.OrderID,
        oi.Quantity,
        m.ItemID,
        m.RestaurantID,
        m.ItemName,
        m.Price
    FROM dbo.OrderItem oi
    INNER JOIN dbo.MenuItem m ON oi.ItemID = m.ItemID
    ORDER BY oi.OrderItemID;
END;

CREATE OR ALTER PROCEDURE dbo.AddOrderItem
    @OrderID INT,
    @ItemID INT,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Quantity <= 0
            THROW 50001, 'Quantity must be greater than zero.', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.MenuItem
            WHERE ItemID = @ItemID
        )
            THROW 50002, 'Invalid menu item.', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.[Order]
            WHERE OrderID = @OrderID
        )
            THROW 50003, 'Order not found.', 1;

        INSERT INTO dbo.OrderItem (OrderID, ItemID, Quantity)
        VALUES (@OrderID, @ItemID, @Quantity);

        DECLARE @OrderItemID INT = SCOPE_IDENTITY();

        UPDATE dbo.[Order]
        SET TotalAmount = (
            SELECT COALESCE(SUM(mi.Price * oi.Quantity), 0)
            FROM dbo.OrderItem oi
            INNER JOIN dbo.MenuItem mi ON mi.ItemID = oi.ItemID
            WHERE oi.OrderID = @OrderID
        )
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;

        SELECT @OrderItemID AS OrderItemID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.UpdateOrderItem
    @OrderItemID INT,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Quantity <= 0
            THROW 50004, 'Quantity must be greater than zero.', 1;

        DECLARE @OrderID INT;

        SELECT @OrderID = OrderID
        FROM dbo.OrderItem
        WHERE OrderItemID = @OrderItemID;

        IF @OrderID IS NULL
            THROW 50005, 'Order item not found.', 1;

        UPDATE dbo.OrderItem
        SET Quantity = @Quantity
        WHERE OrderItemID = @OrderItemID;

        UPDATE dbo.[Order]
        SET TotalAmount = (
            SELECT COALESCE(SUM(mi.Price * oi.Quantity), 0)
            FROM dbo.OrderItem oi
            INNER JOIN dbo.MenuItem mi ON mi.ItemID = oi.ItemID
            WHERE oi.OrderID = @OrderID
        )
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.DeleteOrderItem
    @OrderItemID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @OrderID INT;

        SELECT @OrderID = OrderID
        FROM dbo.OrderItem
        WHERE OrderItemID = @OrderItemID;

        IF @OrderID IS NULL
            THROW 50006, 'Order item not found.', 1;

        IF (
            SELECT COUNT(*)
            FROM dbo.OrderItem
            WHERE OrderID = @OrderID
        ) <= 1
            THROW 50007, 'An order must contain at least one item.', 1;

        DELETE FROM dbo.OrderItem
        WHERE OrderItemID = @OrderItemID;

        UPDATE dbo.[Order]
        SET TotalAmount = (
            SELECT COALESCE(SUM(mi.Price * oi.Quantity), 0)
            FROM dbo.OrderItem oi
            INNER JOIN dbo.MenuItem mi ON mi.ItemID = oi.ItemID
            WHERE oi.OrderID = @OrderID
        )
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;

select*from OrderItem where OrderID=54;

CREATE OR ALTER PROCEDURE dbo.AssignRiderToOrder
    @OrderID INT,
    @RiderID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @OrderStatus NVARCHAR(20);
        DECLARE @ExistingRiderID INT;
        DECLARE @RiderStatus NVARCHAR(20);

        -- Lock and validate the order.
        SELECT
            @OrderStatus = Status,
            @ExistingRiderID = RiderID
        FROM dbo.[Order] WITH (UPDLOCK, HOLDLOCK)
        WHERE OrderID = @OrderID;

        IF @OrderStatus IS NULL
            THROW 50020, 'Order not found.', 1;

        IF @OrderStatus <> 'Preparing'
            THROW 50021, 'Only orders being prepared can receive a rider.', 1;

        IF @ExistingRiderID IS NOT NULL
            THROW 50022, 'A rider is already assigned to this order.', 1;

        -- Lock and validate the rider.
        SELECT @RiderStatus = Status
        FROM dbo.Rider WITH (UPDLOCK, HOLDLOCK)
        WHERE RiderID = @RiderID;

        IF @RiderStatus IS NULL
            THROW 50023, 'Rider not found.', 1;

        IF @RiderStatus <> 'Available'
            THROW 50024, 'Rider is not available.', 1;

        -- Assign rider and mark them busy.
        UPDATE dbo.Rider
        SET Status = 'Busy',
            StatusUpdatedAt = SYSDATETIME()
        WHERE RiderID = @RiderID;

        UPDATE dbo.[Order]
        SET RiderID = @RiderID
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;

        SELECT
            @OrderID AS OrderID,
            @RiderID AS RiderID,
            'Busy' AS RiderStatus;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;


SELECT OrderID, RiderID, Status
FROM dbo.[Order]
ORDER BY OrderID DESC;

SELECT RiderID, FirstName, LastName, Status, StatusUpdatedAt
FROM dbo.Rider;


CREATE OR ALTER PROCEDURE dbo.MarkOrderPickedUp
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Status NVARCHAR(20);
        DECLARE @RiderID INT;

        SELECT
            @Status = Status,
            @RiderID = RiderID
        FROM dbo.[Order] WITH (UPDLOCK, HOLDLOCK)
        WHERE OrderID = @OrderID;

        IF @Status IS NULL
            THROW 50030, 'Order not found.', 1;

        IF @Status <> 'Preparing'
            THROW 50031, 'Order must be in Preparing status.', 1;

        IF @RiderID IS NULL
            THROW 50032, 'A rider must be assigned before pickup.', 1;

        UPDATE dbo.[Order]
        SET Status = 'Picked Up'
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;

CREATE OR ALTER PROCEDURE dbo.MarkOrderDelivered
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Status NVARCHAR(20);
        DECLARE @RiderID INT;

        SELECT
            @Status = Status,
            @RiderID = RiderID
        FROM dbo.[Order] WITH (UPDLOCK, HOLDLOCK)
        WHERE OrderID = @OrderID;

        IF @Status IS NULL
            THROW 50033, 'Order not found.', 1;

        IF @Status <> 'Picked Up'
            THROW 50034, 'Only picked-up orders can be delivered.', 1;

        IF @RiderID IS NULL
            THROW 50035, 'No rider is assigned to this order.', 1;

        -- Lock and validate rider.
        DECLARE @RiderStatus NVARCHAR(20);

        SELECT @RiderStatus = Status
        FROM dbo.Rider WITH (UPDLOCK, HOLDLOCK)
        WHERE RiderID = @RiderID;

        IF @RiderStatus IS NULL
            THROW 50036, 'Assigned rider not found.', 1;

        IF @RiderStatus <> 'Busy'
            THROW 50037, 'Assigned rider is not marked Busy.', 1;

        -- Complete order.
        UPDATE dbo.[Order]
        SET Status = 'Delivered',
            DeliveredAt = SYSDATETIME()
        WHERE OrderID = @OrderID;

        -- Release rider.
        UPDATE dbo.Rider
        SET Status = 'Available',
            StatusUpdatedAt = SYSDATETIME()
        WHERE RiderID = @RiderID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;

CREATE OR ALTER PROCEDURE dbo.CancelOrder
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Status NVARCHAR(20);
        DECLARE @RiderID INT;

        -- Lock the order.
        SELECT
            @Status = Status,
            @RiderID = RiderID
        FROM dbo.[Order] WITH (UPDLOCK, HOLDLOCK)
        WHERE OrderID = @OrderID;

        IF @Status IS NULL
            THROW 50040, 'Order not found.', 1;

        IF @Status IN ('Delivered', 'Cancelled')
            THROW 50041, 'This order cannot be cancelled.', 1;

        -- Release the assigned rider, if any.
        IF @RiderID IS NOT NULL
        BEGIN
            DECLARE @RiderStatus NVARCHAR(20);

            SELECT @RiderStatus = Status
            FROM dbo.Rider WITH (UPDLOCK, HOLDLOCK)
            WHERE RiderID = @RiderID;

            IF @RiderStatus IS NULL
                THROW 50042, 'Assigned rider not found.', 1;

            IF @RiderStatus <> 'Busy'
                THROW 50043, 'Assigned rider is not marked Busy.', 1;

            UPDATE dbo.Rider
            SET Status = 'Available',
                StatusUpdatedAt = SYSDATETIME()
            WHERE RiderID = @RiderID;
        END;

        -- Cancel the order.
        UPDATE dbo.[Order]
        SET Status = 'Cancelled'
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;

CREATE TABLE dbo.Payment
(
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,

    OrderID INT NOT NULL,

    Amount DECIMAL(10,2) NOT NULL,

    Status NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Payment_Status DEFAULT 'Pending',

    PaymentDate DATETIME2 NOT NULL
        CONSTRAINT DF_Payment_PaymentDate DEFAULT SYSDATETIME(),

    RefundDate DATETIME2 NULL,

    CONSTRAINT FK_Payment_Order
        FOREIGN KEY (OrderID)
        REFERENCES dbo.[Order](OrderID),

    CONSTRAINT CK_Payment_Amount
        CHECK (Amount >= 0),

    CONSTRAINT CK_Payment_Status
        CHECK (Status IN ('Pending', 'Success', 'Failed', 'Refunded')),

    CONSTRAINT CK_Payment_RefundDate
        CHECK (
            (Status = 'Refunded' AND RefundDate IS NOT NULL)
            OR
            (Status <> 'Refunded' AND RefundDate IS NULL)
        )
);

CREATE INDEX IX_Payment_OrderID
ON dbo.Payment(OrderID);

/* =========================================
   1. CREATE PAYMENT ATTEMPT
   ========================================= */

CREATE OR ALTER PROCEDURE dbo.AddPaymentAttempt
    @OrderID INT,
    @Amount DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @OrderStatus NVARCHAR(20);
        DECLARE @OrderTotal DECIMAL(10,2);

        SELECT
            @OrderStatus = Status,
            @OrderTotal = TotalAmount
        FROM dbo.[Order] WITH (UPDLOCK, HOLDLOCK)
        WHERE OrderID = @OrderID;

        IF @OrderStatus IS NULL
            THROW 50050, 'Order not found.', 1;

        IF @OrderStatus <> 'Placed'
            THROW 50051, 'Payment can only be initiated for placed orders.', 1;

        IF @Amount <> @OrderTotal
            THROW 50052, 'Payment amount does not match order total.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.Payment
            WHERE OrderID = @OrderID
              AND Status IN ('Pending', 'Success', 'Refunded')
        )
            THROW 50053, 'An active or completed payment already exists for this order.', 1;

        INSERT INTO dbo.Payment (OrderID, Amount, Status)
        VALUES (@OrderID, @Amount, 'Pending');

        DECLARE @PaymentID INT = SCOPE_IDENTITY();

        COMMIT TRANSACTION;

        SELECT @PaymentID AS PaymentID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;


/* =========================================
   2. PROCESS PAYMENT RESULT
   ========================================= */

CREATE OR ALTER PROCEDURE dbo.ProcessPayment
    @PaymentID INT,
    @IsSuccessful BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @OrderID INT;
        DECLARE @PaymentStatus NVARCHAR(20);
        DECLARE @OrderStatus NVARCHAR(20);

        SELECT
            @OrderID = OrderID,
            @PaymentStatus = Status
        FROM dbo.Payment WITH (UPDLOCK, HOLDLOCK)
        WHERE PaymentID = @PaymentID;

        IF @OrderID IS NULL
            THROW 50054, 'Payment not found.', 1;

        IF @PaymentStatus <> 'Pending'
            THROW 50055, 'Only pending payments can be processed.', 1;

        SELECT @OrderStatus = Status
        FROM dbo.[Order] WITH (UPDLOCK, HOLDLOCK)
        WHERE OrderID = @OrderID;

        IF @OrderStatus IS NULL
            THROW 50056, 'Associated order not found.', 1;

        IF @OrderStatus <> 'Placed'
            THROW 50057, 'Payment cannot be processed because the order is no longer placed.', 1;

        IF @IsSuccessful = 1
           AND EXISTS (
                SELECT 1
                FROM dbo.Payment
                WHERE OrderID = @OrderID
                  AND Status = 'Success'
                  AND PaymentID <> @PaymentID
           )
            THROW 50058, 'Another successful payment already exists for this order.', 1;

        UPDATE dbo.Payment
        SET Status =
            CASE
                WHEN @IsSuccessful = 1 THEN 'Success'
                ELSE 'Failed'
            END
        WHERE PaymentID = @PaymentID;

        COMMIT TRANSACTION;

        SELECT
            PaymentID,
            OrderID,
            Amount,
            Status,
            PaymentDate,
            RefundDate
        FROM dbo.Payment
        WHERE PaymentID = @PaymentID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;


/* =========================================
   3. REFUND PAYMENT AND CANCEL ORDER
   ========================================= */

CREATE OR ALTER PROCEDURE dbo.RefundPayment
    @PaymentID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @OrderID INT;
        DECLARE @PaymentStatus NVARCHAR(20);
        DECLARE @OrderStatus NVARCHAR(20);

        SELECT
            @OrderID = OrderID,
            @PaymentStatus = Status
        FROM dbo.Payment WITH (UPDLOCK, HOLDLOCK)
        WHERE PaymentID = @PaymentID;

        IF @OrderID IS NULL
            THROW 50059, 'Payment not found.', 1;

        IF @PaymentStatus <> 'Success'
            THROW 50060, 'Only successful payments can be refunded.', 1;

        SELECT @OrderStatus = Status
        FROM dbo.[Order] WITH (UPDLOCK, HOLDLOCK)
        WHERE OrderID = @OrderID;

        IF @OrderStatus IS NULL
            THROW 50061, 'Associated order not found.', 1;

        IF @OrderStatus <> 'Placed'
            THROW 50062, 'Refund is only allowed while the order is placed.', 1;

        -- Refund payment.
        UPDATE dbo.Payment
        SET Status = 'Refunded',
            RefundDate = SYSDATETIME()
        WHERE PaymentID = @PaymentID;

        -- Automatically cancel associated order.
        UPDATE dbo.[Order]
        SET Status = 'Cancelled'
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;

        SELECT
            p.PaymentID,
            p.OrderID,
            p.Amount,
            p.Status AS PaymentStatus,
            p.RefundDate,
            o.Status AS OrderStatus
        FROM dbo.Payment p
        INNER JOIN dbo.[Order] o
            ON o.OrderID = p.OrderID
        WHERE p.PaymentID = @PaymentID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;


/* =========================================
   1. GET PAYMENT BY ID
   ========================================= */

CREATE OR ALTER PROCEDURE dbo.GetPaymentById
    @PaymentID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PaymentID,
        OrderID,
        Amount,
        Status,
        PaymentDate,
        RefundDate
    FROM dbo.Payment
    WHERE PaymentID = @PaymentID;
END;


/* =========================================
   2. GET PAYMENTS BY ORDER ID
   ========================================= */

CREATE OR ALTER PROCEDURE dbo.GetPaymentsByOrderId
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PaymentID,
        OrderID,
        Amount,
        Status,
        PaymentDate,
        RefundDate
    FROM dbo.Payment
    WHERE OrderID = @OrderID
    ORDER BY PaymentDate DESC, PaymentID DESC;
END;


CREATE TABLE dbo.RestaurantPayout
(
    PayoutID INT IDENTITY(1,1) PRIMARY KEY,
    RestaurantID INT NOT NULL,
    WeekStart DATE NOT NULL,
    WeekEnd DATE NOT NULL,
    TotalOrders INT NOT NULL DEFAULT 0,
    GrossRevenue DECIMAL(12,2) NOT NULL DEFAULT 0,
    PayoutAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    PaidAt DATETIME2 NULL,

    CONSTRAINT FK_RestaurantPayout_Restaurant
        FOREIGN KEY (RestaurantID)
        REFERENCES dbo.Restaurant(RestaurantID),

    CONSTRAINT UQ_RestaurantPayout_Period
        UNIQUE (RestaurantID, WeekStart, WeekEnd),

    CONSTRAINT CK_RestaurantPayout_Period
        CHECK (WeekEnd > WeekStart),

    CONSTRAINT CK_RestaurantPayout_Status
        CHECK (Status IN ('Pending', 'Paid')),

    CONSTRAINT CK_RestaurantPayout_Amounts
        CHECK (
            TotalOrders >= 0
            AND GrossRevenue >= 0
            AND PayoutAmount >= 0
            AND GrossRevenue = PayoutAmount
        ),

    CONSTRAINT CK_RestaurantPayout_PaidAt
        CHECK (
            (Status = 'Paid' AND PaidAt IS NOT NULL)
            OR
            (Status = 'Pending' AND PaidAt IS NULL)
        )
);

CREATE TABLE dbo.RestaurantPayoutOrder
(
    PayoutID INT NOT NULL,
    OrderID INT NOT NULL,

    CONSTRAINT PK_RestaurantPayoutOrder
        PRIMARY KEY (PayoutID, OrderID),

    CONSTRAINT UQ_RestaurantPayoutOrder_Order
        UNIQUE (OrderID),

    CONSTRAINT FK_RestaurantPayoutOrder_Payout
        FOREIGN KEY (PayoutID)
        REFERENCES dbo.RestaurantPayout(PayoutID),

    CONSTRAINT FK_RestaurantPayoutOrder_Order
        FOREIGN KEY (OrderID)
        REFERENCES dbo.[Order](OrderID)
);



CREATE OR ALTER PROCEDURE dbo.CreateWeeklyPayout
    @RestaurantID INT,
    @WeekStart DATE,
    @WeekEnd DATE
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @WeekEnd <= @WeekStart
        THROW 50020, 'Invalid payout period.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @PayoutID INT;

        -- Prevent duplicate payout periods.
        IF EXISTS
        (
            SELECT 1
            FROM dbo.RestaurantPayout WITH (UPDLOCK, HOLDLOCK)
            WHERE RestaurantID = @RestaurantID
              AND WeekStart = @WeekStart
              AND WeekEnd = @WeekEnd
        )
            THROW 50021, 'Payout already exists for this period.', 1;

        -- Create the payout record.
        INSERT INTO dbo.RestaurantPayout
            (RestaurantID, WeekStart, WeekEnd)
        VALUES
            (@RestaurantID, @WeekStart, @WeekEnd);

        SET @PayoutID = SCOPE_IDENTITY();

        -- Attach eligible delivered orders.
        INSERT INTO dbo.RestaurantPayoutOrder
            (PayoutID, OrderID)
        SELECT
            @PayoutID,
            o.OrderID
        FROM dbo.[Order] o WITH (UPDLOCK, HOLDLOCK)
        WHERE o.RestaurantID = @RestaurantID
          AND o.Status = 'Delivered'
          AND o.DeliveredAt >= CAST(@WeekStart AS DATETIME2)
          AND o.DeliveredAt < CAST(@WeekEnd AS DATETIME2);

        IF @@ROWCOUNT = 0
            THROW 50022, 'No delivered orders found for this period.', 1;

        -- Calculate the full payout. No commission is deducted.
        UPDATE p
        SET
            TotalOrders = x.TotalOrders,
            GrossRevenue = x.TotalRevenue,
            PayoutAmount = x.TotalRevenue
        FROM dbo.RestaurantPayout p
        CROSS APPLY
        (
            SELECT
                COUNT(*) AS TotalOrders,
                SUM(o.TotalAmount) AS TotalRevenue
            FROM dbo.RestaurantPayoutOrder po
            INNER JOIN dbo.[Order] o
                ON o.OrderID = po.OrderID
            WHERE po.PayoutID = @PayoutID
        ) x
        WHERE p.PayoutID = @PayoutID;

        COMMIT TRANSACTION;

        SELECT *
        FROM dbo.RestaurantPayout
        WHERE PayoutID = @PayoutID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;


CREATE OR ALTER PROCEDURE dbo.MarkRestaurantPayoutPaid
    @PayoutID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.RestaurantPayout
    SET
        Status = 'Paid',
        PaidAt = SYSDATETIME()
    WHERE PayoutID = @PayoutID
      AND Status = 'Pending';

    IF @@ROWCOUNT = 0
        THROW 50023, 'Payout not found or already paid.', 1;

    SELECT *
    FROM dbo.RestaurantPayout
    WHERE PayoutID = @PayoutID;
END;


CREATE OR ALTER PROCEDURE dbo.GetRestaurantPayouts
    @RestaurantID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.PayoutID,
        p.RestaurantID,
        r.Name AS RestaurantName,
        p.WeekStart,
        p.WeekEnd,
        p.TotalOrders,
        p.GrossRevenue,
        p.PayoutAmount,
        p.Status,
        p.CreatedAt,
        p.PaidAt
    FROM dbo.RestaurantPayout p
    INNER JOIN dbo.Restaurant r
        ON r.RestaurantID = p.RestaurantID
    WHERE @RestaurantID IS NULL
       OR p.RestaurantID = @RestaurantID
    ORDER BY p.WeekStart DESC, p.PayoutID DESC;
END;


SELECT name
FROM sys.procedures
WHERE name IN (
    'AddPaymentAttempt',
    'ProcessPayment',
    'RefundPayment',
    'GetPaymentById',
    'GetPaymentsByOrderId'
)
ORDER BY name;

SELECT*FROM dbo.Payment;
select*from [order]
select*from rider
SELECT
    o.OrderID,
    o.Status,
    o.RiderID,
    o.OrderDate,
    o.DeliveredAt,
    r.FirstName,
    r.Status AS RiderStatus
FROM dbo.[Order] o
LEFT JOIN dbo.Rider r
    ON o.RiderID = r.RiderID
ORDER BY o.OrderID DESC;
EXEC dbo.GetAverageDeliveryTimeByRestaurant;
EXEC dbo.CreateWeeklyPayout
    @RestaurantID = 1,
    @WeekStart = '2026-12-01',
    @WeekEnd = '2026-12-08';

EXEC dbo.GetRestaurantPayouts;

select * from customer
update Customer set Phone='9876543299' where CustomerID=1
select*from [order]

-- 1. Add Order Item (Only allowed when Order Status = 'Placed')
CREATE OR ALTER PROCEDURE dbo.AddOrderItem
    @OrderID INT,
    @ItemID INT,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Quantity <= 0
            THROW 50001, 'Quantity must be greater than zero.', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.MenuItem
            WHERE ItemID = @ItemID
        )
            THROW 50002, 'Invalid menu item.', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.[Order]
            WHERE OrderID = @OrderID
        )
            THROW 50003, 'Order not found.', 1;

        INSERT INTO dbo.OrderItem (OrderID, ItemID, Quantity)
        VALUES (@OrderID, @ItemID, @Quantity);

        DECLARE @OrderItemID INT = SCOPE_IDENTITY();

        UPDATE dbo.[Order]
        SET TotalAmount = (
            SELECT COALESCE(SUM(mi.Price * oi.Quantity), 0)
            FROM dbo.OrderItem oi
            INNER JOIN dbo.MenuItem mi ON mi.ItemID = oi.ItemID
            WHERE oi.OrderID = @OrderID
        )
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;

        SELECT @OrderItemID AS OrderItemID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;

-- 2. Update Order Item (Only allowed when Order Status = 'Placed')
CREATE OR ALTER PROCEDURE dbo.UpdateOrderItem
    @OrderItemID INT,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Quantity <= 0
            THROW 50004, 'Quantity must be greater than zero.', 1;

        DECLARE @OrderID INT;

        SELECT @OrderID = OrderID
        FROM dbo.OrderItem
        WHERE OrderItemID = @OrderItemID;

        IF @OrderID IS NULL
            THROW 50005, 'Order item not found.', 1;

        DECLARE @OrderStatus NVARCHAR(20);

        SELECT @OrderStatus = Status
        FROM dbo.[Order] WITH (UPDLOCK, HOLDLOCK)
        WHERE OrderID = @OrderID;

        IF @OrderStatus <> 'Placed'
            THROW 50008, 'Items can only be updated while the order status is Placed.', 1;

        UPDATE dbo.OrderItem
        SET Quantity = @Quantity
        WHERE OrderItemID = @OrderItemID;

        UPDATE dbo.[Order]
        SET TotalAmount = (
            SELECT COALESCE(SUM(mi.Price * oi.Quantity), 0)
            FROM dbo.OrderItem oi
            INNER JOIN dbo.MenuItem mi ON mi.ItemID = oi.ItemID
            WHERE oi.OrderID = @OrderID
        )
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;

-- 3. Delete Order Item (Only allowed when Order Status = 'Placed')
CREATE OR ALTER PROCEDURE dbo.DeleteOrderItem
    @OrderItemID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @OrderID INT;

        SELECT @OrderID = OrderID
        FROM dbo.OrderItem
        WHERE OrderItemID = @OrderItemID;

        IF @OrderID IS NULL
            THROW 50006, 'Order item not found.', 1;

        DECLARE @OrderStatus NVARCHAR(20);

        SELECT @OrderStatus = Status
        FROM dbo.[Order] WITH (UPDLOCK, HOLDLOCK)
        WHERE OrderID = @OrderID;

        IF @OrderStatus <> 'Placed'
            THROW 50008, 'Items can only be deleted while the order status is Placed.', 1;

        IF (
            SELECT COUNT(*)
            FROM dbo.OrderItem
            WHERE OrderID = @OrderID
        ) <= 1
            THROW 50007, 'An order must contain at least one item.', 1;

        DELETE FROM dbo.OrderItem
        WHERE OrderItemID = @OrderItemID;

        UPDATE dbo.[Order]
        SET TotalAmount = (
            SELECT COALESCE(SUM(mi.Price * oi.Quantity), 0)
            FROM dbo.OrderItem oi
            INNER JOIN dbo.MenuItem mi ON mi.ItemID = oi.ItemID
            WHERE oi.OrderID = @OrderID
        )
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;