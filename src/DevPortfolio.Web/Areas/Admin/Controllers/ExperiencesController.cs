using DevPortfolio.Web.Areas.Admin.ViewModels;
using DevPortfolio.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = "AdminOnly")]
public class ExperiencesController : Controller
{
    private readonly IAdminContentService _contentService;

    public ExperiencesController(IAdminContentService contentService)
    {
        _contentService = contentService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var items = await _contentService.GetExperiencesAsync(cancellationToken);
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ExperienceFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExperienceFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _contentService.CreateExperienceAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to create experience entry.");
            return View(model);
        }

        TempData["AdminSuccess"] = "Experience entry created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var model = await _contentService.GetExperienceForEditAsync(id, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ExperienceFormViewModel model, CancellationToken cancellationToken)
    {
        model.Id = id;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _contentService.UpdateExperienceAsync(id, model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to update experience entry.");
            return View(model);
        }

        TempData["AdminSuccess"] = "Experience entry updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _contentService.DeleteExperienceAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["AdminError"] = result.ErrorMessage ?? "Unable to delete experience entry.";
        }
        else
        {
            TempData["AdminSuccess"] = "Experience entry deleted.";
        }

        return RedirectToAction(nameof(Index));
    }
}
