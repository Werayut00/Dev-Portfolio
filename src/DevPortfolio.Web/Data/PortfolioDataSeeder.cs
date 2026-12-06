using DevPortfolio.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Web.Data;

public static class PortfolioDataSeeder
{
    private sealed record TechSeed(string Name, string Category);

    private sealed record ProjectSeed(
        string Title,
        string Slug,
        string Summary,
        string Description,
        string ProblemStatement,
        string Solution,
        string Responsibilities,
        string Architecture,
        string DatabaseDesign,
        string ChallengesAndLessons,
        string? GitHubUrl,
        string? DemoUrl,
        bool IsFeatured,
        int SortOrder,
        string[] Technologies);

    private static readonly TechSeed[] InitialTechnologies =
    {
        new("C#", "Backend"),
        new("ASP.NET Core MVC", "Backend"),
        new("ASP.NET MVC", "Backend"),
        new("ASP.NET", "Backend"),
        new("Entity Framework Core", "Data"),
        new("SQL Server", "Database"),
        new("MySQL", "Database"),
        new("WPF", "Desktop"),
        new("Node-RED", "Integration"),
        new("Razor Views", "Frontend"),
        new("Bootstrap 5", "Frontend"),
        new("Bootstrap", "Frontend"),
        new("HTML5", "Frontend"),
        new("CSS3", "Frontend"),
        new("JavaScript", "Frontend"),
        new("xUnit", "Testing")
    };

    private static readonly ProjectSeed[] InitialProjects =
    {
        new(
            Title: "DevPortfolio",
            Slug: "devportfolio",
            Summary: "Personal developer portfolio and content management application built with ASP.NET Core MVC, Entity Framework Core, and Microsoft SQL Server.",
            Description: "DevPortfolio is a production-minded personal portfolio web application designed to showcase C# / ASP.NET Core projects, engineering experience, and technical architecture while providing an authenticated admin area for managing portfolio content.",
            ProblemStatement: "Static portfolio pages are easy to outgrow when case studies, technology tags, experience timelines, and incoming contact inquiries need to be maintained safely without editing HTML directly.",
            Solution: "Built a server-rendered ASP.NET Core MVC application backed by Microsoft SQL Server and EF Core migrations, featuring a Dark Modern CSS custom-property design system, public project search and technology filtering, server-side form validation, and an ASP.NET Core Identity protected admin workflow.",
            Responsibilities: "End-to-end architecture and implementation: relational schema design with Fluent API configurations, EF Core migrations, service layer and ViewModel separation, Razor views with Bootstrap 5, security hardening, and xUnit automated testing.",
            Architecture: "Single ASP.NET Core MVC web project organized by responsibility (Controllers, Models, Data/Configurations, Services, ViewModels, Views, Areas/Admin) with a separate xUnit test project. Controllers remain thin and delegate data access and validation workflows to injected services using async/await.",
            DatabaseDesign: "Microsoft SQL Server schema managed via EF Core migrations with explicit primary keys, foreign keys, UTC timestamps, unique indexes on Project.Slug and Technology.Name, composite join table ProjectTechnologies, ordered ProjectImages, check-constrained Experiences, ContactMessages, and ASP.NET Core Identity tables.",
            ChallengesAndLessons: "Keeping strict separation between database entities and form ViewModels prevents over-posting bugs and simplifies validation testing. Managing local connection strings with User Secrets and explicit EF Core configurations keeps the codebase safe to publish and straightforward to maintain.",
            GitHubUrl: "https://github.com/Werayut00/Dev-Portfolio",
            DemoUrl: null,
            IsFeatured: true,
            SortOrder: 1,
            Technologies: new[] { "C#", "ASP.NET Core MVC", "Entity Framework Core", "SQL Server", "Bootstrap 5", "Razor Views", "JavaScript", "xUnit" }),

        new(
            Title: "SportComplex",
            Slug: "sportcomplex",
            Summary: "Online sports facility booking marketplace supporting facility browsing, booking workflows, user roles, and facility management.",
            Description: "SportComplex is an online sports facility booking web application built with C#, ASP.NET MVC, and MySQL. It connects players looking for sports venues with facility operators managing listings and reservations.",
            ProblemStatement: "Booking sports facilities manually makes it difficult for users to browse available venues and for operators to coordinate schedules, facility records, and role-specific operations in one place.",
            Solution: "Implemented a structured ASP.NET MVC web application backed by MySQL that provides facility browsing, booking-related workflows, separated user roles, and facility management screens with responsive Bootstrap layouts.",
            Responsibilities: "Developed MVC controllers, views, and relational MySQL data workflows covering facility browsing, booking processes, role-based access separation, and facility management features.",
            Architecture: "Server-rendered ASP.NET MVC architecture combining C# backend logic with MySQL persistence and a responsive frontend built with Bootstrap, HTML5, CSS3, and JavaScript.",
            DatabaseDesign: "Relational MySQL database modeling users and roles, sports facilities, and booking records to support browsing, reservation workflows, and administrative facility management.",
            ChallengesAndLessons: "Coordinating role boundaries between regular users and facility managers reinforced the importance of clear server-side authorization checks and consistent relational constraints around booking data.",
            GitHubUrl: null,
            DemoUrl: null,
            IsFeatured: true,
            SortOrder: 2,
            Technologies: new[] { "C#", "ASP.NET MVC", "MySQL", "Bootstrap", "HTML5", "CSS3", "JavaScript" }),

        new(
            Title: "Factory Monitoring Dashboard",
            Slug: "factory-monitoring-dashboard",
            Summary: "Production monitoring dashboard displaying machine production statuses such as OK/NG using C#, WPF, ASP.NET, Node-RED, and SQL Server.",
            Description: "Factory Monitoring Dashboard is a production monitoring system that surfaces machine production statuses, including OK and NG states, across desktop and web interfaces backed by Microsoft SQL Server and Node-RED integration flows.",
            ProblemStatement: "Operators and supervisors need clear visibility into machine production statuses (such as OK/NG outcomes) without manually checking individual machines or scattered logs.",
            Solution: "Combined Node-RED data flow integration with SQL Server storage and C# visualization interfaces in WPF and ASP.NET to present machine production statuses clearly for monitoring.",
            Responsibilities: "Worked on C# application components (WPF and ASP.NET), SQL Server data integration, and displaying machine production statuses (OK/NG) fed through Node-RED flows.",
            Architecture: "Multi-component monitoring setup connecting Node-RED flows to Microsoft SQL Server, with C# WPF and ASP.NET presentation layers reading and displaying machine production status data.",
            DatabaseDesign: "Microsoft SQL Server tables storing machine production status records (including OK/NG indicators) for querying and display across the monitoring interfaces.",
            ChallengesAndLessons: "Integrating data collection flows from Node-RED with SQL Server and C# display clients highlighted the value of clear status schemas, reliable database connectivity, and readable UI hierarchy for operational screens.",
            GitHubUrl: null,
            DemoUrl: null,
            IsFeatured: true,
            SortOrder: 3,
            Technologies: new[] { "C#", "WPF", "ASP.NET", "Node-RED", "SQL Server" })
    };

    public static async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        var existingTechs = await dbContext.Technologies
            .ToDictionaryAsync(t => t.Name, StringComparer.OrdinalIgnoreCase, cancellationToken);

        var addedTech = false;
        foreach (var seed in InitialTechnologies)
        {
            if (!existingTechs.ContainsKey(seed.Name))
            {
                var entity = new Technology
                {
                    Name = seed.Name,
                    Category = seed.Category
                };
                dbContext.Technologies.Add(entity);
                existingTechs[seed.Name] = entity;
                addedTech = true;
            }
        }

        if (addedTech)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var existingSlugs = await dbContext.Projects
            .Select(p => p.Slug)
            .ToListAsync(cancellationToken);

        var slugSet = new HashSet<string>(existingSlugs, StringComparer.OrdinalIgnoreCase);
        var nowUtc = DateTime.UtcNow;
        var addedProject = false;

        foreach (var seed in InitialProjects)
        {
            if (slugSet.Contains(seed.Slug))
            {
                continue;
            }

            var project = new Project
            {
                Title = seed.Title,
                Slug = seed.Slug,
                Summary = seed.Summary,
                Description = seed.Description,
                ProblemStatement = seed.ProblemStatement,
                Solution = seed.Solution,
                Responsibilities = seed.Responsibilities,
                Architecture = seed.Architecture,
                DatabaseDesign = seed.DatabaseDesign,
                ChallengesAndLessons = seed.ChallengesAndLessons,
                GitHubUrl = seed.GitHubUrl,
                DemoUrl = seed.DemoUrl,
                Status = ProjectStatus.Published,
                IsFeatured = seed.IsFeatured,
                SortOrder = seed.SortOrder,
                CreatedAtUtc = nowUtc,
                UpdatedAtUtc = nowUtc
            };

            foreach (var techName in seed.Technologies)
            {
                if (existingTechs.TryGetValue(techName, out var tech))
                {
                    project.ProjectTechnologies.Add(new ProjectTechnology
                    {
                        Project = project,
                        TechnologyId = tech.Id
                    });
                }
            }

            dbContext.Projects.Add(project);
            addedProject = true;
        }

        if (addedProject)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
