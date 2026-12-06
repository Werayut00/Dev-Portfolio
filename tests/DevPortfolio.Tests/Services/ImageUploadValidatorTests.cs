using System.Text;
using DevPortfolio.Web.Services;

namespace DevPortfolio.Tests.Services;

public class ImageUploadValidatorTests
{
    [Fact]
    public async Task ValidateAsync_ValidPngHeader_Passes()
    {
        var pngBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D };
        await using var stream = new MemoryStream(pngBytes);

        var result = await ImageUploadValidator.ValidateAsync("screenshot.png", "image/png", pngBytes.Length, stream);

        Assert.True(result.IsValid);
        Assert.Equal(".png", result.NormalizedExtension);
    }

    [Fact]
    public async Task ValidateAsync_ValidJpegHeader_PassesAndNormalizesExtension()
    {
        var jpegBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 };
        await using var stream = new MemoryStream(jpegBytes);

        var result = await ImageUploadValidator.ValidateAsync("photo.JPEG", "image/jpeg", jpegBytes.Length, stream);

        Assert.True(result.IsValid);
        Assert.Equal(".jpg", result.NormalizedExtension);
    }

    [Fact]
    public async Task ValidateAsync_SpoofedPngWithScriptContent_FailsSignatureCheck()
    {
        var fakeBytes = Encoding.UTF8.GetBytes("<script>alert('xss')</script>");
        await using var stream = new MemoryStream(fakeBytes);

        var result = await ImageUploadValidator.ValidateAsync("evil.png", "image/png", fakeBytes.Length, stream);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_DisallowedExtensionOrOversizedFile_Fails()
    {
        var svgBytes = Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg'></svg>");
        await using var svgStream = new MemoryStream(svgBytes);
        var svgResult = await ImageUploadValidator.ValidateAsync("icon.svg", "image/svg+xml", svgBytes.Length, svgStream);
        Assert.False(svgResult.IsValid);

        var pngBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        await using var pngStream = new MemoryStream(pngBytes);
        var oversized = await ImageUploadValidator.ValidateAsync(
            "huge.png",
            "image/png",
            ImageUploadValidator.MaxFileSizeBytes + 1,
            pngStream);
        Assert.False(oversized.IsValid);
    }

    [Theory]
    [InlineData("Factory Monitoring Dashboard", "factory-monitoring-dashboard")]
    [InlineData("  C# / ASP.NET Core MVC!  ", "c-aspnet-core-mvc")]
    [InlineData("SportComplex---2026", "sportcomplex-2026")]
    public void SlugHelper_Normalize_ProducesUrlSafeSlug(string input, string expected)
    {
        Assert.Equal(expected, SlugHelper.Normalize(input));
    }
}
