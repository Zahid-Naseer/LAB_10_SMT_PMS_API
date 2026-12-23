# LAB_10_SMT_PMS_API - Product Management System (REST API)

**Student:** Zahid Bin Naseer (25-ST-072), Section B, 3rd Semester Software Engineering Technology
**Course:** Software Modeling Technologies (Lab) - Lab 10
**Teacher:** Sir Umar Hayat

## Objective
Design a Product Management REST API in Visual Studio using ASP.NET Core
Web API, so a client can create, read, update and delete product records
through HTTP requests, and test the endpoints with Swagger.

## Endpoints
| Method | Endpoint | Work | Success response |
|---|---|---|---|
| GET | `/api/Products` | List all products | 200 OK |
| GET | `/api/Products/{id}` | Get one product | 200 OK / 404 Not Found |
| POST | `/api/Products` | Add a new product (JSON body) | 201 Created |
| PUT | `/api/Products/{id}` | Update a product | 204 No Content / 400 / 404 |
| DELETE | `/api/Products/{id}` | Delete a product | 204 No Content / 404 |

## What is inside
- `Models/Product.cs` - Product class with validation.
- `Data/AppDbContext.cs` - EF Core database context (`DbSet<Product> Products`).
- `Controllers/ProductsController.cs` - the five CRUD endpoints above.
- `Program.cs` - registers controllers, `AppDbContext` (SQL Server) and Swagger.

## How to run
1. Check `DefaultConnection` in `appsettings.json` (database `Lab10DB` on
   LocalDB by default; change the server name if yours is different).
2. Create the database table with EF Core migrations, in Package Manager
   Console: `Add-Migration InitialCreate` then `Update-Database`
   (or `dotnet ef migrations add InitialCreate` and
   `dotnet ef database update`).
3. Press F5 in Visual Studio, or run `dotnet run`.
4. Open `/swagger` in the browser. Expand an endpoint, click
   **Try it out**, then **Execute** to test it.
