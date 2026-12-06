using System.ComponentModel.DataAnnotations;

namespace DevPortfolio.Web.Areas.Admin.ViewModels;

public class AdminLoginViewModel
{
    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class AdminDashboardViewModel
{
    public int TotalProjects { get; init; }
    public int PublishedProjects { get; init; }
    public int DraftProjects { get; init; }
    public int TotalTechnologies { get; init; }
    public int TotalExperiences { get; init; }
    public int TotalEducations { get; init; }
    public int TotalMessages { get; init; }
    public int UnreadMessages { get; init; }
}
