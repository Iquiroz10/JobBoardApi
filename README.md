# JobBoard API

A production-ready RESTful API for a job board platform, built with **ASP.NET Core 8**, clean layered architecture, JWT authentication, and structured error handling.

This project represents my first end-to-end system design — built to complement 13 years of professional .NET experience in enterprise environments, where my work has focused on L3 support, production deployments, SQL, and maintaining and evolving large existing codebases.

---

## What This Project Does

JobBoard API allows companies to post job listings and candidates to apply, with full role-based access control, input validation, and consistent error handling throughout.

**Core workflows:**
- Employers register, authenticate, and manage job listings
- Candidates register, browse open positions, and submit applications
- All protected routes require a valid JWT token with role claims
- Application status tracked through its full lifecycle (`Pending` → `Reviewed` → `Accepted` / `Rejected`)

---

## Architecture

The project follows a **4-layer clean architecture** pattern, enforcing strict separation of concerns:

```
JobBoard.Domain          → Entities, enums, core business rules (no framework dependencies)
JobBoard.Application     → Interfaces, DTOs, service contracts
JobBoard.Infrastructure  → EF Core, AuthService, JobService, AppDbContext
JobBoard.API             → Controllers, middleware, Program.cs, validators
```

The domain layer has zero dependencies on any framework or infrastructure — business logic is fully isolated and independently testable.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 |
| ORM | Entity Framework Core 8 |
| Database | SQL Server (Docker) |
| Authentication | JWT Bearer Tokens |
| Password Hashing | BCrypt.Net |
| Validation | FluentValidation |
| API Documentation | Swagger / OpenAPI |

---

## Key Features

**Authentication & Authorization**
- User registration and login with BCrypt password hashing
- JWT token issuance with role claims (`Employer`, `Candidate`)
- Route-level authorization using `[Authorize(Roles = "...")]`

**Job Listings**
- Full CRUD: create, read, update, deactivate
- Employers can only manage their own listings
- Candidates can browse and filter active listings

**Job Applications**
- Candidates apply to open positions
- Duplicate application prevention enforced at the service layer
- Full application status lifecycle tracking

**Input Validation**
- All input validated with FluentValidation before reaching controllers
- Custom error messages per field returned as structured `400` responses
- Validation rules isolated in dedicated classes — not scattered across DTOs

**Global Error Handling**
- Custom middleware catches all unhandled exceptions
- Consistent error response shape across the entire API
- No stack traces exposed to the client

---

## API Endpoints

### Auth
```
POST /api/auth/register    → Create account (Employer or Candidate)
POST /api/auth/login       → Get JWT token
```

### Jobs
```
GET    /api/jobs           → List all active listings
GET    /api/jobs/{id}      → Get listing by ID
POST   /api/jobs           → Create listing         [Employer]
PUT    /api/jobs/{id}      → Update listing          [Employer]
DELETE /api/jobs/{id}      → Deactivate listing      [Employer]
```

### Applications
```
POST   /api/applications           → Apply to a job         [Candidate]
GET    /api/applications/mine      → My applications        [Candidate]
GET    /api/applications/job/{id}  → Applicants by listing  [Employer]
PUT    /api/applications/{id}      → Update status          [Employer]
```

---

## Running Locally

**Prerequisites:** .NET 8 SDK, Docker Desktop

```bash
# 1. Start SQL Server in Docker
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourPassword123!" \
  -p 1433:1433 --name jobboard-sql -d mcr.microsoft.com/mssql/server:2022-latest

# 2. Apply migrations
dotnet ef database update --project JobBoard.Infrastructure --startup-project JobBoard.API

# 3. Run the API
dotnet run --project JobBoard.API

# 4. Open Swagger
# http://localhost:5000/swagger
```

---

## Project Structure

```
JobBoard/
├── JobBoard.Domain/
│   ├── Entities/         (Job, JobApplication, User)
│   └── Enums/            (JobStatus, ApplicationStatus, UserRole)
├── JobBoard.Application/
│   ├── Interfaces/       (IJobService, IJobApplicationService, IAuthService)
│   └── DTOs/             (CreateJobDTO, ApplyToJobDTO, LoginDTO ...)
├── JobBoard.Infrastructure/
│   ├── Data/             (AppDbContext, EF Core migrations)
│   └── Services/         (AuthService, JobService, JobApplicationService)
└── JobBoard.API/
    ├── Controllers/      (AuthController, JobsController, ApplicationsController)
    ├── Middleware/        (ErrorHandlingMiddleware)
    └── Validators/       (FluentValidation validators)
```

---

## Design Decisions

**Why layered architecture?**
Enforces the dependency rule — the domain never imports from infrastructure. The ORM, database, or any infrastructure concern can be swapped without touching business logic. This also reflects how enterprise .NET systems are structured at scale.

**Why FluentValidation over Data Annotations?**
Validation rules live in dedicated classes, not scattered across DTOs. Complex rules — cross-field validation, conditional requirements — are readable and independently testable. It also keeps controllers and models clean.

**Why global error middleware?**
Controllers stay focused on request handling — no try/catch blocks. Every unhandled exception follows the same path and returns the same response shape, making frontend integration predictable and error monitoring straightforward.

---

## What's Next

- [ ] Unit tests with xUnit and Moq
- [ ] Pagination on listing endpoints
- [ ] Email notifications on application status changes
- [ ] Deploy to Azure App Service + Azure SQL

---

## About

.NET developer with 13 years of professional experience in enterprise environments — L3 support, production deployments, SQL, system maintenance, and evolving large existing codebases across the full stack.

This project was designed and built from scratch to demonstrate end-to-end system design skills: layered architecture, authentication pipelines, validation, and structured error handling in a realistic domain.

Open to backend and full-stack opportunities in the US, Canada, and internationally.
