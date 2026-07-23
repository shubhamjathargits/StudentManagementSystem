# Student Management System

A full stack Student Management System built for the **Zest India IT Pvt Ltd** Full Stack Developer technical assignment.

- **Backend:** ASP.NET Core 8 Web API (Layered Architecture, EF Core, JWT Auth, Serilog, Swagger)
- **Frontend:** Angular 17 (Standalone Components)
- **Database:** SQL Server

---

## Features

- Student CRUD — Get All, Add, Update, Delete
- JWT Authentication protecting all Student endpoints
- Global Exception Handling middleware for clean, consistent error responses
- Request logging with Serilog (console + rolling file logs)
- Swagger UI with JWT bearer support for easy API testing
- Layered architecture: Controller → Service → Repository → EF Core → SQL Server
- Simple, clean Angular UI: Login page + Student dashboard (list, add, edit, delete)

---

## Project Structure

```
student-management-system/
├── backend/
│   └── StudentManagementAPI/
│       ├── Controllers/        # AuthController, StudentsController
│       ├── Services/           # Business logic layer
│       ├── Repositories/       # EF Core data access layer
│       ├── Models/             # Entities + DTOs
│       ├── Data/               # AppDbContext
│       ├── Middleware/         # Global exception handling
│       └── Program.cs
│
└── frontend/
    └── student-management-ui/
        └── src/app/
            ├── auth/            # Login, auth service, guard, JWT interceptor
            └── students/        # Student list, add/edit form, student service
```

---

## Backend Setup (ASP.NET Core Web API)

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, or full SQL Server)

### Steps

1. Open a terminal inside `backend/StudentManagementAPI`.
2. Restore the NuGet packages:
   ```bash
   dotnet restore
   ```
3. Update the connection string in `appsettings.json` if needed (defaults to a local `StudentManagementDB` using Windows auth):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=StudentManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
4. Create the initial EF Core migration and database:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   *(If `dotnet ef` isn't installed: `dotnet tool install --global dotnet-ef`)*
5. Run the API:
   ```bash
   dotnet run
   ```
6. The API starts at `http://localhost:5000` and Swagger UI opens automatically at `http://localhost:5000/swagger`.

> The app also calls `db.Database.Migrate()` on startup, so once the initial migration is created, the database schema stays up to date automatically on future runs.

### Demo Login
Use these credentials to log in and receive a JWT (configured in `appsettings.json`):

| Username | Password  |
|----------|-----------|
| admin    | Admin@123 |

### API Endpoints

| Method | Endpoint             | Auth Required | Description          |
|--------|-----------------------|:--------------:|-----------------------|
| POST   | `/api/auth/login`     | No             | Log in, returns JWT   |
| GET    | `/api/students`       | Yes            | Get all students      |
| GET    | `/api/students/{id}`  | Yes            | Get a single student  |
| POST   | `/api/students`       | Yes            | Create a new student  |
| PUT    | `/api/students/{id}`  | Yes            | Update a student      |
| DELETE | `/api/students/{id}`  | Yes            | Delete a student      |

For protected endpoints, add the header: `Authorization: Bearer {token}`

---

## Frontend Setup (Angular)

### Prerequisites
- [Node.js](https://nodejs.org/) (v18 or later) and npm
- Angular CLI: `npm install -g @angular/cli`

### Steps

1. Open a terminal inside `frontend/student-management-ui`.
2. Install dependencies:
   ```bash
   npm install
   ```
3. Make sure the backend API is running at `http://localhost:5000` (the frontend is pre-configured to call this URL).
4. Start the Angular dev server:
   ```bash
   ng serve
   ```
5. Open your browser at `http://localhost:4200` and log in with the demo credentials above.

---

## Tech Stack Summary

| Layer      | Technology                                   |
|------------|-----------------------------------------------|
| Frontend   | Angular 17, TypeScript, HTML/CSS               |
| Backend    | ASP.NET Core 8 Web API, C#                     |
| Database   | SQL Server, Entity Framework Core (Code First) |
| Auth       | JWT Bearer Authentication                      |
| Logging    | Serilog                                        |
| API Docs   | Swagger / OpenAPI                              |

---

## Notes

- This project follows a clean layered architecture (Controller → Service → Repository) to keep concerns separated and the codebase easy to extend.
- A global exception middleware ensures every error returns a consistent JSON shape instead of a raw stack trace.
- The Angular app uses standalone components and a functional HTTP interceptor to automatically attach the JWT to every API call.

---

**Created by Shubham Jathar** &copy; 2026
