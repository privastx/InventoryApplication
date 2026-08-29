# InventoryApplication

![GIF](https://github.com/nate51315/InventoryApplication/blob/master/InventoryApp.gif)

An inventory management system with a Windows Forms UI and REST API backend. Manage products, categories, customers, orders, sales, and user accounts. Designed to integrate with AI agents via MCP (Model Context Protocol).

## Architecture

```
┌──────────────────┐
│   WinForms UI    │
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│  Inventory.Core  │ ← Shared services & data access
└────────┬─────────┘
         │
    ┌────┴────┐
    ▼         ▼
┌────────┐ ┌──────────┐
│ WinForms│ │  API     │ ← ASP.NET Core 8 (Linux-compatible)
└────────┘ └────┬─────┘
                │
                ▼
           ┌──────────┐
           │ SQL Server│
           └──────────┘
```

The API layer enables future MCP server integration — AI agents query the same services as the desktop app.

## Prerequisites

### For the WinForms application
- .NET 8 SDK
- SQL Server (any edition)

### For the API
- .NET 8 SDK
- SQL Server (any edition)

### Database
- SQL Server database named `InventoryDatabase`
- Run `scripts/scripts.sql` to create tables and stored procedures

## Project Structure

```
InventoryApplication/                         ← Repository root
│
├── InventoryApplication/                     ← Windows Forms desktop app (net8.0-windows)
│   ├── Login.cs                            ← User authentication
│   ├── Dashboard.cs                        ← Main navigation
│   ├── Inventory.cs                        ← Product CRUD
│   ├── Categories.cs                       ← Category CRUD
│   ├── Customers.cs                        ← Customer CRUD
│   ├── CreateOrders.cs                     ← Order creation workflow
│   ├── ManageOrders.cs                     ← Order & sales viewing
│   └── Users.cs                            ← User management
│
├── InventoryApplication.Core/              ← Shared business logic
│   ├── Models/                             ← Domain entities
│   │   ├── Product.cs
│   │   ├── Category.cs
│   │   ├── Customer.cs
│   │   ├── Order.cs
│   │   ├── Sale.cs
│   │   └── User.cs
│   ├── Services/                           ← Business logic layer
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
│   └── Data/                               ← Database access
│       ├── DatabaseContext.cs
│       └── Repository.cs
│
├── InventoryApplication.API/               ← REST API (ASP.NET Core 8)
│   ├── Controllers/
│   │   ├── InventoryController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CustomersController.cs
│   │   ├── OrdersController.cs
│   │   ├── SalesController.cs
│   │   └── UsersController.cs
│   ├── Program.cs                          ← API startup
│   └── appsettings.json                    ← Configuration
│
├── scripts/                                ← Database setup
│   ├── scripts.sql                         ← Table & stored procedure definitions
│   └── Stored Procedures/
│       ├── uspLogin.sql
│       ├── uspAddUser.sql
│       └── uspUpdateUser.sql
│
└── docs/ ← Documentation
    ├── background.md                       ← AI integration concepts
    ├── changes.md                          ← Refactoring plan
    └── checklist.md                        ← Implementation checklist
```

## API Documentation

The API runs on port 5000 by default. Swagger UI is available at `http://localhost:5000/swagger`.

### Inventory Endpoints

| Method | Endpoint              | Description          |
|--------|-----------------------|----------------------|
| GET    | /api/inventory        | List all products    |
| GET    | /api/inventory/{id}   | Get product by ID    |
| GET    | /api/inventory/search?q= | Search products   |
| POST   | /api/inventory        | Create product       |
| PUT    | /api/inventory/{id}   | Update product       |
| DELETE | /api/inventory/{id}   | Delete product       |

### Categories Endpoints

| Method | Endpoint              | Description          |
|--------|-----------------------|----------------------|
| GET    | /api/categories       | List all categories  |
| GET    | /api/categories/{id}  | Get category by ID   |
| POST   | /api/categories       | Create category      |
| PUT    | /api/categories/{id}  | Update category      |
| DELETE | /api/categories/{id}  | Delete category      |

### Customers Endpoints

| Method | Endpoint              | Description          |
|--------|-----------------------|----------------------|
| GET    | /api/customers        | List all customers   |
| GET    | /api/customers/{id}   | Get customer by ID   |
| GET    | /api/customers/search?q= | Search customers  |
| POST   | /api/customers        | Create customer      |
| PUT    | /api/customers/{id}   | Update customer      |
| DELETE | /api/customers/{id}   | Delete customer      |

### Orders Endpoints

| Method | Endpoint              | Description          |
|--------|-----------------------|----------------------|
| GET    | /api/orders           | List all orders      |
| GET    | /api/orders/{id}      | Get order by ID      |
| GET    | /api/orders/{id}/details | Get order line items |
| POST   | /api/orders           | Create order         |

### Sales Endpoints

| Method | Endpoint              | Description          |
|--------|-----------------------|----------------------|
| GET    | /api/sales            | List all sales       |
| GET    | /api/sales/order/{orderId} | Get sales for order |
| GET    | /api/sales/product/{productName} | Get sales for product |
| GET    | /api/sales/history?productId=&days= | Sales history |
| POST   | /api/sales            | Create sales from order |
| POST   | /api/sales/update-quantity | Update product quantity |

### Users Endpoints

| Method | Endpoint              | Description          |
|--------|-----------------------|----------------------|
| GET    | /api/users            | List all users       |
| POST   | /api/users/login      | Authenticate user    |
| POST   | /api/users            | Create user          |
| PUT    | /api/users/{id}       | Update user info     |
| PUT    | /api/users/{id}/password | Update user password |
| DELETE | /api/users/{id}       | Delete user          |

## How to Run

### WinForms Application

1. Open `InventoryApplication.sln` in Visual Studio
2. Update the connection string in `InventoryApplication/appsettings.json`
3. Set `InventoryApplication` as the startup project
4. Run with F5

### API Server (Linux-compatible)

```bash
cd InventoryApplication.API
dotnet restore
dotnet build
dotnet run
```

The API starts at `http://localhost:5000`. Swagger UI is at `http://localhost:5000/swagger`.

### Configuration

Both the WinForms app and API read the connection string from their respective config files:

- **WinForms:** `InventoryApplication/appsettings.json`
- **API:** `InventoryApplication.API/appsettings.json`

Update the `connString` value to point to your SQL Server instance:

```json
"connString": "Server=localhost;Database=InventoryDatabase;User Id=your_username;Password=your_password;TrustServerCertificate=True;"
```

## Database Setup

1. Create a new database named `InventoryDatabase`
2. Run `scripts/scripts.sql` to create all tables
3. Run the stored procedures in `scripts/Stored Procedures/`

### Tables

- **Products** — Product inventory with pricing and quantity
- **Categories** — Product categories
- **Customers** — Customer contact and billing information
- **Orders** — Sales orders linked to customers
- **Sales** — Individual line items within orders
- **Users** — Application user accounts with password hashing

## License

This project is licensed under MIT. See [LICENSE](LICENSE).