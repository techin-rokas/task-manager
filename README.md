# Task Manager — ASP.NET Core REST API

Task management REST API with JWT authentication, BCrypt password hashing, and role-based access (Admin / User).

---

## Technologies

| Layer | Technology |
|-------|-----------|
| Web API | ASP.NET Core 10 |
| ORM | Entity Framework Core 9 + Pomelo MySQL |
| Authentication | JWT Bearer tokens |
| Passwords | BCrypt.Net-Next (salt + hash) |
| Documentation | Swagger / OpenAPI |

---

## Architecture

```
TaskManager/            ← class library (logic, data)
├── Entities/           ← DB models (User, TaskItem, Category, Project)
├── Data/                ← DbContext + DesignTimeFactory (migrations)
├── Repositories/        ← DB operations (interface + implementation)
└── Services/            ← Business logic (interface + implementation)

TaskManager.API/        ← ASP.NET Core Web API
├── Controllers/         ← HTTP endpoints
├── Program.cs           ← DI registration, JWT, Swagger
└── appsettings.json     ← configuration (DB, JWT secret) — gitignored, not committed

TaskManager.Tests/      ← xUnit + Moq unit tests for the Services layer
```

**Data relationships (one-to-many):**
- `User` → `TaskItem` (one user has many tasks)
- `Category` → `TaskItem` (one category has many tasks)
- `Project` → `TaskItem` (one project has many tasks)

---

## Getting started

### 1. Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Git](https://git-scm.com/) (to clone the repo)
- MySQL server (e.g. XAMPP, MySQL Workbench, Docker)
- EF Core CLI tool (not included in the SDK — required for `dotnet ef ...` commands):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### 2. Start MySQL (Docker)

```bash
docker run -d -p 3306:3306 -e MYSQL_ROOT_PASSWORD=root --name mysql mysql:8
```

Wait ~10 seconds for MySQL to boot up before continuing.

> If you use XAMPP, just start MySQL from the XAMPP Control Panel. You don't need to create the database manually — EF Core will create it automatically.

### 3. Configure secrets

```bash
cp TaskManager.API/appsettings.example.json TaskManager.API/appsettings.json
```

Edit `TaskManager.API/appsettings.json` and fill in your own DB credentials, JWT secret (32+ chars) and admin seed credentials. This file is gitignored and must never be committed.

### 4. Apply migrations

Migrations are already committed to the repo (`TaskManager/Migrations/`) — just apply them to your database:

```bash
dotnet ef database update --project TaskManager --startup-project TaskManager.API
```

> If you change an entity later, generate a new migration with:
> `dotnet ef migrations add <Name> --project TaskManager --startup-project TaskManager.API`

### 5. Run the API

```bash
cd TaskManager.API
dotnet run
```

Open in browser: **http://localhost:5080/swagger**

---

## Usage (Swagger UI)

### Register

`POST /api/auth/register`
```json
{
  "username": "rokas",
  "email": "rokas@example.com",
  "password": "secret123"
}
```

> An admin user is created **automatically** the first time the API runs (after migrations), using the `AdminSeed` section of your `appsettings.json` (username, email, password). Use those credentials to log in as Admin — never commit real credentials to `appsettings.json` or this README.

### Login

`POST /api/auth/login`
```json
{
  "email": "rokas@example.com",
  "password": "secret123"
}
```

You'll get a `token`. In Swagger UI click **Authorize** at the top → enter `Bearer <token>` (must include the word `Bearer` before the token, e.g. `Bearer eyJhbGci...`).

### Create a category (Admin)

`POST /api/categories`
```json
{ "name": "Bug" }
```

### Create a project (Admin)

`POST /api/projects`
```json
{ "name": "Website Redesign", "description": "Revamp the marketing site" }
```

### Add a task (User)

`POST /api/tasks`
```json
{
  "title": "Fix login button alignment",
  "description": "Button overflows on mobile",
  "dueDate": "2026-07-01T00:00:00Z",
  "priority": 3,
  "status": "Todo",
  "categoryId": 1,
  "projectId": 1
}
```

---

## Endpoints

### Auth
| Method | URL | Description |
|--------|-----|-------------|
| POST | `/api/auth/register` | Register (returns 201) |
| POST | `/api/auth/login` | Login → JWT token |

### Tasks
| Method | URL | Role | Description |
|--------|-----|------|-------------|
| GET | `/api/tasks` | Admin | All tasks, all users |
| GET | `/api/tasks/by-user/{userId}` | Admin | Tasks filtered by user ID |
| GET | `/api/tasks/by-user-email/{email}` | Admin | Tasks filtered by user email |
| GET | `/api/tasks/last/by-user/{userId}` | Admin | User's last created/updated task, by ID |
| GET | `/api/tasks/last/by-user-email/{email}` | Admin | User's last created/updated task, by email |
| PUT | `/api/tasks/last/reset/{userId}` | Admin | Clear the user's last-task reference (does not delete the task itself) |
| POST | `/api/tasks` | User | Create a task (own) |
| GET | `/api/tasks/my` | User | List own tasks |
| GET | `/api/tasks/{id}` | User/Admin | View a specific task (own, or any if Admin) |
| PUT | `/api/tasks/{id}` | User | Update own task |
| DELETE | `/api/tasks/{id}` | User/Admin | Delete own task, or any task if Admin |
| GET | `/api/tasks/last` | User | View own last created/updated task |

### Categories / Projects
| Method | URL | Role | Description |
|--------|-----|------|-------------|
| GET | `/api/categories` | User | All categories |
| POST | `/api/categories` | Admin | Create category (201) |
| DELETE | `/api/categories/{id}` | Admin | Delete category (204) |
| GET | `/api/projects` | User | All projects |
| POST | `/api/projects` | Admin | Create project (201) |
| DELETE | `/api/projects/{id}` | Admin | Delete project (204) |

---

## Password hashing

```csharp
// Register — hashed before saving to DB
user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

// Login — verified against the hash, never the original
bool valid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
```

BCrypt automatically generates a **salt** and embeds it in the hash. Only the hash is stored — the original password cannot be recovered.

---

## JWT Authentication

The token is generated in `AuthService.GenerateJwtToken()` with these `Claims`:
- `NameIdentifier` — user ID
- `Email` — email address
- `Role` — `"Admin"` or `"User"`

Token is valid for **8 hours**. The JWT secret is stored in `appsettings.json` → `Jwt:Secret`.

---

## Running unit tests

Business logic (e.g. `TaskItemService`) is covered by unit tests in `TaskManager.Tests`, using **xUnit** + **Moq**. Repositories are mocked, so tests run in isolation without a database or any other external dependency.

```bash
dotnet test
```

This runs every test in the solution (`task-manager-api.slnx`). To run only the test project:

```bash
dotnet test TaskManager.Tests/TaskManager.Tests.csproj
```

---

## HTTP status codes

| Code | Used for |
|------|----------|
| 200 OK | GET requests |
| 201 Created | POST (creation) |
| 204 No Content | PUT, DELETE (no body returned) |
| 400 Bad Request | Validation errors |
| 401 Unauthorized | Missing/invalid JWT token |
| 403 Forbidden | Insufficient permissions (e.g. User editing another user's task) |
| 404 Not Found | Resource not found |
