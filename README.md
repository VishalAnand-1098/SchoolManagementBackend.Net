# School Management System - Backend API

ASP.NET Core 9 Web API with Clean Architecture, PostgreSQL, JWT authentication, and Entity Framework Core (Code First).

## Tech Stack

- ASP.NET Core 9 Web API
- Entity Framework Core 9 + PostgreSQL
- Repository Pattern + Unit of Work
- AutoMapper, FluentValidation
- JWT + Refresh Token
- Serilog, Swagger

## Project Structure

```
backend/
├── SchoolManagement.sln
└── src/
    ├── SchoolManagement.API/          # Web API, middleware, controllers
    ├── SchoolManagement.Business/     # Services, DTOs, validators, mappings
    ├── SchoolManagement.Repository/   # Generic repository, unit of work
    ├── SchoolManagement.Data/         # DbContext, configurations, migrations
    └── SchoolManagement.Domain/       # Entities, enums, interfaces
```

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/) (local or Docker)

## Setup

1. Update connection string in `src/SchoolManagement.API/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=SchoolManagementDb;Username=postgres;Password=YOUR_PASSWORD"
}
```

2. Apply migrations:

```bash
dotnet ef database update --project src/SchoolManagement.Data --startup-project src/SchoolManagement.API
```

3. Run the API:

```bash
dotnet run --project src/SchoolManagement.API
```

4. Open Swagger: `http://localhost:5070/swagger` (or `https://localhost:7263/swagger` with HTTPS profile)

## Default Super Admin

| Field    | Value                          |
|----------|--------------------------------|
| Email    | superadmin@schoolmanagement.com |
| Password | Admin@123                      |

## API Endpoints (Phase 1 - Auth)

| Method | Endpoint              | Description        |
|--------|-----------------------|--------------------|
| POST   | /api/auth/login       | Login              |
| POST   | /api/auth/register    | Register user (SuperAdmin only) |
| POST   | /api/auth/refresh-token | Refresh JWT      |
| POST   | /api/auth/revoke-token  | Revoke refresh token |
| GET    | /api/auth/me          | Current user profile |

## Separate Repository

This folder is designed to be its own Git repository. Initialize with:

```bash
cd backend
git init
git add .
git commit -m "Initial backend setup - Phase 1"
```
