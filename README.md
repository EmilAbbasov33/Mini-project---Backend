# eLEARNING (ASP.NET Core MVC)

## Demo Accounts (for `ElearningMvcDb.bacpac` / Local Testing)

| Role | Name | Email (Login) | Password |
|---|---|---|---|
| **Admin** (`SuperAdmin`) | Sistem Admini | `admin@elearning.com` | `Admin123!` |
| **Instructor** | Demo Təlimçi | `instructor-demo@elearning.test` | `E8DJV!Q8^=ZsiRz7` |
| **Member** | Demo Tələbə | `member-demo@elearning.test` | `E8DJV!Q8^=ZsiRz7` |

> Note: These demo credentials match the exported `ElearningMvcDb.bacpac` database. If starting with a fresh database, configure `Seed:AdminPassword` and `Seed:DemoPassword` via `dotnet user-secrets` before running.

Online course platform with a public site and an admin panel. The home page and the course pages
are fully managed from the admin panel: slider, feature cards, About block, categories, courses,
instructors, testimonials and the footer (contacts, social links, copyright).

**Stack:** .NET 10 · ASP.NET Core MVC · EF Core (SQL Server) · ASP.NET Core Identity

## Getting started

```bash
# 1. Password for the seeded admin (admin@elearning.com) and demo accounts when seeding a fresh DB.
cd ElearningMVC
dotnet user-secrets set "Seed:AdminPassword" "Admin123!"
dotnet user-secrets set "Seed:DemoPassword" "E8DJV!Q8^=ZsiRz7"

# 2. Run. Migrations and seed data are applied on startup (SQL Server LocalDB by default).
dotnet run
```

Connection string: `ConnectionStrings:DefaultConnection` in `appsettings.json`.
In production, set `Seed__AdminPassword` and `ConnectionStrings__DefaultConnection` as environment
variables. Set `Database:InitializeOnStartup=false` to apply migrations from a deployment step instead.

### Database backup

`ElearningMvcDb.bacpac` is an export of the database (schema and data). It is in the repository root, next to this README. To restore it, use
SSMS (**Databases → Import Data-tier Application**) or:

```bash
SqlPackage /Action:Import /SourceFile:ElearningMvcDb.bacpac /TargetServerName:"(localdb)\MSSQLLocalDB" /TargetDatabaseName:ElearningMvcDb
```

## Admin panel

| Section | What it manages |
|---|---|
| Dashboard | Totals, latest enrollments and messages |
| Courses | Title, price, image, rating, format, certificate, access text, popular flag, **show on site** |
| Categories | Name, description, active flag (inactive categories hide their courses) |
| Instructors | Profile, photo, social links, **show on home page** |
| Testimonials | Student reviews with active flag |
| Slider | Home page slides: texts, image, buttons, order, active flag |
| Feature cards | Home page cards: Font Awesome icon (live preview), title, text, order |
| Site settings | Footer contacts, social links, copyright, newsletter text, home page About block |
| Enrollments, Messages | Course enrollments and contact form messages |
| Roles, Users | Roles, their permissions and user role assignment |

Hidden courses and courses of inactive categories disappear from the site; their direct links return
404 and enrollment is refused.

## Project layout

```
ElearningMvcDb.bacpac  Database export (schema and data)
ElearningMVC/        The web project:

Areas/Admin          Admin panel (controllers + views)
Controllers, Views   Public site
Data                 DbContext, entity configurations (one per entity), seeder
Helpers
  Enums              Roles, EnrollmentStatus
  Extensions         Startup wiring, flash messages, paging, role helpers
  Results            OperationResult, PagedResult
  Security           Permissions and the permission authorization handler
  Validation         Image upload and safe URL validation
Migrations           EF Core migrations
Models               Entities and entity ↔ view model mapping
Services             Business logic behind interfaces
ViewModels           Form and page models (e.g. Accounts/RegisterVM, Home/HomeVM)
```

## Code knowledge graph (optional, local only)

To explore the code (as a person or with an AI assistant) you can build a knowledge graph with
[graphify](https://github.com/Graphify-Labs/graphify) (`pip install graphifyy`, note the double y):

```bash
graphify extract . --code-only   # offline, no API cost
graphify cluster-only .          # writes graphify-out/GRAPH_REPORT.md and graph.html
graphify update .                # refresh after code changes
```

The result goes to `graphify-out/`. It is a generated, local folder: **do not commit or push it**.
Add the line `graphify-out/` to your local `.git/info/exclude` (never pushed) before building it.

## Security model

- **Permissions** (`Helpers/Security/Permissions.cs`) are role claims. Each permission is also a policy
  name: `[Authorize(Policy = Permissions.Courses.Edit)]`. `SuperAdmin` passes every policy, so new
  roles can be given exactly the permissions they need from the admin panel.
- Users can't change their own roles. A non-SuperAdmin can only grant permissions they hold
  themselves. The last SuperAdmin can't be demoted.
- Text entered in the admin panel is HTML-encoded on the site; links accept only `/path`, `http(s)://`
  or `#`.
- Login lockout (5 attempts / 15 min), per-IP rate limiting on login/register, and security headers.
- Uploads: 5 MB, image extensions only, content checked against the file signature. Files are only
  ever deleted from `wwwroot/uploads`.

## Health check

`GET /health` returns `Healthy` when the database is reachable.
