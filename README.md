# 📌 Task Manager API

A clean and scalable **Task Management System API** built with **ASP.NET Core (.NET 9)** using **Clean Architecture principles**.  
This project provides user authentication, project/task management, and structured layering for maintainability and scalability.

---

## 🚀 Features

- 🔐 Authentication & Authorization (JWT)
- 👤 User registration & login
- 📁 Project management
- ✅ Task CRUD operations
- 📊 Task status tracking (ToDo / In Progress / Done)
- 🧱 Clean Architecture (Domain / Application / Infrastructure / API)
- 🧪 Validation using FluentValidation
- 🗄️ Entity Framework Core with SQL Server
- 📦 Docker
- 📄 Swagger API documentation

---

## 🏗️ Project Structure

```
TaskManager/
│
├── TaskManager.API          # Presentation layer (Controllers)
├── TaskManager.Application  # Business logic (CQRS, DTOs, Services)
├── TaskManager.Domain       # Core entities & enums
├── TaskManager.Infrastructure # Database, Identity, external services
```

---

## ⚙️ Tech Stack

- ASP.NET Core 9
- Entity Framework Core
- SQL Server
- JWT Authentication
- MediatR (CQRS Pattern)
- FluentValidation
- Swagger / OpenAPI
- Docker 

---

## 🧑‍💻 Getting Started

### 1. Clone Repository

```bash
git clone https://github.com/abramfarouk/TaskManager.git
cd TaskManager
```

---

### 2. Configure Database

Update connection string in:

```
TaskManager.API/appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=TaskManagerDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

### 3. Run Migrations

```bash
dotnet ef database update
```

---

### 4. Run Application

```bash
dotnet run --project TaskManager.API
```

---

## 📬 API Endpoints

### Auth

- POST /api/auth/register
- POST /api/auth/login

### Projects

- GET /api/projects
- POST /api/projects
- PUT /api/projects/{id}
- DELETE /api/projects/{id}

### Tasks

- GET /api/tasks
- POST /api/tasks
- PUT /api/tasks/{id}
- DELETE /api/tasks/{id}

---

## 📖 API Documentation

Once running, open:

```
https://localhost:5001/swagger
```

---

## 🐳 Docker 

### Build & Run

```bash
docker-compose up --build
```
---

## 🧠 Architecture Overview

This project follows **Clean Architecture**:

- Domain Layer → Business entities
- Application Layer → Use cases & business rules
- Infrastructure Layer → Database & external services
- API Layer → Controllers & endpoints

---

## 📌 Key Principles

- Separation of Concerns
- Dependency Inversion
- SOLID Principles
- Scalable folder structure
- Maintainable CQRS pattern

---

## 👤 Author

**Abram Farouk**  
GitHub: https://github.com/abramfarouk




