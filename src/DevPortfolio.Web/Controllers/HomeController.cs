using DevPortfolio.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Web.Controllers;

public class HomeController : Controller
{
    private readonly IPortfolioPublicService _portfolioService;

    public HomeController(IPortfolioPublicService portfolioService)
    {
        _portfolioService = portfolioService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await _portfolioService.GetHomePageDataAsync(cancellationToken);
        return View(model);
    }

    [HttpGet("/About")]
    public async Task<IActionResult> About(CancellationToken cancellationToken)
    {
        var educations = await _portfolioService.GetEducationsAsync(cancellationToken);
        return View(educations);
    }
}
