using DevPortfolio.Web.Services;
using DevPortfolio.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Web.Controllers;

public class ContactController : Controller
{
    private readonly IContactService _contactService;
    private readonly IUiTextService _uiText;
    private readonly ILogger<ContactController> _logger;

    public ContactController(
        IContactService contactService,
        IUiTextService uiText,
        ILogger<ContactController> logger)
    {
        _contactService = contactService;
        _uiText = uiText;
        _logger = logger;
    }

    [HttpGet("/Contact")]
    public IActionResult Index()
    {
        return View(new ContactFormViewModel());
    }

    [HttpPost("/Contact")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("ContactSubmit")]
    public async Task<IActionResult> Index(ContactFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _contactService.SubmitMessageAsync(model, cancellationToken);
            TempData["ContactSuccess"] = _uiText["Contact.SuccessMessage"];
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error occurred while saving a contact message.");
            ModelState.AddModelError(string.Empty, "Unable to send your message right now. Please try again later.");
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while saving a contact message.");
            ModelState.AddModelError(string.Empty, "An unexpected error occurred while sending your message. Please try again later.");
            return View(model);
        }
    }
}
