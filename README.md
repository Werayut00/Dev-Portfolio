# DevPortfolio

A personal developer portfolio and content management web application built with **C#**, **ASP.NET Core MVC**, **Entity Framework Core**, **ASP.NET Core Identity**, and **Microsoft SQL Server**.

## Key Features

### Public Website
- **Bilingual UI (English / Thai):** Built-in `TH | EN` language switcher backed by ASP.NET Core Request Localization (cookie, query string `?culture=th`, and `Accept-Language` header).
- **Home:** Hero introduction, primary technology stack, featured published projects, experience summary, and contact CTA.
- **Projects (`/Projects`):** Database-backed project catalog displaying `Published` projects only, with keyword search and technology filters.
- **Case Study Details (`/Projects/{slug}`):** Structured breakdown including overview, problem statement, proposed solution, responsibilities, technical architecture, database design, screenshots, key challenges/lessons, and verified GitHub/demo links.
- **About & Experience (`/About`, `/Experience`):** Developer approach and SQL Server-backed career timeline.
- **Contact (`/Contact`):** Server-validated contact form with anti-forgery protection, rate limiting, PRG redirect pattern, and SQL Server persistence.
- **Custom Error Pages:** Dedicated dark-theme `404` and `500` error views with zero stack-trace exposure.

### Admin Dashboard (`/Admin`)
- Protected by **ASP.NET Core Identity** and the `AdminOnly` authorization policy (no public registration; no hardcoded credentials).
- **Dashboard:** Live counts for published/draft projects, technologies, experience entries, and unread contact messages.
- **Project CRUD & Screenshots:** Create/edit/publish/unpublish/delete projects, assign technologies, and upload screenshots with strict extension, MIME, size (5 MB), and magic-byte signature validation.
- **Technology, Experience & Message Management:** Full CRUD for technologies and experience entries (with date-range validation), plus contact inbox filtering (`All` / `Unread`), read-status management, and deletion.

## Technology Stack

- **Backend:** C#, ASP.NET Core MVC (`.NET 8`), Entity Framework Core `8.0.x`, ASP.NET Core Identity
- **Database:** Microsoft SQL Server (`Microsoft.EntityFrameworkCore.SqlServer`) + EF Core Migrations
- **Frontend:** Razor Views, Bootstrap 5, CSS Custom Properties (Dark Modern theme), Vanilla JavaScript
- **Testing:** xUnit, `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.AspNetCore.Mvc.Testing`

## Solution Structure

```text
Dev-Portfolio/
├── DevPortfolio.sln
├── global.json
├── .config/dotnet-tools.json         # Local dotnet-ef CLI tool
├── src/
│   └── DevPortfolio.Web/
│       ├── Areas/Admin/              # Admin Auth, Dashboard, CRUD controllers & views
│       ├── Controllers/              # Public MVC & Error/Language controllers
│       ├── Data/                     # ApplicationDbContext, Configurations, Migrations, Seeders
│       ├── Middleware/               # SecurityHeadersMiddleware
│       ├── Models/                   # Domain entities
│       ├── Services/                 # Business logic, validation, localization, image storage
│       ├── ViewModels/               # Strongly-typed presentation & form input models
│       ├── Views/                    # Razor views & shared partials
│       └── wwwroot/                  # theme.css, site.css, site.js, Bootstrap 5
└── tests/
    └── DevPortfolio.Tests/           # Schema, ViewModel, Service, Security & HTTP Integration tests
```

## Local Development Setup

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download) (`8.0.204` or newer `8.0.x` feature band; note .NET 10 LTS is the latest supported LTS if upgrading)
- Microsoft SQL Server (`SQLEXPRESS`, Developer Edition, or LocalDB)
- Local `dotnet-ef` tool (restored automatically via `dotnet tool restore`)

### 1. Restore Tools and Packages
```powershell
dotnet tool restore
dotnet restore DevPortfolio.sln
```

### 2. Configure Local Secrets (Never Commit Secrets)
Set your local SQL Server connection string and optional admin bootstrap credentials in .NET User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=DevPortfolioDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true" --project src/DevPortfolio.Web

# Optional: credentials used only by --seed-admin
dotnet user-secrets set "AdminSeed:Email" "admin@example.com" --project src/DevPortfolio.Web
dotnet user-secrets set "AdminSeed:Password" "ChangeThisStrongPassword!123" --project src/DevPortfolio.Web
```

### 3. Apply EF Core Migrations to SQL Server
```powershell
dotnet tool run dotnet-ef database update --project src/DevPortfolio.Web/DevPortfolio.Web.csproj --startup-project src/DevPortfolio.Web/DevPortfolio.Web.csproj
```

### 4. Seed Initial Case Studies & Admin Account (Idempotent)
```powershell
# Seeds SportComplex, Factory Monitoring Dashboard, and DevPortfolio if missing
dotnet run --project src/DevPortfolio.Web -- --seed

# Creates the Admin role and configured administrator account if missing
dotnet run --project src/DevPortfolio.Web -- --seed-admin
```

### 5. Run Locally
```powershell
dotnet run --project src/DevPortfolio.Web --launch-profile https
```
Or HTTP only:
```powershell
dotnet run --project src/DevPortfolio.Web --launch-profile http
```

### 6. Build and Run Tests
```powershell
dotnet build DevPortfolio.sln
dotnet test DevPortfolio.sln
```

## Security Highlights

- **Authentication & Authorization:** ASP.NET Core Identity with `AdminOnly` role policy on all admin controllers, 12-character password policy, account lockout after 5 failed attempts, and `HttpOnly` / `SameSite=Lax` / HTTPS cookies in production.
- **CSRF Protection:** `[ValidateAntiForgeryToken]` enforced across all state-changing public and admin POST endpoints (verified by automated tests).
- **HTTP Security Headers:** `SecurityHeadersMiddleware` sets `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy`, `Permissions-Policy`, and `Content-Security-Policy` (`script-src 'self'`, `frame-ancestors 'none'`).
- **Rate Limiting:** Built-in ASP.NET Core fixed-window IP rate limiters on `POST /Contact` (`5 req/min`) and `POST /Admin/Account/Login` (`10 req/min`).
- **Upload Validation:** Server-side verification of extension, MIME type, 5 MB limit, magic-byte file headers (PNG/JPEG/WEBP), and randomized GUID filenames.
- **XSS Safety:** Default Razor HTML encoding everywhere; zero `Html.Raw` usage.

## Deployment Guide (Azure App Service + SQL Server / Azure SQL)

> **Important:** Verify current hosting and database pricing tiers in Azure (or your chosen ASP.NET Core + SQL Server host) before provisioning resources. Do not assume a free tier is available without confirming current eligibility.

### 1. Build Release Artifacts
```powershell
dotnet test DevPortfolio.sln -c Release
dotnet publish src/DevPortfolio.Web/DevPortfolio.Web.csproj -c Release -o ./publish
```

### 2. Configure Production Settings (Environment Variables / Managed Configuration)
Never store production secrets in `appsettings.json` or Git. Configure the following in Azure App Service **Configuration / Environment Variables**:
- `ASPNETCORE_ENVIRONMENT` = `Production`
- `ConnectionStrings__DefaultConnection` = `<Production SQL Server / Azure SQL connection string with Encrypt=True>` (or configure under Connection Strings with type `SQLAzure` / `SQLServer`)
- Enforce **HTTPS Only** in Azure App Service TLS/SSL settings (`Program.cs` already enables `UseForwardedHeaders()`, `UseHsts()`, `UseHttpsRedirection()`, and `CookieSecurePolicy.Always` in non-Development environments).
- Configure Health Check path in Azure App Service to `/health`.

### 3. Safe Reviewed Database Migration Procedure
Never run unreviewed destructive migrations automatically during application startup in production. Instead, generate and review an idempotent SQL migration script before applying it:

```powershell
dotnet tool run dotnet-ef migrations script --idempotent --project src/DevPortfolio.Web/DevPortfolio.Web.csproj --startup-project src/DevPortfolio.Web/DevPortfolio.Web.csproj --output ./migrations.sql
```

1. Take a pre-deployment database backup snapshot.
2. Review `./migrations.sql` to verify there are no unintended `DROP` or data-loss statements.
3. Apply `./migrations.sql` to the target SQL Server / Azure SQL instance using `sqlcmd`, SSMS, or an approved CI/CD deployment stage.
4. Deploy the published application package to Azure App Service and verify `/health` returns `200 OK` (`Healthy`).
5. For initial admin account creation in production, supply `AdminSeed__Email` and `AdminSeed__Password` temporarily for a one-off `--seed-admin` execution, then remove `AdminSeed__Password` from environment variables afterward.

### 4. Database Backup & Recovery Considerations
- **Automated Backups:** Enable automated SQL Server backups / Azure SQL Point-in-Time Restore (PITR) with retention aligned to your recovery point objective (RPO).
- **Pre-Migration Snapshots:** Always capture an on-demand backup or BACPAC export before applying schema migrations.
- **Uploaded Assets:** If hosting on Azure App Service with local `wwwroot/images/projects` storage, back up uploaded images regularly or migrate `IImageStorageService` to Azure Blob Storage when scaling beyond a single instance.
- **Restore Verification:** Periodically test restoring a backup to a non-production database to confirm recovery procedures work end-to-end.
