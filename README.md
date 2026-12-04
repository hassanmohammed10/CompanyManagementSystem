# Company Management System

ASP.NET Core Web API for managing company departments and employees using **Entity Framework Core (Database First)**, **SQL Server**, **JWT authentication**, and **role-based authorization**.

## Tech Stack

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core (Database First) + SQL Server
- JWT Bearer Authentication
- BCrypt password hashing (`BCrypt.Net-Next`)

## Project Structure

```text
CompanyManagementSystem/
├── Controllers/
│   ├── AuthController.cs
│   ├── DepartmentsController.cs
│   └── EmployeesController.cs
├── DTOs/
│   ├── DepartmentDto.cs
│   ├── DepartmentRequestDto.cs
│   ├── EmployeeDto.cs
│   ├── EmployeeRequestDto.cs
│   ├── LoginRequestDto.cs
│   └── LoginResponseDto.cs
├── Models/
│   ├── CompanyContext.cs
│   ├── Department.cs
│   ├── Employee.cs
│   └── User.cs
├── Database/
│   └── CompanyDB.sql
├── Postman/
│   └── CompanyAPI.postman_collection.json
├── appsettings.json
└── Program.cs
```

## Setup Steps

### 1. Create the Database

Run `Database/CompanyDB.sql` against your local SQL Server instance.

Using SQL Server LocalDB (`sqlcmd`):

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -i "Database\CompanyDB.sql"
```

Or open `Database/CompanyDB.sql` in SQL Server Management Studio (SSMS) and execute it.

### 2. Configure the Connection String

`appsettings.json` is preconfigured for Windows Authentication on `(localdb)\MSSQLLocalDB`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CompanyDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

If you use SQL Server Express or a default SQL Server instance, update `Server=` in `appsettings.json` (for example, `Server=.\\SQLEXPRESS` or `Server=localhost`).

### 3. Configure the JWT Secret in User Secrets

The JWT signing key is stored in .NET User Secrets and is **not** committed to source control. Set a secret key (at least 32 characters) before running the API:

```bash
dotnet user-secrets set "Jwt:Key" "ReplaceWithAStrongSecretKeyAtLeast32CharactersLong!"
```

### 4. Restore, Build, and Run

```bash
dotnet restore
dotnet build
dotnet run
```

By default, the API listens on `http://localhost:5212` (or `https://localhost:7175;http://localhost:5212` with the `https` launch profile).

## Test Users & Roles

`Database/CompanyDB.sql` seeds two users with BCrypt-hashed passwords:

| Username | Password | Role | Permissions |
| --- | --- | --- | --- |
| `admin` | `Admin@123` | `Admin` | Full CRUD on Departments and Employees |
| `user` | `User@123` | `User` | Read-only (`GET` endpoints only) |

## How to Get a JWT

Send a `POST` request to `/api/auth/login`:

```http
POST http://localhost:5212/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin@123"
}
```

Example response (`200 OK`):

```json
{
  "token": "<jwt-token>",
  "id": 1,
  "username": "admin",
  "role": "Admin"
}
```

Include the returned token in the `Authorization` header for protected endpoints:

```http
Authorization: Bearer <jwt-token>
```

## API Endpoints

### Auth
- `POST /api/auth/login` — Authenticate and receive a JWT (unauthenticated).

### Departments (`[Authorize]`)
- `GET /api/departments` — List all departments (`Admin`, `User`)
- `GET /api/departments/{id}` — Get department by ID (`Admin`, `User`)
- `POST /api/departments` — Create a department (`Admin` only)
- `PUT /api/departments/{id}` — Update a department (`Admin` only)
- `DELETE /api/departments/{id}` — Delete a department (`Admin` only; returns `400` if department has employees)

### Employees (`[Authorize]`)
- `GET /api/employees` — List all employees (`Admin`, `User`)
- `GET /api/employees/{id}` — Get employee by ID (`Admin`, `User`)
- `GET /api/employees/department/{departmentId}` — List employees in a department (`Admin`, `User`)
- `POST /api/employees` — Create an employee (`Admin` only)
- `PUT /api/employees/{id}` — Update an employee (`Admin` only)
- `DELETE /api/employees/{id}` — Delete an employee (`Admin` only)

## Postman Collection

Import `Postman/CompanyAPI.postman_collection.json` into Postman to test authentication, role-based authorization (`401` / `403`), full CRUD flows, invalid IDs (`404`), and validation/business-rule errors (`400`).
