📘 Insurance Policy Purchase API

A Clean Architecture ASP.NET Core Web API that allows users to purchase an insurance policy.
After successful payment:

✅ Payment transaction is recorded

✅ Policy record is created

✅ Email notification is sent to the customer

✅ Swagger UI available for testing

🏗️ Architecture

This project follows Clean Architecture principles:

InsurancePolicySystem
│
├── Insurance.API              → Presentation Layer (Controllers, Swagger)
├── Insurance.Application      → Business Logic Layer (DTOs, Interfaces, Services)
├── Insurance.Domain           → Core Entities
└── Insurance.Infrastructure   → Database, Repository, Email Service
Layer Responsibilities
Layer	Responsibility
Domain	Entities & Core Models
Application	Business Logic & Interfaces
Infrastructure	EF Core, Repositories, Email Implementation
API	Controllers & Dependency Injection
🛠️ Technologies Used

.NET 8

ASP.NET Core Web API

Entity Framework Core (Code First)

SQL Server (SSMS)

Swagger (OpenAPI)

Clean Architecture

C#

🗄️ Database Design
📌 Policy Table
Column	Type
Id	GUID (Primary Key)
UserId	GUID
ProductType	NVARCHAR
Status	NVARCHAR
CreatedOn	DATETIME
📌 PaymentTransaction Table
Column	Type
Id	GUID (Primary Key)
UserId	GUID
InvoiceNo	NVARCHAR
Amount	DECIMAL
Status	NVARCHAR
CreatedOn	DATETIME
🚀 Getting Started
1️⃣ Clone Repository
git clone https://github.com/your-username/InsurancePolicySystem.git
cd InsurancePolicySystem
2️⃣ Configure Database

Open:

Insurance.API/appsettings.json

Update connection string:

"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=InsuranceDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
3️⃣ Run EF Core Migration

Open Package Manager Console in Visual Studio.

Set Default Project → Insurance.Infrastructure

Run:

Add-Migration InitialCreate
Update-Database

Database will be created in SQL Server.

4️⃣ Run the Project

Set Startup Project → Insurance.API

Press:

F5

Swagger UI will open automatically.

🧪 API Testing (Swagger)
📌 Purchase Policy
Endpoint
POST /api/policy/purchase
Request Body
{
  "userId": "11111111-1111-1111-1111-111111111111",
  "productType": "Health Insurance",
  "amount": 500
}
🔄 Business Flow
Client Request
      ↓
Create Payment Transaction
      ↓
If Payment Success
      ↓
Create Policy Record
      ↓
Send Email Notification
      ↓
Return Success Response
📧 Email Notification

Currently implemented as a demo service.

You can replace it with:

SMTP

SendGrid

MailKit

Background Queue

🔐 Future Improvements

JWT Authentication

Real Payment Gateway Integration

Unit of Work Pattern

Transaction Handling

Logging Middleware

Global Exception Handling

Background Email Queue

Fluent Validation

Docker Support

🧠 Clean Architecture Benefits

Separation of concerns

Testable business logic

Easy to extend

Maintainable structure

Infrastructure independent core

📂 Folder Structure Overview
Insurance.API
 ├── Controllers
 ├── Program.cs
 ├── appsettings.json

Insurance.Application
 ├── DTOs
 ├── Interfaces
 ├── Services

Insurance.Domain
 ├── Entities

Insurance.Infrastructure
 ├── Data
 ├── Repositories
 ├── Services
👨‍💻 Author

Developed using:

Visual Studio 2022

SQL Server Management Studio (SSMS)

.NET 8
