# Inventory & Order Management API

A sample ASP.NET Core Web API built with **C# / .NET 8**, **Entity Framework Core** and
**Microsoft SQL Server (T-SQL)**, demonstrating a small inventory and order-processing
system — the kind of business application I built during 16 years of software
development in Iran, refreshed with current .NET tooling.

## Features
- Product catalogue with unique SKU and stock levels
- Low-stock report endpoint
- Order creation that validates stock and decrements inventory inside a database transaction
- Sales summary reporting (LINQ) plus equivalent hand-written **T-SQL** in [`sql/reporting-queries.sql`](sql/reporting-queries.sql), including a stored procedure
- Swagger UI for exploring the API

## Tech stack
C# · ASP.NET Core Web API · Entity Framework Core · SQL Server / T-SQL · Swagger

## Getting started
1. Install the .NET 8 SDK and SQL Server (or SQL Server Express / LocalDB).
2. Update `ConnectionStrings:DefaultConnection` in `appsettings.json`.
3. Create the database:
   ```
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
4. Run the API:
   ```
   dotnet run
   ```
5. Open `https://localhost:5001/swagger` (port shown in the console) to try the endpoints.

## Example request
```http
POST /api/orders
Content-Type: application/json

{
  "customerId": 1,
  "items": [ { "productId": 1, "quantity": 3 } ]
}
```

## About the author
Nafiseh Najafi — software developer with 16 years of experience in C#/.NET
(.NET Core, WinForms, Web Forms) and SQL Server/T-SQL, plus SAP ERP sales/stock
data and Excel reporting. MSc International Business with Data Analytics
(Ulster University). Based in Birmingham, UK.
