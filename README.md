# EmployeeManagementSystem API

A simple ASP.NET Core Web API built with **.NET Core + EF Core + SQL Server** that inserts employee details into a database using a clean layered architecture.

---

## 🚀 Features
- Create Employee API (POST)
- Layered Architecture:
  - Controller → Service → DbContext → SQL Server
- Entity Framework Core (ORM)
- SQL Server Database
- Swagger/OpenAPI for testing APIs

---

## 🧱 Tech Stack
- .NET 9 / .NET Core Web API
- Entity Framework Core
- SQL Server
- VS Code
- Swagger (Swashbuckle)

---

## 📁 Project Structure
EmployeeManagementSystem
│
├── Controllers
│ └── EmployeeController.cs
├── Services
│ ├── IEmployeeService.cs
│ └── EmployeeService.cs
├── Data
│ └── AppDbContext.cs
├── Models
│ └── Employee.cs
├── Program.cs
├── appsettings.json
└── README.md


---

## ⚙️ Prerequisites
Make sure you have installed:

- [.NET SDK](https://dotnet.microsoft.com/download)
- SQL Server
- SQL Server Management Studio (SSMS)
- VS Code

Check installed SDK:
```bash
dotnet --version
🗄️ Database Setup (SQL Server)

Run the following SQL script in SSMS:

CREATE DATABASE EmployeeDB;
GO

USE EmployeeDB;
GO

CREATE TABLE Employee (
    EmployeeId INT PRIMARY KEY,
    EmployeeName NVARCHAR(100),
    Designation NVARCHAR(100),
    Salary DECIMAL(10,2)
);
🔌 Connection String

Update appsettings.json:

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EmployeeDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
📦 Install Required NuGet Packages

Run inside project folder:

dotnet add package Microsoft.EntityFrameworkCore --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 9.0.0
dotnet add package Swashbuckle.AspNetCore --version 7.0.0

▶️ Run the Application
dotnet run

Swagger UI will open at:

https://localhost:xxxx/swagger
📬 API Endpoint
Create Employee

POST /api/employee/create

Request Body
{
  "employeeId": 1,
  "employeeName": "Piyush",
  "designation": "Senior .NET Developer",
  "salary": 90000
}
Response
{
  "employeeId": 1,
  "employeeName": "Piyush",
  "designation": "Senior .NET Developer",
  "salary": 90000
}
🔄 Application Flow
HTTP Request
   ↓
EmployeeController
   ↓
EmployeeService
   ↓
AppDbContext (EF Core)
   ↓
SQL Server Database
