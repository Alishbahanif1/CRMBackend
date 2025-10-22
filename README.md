**CRM Backend — ASP.NET Core
**
This repository contains the backend implementation of a Customer Relationship Management (CRM) application.
It was developed as part of a technical assignment for Greybeard Corporate Solutions. The backend exposes RESTful APIs for managing customer data and interacts with a React-based frontend.

**Overview**

The backend is built using ASP.NET Core and Entity Framework Core, providing a modular and scalable API design.
It supports both PostgreSQL (recommended for production) and SQLite (for lightweight testing).

**Features
**
RESTful APIs for managing customers (Create, Read, Update, Delete)

Database integration with Entity Framework Core

Configurable database provider (PostgreSQL or SQLite)

Error handling and input validation

CORS configuration for frontend integration

Swagger documentation for testing and API reference

Inline comments for clarity and maintainability

**Technologies Used**

.NET 8 / ASP.NET Core Web API

Entity Framework Core

PostgreSQL or SQLite

Swagger (Swashbuckle)

C#

**Project Structure**
CRMBackend/
│
├── Controllers/
│   └── CustomersController.cs       # Handles all customer-related endpoints
│
├── Models/
│   └── Customer.cs                  # Defines the Customer entity
│
├── DTOs/
│   └── CustomerDto.cs               # Data Transfer Object for customer data
│
├── Data/
│   └── ApplicationDbContext.cs      # EF Core DbContext for database operations
│
├── Migrations/                      # Auto-generated migration files
│
├── Program.cs                       # Application entry point and service configuration
├── appsettings.json                 # Application configuration file
└── README.md                        # Project documentation


**Setup and Installation**
**1. Clone the Repository**

git clone https://github.com/Alishbahanif1/CRMBackend.git
cd CRMBackend
**2. Restore Dependencies**
dotnet restore
**Database Configuration****
**PostgreSQL**
**Prerequisites**

PostgreSQL installed and running locally

Default port: 5432

**Update Connection String**

In appsettings.json, set the following connection string:
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=CRM_DB;Username=postgres;Password=your_password"
}
**
Register the Database Context**

Ensure the following configuration exists in Program.cs:
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
**Database Migration and Initialization
**
After configuring the database, run the following commands to create the schema:

dotnet ef migrations add InitialCreate
dotnet ef database update
**Running the Application**
Start the backend server:
dotnet run
