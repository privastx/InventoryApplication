# Inventory Application 

## Overview

An inventory management system with a Windows Forms desktop UI and REST API backend. The application manages products, categories, customers, orders, sales, and user accounts. Designed to integrate with AI agents via MCP (Model Context Protocol).

---

## Goal

Refactor a monolithic WinForms application (with inline SQL queries in forms) into a layered architecture that exposes a clean service/API boundary. This enables:

1. The existing WinForms UI to continue working
2. A new REST API to serve the same business logic
3. Future MCP server integration for AI agents

---

## Target Architecture

```
C# WinForms ──┐
              │
              ▼
        C# Services ──► Database
              ▲
              │
        ASP.NET API
              ▲
              │
        Python MCP (future)
              ▲
              │
          AI Agent (future)
```

---

## Project Structure

```
InventoryApplication/
│
├── InventoryApplication/                 ← Windows Forms desktop app (net8.0-windows)
│   ├── Login.cs                          ← User authentication
│   ├── Dashboard.cs                      ← Main navigation
│   ├── Inventory.cs                      ← Product CRUD
│   ├── Categories.cs                     ← Category CRUD
│   ├── Customers.cs                      ← Customer CRUD
│   ├── CreateOrders.cs                   ← Order creation workflow
│   ├── ManageOrders.cs                   ← Order & sales viewing
│   ├── Users.cs                          ← User management
│   └── appsettings.json                  ← Connection string
│
├── InventoryApplication.Core/            ← Shared business logic (net8.0)
│   ├── Models/                           ← Domain entities / DTOs
│   │   ├── Product.cs
│   │   ├── Category.cs
│   │   ├── Customer.cs
│   │   ├── Order.cs
│   │   ├── Sale.cs
│   │   └── User.cs
│   ├── Services/                         ← Business logic layer
│   │   ├── IInventoryService.cs
│   │   ├── InventoryService.cs
│   │   ├── ICategoryService.cs
│   │   ├── CategoryService.cs
│   │   ├── ICustomerService.cs
│   │   ├── CustomerService.cs
│   │   ├── IOrderService.cs
│   │   ├── OrderService.cs
│   │   ├── ISalesService.cs
│   │   ├── SalesService.cs
│   │   ├── IUserService.cs
│   │   └── UserService.cs
│   └── Data/                             ← Database access
│       ├── DatabaseContext.cs
│       └── Repository.cs
│
├── InventoryApplication.API/             ← REST API (ASP.NET Core 8)
│   ├── Controllers/
│   │   ├── InventoryController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CustomersController.cs
│   │   ├── OrdersController.cs
│   │   ├── SalesController.cs
│   │   └── UsersController.cs
│   ├── Program.cs                        ← API startup, DI, CORS, Swagger
│   └── appsettings.json                  ← Connection string
│
├── scripts/                              ← Database setup
│   ├── scripts.sql                       ← Table definitions
│   └── Stored Procedures/
│       ├── uspLogin.sql
│       ├── uspAddUser.sql
│       └── uspUpdateUser.sql
│
└── docs/
    ├── changes.md                        ← Architecture discussion
    └── checklist.md                      ← Implementation checklist
```

---

## Requirements

### 1. Core Library (`InventoryApplication.Core`)

A shared .NET 8 class library containing:

**Models** — DTOs representing domain entities:
- `Product` (ProductID, ProductName, ProductPrice, ProductQuantity, CategoryName)
- `Category` (CategoryID, CategoryName)
- `Customer` (CustomerID, FirstName, LastName, Phone, Email, City, Address, Balance)
- `Order` (OrderID, CustomerID, OrderDate, TotalAmount)
- `Sale` (SaleID, OrderID, FirstName, ProductName, Quantity, TotalPrice)
- `User` (UserID, LoginName, FirstName, LastName)

**Data Access** — Repository pattern using Dapper:
- `Repository` base class with connection management
- `DatabaseContext` for configuration
- Raw SQL queries (no ORM like Entity Framework)
- Stored procedures (`uspLogin`, `uspAddUser`, `uspUpdateUser`) wrapped in services

**Services** — Async business logic interfaces and implementations:
- `IInventoryService` — CRUD for products
- `ICategoryService` — CRUD for categories
- `ICustomerService` — CRUD for customers
- `IOrderService` — CRUD for orders, order details
- `ISalesService` — Sales queries, bulk insert, quantity updates
- `IUserService` — User CRUD, login, password management

All services must be async/await and injectable via DI.

### 2. WinForms Application (`InventoryApplication`)

A .NET 8 Windows Forms app that:
- Targets `net8.0-windows` with `<UseWindowsForms>true</UseWindowsForms>`
- References `InventoryApplication.Core`
- Uses Core services for all database operations (no inline SQL in forms)
- Keeps UI logic (button clicks, grid binding, validation) in the forms
- Reads connection string from `appsettings.json`

Forms to refactor:
- `Login.cs` → `UserService.LoginAsync()`
- `Inventory.cs` → `InventoryService`, `CategoryService`
- `Categories.cs` → `CategoryService`
- `Customers.cs` → `CustomerService`
- `CreateOrders.cs` → `CustomerService`, `InventoryService`, `OrderService`, `SalesService`
- `ManageOrders.cs` → `OrderService`, `SalesService`
- `Users.cs` → `UserService`

### 3. REST API (`InventoryApplication.API`)

An ASP.NET Core 8 Web API that:
- References `InventoryApplication.Core`
- Registers all services in DI
- Enables Swagger UI in development
- Configures CORS for local development
- Reads connection string from `appsettings.json`

**Controllers and Endpoints:**

| Controller | Method | Endpoint | Description |
|------------|--------|----------|-------------|
| Inventory | GET | `/api/inventory` | List all products |
| Inventory | GET | `/api/inventory/{id}` | Get product by ID |
| Inventory | GET | `/api/inventory/search?q=` | Search products |
| Inventory | POST | `/api/inventory` | Create product |
| Inventory | PUT | `/api/inventory/{id}` | Update product |
| Inventory | DELETE | `/api/inventory/{id}` | Delete product |
| Categories | GET | `/api/categories` | List all categories |
| Categories | GET | `/api/categories/{id}` | Get category by ID |
| Categories | POST | `/api/categories` | Create category |
| Categories | PUT | `/api/categories/{id}` | Update category |
| Categories | DELETE | `/api/categories/{id}` | Delete category |
| Customers | GET | `/api/customers` | List all customers |
| Customers | GET | `/api/customers/{id}` | Get customer by ID |
| Customers | GET | `/api/customers/search?q=` | Search customers |
| Customers | POST | `/api/customers` | Create customer |
| Customers | PUT | `/api/customers/{id}` | Update customer |
| Customers | DELETE | `/api/customers/{id}` | Delete customer |
| Orders | GET | `/api/orders` | List all orders |
| Orders | GET | `/api/orders/{id}` | Get order by ID |
| Orders | GET | `/api/orders/{id}/details` | Get order line items |
| Orders | POST | `/api/orders` | Create order |
| Sales | GET | `/api/sales` | List all sales |
| Sales | GET | `/api/sales/order/{orderId}` | Sales for an order |
| Sales | GET | `/api/sales/product/{productName}` | Sales for a product |
| Sales | GET | `/api/sales/history?productId=&days=` | Sales history |
| Sales | POST | `/api/sales` | Bulk insert sales from order |
| Sales | POST | `/api/sales/update-quantity` | Update product quantity |
| Users | GET | `/api/users` | List all users |
| Users | POST | `/api/users/login` | Authenticate user |
| Users | POST | `/api/users` | Create user |
| Users | PUT | `/api/users/{id}` | Update user info |
| Users | PUT | `/api/users/{id}/password` | Update user password |
| Users | DELETE | `/api/users/{id}` | Delete user |

### 4. Database

SQL Server database named `InventoryDatabase` with tables:
- **Products** — Product inventory with pricing and quantity
- **Categories** — Product categories
- **Customers** — Customer contact and billing information
- **Orders** — Sales orders linked to customers
- **Sales** — Individual line items within orders
- **Users** — Application user accounts with password hashing

Stored procedures:
- `uspLogin` — Authenticate user
- `uspAddUser` — Create user with password hashing
- `uspUpdateUser` — Update user password

---

## What to Avoid

- **Do not** have the MCP server connect directly to the database (duplicates business logic)
- **Do not** automate the WinForms UI (no simulating button clicks)
- **Do not** use Entity Framework — stick with Dapper and raw SQL
- **Do not** leave inline SQL in WinForms forms

---

## Configuration

Connection strings are stored in `appsettings.json` for both the API and WinForms:

```json
"connString": "Server=localhost;Database=InventoryDatabase;User Id=your_username;Password=your_password;TrustServerCertificate=True;"
```

---

## Dependencies

- **Core:** Dapper 2.1.35, Microsoft.Extensions.Configuration.Json 8.0.0, System.Data.SqlClient 4.8.6
- **API:** Swashbuckle.AspNetCore 6.6.2, Microsoft.NET.Sdk.Web
- **WinForms:** Microsoft.NET.Sdk (net8.0-windows, UseWindowsForms)

---

## See Also

- **checklist.md** — Detailed implementation checklist with all completed and pending tasks
- **changes.md** — Full discussion of refactoring options and rationale
