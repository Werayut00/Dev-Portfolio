using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace DevPortfolio.Web.Services;

public class LocalImageStorageService : IImageStorageService
{
    private const string ProjectImagesRelativeFolder = "/images/projects/";
    private readonly IWebHostEnvironment _environment;

    public LocalImageStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<ImageSaveResult> SaveProjectImageAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file is null)
        {
            return new ImageSaveResult(false, null, "Please select an image file to upload.");
        }

        await using var stream = file.OpenReadStream();
        var validation = await ImageUploadValidator.ValidateAsync(
            file.FileName,
            file.ContentType,
            file.Length,
            stream,
            cancellationToken);

        if (!validation.IsValid || validation.NormalizedExtension is null)
        {
            return new ImageSaveResult(false, null, validation.ErrorMessage ?? "Invalid image file.");
        }

        var webRoot = _environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
        {
            webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");
        }

        var uploadDirectory = Path.Combine(webRoot, "images", "projects");
        Directory.CreateDirectory(uploadDirectory);

        var safeFileName = $"{Guid.NewGuid():N}{validation.NormalizedExtension}";
        var fullPath = Path.Combine(uploadDirectory, safeFileName);

        await using var outputStream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await stream.CopyToAsync(outputStream, cancellationToken);

        return new ImageSaveResult(true, $"{ProjectImagesRelativeFolder}{safeFileName}", null);
    }

    public void DeleteProjectImage(string? relativeUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl) ||
            !relativeUrl.StartsWith(ProjectImagesRelativeFolder, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fileName = Path.GetFileName(relativeUrl);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return;
        }

        var webRoot = _environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
        {
            webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");
        }

        var uploadDirectory = Path.GetFullPath(Path.Combine(webRoot, "images", "projects"));
        var targetPath = Path.GetFullPath(Path.Combine(uploadDirectory, fileName));

        if (!targetPath.StartsWith(uploadDirectory, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (File.Exists(targetPath))
        {
            File.Delete(targetPath);
        }
    }
}
