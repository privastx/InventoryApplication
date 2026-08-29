# Refactor Checklist — Option 2: MCP via C# API

## Phase 1: Project Structure

- [] Add `InventoryApplication.Core` class library project (shared services)
- [] Add `InventoryApplication.API` ASP.NET Core Web API project
- [] Update `InventoryApplication.sln` to include new projects
- [] Add project references: API → Core, WinForms → Core
- [] Create folder structure:
  - `InventoryApplication.Core/Services/`
  - `InventoryApplication.Core/Models/` (or use shared DTOs)
  - `InventoryApplication.Core/Data/` (repository/data access)
  - `InventoryApplication.API/Controllers/`
  - `InventoryApplication.API/Program.cs`

## Phase 2: Extract Models / DTOs

- [] Create `Product` model/DTO (ProductID, ProductName, ProductPrice, ProductQuantity, CategoryName)
- [] Create `Category` model/DTO (CategoryID, CategoryName)
- [] Create `Customer` model/DTO (CustomerID, FirstName, LastName, Phone, Email, City, Address, Balance)
- [] Create `Order` model/DTO (OrderID, CustomerID, OrderDate, TotalAmount)
- [] Create `Sale` model/DTO (SaleID, OrderID, FirstName, ProductName, Quantity, TotalPrice)
- [] Create `User` model/DTO (UserID, LoginName, FirstName, LastName)
- [] Create input DTOs for create/update operations (API request records)

## Phase 3: Extract Data Access Layer

- [] Create `Repository` base class for database connections
- [] Extract connection string handling into shared configuration (Core project)
- [] Implement raw SQL / Dapper queries for each table
- [] Keep existing stored procedures (`uspLogin`, `uspAddUser`, `uspUpdateUser`) as-is for now
- [] Create base repository with common CRUD patterns

## Phase 4: Extract Services from WinForms

### InventoryService
- [] `GetProductsAsync()` — SELECT * FROM products
- [] `GetProductsByNameAsync(string search)` — filtered search
- [] `GetProductByIdAsync(int productId)` — single product lookup
- [] `CreateProductAsync(Product product)` — INSERT
- [] `UpdateProductAsync(Product product)` — UPDATE
- [] `DeleteProductAsync(int productId)` — DELETE

### CategoryService
- [] `GetCategoriesAsync()` — SELECT * FROM categories
- [] `GetCategoryByIdAsync(int categoryId)` — single category lookup
- [] `CreateCategoryAsync(Category category)` — INSERT
- [] `UpdateCategoryAsync(Category category)` — UPDATE
- [] `DeleteCategoryAsync(int categoryId)` — DELETE

### CustomerService
- [] `GetCustomersAsync()` — SELECT * FROM customers
- [] `GetCustomersByNameAsync(string search)` — filtered search
- [] `GetCustomerByIdAsync(int customerId)` — single customer lookup
- [] `CreateCustomerAsync(Customer customer)` — INSERT
- [] `UpdateCustomerAsync(Customer customer)` — UPDATE
- [] `DeleteCustomerAsync(int customerId)` — DELETE

### OrderService
- [] `GetOrdersAsync()` — SELECT * FROM orders
- [] `GetOrderByIdAsync(int orderId)` — single order lookup
- [] `CreateOrderAsync(Order order)` — INSERT into orders + return new ID
- [] `GetOrderDetailsAsync(int orderId)` — join orders + sales

### SalesService
- [] `GetSalesAsync()` — SELECT * FROM sales
- [] `GetSalesByOrderIdAsync(int orderId)` — filtered sales
- [] `GetSalesByProductAsync(string productName)` — filtered sales
- [] `CreateSalesFromOrderAsync(int orderId, List<Sale> sales)` — bulk insert
- [] `GetSalesHistoryAsync(int productId, int days)` — date-filtered sales (days defaults to 30)
- [] `UpdateProductQuantityAsync(int productId, int quantity)` — update stock

### UserService
- [] `GetUsersAsync()` — SELECT DISTINCT UserID, LoginName, FirstName, LastName FROM Users
- [] `CreateUserAsync(string login, string password, string firstName, string lastName)` — call uspAddUser
- [] `UpdateUserInfoAsync(int userId, string login, string firstName, string lastName)` — UPDATE Users
- [] `UpdateUserPasswordAsync(int userId, string password)` — call uspUpdateUser
- [] `DeleteUserAsync(int userId)` — DELETE FROM Users
- [] `LoginAsync(string loginName, string password)` — call uspLogin

## Phase 5: Build ASP.NET Core API

### InventoryController
- [] `GET /api/inventory` — list all products
- [] `GET /api/inventory/{id}` — single product
- [] `GET /api/inventory/search?q=` — search products
- [] `POST /api/inventory` — create product
- [] `PUT /api/inventory/{id}` — update product
- [] `DELETE /api/inventory/{id}` — delete product

### CategoriesController
- [] `GET /api/categories` — list all categories
- [] `GET /api/categories/{id}` — single category
- [] `POST /api/categories` — create category
- [] `PUT /api/categories/{id}` — update category
- [] `DELETE /api/categories/{id}` — delete category

### CustomersController
- [] `GET /api/customers` — list all customers
- [] `GET /api/customers/{id}` — single customer
- [] `GET /api/customers/search?q=` — search customers
- [] `POST /api/customers` — create customer
- [] `PUT /api/customers/{id}` — update customer
- [] `DELETE /api/customers/{id}` — delete customer

### OrdersController
- [] `GET /api/orders` — list all orders
- [] `GET /api/orders/{id}` — single order
- [] `POST /api/orders` — create order (returns new OrderID)
- [] `GET /api/orders/{id}/details` — order with line items

### SalesController
- [] `GET /api/sales` — list all sales
- [] `GET /api/sales/order/{orderId}` — sales for an order
- [] `GET /api/sales/product/{productName}` — sales for a product
- [] `GET /api/sales/history?productId=&days=` — sales history (days defaults to 30)
- [] `POST /api/sales` — bulk insert sales from order
- [] `POST /api/sales/update-quantity` — update product quantity

### UsersController
- [] `GET /api/users` — list all users
- [] `POST /api/users/login` — authenticate (call uspLogin)
- [] `POST /api/users` — create user (call uspAddUser)
- [] `PUT /api/users/{id}` — update user info
- [] `PUT /api/users/{id}/password` — update password (call uspUpdateUser)
- [] `DELETE /api/users/{id}` — delete user

### Health / Config
- [] Add health check endpoint (`GET /health`)
- [] Configure CORS for local development
- [] Add API key or JWT auth (optional, for MCP access control)

## Phase 6: Update WinForms to Use Core Services

### General
- [] Move all `SqlConnection` / `SqlCommand` logic out of forms into Core services
- [] Replace inline SQL queries with service method calls
- [] Remove `DataTable` direct database fills — use service return types
- [] Keep form UI logic (button clicks, grid binding, validation) in WinForms

### Forms to Refactor
- [] `Login.cs` — call `UserService.LoginAsync()`
- [] `Inventory.cs` — call `InventoryService`, `CategoryService`
- [] `Categories.cs` — call `CategoryService`
- [] `Customers.cs` — call `CustomerService`
- [] `CreateOrders.cs` — call `CustomerService`, `InventoryService`, `OrderService`, `SalesService`
- [] `ManageOrders.cs` — call `OrderService`, `SalesService`
- [] `Users.cs` — call `UserService`
- [] Add API project to solution build order (API depends on Core, WinForms depends on Core)

## Phase 7: Configuration & Deployment

- [] Move connection string to `appsettings.json` (API and WinForms)
- [] Share connection string via Core project configuration
- [] Add API project to solution build order (API depends on Core, WinForms depends on Core)
- [] Configure Kestrel for API (default with Microsoft.NET.Sdk.Web)
- [] Add launch settings for API (`launchSettings.json`)
- [] Create `ai/mcp/order_tools.py` — `get_orders`, `get_order_details`
- [] Create `ai/mcp/user_tools.py` — `get_users`, `login`
- [] MCP calls API endpoints via HTTP (requests / httpx)
- [] MCP returns structured JSON to AI agent

## Notes

- Database logic has been extracted from forms into Core services
- Stored procedures (`uspLogin`, `uspAddUser`, `uspUpdateUser`) are wrapped in UserService
- Service layer has been built with async/await pattern
- Validation logic is still in forms — consider moving to Core (DTO validation)
- Error handling is minimal (bare `catch` blocks) — add proper exception handling in services