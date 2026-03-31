# 🚀 Admin Management API

## Description

A backend RESTful API built with ASP.NET Core for managing products, inventory, and authentication.
This project demonstrates clean architecture, JWT authentication, and scalable API design.

---

## Tech Stack

* **ASP.NET Core Web API**
* **Entity Framework Core**
* **MySQL**
* **JWT Authentication**
* **LINQ**
* **GenAI**

---
---
## AI Integration

This project integrates **Generative AI** at a basic level to support extensible backend functionality.

### 🔧 Implementation Scope

* Configured **tool/function calling** for handling queries
* Integrated AI service into backend via a dedicated service layer
* Enabled structured input/output for controlled AI responses

### 🚀 Future Improvements

* Expand tool set for more dynamic use cases
* Add natural language query parsing
* Implement context-aware responses
* Improve AI-driven data insights

---

##  Architecture

The project follows a layered architecture:

* **Controllers** → Handle HTTP requests
* **Services** → Business logic
* **Repositories** → Data access (EF Core)
* **Models / DTOs** → Data transfer
* **Middleware** → Global exception handling

---

##  Features

### Authentication

* Login with JWT
* Access Token & Refresh Token
* Secure endpoints with authorization

### Product Management

* Create / Update / Delete products
* Get product list with pagination & filtering

### Inventory Management

* Track product quantity
* Update stock

### Dashboard APIs

* Aggregated data for charts
* Filtering & grouping support

---

## Setup & Run

### 1. Clone project

### 2. Configure database

Create your own:

```
appsettings.Development.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;database=your_db;user=root;password=your_password"
  },
  "Jwt": {
    "Key": "your_secret_key",
    "Issuer": "your_app",
    "Audience": "your_app"
  }
}
```

---

### 3. Run migrations

### 4. Run project

```bash
dotnet run
```

##  API Testing
* Postman
* Swagger UI (if enabled)

