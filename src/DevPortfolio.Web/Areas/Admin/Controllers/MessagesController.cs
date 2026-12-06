using DevPortfolio.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = "AdminOnly")]
public class MessagesController : Controller
{
    private readonly IAdminContentService _contentService;

    public MessagesController(IAdminContentService contentService)
    {
        _contentService = contentService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] string? filter, CancellationToken cancellationToken)
    {
        var unreadOnly = string.Equals(filter, "unread", StringComparison.OrdinalIgnoreCase);
        var model = await _contentService.GetMessagesAsync(unreadOnly, cancellationToken);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var message = await _contentService.GetMessageDetailsAsync(id, markAsRead: true, cancellationToken);
        if (message is null)
        {
            return NotFound();
        }

        return View(message);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRead(int id, string? returnTo, CancellationToken cancellationToken)
    {
        var result = await _contentService.ToggleMessageReadAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["AdminError"] = result.ErrorMessage ?? "Unable to update message status.";
        }
        else
        {
            TempData["AdminSuccess"] = "Message status updated.";
        }

        if (string.Equals(returnTo, "details", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction(nameof(Details), new { id });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _contentService.DeleteMessageAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["AdminError"] = result.ErrorMessage ?? "Unable to delete message.";
        }
        else
        {
            TempData["AdminSuccess"] = "Message deleted.";
        }

        return RedirectToAction(nameof(Index));
    }
}
