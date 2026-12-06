using System.ComponentModel.DataAnnotations;
using DevPortfolio.Web.Models;

namespace DevPortfolio.Web.Areas.Admin.ViewModels;

public class AdminProjectListItemViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public ProjectStatus Status { get; init; }
    public bool IsFeatured { get; init; }
    public int SortOrder { get; init; }
    public int TechnologyCount { get; init; }
    public int ImageCount { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
}

public class TechnologyCheckboxViewModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public bool Selected { get; set; }
}

public class AdminProjectImageViewModel
{
    public int Id { get; init; }
    public int ProjectId { get; init; }
    public string ImageUrl { get; init; } = string.Empty;
    public string AltText { get; init; } = string.Empty;
    public int SortOrder { get; init; }
}

public class ProjectFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(160)]
    [Display(Name = "Slug (URL identifier)")]
    public string? Slug { get; set; }

    [Required(ErrorMessage = "Summary is required.")]
    [StringLength(400)]
    public string Summary { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Problem Statement")]
    public string? ProblemStatement { get; set; }

    [Display(Name = "Proposed Solution")]
    public string? Solution { get; set; }

    [Display(Name = "My Responsibilities")]
    public string? Responsibilities { get; set; }

    [Display(Name = "Technical Architecture")]
    public string? Architecture { get; set; }

    [Display(Name = "Database Design")]
    public string? DatabaseDesign { get; set; }

    [Display(Name = "Key Challenges & Lessons Learned")]
    public string? ChallengesAndLessons { get; set; }

    [Url(ErrorMessage = "Please enter a valid GitHub URL.")]
    [StringLength(500)]
    [Display(Name = "GitHub Repository URL")]
    public string? GitHubUrl { get; set; }

    [Url(ErrorMessage = "Please enter a valid Demo URL.")]
    [StringLength(500)]
    [Display(Name = "Live Demo URL")]
    public string? DemoUrl { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Draft;

    [Display(Name = "Feature on Home page")]
    public bool IsFeatured { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Sort Order")]
    public int SortOrder { get; set; }

    public List<int> SelectedTechnologyIds { get; set; } = new();

    public List<TechnologyCheckboxViewModel> AvailableTechnologies { get; set; } = new();
    public List<AdminProjectImageViewModel> Images { get; set; } = new();
}

public class ProjectImageUploadViewModel
{
    [Required]
    public int ProjectId { get; set; }

    [Required(ErrorMessage = "Alt text is required for accessibility.")]
    [StringLength(200)]
    [Display(Name = "Alt Text")]
    public string AltText { get; set; } = string.Empty;

    [Range(0, 1000)]
    [Display(Name = "Sort Order")]
    public int SortOrder { get; set; }
}

public class AdminTechnologyListItemViewModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public int ProjectCount { get; init; }
}

public class TechnologyFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Technology name is required.")]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(60)]
    public string Category { get; set; } = string.Empty;
}
