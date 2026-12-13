# FoodExpress — Food Delivery Platform (Console Application)

**FoodExpress** is a layered, menu-driven C# (.NET 10) console application built for **Urban Bite Technologies** to automate restaurant order routing, rider dispatch, delivery SLA monitoring, analytics reporting, and weekly restaurant payouts backed by SQL Server and ADO.NET.

---

## Table of Contents
1. [Key Functionalities](#key-functionalities)
2. [Technology Stack](#technology-stack)
3. [Project Structure](#project-structure)
4. [Database Setup (`FoodExpressDB`)](#database-setup-foodexpressdb)
5. [Application Configuration](#application-configuration)
6. [How to Build & Run](#how-to-build--run)
7. [Running Unit Tests](#running-unit-tests)

---

## Key Functionalities

* **Entity & Domain Modeling (OOP):** Encapsulated domain entities (`Person`, `Customer`, `Rider`, `Restaurant`, `MenuItem`, `Order`, `OrderItem`, `Payment`) demonstrating inheritance, composition, business validation rules, and runtime polymorphism (`Person.GetRoleSummary()`).
* **Full CRUD & Transactional Persistence:** Parameterised ADO.NET queries across 6 core service interfaces (`ICustomerService`, `IRestaurantService`, `IMenuItemService`, `IRiderService`, `IOrderService`, `IOrderItemService`) plus `IPaymentService` and `DatabaseContext`.
* **Automated Order Lifecycle & SLA Monitoring:** Enforces restaurant hourly capacity limits, payment verification before order acceptance, rider availability checks, and a configurable **60-minute delivery SLA window** (`DeliveryTimeoutException`).
* **Analytics & Weekly Payout Reporting (`ReportGenerator`):** LINQ-powered operational analytics including top-selling menu items, busiest restaurants, average delivery durations, idle riders, restaurant revenue, frequent customers, and auditable weekly restaurant payouts.
* **Asynchronous Concurrency Scenarios (`ConcurrencyModule`):** Runs independent I/O-bound workflows concurrently using `Task.WhenAll` and `SemaphoreSlim` worker pools with before/after execution timestamps:
  1. Parallel Rider Matching
  2. Multi-Restaurant Order Fan-Out
  3. Delivery ETA Recalculation
  4. Restaurant Live Dashboard Load
* **Custom Exception Hierarchy:** 7 domain-specific exceptions (`EmptyOrderException`, `RestaurantAtCapacityException`, `RiderUnavailableException`, `InvalidMenuItemException`, `OrderNotFoundException`, `PaymentDeclinedException`, `DeliveryTimeoutException`) thrown by entities/services and handled cleanly in the console layer.

---

## Technology Stack

| Layer / Requirement | Technology |
| :--- | :--- |
| **Language & Runtime** | C# 13 / .NET 10 (LTS) |
| **Database** | Microsoft SQL Server (`FoodExpressDB`) |
| **Data Access** | ADO.NET (`Microsoft.Data.SqlClient`) |
| **Configuration** | `Microsoft.Extensions.Configuration.Json` (`appsettings.json`) |
| **Unit Testing & Mocking** | NUnit 4 & Moq |

---

## Project Structure

```text
FoodExpress/
├── FoodExpress.slnx
├── README.md
├── Database/
|   ├── dummy data                  # Sample data in .csv format
│   ├── schema.sql                  # DDL tables, constraints, stored procedures & seed data
│   └── ER_Diagram.png              # Entity-Relationship diagram for FoodExpressDB
├── FoodExpress/                    # Main Console Application
│   ├── Program.cs                  # Application entry point
│   ├── appsettings.json            # SQL Server connection string configuration
│   ├── Entity/                     # Domain models (no DB access code)
│   │   ├── Person.cs               # Abstract base class
│   │   ├── Customer.cs
│   │   ├── Rider.cs
│   │   ├── Restaurant.cs
│   │   ├── MenuItem.cs
│   │   ├── Order.cs
│   │   ├── OrderItem.cs
│   │   └── Payment.cs
│   ├── Dao/                        # Service interfaces
│   │   ├── ICustomerService.cs
│   │   ├── IRestaurantService.cs
│   │   ├── IMenuItemService.cs
│   │   ├── IRiderService.cs
│   │   ├── IOrderService.cs
│   │   ├── IOrderItemService.cs
│   │   └── IPaymentService.cs
│   ├── DaoImpl/                    # ADO.NET service implementations
│   │   ├── CustomerService.cs
│   │   ├── RestaurantService.cs
│   │   ├── MenuItemService.cs
│   │   ├── RiderService.cs
│   │   ├── OrderService.cs
│   │   ├── OrderItemService.cs
│   │   └── PaymentService.cs
│   ├── Exceptions/                 # Custom domain exceptions
│   │   ├── EmptyOrderException.cs
│   │   ├── RestaurantAtCapacityException.cs
│   │   ├── RiderUnavailableException.cs
│   │   ├── InvalidMenuItemException.cs
│   │   ├── OrderNotFoundException.cs
│   │   ├── PaymentDeclinedException.cs
│   │   └── DeliveryTimeoutException.cs
│   ├── Reports/                    # LINQ analytics & payout reporting
│   │   └── ReportGenerator.cs
│   ├── Util/                       # Database & configuration utilities
│   │   ├── PropertyUtil.cs         # Reads connection string from appsettings.json
│   │   ├── DBConnection.cs         # Creates SqlConnection instances
│   │   └── DatabaseContext.cs      # Aggregates service dependencies
│   └── Main/                       # Menu-driven console modules
│       ├── MainModule.cs
│       ├── CustomerModule.cs
│       ├── RestaurantModule.cs
│       ├── MenuItemModule.cs
│       ├── RiderModule.cs
│       ├── OrderModule.cs
│       ├── OrderItemModule.cs
│       ├── DomainModule.cs
│       ├── ReportModule.cs
│       └── ConcurrencyModule.cs
└── FoodExpress.Tests/              # NUnit Test Suite (28 test cases)
    └── FoodExpressTestCases.cs     
```

---

## Database Setup (`FoodExpressDB`)

1. Open **SQL Server Management Studio (SSMS)** or **Azure Data Studio** and connect to your local SQL Server instance.
2. Open `Database/schema.sql` and execute the script to:
   * Create the `FoodExpressDB` database.
   * Create all normalized tables (`Customer`, `Restaurant`, `MenuItem`, `Rider`, `[Order]`, `OrderItem`, `Payment`) with primary keys, foreign keys, `CHECK` constraints, and `DEFAULT` values.
   * Create supporting stored procedures and insert sample records across all tables (including 200+ `OrderItem` rows).

---

## Application Configuration

Update `FoodExpress/appsettings.json` with your SQL Server connection details (no credentials are hardcoded in C# source files):

```json
{
  "ConnectionStrings": {
    "FoodExpressDB": "Server=localhost;Database=FoodExpressDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> **Note:** If you use SQL Server Authentication instead of Windows Authentication, replace `Trusted_Connection=True;` with `User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;`. `PropertyUtil.GetPropertyString()` reads this file at runtime and supplies the connection string to `DBConnection.GetConnection()`.

---

## How to Build & Run

1. **Clone or extract the repository** and navigate to the solution root

2. **Restore packages and build the solution:**
   ```bash
   dotnet build
   ```

3. **Run the console application:**
   ```bash
   dotnet run --project FoodExpress
   ```

---

## Running Unit Tests

The `FoodExpress.Tests` project includes **28 NUnit test cases** covering `TC01` through `TC10` (custom exception validation, boundary conditions, edge cases on empty collections, and mocked DAO verification with `Moq`):

```bash
dotnet test
```

Expected output:
```text
Test summary: total: 28, failed: 0, succeeded: 28, skipped: 0