using DevPortfolio.Web.Services;
using DevPortfolio.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Web.Controllers;

public class ExperienceController : Controller
{
    private readonly IPortfolioPublicService _portfolioService;

    public ExperienceController(IPortfolioPublicService portfolioService)
    {
        _portfolioService = portfolioService;
    }

    [HttpGet("/Experience")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var experiences = await _portfolioService.GetExperiencesAsync(cancellationToken);
        var educations = await _portfolioService.GetEducationsAsync(cancellationToken);

        return View(new ExperiencePageViewModel
        {
            Experiences = experiences,
            Educations = educations
        });
    }
}
