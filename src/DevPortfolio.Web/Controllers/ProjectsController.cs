using DevPortfolio.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Web.Controllers;

public class ProjectsController : Controller
{
    private readonly IPortfolioPublicService _portfolioService;

    public ProjectsController(IPortfolioPublicService portfolioService)
    {
        _portfolioService = portfolioService;
    }

    [HttpGet("/Projects")]
    public async Task<IActionResult> Index(
        [FromQuery] string? search,
        [FromQuery] string? technology,
        CancellationToken cancellationToken)
    {
        var model = await _portfolioService.GetPublishedProjectsAsync(search, technology, cancellationToken);
        return View(model);
    }

    [HttpGet("/Projects/{slug}")]
    public async Task<IActionResult> Details(string slug, CancellationToken cancellationToken)
    {
        var project = await _portfolioService.GetPublishedProjectBySlugAsync(slug, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        return View(project);
    }
}
