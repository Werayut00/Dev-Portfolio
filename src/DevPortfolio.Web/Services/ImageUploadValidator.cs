namespace DevPortfolio.Web.Services;

public record ImageValidationResult(bool IsValid, string? ErrorMessage, string? NormalizedExtension = null);

public static class ImageUploadValidator
{
    public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly Dictionary<string, string[]> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        [".png"] = new[] { "image/png" },
        [".jpg"] = new[] { "image/jpeg" },
        [".jpeg"] = new[] { "image/jpeg" },
        [".webp"] = new[] { "image/webp" }
    };

    public static async Task<ImageValidationResult> ValidateAsync(
        string fileName,
        string contentType,
        long length,
        Stream contentStream,
        CancellationToken cancellationToken = default)
    {
        if (length <= 0)
        {
            return new ImageValidationResult(false, "Uploaded image file is empty.");
        }

        if (length > MaxFileSizeBytes)
        {
            return new ImageValidationResult(false, "Image file size must not exceed 5 MB.");
        }

        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.TryGetValue(extension, out var validMimeTypes))
        {
            return new ImageValidationResult(false, "Only PNG, JPG, JPEG, and WEBP image files are allowed.");
        }

        if (!validMimeTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
        {
            return new ImageValidationResult(false, "Image MIME type does not match the file extension.");
        }

        var header = new byte[12];
        var bytesRead = await contentStream.ReadAsync(header.AsMemory(0, header.Length), cancellationToken);
        if (contentStream.CanSeek)
        {
            contentStream.Position = 0;
        }

        if (!MatchesSignature(extension, header, bytesRead))
        {
            return new ImageValidationResult(false, "File contents do not match a valid PNG, JPEG, or WEBP image.");
        }

        var normalizedExtension = extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
            ? ".jpg"
            : extension.ToLowerInvariant();

        return new ImageValidationResult(true, null, normalizedExtension);
    }

    private static bool MatchesSignature(string extension, byte[] header, int bytesRead)
    {
        if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
        {
            return bytesRead >= 8 &&
                   header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                   header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;
        }

        if (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            return bytesRead >= 3 &&
                   header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        }

        if (extension.Equals(".webp", StringComparison.OrdinalIgnoreCase))
        {
            return bytesRead >= 12 &&
                   header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F' &&
                   header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P';
        }

        return false;
    }
}
