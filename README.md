# Product Catalog & Ordering API

A production-grade C# Web API built with ASP.NET Core, following Clean Architecture principles.

## 🎯 Features
- **Product Management:** Full CRUD operations for a product catalog.
- **Order Processing:** Atomic placement of orders with multi-product support.
- **Concurrency Protection:** Optimistic locking with automatic retries to prevent overselling of stock.
- **Clean Architecture:** Strict separation of Domain, Application, Infrastructure, and API layers.
- **Quality Assurance:** Comprehensive integration tests covering business edge cases.

## 🛠 Tech Stack
- **Framework:** .NET 10 (Current Environment) / .NET 8 (LTS Compatible)
- **Database:** SQLite (Relational)
- **ORM:** Entity Framework Core
- **Validation:** FluentValidation
- **Mapping:** AutoMapper
- **API Versioning:** Asp.Versioning.Mvc
- **Documentation:** Swagger (Swashbuckle)

## 🚀 Setup Instructions
1. **Prerequisites:** Install the [.NET SDK](https://dotnet.microsoft.com/download).
2. **Build:**
   ```bash
   dotnet build
   ```
3. **Run the API:**
   ```bash
   dotnet run --project src/ProductCatalog.API
   ```
   The API will automatically apply database migrations on startup in Development mode.
4. **Testing:**
   ```bash
   dotnet test
   ```
5. **Swagger UI:** Once running, access the interactive documentation at `http://localhost:<port>/swagger`.

## 🧠 Key Design Decisions & Assumptions
- **Concurrency Strategy:** I used **Optimistic Concurrency** with a `Version` Guid on the `Product` entity. This is highly scalable and ensures that stock updates are atomic.
- **Retry Mechanism:** The `OrderService` implements a retry loop for concurrency conflicts. If a stock update fails because another request changed the stock, the service reloads the data and tries again (up to 10 times) before failing.
- **Domain-Centric Logic:** Stock management logic (adding/removing stock) is encapsulated within the `Product` entity to ensure business rules are always enforced.
- **Unit of Work:** Implemented to ensure that the creation of an `Order` and the decrementing of `Product` stock happen within a single atomic database transaction.
- **API Versioning:** Versioning is implemented via the URL path (`/api/v1/...`) to ensure backward compatibility as the API evolves.

## 📝 Important Notes
- **Environment:** While initially requested for .NET 8, the project currently targets .NET 10 to align with the provided environment's available SDKs and package versions.
- **Error Handling:** A global middleware handles all exceptions, returning standard `RFC 7807 Problem Details` responses.
