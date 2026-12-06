using DevPortfolio.Web.Areas.Admin.ViewModels;
using DevPortfolio.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = "AdminOnly")]
public class TechnologiesController : Controller
{
    private readonly IAdminProjectService _adminService;

    public TechnologiesController(IAdminProjectService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var items = await _adminService.GetTechnologiesAsync(cancellationToken);
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TechnologyFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["AdminError"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }

        var result = await _adminService.CreateTechnologyAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["AdminError"] = result.ErrorMessage ?? "Unable to add technology.";
        }
        else
        {
            TempData["AdminSuccess"] = $"Technology '{model.Name.Trim()}' added.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var model = await _adminService.GetTechnologyForEditAsync(id, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TechnologyFormViewModel model, CancellationToken cancellationToken)
    {
        model.Id = id;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _adminService.UpdateTechnologyAsync(id, model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to update technology.");
            return View(model);
        }

        TempData["AdminSuccess"] = "Technology updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _adminService.DeleteTechnologyAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["AdminError"] = result.ErrorMessage ?? "Unable to delete technology.";
        }
        else
        {
            TempData["AdminSuccess"] = "Technology deleted.";
        }

        return RedirectToAction(nameof(Index));
    }
}
