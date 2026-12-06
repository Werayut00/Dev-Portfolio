using DevPortfolio.Web.Areas.Admin.ViewModels;
using DevPortfolio.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = "AdminOnly")]
public class ProjectsController : Controller
{
    private readonly IAdminProjectService _adminService;

    public ProjectsController(IAdminProjectService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var projects = await _adminService.GetProjectsAsync(cancellationToken);
        return View(projects);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = await _adminService.BuildEmptyProjectFormAsync(cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await _adminService.PopulateProjectFormLookupsAsync(model, cancellationToken);
            return View(model);
        }

        var result = await _adminService.CreateProjectAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to create project.");
            await _adminService.PopulateProjectFormLookupsAsync(model, cancellationToken);
            return View(model);
        }

        TempData["AdminSuccess"] = "Project created successfully.";
        return RedirectToAction(nameof(Edit), new { id = result.EntityId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var model = await _adminService.GetProjectForEditAsync(id, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProjectFormViewModel model, CancellationToken cancellationToken)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            await _adminService.PopulateProjectFormLookupsAsync(model, cancellationToken);
            return View(model);
        }

        var result = await _adminService.UpdateProjectAsync(id, model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to update project.");
            await _adminService.PopulateProjectFormLookupsAsync(model, cancellationToken);
            return View(model);
        }

        TempData["AdminSuccess"] = "Project updated successfully.";
        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
    {
        var result = await _adminService.ToggleProjectStatusAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["AdminError"] = result.ErrorMessage ?? "Unable to update project status.";
        }
        else
        {
            TempData["AdminSuccess"] = "Project status updated.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _adminService.DeleteProjectAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["AdminError"] = result.ErrorMessage ?? "Unable to delete project.";
        }
        else
        {
            TempData["AdminSuccess"] = "Project deleted.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddImage(
        int id,
        IFormFile? imageFile,
        string altText,
        int sortOrder,
        CancellationToken cancellationToken)
    {
        if (imageFile is null)
        {
            TempData["AdminError"] = "Please choose a PNG, JPEG, or WEBP image file to upload.";
            return RedirectToAction(nameof(Edit), new { id });
        }

        var result = await _adminService.AddProjectImageAsync(id, imageFile, altText, sortOrder, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["AdminError"] = result.ErrorMessage ?? "Unable to upload image.";
        }
        else
        {
            TempData["AdminSuccess"] = "Project screenshot uploaded.";
        }

        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteImage(int id, CancellationToken cancellationToken)
    {
        var result = await _adminService.DeleteProjectImageAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["AdminError"] = result.ErrorMessage ?? "Unable to delete image.";
            return RedirectToAction(nameof(Index));
        }

        TempData["AdminSuccess"] = "Project screenshot removed.";
        return RedirectToAction(nameof(Edit), new { id = result.EntityId });
    }
}
