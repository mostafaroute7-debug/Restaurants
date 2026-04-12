# 🍽️ Restaurant Management API

A scalable and production-ready RESTful API built using ASP.NET Core (.NET 8), following Clean Architecture principles and modern backend best practices.

---

## 🚀 Overview

This project simulates a real-world restaurant management system, providing APIs for managing users, orders, and system operations with a focus on scalability, maintainability, and performance.

---

## 🧠 Architecture

The project is built using **Clean Architecture**, ensuring separation of concerns and maintainability.

### Layers:
- **Core** → Business logic & domain entities  
- **Application** → Use cases, CQRS, validation  
- **Infrastructure** → Database, external services  
- **API** → Controllers & endpoints  

---

## ⚙️ Key Features

- 🔐 Authentication & Authorization using ASP.NET Core Identity & JWT  
- 🧠 CQRS Pattern (Command Query Responsibility Segregation)  
- 📦 Clean Architecture with clear separation of concerns  
- ✅ Input validation using FluentValidation  
- 📊 Structured Logging & centralized exception handling  
- 🧪 Unit & Integration Testing  
- 🚀 CI/CD pipeline for automated deployment  
- ☁️ Deployment on Microsoft Azure  

---

## 🛠️ Tech Stack

- ASP.NET Core (.NET 8)
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- FluentValidation
- MediatR (for CQRS)
- Logging (Serilog or built-in logging)
- xUnit / NUnit (Testing)
- Azure (Deployment)
- GitHub Actions / CI-CD

---

## 📡 API Endpoints (Examples)

| Method | Endpoint | Description |
|------|--------|------------|
| POST | /api/auth/register | Register new user |
| POST | /api/auth/login | User login |
| GET  | /api/products | Get all products |
| POST | /api/orders | Create new order |

---

## ▶️ Getting Started

### 1. Clone the repository
```bash
git clone https://github.com/mostafaroute7-debug/Restaurants.git
