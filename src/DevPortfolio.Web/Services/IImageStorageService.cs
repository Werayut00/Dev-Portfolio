using Microsoft.AspNetCore.Http;

namespace DevPortfolio.Web.Services;

public record ImageSaveResult(bool Succeeded, string? RelativeUrl, string? ErrorMessage);

public interface IImageStorageService
{
    Task<ImageSaveResult> SaveProjectImageAsync(IFormFile file, CancellationToken cancellationToken = default);
    void DeleteProjectImage(string? relativeUrl);
}
