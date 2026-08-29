# Refactor Checklist — Option 2: MCP via C# API

## Phase 1: Project Structure

- [x] Add `InventoryApplication.Core` class library project (shared services)
- [x] Add `InventoryApplication.API` ASP.NET Core Web API project
- [x] Update `InventoryApplication.sln` to include new projects
- [x] Add project references: API → Core, WinForms → Core
- [x] Create folder structure:
  - `InventoryApplication.Core/Services/`
  - `InventoryApplication.Core/Models/` (or use shared DTOs)
  - `InventoryApplication.Core/Data/` (repository/data access)
  - `InventoryApplication.API/Controllers/`
  - `InventoryApplication.API/Program.cs`

## Phase 2: Extract Models / DTOs

- [x] Create `Product` model/DTO (ProductID, ProductName, ProductPrice, ProductQuantity, CategoryName)
- [x] Create `Category` model/DTO (CategoryID, CategoryName)
- [x] Create `Customer` model/DTO (CustomerID, FirstName, LastName, Phone, Email, City, Address, Balance)
- [x] Create `Order` model/DTO (OrderID, CustomerID, OrderDate, TotalAmount)
- [x] Create `Sale` model/DTO (SaleID, OrderID, FirstName, ProductName, Quantity, TotalPrice)
- [x] Create `User` model/DTO (UserID, LoginName, FirstName, LastName)
- [x] Create input DTOs for create/update operations (API request records)

## Phase 3: Extract Data Access Layer

- [x] Create `Repository` base class for database connections
- [x] Extract connection string handling into shared configuration (Core project)
- [x] Implement raw SQL / Dapper queries for each table
- [x] Keep existing stored procedures (`uspLogin`, `uspAddUser`, `uspUpdateUser`) as-is for now
- [x] Create base repository with common CRUD patterns

## Phase 4: Extract Services from WinForms

### InventoryService
- [x] `GetProductsAsync()` — SELECT * FROM products
- [x] `GetProductsByNameAsync(string search)` — filtered search
- [x] `GetProductByIdAsync(int productId)` — single product lookup
- [x] `CreateProductAsync(Product product)` — INSERT
- [x] `UpdateProductAsync(Product product)` — UPDATE
- [x] `DeleteProductAsync(int productId)` — DELETE

### CategoryService
- [x] `GetCategoriesAsync()` — SELECT * FROM categories
- [x] `GetCategoryByIdAsync(int categoryId)` — single category lookup
- [x] `CreateCategoryAsync(Category category)` — INSERT
- [x] `UpdateCategoryAsync(Category category)` — UPDATE
- [x] `DeleteCategoryAsync(int categoryId)` — DELETE

### CustomerService
- [x] `GetCustomersAsync()` — SELECT * FROM customers
- [x] `GetCustomersByNameAsync(string search)` — filtered search
- [x] `GetCustomerByIdAsync(int customerId)` — single customer lookup
- [x] `CreateCustomerAsync(Customer customer)` — INSERT
- [x] `UpdateCustomerAsync(Customer customer)` — UPDATE
- [x] `DeleteCustomerAsync(int customerId)` — DELETE

### OrderService
- [x] `GetOrdersAsync()` — SELECT * FROM orders
- [x] `GetOrderByIdAsync(int orderId)` — single order lookup
- [x] `CreateOrderAsync(Order order)` — INSERT into orders + return new ID
- [x] `GetOrderDetailsAsync(int orderId)` — join orders + sales

### SalesService
- [x] `GetSalesAsync()` — SELECT * FROM sales
- [x] `GetSalesByOrderIdAsync(int orderId)` — filtered sales
- [x] `GetSalesByProductAsync(string productName)` — filtered sales
- [x] `CreateSalesFromOrderAsync(int orderId, List<Sale> sales)` — bulk insert
- [x] `GetSalesHistoryAsync(int productId, int days)` — date-filtered sales (days defaults to 30)
- [x] `UpdateProductQuantityAsync(int productId, int quantity)` — update stock

### UserService
- [x] `GetUsersAsync()` — SELECT DISTINCT UserID, LoginName, FirstName, LastName FROM Users
- [x] `CreateUserAsync(string login, string password, string firstName, string lastName)` — call uspAddUser
- [x] `UpdateUserInfoAsync(int userId, string login, string firstName, string lastName)` — UPDATE Users
- [x] `UpdateUserPasswordAsync(int userId, string password)` — call uspUpdateUser
- [x] `DeleteUserAsync(int userId)` — DELETE FROM Users
- [x] `LoginAsync(string loginName, string password)` — call uspLogin

## Phase 5: Build ASP.NET Core API

### InventoryController
- [x] `GET /api/inventory` — list all products
- [x] `GET /api/inventory/{id}` — single product
- [x] `GET /api/inventory/search?q=` — search products
- [x] `POST /api/inventory` — create product
- [x] `PUT /api/inventory/{id}` — update product
- [x] `DELETE /api/inventory/{id}` — delete product

### CategoriesController
- [x] `GET /api/categories` — list all categories
- [x] `GET /api/categories/{id}` — single category
- [x] `POST /api/categories` — create category
- [x] `PUT /api/categories/{id}` — update category
- [x] `DELETE /api/categories/{id}` — delete category

### CustomersController
- [x] `GET /api/customers` — list all customers
- [x] `GET /api/customers/{id}` — single customer
- [x] `GET /api/customers/search?q=` — search customers
- [x] `POST /api/customers` — create customer
- [x] `PUT /api/customers/{id}` — update customer
- [x] `DELETE /api/customers/{id}` — delete customer

### OrdersController
- [x] `GET /api/orders` — list all orders
- [x] `GET /api/orders/{id}` — single order
- [x] `POST /api/orders` — create order (returns new OrderID)
- [x] `GET /api/orders/{id}/details` — order with line items

### SalesController
- [x] `GET /api/sales` — list all sales
- [x] `GET /api/sales/order/{orderId}` — sales for an order
- [x] `GET /api/sales/product/{productName}` — sales for a product
- [x] `GET /api/sales/history?productId=&days=` — sales history (days defaults to 30)
- [x] `POST /api/sales` — bulk insert sales from order
- [x] `POST /api/sales/update-quantity` — update product quantity

### UsersController
- [x] `GET /api/users` — list all users
- [x] `POST /api/users/login` — authenticate (call uspLogin)
- [x] `POST /api/users` — create user (call uspAddUser)
- [x] `PUT /api/users/{id}` — update user info
- [x] `PUT /api/users/{id}/password` — update password (call uspUpdateUser)
- [x] `DELETE /api/users/{id}` — delete user

### Health / Config
- [ ] Add health check endpoint (`GET /health`)
- [x] Configure CORS for local development
- [ ] Add API key or JWT auth (optional, for MCP access control)

## Phase 6: Update WinForms to Use Core Services

### General
- [x] Move all `SqlConnection` / `SqlCommand` logic out of forms into Core services
- [x] Replace inline SQL queries with service method calls
- [x] Remove `DataTable` direct database fills — use service return types
- [x] Keep form UI logic (button clicks, grid binding, validation) in WinForms

### Forms to Refactor
- [x] `Login.cs` — call `UserService.LoginAsync()`
- [x] `Inventory.cs` — call `InventoryService`, `CategoryService`
- [x] `Categories.cs` — call `CategoryService`
- [x] `Customers.cs` — call `CustomerService`
- [x] `CreateOrders.cs` — call `CustomerService`, `InventoryService`, `OrderService`, `SalesService`
- [x] `ManageOrders.cs` — call `OrderService`, `SalesService`
- [x] `Users.cs` — call `UserService`
- [x] Add API project to solution build order (API depends on Core, WinForms depends on Core)

## Phase 7: Configuration & Deployment

- [x] Move connection string to `appsettings.json` (API and WinForms)
- [x] Share connection string via Core project configuration
- [x] Add API project to solution build order (API depends on Core, WinForms depends on Core)
- [x] Configure Kestrel for API (default with Microsoft.NET.Sdk.Web)
- [x] Add launch settings for API (`launchSettings.json`)
- [ ] Create `ai/mcp/order_tools.py` — `get_orders`, `get_order_details`
- [ ] Create `ai/mcp/user_tools.py` — `get_users`, `login`
- [ ] MCP calls API endpoints via HTTP (requests / httpx)
- [ ] MCP returns structured JSON to AI agent

## Notes

- Database logic has been extracted from forms into Core services
- Stored procedures (`uspLogin`, `uspAddUser`, `uspUpdateUser`) are wrapped in UserService
- Service layer has been built with async/await pattern
- Validation logic is still in forms — consider moving to Core (DTO validation)
- Error handling is minimal (bare `catch` blocks) — add proper exception handling in services