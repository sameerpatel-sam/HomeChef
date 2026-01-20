# Home Chef Food Aggregation Platform

A .NET 8 ASP.NET Core Web API solution for a Home Chef Food Aggregation Platform using Clean Architecture.

## ??? Architecture

This solution follows **Clean Architecture** with the following layers:

```
src/
??? Domain/          # Enterprise business rules & entities
??? Application/     # Business logic & use cases
??? Infrastructure/  # External concerns (DB, cache, services)
??? Api/            # Presentation layer (REST endpoints)
```

## ?? Technology Stack

- **.NET 8**
- **ASP.NET Core Web API**
- **Entity Framework Core** (PostgreSQL)
- **Redis** (Caching)
- **JWT Authentication**
- **Swagger/OpenAPI** (API Documentation)
- **Serilog** (Logging)
- **FluentValidation** (Input validation)
- **AutoMapper** (Object mapping)

## ?? Core Features (Planned)

### 1. Authentication & Authorization
- User registration and login
- Roles: CUSTOMER, CHEF
- JWT token generation and validation

### 2. Customer Module
- Browse chefs (online/offline)
- View chef menus
- Add items to cart (single chef per cart rule)
- Place orders
- View order status

### 3. Chef Module
- Chef profile management
- Toggle online/offline status
- Menu item CRUD operations
- Receive and acknowledge orders
- Update order status

### 4. Order Management
- Order lifecycle: PLACED ? PAID ? ACKNOWLEDGED ? IN_PROGRESS ? COMPLETED/CANCELLED
- Valid state transition enforcement
- Soft deletes
- Auditing (CreatedAt, UpdatedAt)

### 5. Payment Module
- Payment abstraction (IPaymentService)
- Mock implementation
- Payment transaction persistence

## ??? Domain Entities

- **User** (Id, Name, Email, PasswordHash, Role)
- **Chef** (Id, UserId, IsOnline)
- **MenuItem** (Id, ChefId, Name, Price, IsAvailable)
- **Cart** (Id, CustomerId, ChefId)
- **CartItem** (Id, CartId, MenuItemId, Quantity)
- **Order** (Id, CustomerId, ChefId, Status, TotalAmount)
- **OrderItem** (Id, OrderId, MenuItemId, Quantity, UnitPrice)
- **Payment** (Id, OrderId, Amount, Status, TransactionRef)

## ?? API Endpoints (Planned)

```
POST   /api/auth/register
POST   /api/auth/login
GET    /api/chefs?status=online
GET    /api/chefs/{chefId}/menu
POST   /api/cart/items
POST   /api/orders
GET    /api/orders/{orderId}
POST   /api/chef/status
POST   /api/chef/orders/{orderId}/acknowledge
POST   /api/payments/initiate
```

## ?? Getting Started

### Prerequisites

- .NET 8 SDK
- PostgreSQL
- Redis (optional for caching)

### Running the Application

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd HomeChef
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the API**
   ```bash
   cd src/Api
   dotnet run
   ```

5. **Access Swagger UI**
   ```
   http://localhost:5180/swagger
   ```

## ?? Configuration

### appsettings.json

```json
{
  "Jwt": {
    "Key": "your-secret-key-change-in-production"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=homechef;Username=postgres;Password=yourpassword"
  },
  "Redis": {
    "Configuration": "localhost:6379"
  }
}
```

## ?? Current Status

### ? Completed
- Solution structure setup (Clean Architecture)
- Domain entities and enums defined
- Base classes for auditing and soft deletes
- API project configuration (JWT, Serilog, Swagger)
- NuGet packages installed

### ?? In Progress / Todo
- [ ] Infrastructure layer implementation (DbContext, repositories)
- [ ] Application layer (DTOs, validators, services, AutoMapper profiles)
- [ ] Controllers implementation
- [ ] EF Core migrations
- [ ] Redis caching integration
- [ ] Error handling middleware
- [ ] Unit tests
- [ ] Integration tests

## ??? Development

### Project Dependencies

```
Api ? Application
Infrastructure ? Application + Domain
Application ? Domain
```

### Build and Test

```bash
# Build the solution
dotnet build

# Run tests (when implemented)
dotnet test

# Create migration (when DbContext is ready)
dotnet ef migrations add InitialCreate -p src/Infrastructure -s src/Api

# Update database
dotnet ef database update -p src/Infrastructure -s src/Api
```

## ?? Notes

- This is a work-in-progress solution
- Domain model is complete
- Infrastructure and Application layers need implementation
- Controllers and endpoints are pending
- Database migrations are not yet created

## ?? Contributing

This is a learning/demo project. Contributions and suggestions are welcome!

## ?? License

MIT License (or specify your license)

---

**Last Updated:** January 2026  
**Status:** Initial Setup Complete - Ready for Implementation Phase
