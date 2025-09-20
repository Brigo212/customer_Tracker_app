# Customer Tracker (ASP.NET Core MVC, C#)

A simple, clean MVC application that tracks customer information with **sorting, filtering, paging**, and full **CRUD**. Built with **ASP.NET Core MVC**, **Entity Framework Core**, **SQL Server**, and **Bootstrap 5**. UI themed to a Western Cape–inspired palette and Ubuntu font.

# Features

- Customers: Name, Address, Telephone, Contact Person Name/Email, VAT Number
- **Validation**: Name & Address required; Email validated if provided
- **List View**: sorting (Name/VAT), filtering (Name/VAT), paging (10 per page)
- **Management View**: add & edit with validation feedback
- **Delete**: with confirmation
- **OOP design**: Controller → Service → Repository → EF Core (DbContext)
- **UI**: Modern table styling, pill buttons, responsive on small screens

# Tech Stack

- .NET 8 / ASP.NET Core MVC
- Entity Framework Core (SQL Server)
- SQL Server / LocalDB
- Bootstrap 5, Ubuntu Google Font

# Architecture & OOP

- **Models**: `Customer`
- **Data**: `AppDbContext` (EF Core)
- **Repositories**: `ICustomerRepository`, `CustomerRepository`
- **Services**: `ICustomerService`, `CustomerService`
- **Controllers**: `CustomersController` (Index + Manage)
- **Views**: `Views/Customers/Index.cshtml`, `Views/Customers/Manage.cshtml`
- **Separation of concerns**:
  - Controller is thin
  - Business logic in Service
  - Data access in Repository
  - EF Core context isolated in Data layer

##Getting Started

## Prerequisites
- Visual Studio 2022 (or newer) with ASP.NET & web workload
- SQL Server or LocalDB (default)
- .NET SDK 8+

## Run Locally (Visual Studio)
1. Open the solution in VS.
2. Ensure the connection string in `appsettings.json` points to your SQL instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CustomerAppDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
