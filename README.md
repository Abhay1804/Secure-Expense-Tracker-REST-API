Secure Expense Tracker REST API

Overview

Secure Expense Tracker REST API is a backend application built using ASP.NET Core Web API that allows users to securely manage and track their expenses. The API supports user authentication and provides endpoints to create, view, update, and delete expense records.

Features

User registration and login

Secure API using JWT Authentication

Add new expenses

View all expenses

Update expense details

Delete expenses

Swagger API documentation for testing endpoints

Tech Stack

ASP.NET Core Web API

C#

Entity Framework Core

SQL Server

JWT Authentication

Swagger (OpenAPI)

API Endpoints
Authentication

POST /api/auth/register – Register a new user

POST /api/auth/login – Login and receive JWT token

Expenses

GET /api/expenses – Get all expenses

POST /api/expenses – Add a new expense

PUT /api/expenses/{id} – Update an existing expense

DELETE /api/expenses/{id} – Delete an expense

Setup Instructions
1. Clone the repository
git clone https://github.com/yourusername/secure-expense-tracker-api.git
2. Configure the database

Update the SQL Server connection string in:

appsettings.json
3. Run database migrations
dotnet ef database update
4. Run the application
dotnet run
5. Open Swagger
https://localhost:{port}/swagger
