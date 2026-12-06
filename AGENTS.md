# AGENTS.md

Guidelines for AI coding agents working in the **Dev-Portfolio** repository.

# PROJECT CONTEXT: DevPortfolio

## 1. Project Overview

Build a professional personal developer portfolio website for a C# / ASP.NET Developer.

Project name: DevPortfolio

Primary goals:
- Showcase professional experience, technical skills, and software development projects.
- Demonstrate practical knowledge of C#, ASP.NET Core MVC, Entity Framework Core, SQL Server, authentication, testing, and deployment.
- Provide a polished portfolio suitable for job applications.
- Include an admin dashboard for managing projects and portfolio content.

Target audience:
- Recruiters
- Technical interviewers
- Software development teams hiring C#/.NET developers

The website must be production-minded, maintainable, responsive, secure, and easy to extend.

## 2. Technology Stack

### Backend
- C#
- ASP.NET Core MVC
- Use the latest supported .NET LTS version available at project initialization.
- Built-in Dependency Injection
- Middleware
- Model Validation
- ASP.NET Core Identity for admin authentication
- Entity Framework Core

### Frontend
- Razor Views
- Bootstrap 5
- HTML5
- CSS3
- Vanilla JavaScript
- CSS Variables for theme management
- Responsive design for desktop, tablet, and mobile
- Avoid React or other frontend frameworks in the initial version.

### Database
- Microsoft SQL Server
- Entity Framework Core SQL Server Provider
- EF Core Migrations
- Explicit primary keys, foreign keys, relationships, indexes, and constraints
- Use asynchronous database operations where appropriate

IMPORTANT:
Use Microsoft SQL Server, NOT MySQL.
Use Microsoft.EntityFrameworkCore.SqlServer, NOT a MySQL Provider.
Verify package compatibility before installation.

### Development Tools
- Google Antigravity IDE
- Git and GitHub
- Visual Studio or compatible .NET CLI tooling
- SQL Server LocalDB or SQL Server Developer Edition for local development
- Swagger/OpenAPI only if an HTTP API is introduced
- Docker is optional and should be added only when useful.

## 3. Design System

Design style: Dark Modern, minimal, professional, developer-focused.

Suggested colors:
- Background: #101114
- Surface: #1B1D24
- Primary accent: #A5B4FC
- Main text: #E7E8EE
- Secondary text: #A1A1AA
- Border: #34363D

Design principles:
- Clear typography and visual hierarchy
- Generous whitespace
- Subtle borders and restrained shadows
- Consistent spacing and border radii
- Smooth but lightweight animations
- Strong contrast and readable text
- Responsive layouts
- Accessible semantic HTML
- Visible keyboard focus states
- Respect prefers-reduced-motion
- Avoid excessive gradients, glowing effects, and unnecessary animations
- Avoid generic, repetitive AI-generated layouts.

Create a reusable layout and shared UI components using Razor partial views where appropriate.

Use CSS custom properties instead of scattering color values across stylesheets.

## 4. Website Pages

### Public Pages

1. Home
   - Hero section
   - Professional introduction
   - Primary technologies
   - Featured projects
   - Experience summary
   - Contact call to action

2. Projects
   - Project cards
   - Search and technology filters
   - Published projects only

3. Project Details
   - Project title and summary
   - Problem statement
   - Proposed solution
   - My responsibilities
   - Technical architecture
   - Technology stack
   - Database design
   - Screenshots
   - GitHub repository URL
   - Live demo URL, when available
   - Key challenges and lessons learned

4. About
   - Professional background
   - Development approach
   - Technical interests

5. Experience
   - Work experience
   - Responsibilities
   - Relevant achievements

6. Contact
   - Contact form
   - Server-side validation
   - Clear success and error messages

7. Custom Error Pages
   - 404
   - 500 or generic error handling

### Admin Pages

- Admin login and logout
- Admin dashboard
- Project CRUD
- Project image management
- Technology management
- Experience management
- Contact message management
- Draft and Published status
- Access restricted to authorized administrators

Do not build unnecessary features such as public registration, comments, payments, or chatbots in the initial version.

## 5. Portfolio Content

Prepare the following project case studies using truthful information:

### Project A: SportComplex
- Online sports facility booking marketplace
- C#
- ASP.NET MVC
- MySQL
- Bootstrap, HTML, CSS, JavaScript
- Features include facility browsing, booking-related workflows, user roles, and facility management.

This existing project uses MySQL. Keep its original technology description accurate. The new DevPortfolio application itself must use SQL Server.

### Project B: Factory Monitoring Dashboard
- C#
- WPF
- ASP.NET
- Node-RED
- SQL Server
- Production monitoring dashboard showing machine production statuses such as OK/NG.

Describe only features and responsibilities that can be verified.

### Project C: DevPortfolio
- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- Bootstrap 5
- Razor Views
- JavaScript

Demonstrate CRUD, authentication, validation, database relationships, testing, and deployment.

Never fabricate business metrics, work responsibilities, performance improvements, or project features.

## 6. Database Design

Use SQL Server and EF Core.

Suggested entities:

Project
- Id
- Title
- Slug
- Summary
- Description
- ProblemStatement
- Solution
- Responsibilities
- Architecture
- GitHubUrl
- DemoUrl
- Status
- CreatedAtUtc
- UpdatedAtUtc

Technology
- Id
- Name
- Category

ProjectTechnology
- ProjectId
- TechnologyId

ProjectImage
- Id
- ProjectId
- ImageUrl
- AltText
- SortOrder

Experience
- Id
- Company
- Position
- Description
- StartDate
- EndDate
- IsCurrent

ContactMessage
- Id
- Name
- Email
- Subject
- Message
- CreatedAtUtc
- IsRead

Use ASP.NET Core Identity tables for administrator authentication.

Database requirements:
- Define relationships explicitly.
- Use appropriate required fields, maximum lengths, and column types.
- Add a unique index to Project.Slug.
- Add indexes for frequently queried fields when appropriate.
- Use UTC timestamps.
- Use EF Core Migrations for schema changes.
- Avoid storing secrets or passwords in source code.
- Do not automatically delete production data during deployment.
- Never run destructive migrations without explicit review.

## 7. Architecture and Code Organization

Start with a single ASP.NET Core MVC web project organized by responsibility.

Suggested folders:

Controllers/
Models/
Data/
Data/Configurations/
Services/
ViewModels/
Views/
Views/Shared/
Areas/Admin/Controllers/
Areas/Admin/Views/
wwwroot/css/
wwwroot/js/
wwwroot/images/

Use separate test projects under tests/.

Architecture rules:
- Controllers should remain thin.
- Put business logic in services when appropriate.
- Use ViewModels for presentation and form input.
- Do not bind database entities directly to untrusted form input.
- Use dependency injection.
- Use async/await for I/O operations.
- Use cancellation tokens where appropriate.
- Avoid unnecessary abstraction and overengineering.
- Do not introduce microservices.
- Do not create generic repositories without a clear benefit.
- Keep naming consistent with standard C# conventions.

## 8. Security Requirements

- Use ASP.NET Core Identity for administrator authentication.
- Restrict admin routes with authorization policies.
- Enforce server-side validation.
- Use anti-forgery protection for state-changing MVC forms.
- Use Razor's default HTML encoding.
- Never render untrusted content using Html.Raw.
- Store secrets in User Secrets locally and environment variables in production.
- Use HTTPS in production.
- Validate uploaded image types and sizes if uploads are implemented.
- Prevent unauthorized access to admin actions.
- Use secure cookie settings.
- Apply rate limiting to public endpoints when appropriate.
- Never expose stack traces or database errors to public users.
- Do not hardcode administrator credentials.

## 9. Testing and Quality

Use xUnit for automated tests.

Priorities:
- Unit tests for business logic and services
- Validation tests
- Authorization tests
- Integration tests for important database operations
- Manual responsive UI checks

Quality requirements:
- No unexplained build errors or warnings.
- No placeholder links presented as working features.
- No fake success messages.
- No secrets committed to Git.
- No unverified claims about test results.

Run dotnet build and dotnet test after meaningful changes.

If a test cannot be executed, explain why instead of claiming it passed.

## 10. Deployment

Preferred deployment: Azure App Service or another host that explicitly supports ASP.NET Core and SQL Server.

Deployment requirements:
- Use the appropriate ASP.NET Core hosting model.
- Configure SQL Server connection strings through environment variables or managed configuration.
- Configure production secrets securely.
- Enable HTTPS.
- Apply database migrations through a reviewed deployment procedure.
- Configure logging and error handling.
- Provide a README with local setup and deployment instructions.
- Include database backup and recovery considerations.
- Never assume a free hosting tier or database service is available without verification.

Docker is optional, not mandatory.

## 11. Development Workflow

Work incrementally in the following order:

Phase 1: Inspect the workspace and confirm the available .NET SDK and tooling.

Phase 2: Create the solution, configure SQL Server, define entities, and implement EF Core migrations.

Phase 3: Build the shared layout, design system, and public pages.

Phase 4: Implement project listing, filtering, and project details using database-backed data.

Phase 5: Implement admin authentication and project CRUD.

Phase 6: Implement experience management and contact messages.

Phase 7: Add tests, security checks, accessibility improvements, and error handling.

Phase 8: Deploy the application and document the process.

Do not attempt to implement the entire application in one unreviewed change.

At the start of each phase:
1. Inspect existing files and code.
2. Explain the planned changes.
3. Identify dependencies and risks.
4. Implement a small, coherent set of changes.
5. Build and test.
6. Summarize modified files and remaining work.

Preserve existing working code unless a change is necessary.

Ask for approval before destructive operations, paid services, or irreversible changes.

## 12. AI Agent Working Rules

You are acting as a senior C#/.NET engineer and pragmatic UI developer.

Before writing code:
- Inspect the repository.
- Verify the installed .NET SDK.
- Check current official documentation when framework or package compatibility is uncertain.
- Reuse existing project conventions where appropriate.
- Do not invent APIs, package versions, or project files.

When implementing a feature:
- Explain its purpose briefly.
- Keep the changes focused.
- Follow existing architecture and naming conventions.
- Handle errors explicitly.
- Add or update tests where useful.
- Run relevant build and test commands.
- Report the actual results.

When something is ambiguous, ask a concise clarification question if the answer affects architecture or data integrity. Otherwise, make a reasonable reversible choice and document it.

Do not claim that a feature works until it has been implemented and verified.

## 13. Definition of Done

The project is ready for job applications when:

- The website builds and runs successfully.
- The public pages are responsive and visually consistent.
- Projects are loaded from SQL Server.
- Project CRUD works through the admin area.
- Admin authorization is enforced.
- Forms have server-side validation.
- Automated tests pass, or remaining limitations are clearly documented.
- Production configuration contains no committed secrets.
- The website is deployed and accessible.
- The GitHub repository contains a useful README.
- The portfolio case studies accurately describe the developer's work.

## Initial Task

Do not implement the entire project immediately.

First inspect the current workspace and report:
1. Available .NET SDK versions
2. Current repository structure
3. Required tools and dependencies
4. Recommended initial architecture
5. A prioritized implementation plan

Then wait for approval before making large architectural changes.