# Order Management System

ASP.NET Core 8 Web API for a small order-management back end: customers, products with stock, orders with line items, an invoice per order, and order status tracking with role-based access.

## Features

- Customers, products (price and stock) and orders with order items
- Order totals get a discount in `OrderService`: 5% over 100, 10% over 200
- Stock is checked and decremented when an order is created; an order fails if a product is out of stock
- An invoice is created automatically with every order
- Order status: `Pending`, `Processing`, `Shipped`, `Delivered`, `Cancelled`. Admins change the status and the customer gets a status email through `IEmailService`
- JWT authentication with two roles, `Admin` and `Customer`, enforced per endpoint with `[Authorize(Roles = "Admin")]`
- Passwords hashed with BCrypt
- Swagger UI with a Bearer "Authorize" button

## Storage

EF Core with the **InMemory provider** (`OrderManagementDb`). No database server is needed, and all data resets when the app restarts. Repositories and services sit on top of the `DbContext`.

## API

| Area | Method and route | Access |
|---|---|---|
| Users | `POST /api/users/register`, `POST /api/users/login` | public |
| Products | `GET /api/products`, `GET /api/products/{id}` | public |
| Products | `POST /api/products`, `PUT /api/products/{id}` | Admin |
| Orders | `POST /api/orders`, `GET /api/orders/{id}` | signed in |
| Orders | `GET /api/orders`, `PUT /api/orders/{id}/status` | Admin |
| Customers | `POST /api/customers`, `GET /api/customers/{id}/orders` | signed in |
| Customers | `GET /api/customers/{id}` | Admin |
| Invoices | `GET /api/invoices`, `GET /api/invoices/{id}` | Admin |

## Run it locally

Requirements: .NET 8 SDK.

1. `dotnet restore`
2. Check `OrderManagementSystem/appsettings.json`. `Jwt:Key`, `Jwt:Issuer` and `Jwt:Audience` are read at startup; the key committed here is a local development value, so replace it with your own before you deploy anything.
3. `dotnet run --project OrderManagementSystem`, then open `http://localhost:5170` (or `https://localhost:7232`). Swagger is at `/swagger` in Development.
4. Register with `POST /api/users/register`, log in with `POST /api/users/login`, then use the Authorize button in Swagger and paste the token.

## Tests

`OrderManagementSystem.Tests` uses xUnit and Moq. Two tests cover the order service: it throws when a product is out of stock, and it applies the 10% discount for orders over 200.

```
dotnet test
```

## Project structure

```
OrderManagementSystem            the API
  Controllers                    users, products, orders, customers, invoices
  Services                       order and user logic, IEmailService
  Repositories                   repository interfaces and EF implementations
  DTOs                           request and response shapes
  Models                         Customer, Product, Order, OrderItem, Invoice, User, enums
  Data                           OrderManagementDbContext
OrderManagementSystem.Tests      xUnit tests
```

## Notes and limitations

- Email is simulated: `ConsoleEmailService` prints the message to the console instead of sending it.
- Data lives in memory, so it is lost on restart.
- Stock decrements happen in the same `SaveChanges` call as the order; there is no explicit transaction or concurrency handling.

## Author

Mohamed Magdy, .NET full-stack developer. github.com/Imagdy00
