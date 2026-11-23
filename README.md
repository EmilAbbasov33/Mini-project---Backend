# eLEARNING (ASP.NET Core MVC)

Online course platform with a public site and an admin area: courses, categories, instructors,
testimonials, contact messages, enrollments, plus role and permission management.

**Stack:** .NET 10 · ASP.NET Core MVC · EF Core (SQL Server) · ASP.NET Core Identity

## Getting started

```bash
# 1. Password for the seeded admin (admin@elearning.com). Never committed to the repo.
dotnet user-secrets set "Seed:AdminPassword" "<your-password>" 

# 2. Run. Migrations and seed data are applied on startup (SQL Server LocalDB by default).
dotnet run 
```

Connection string: `ConnectionStrings:DefaultConnection` in `appsettings.json`.
In production, set `Seed__AdminPassword` and `ConnectionStrings__DefaultConnection` as environment
variables. Set `Database:InitializeOnStartup=false` to apply migrations from a deployment step instead.

## Project layout

```
Areas/Admin          Admin panel (controllers + views)
Controllers, Views   Public site
Common               OperationResult, PagedResult, image validation
Data                 DbContext, entity configurations, seeder
Extensions           Startup wiring (Program.cs stays ~40 lines), flash messages
Models               Entities, input models (forms), view models, mapping
Security             Permissions, roles, authorization handler
Services             Business logic behind interfaces
```

## Security model

- **Permissions** (`Security/Permissions.cs`) are role claims. Each permission is also a policy name:
  `[Authorize(Policy = Permissions.Courses.Edit)]`. `SuperAdmin` passes every policy.
- Users can't change their own roles. A non-SuperAdmin can only grant permissions they hold
  themselves. The last SuperAdmin can't be demoted.
- Login lockout (5 attempts / 15 min), per-IP rate limiting on login/register, and security headers.
- Uploads: 2 MB, image extensions only, content checked against the file signature. Files are only
  ever deleted from `wwwroot/uploads`.

## Health check

`GET /health` returns `Healthy` when the database is reachable.
