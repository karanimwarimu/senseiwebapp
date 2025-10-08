# ASP.NET User Profile Web App

A simple ASP.NET Core web application that supports **user registration, sign in, edit profile, and user management**.  
User data and profile images are stored in a **SQL Server** database container.

---

## 🧱 Features
- User registration and authentication
- Profile editing with image upload
- Admin view to edit users
- SQL Server integration using Entity Framework Core
- Docker containerized for easy deployment

---

## 🐳 Docker Setup

### 1. Build and Run Locally
```bash
docker-compose up --build

```
This will start:

webapp: ASP.NET Core application

sqldb: SQL Server instance with initialized database

Access at:
➡️ http://localhost:8080
