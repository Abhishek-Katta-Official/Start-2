using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Files;

namespace Matrimony.Profile.Tests;

public sealed class FileUploadRuleTests
{
    [Theory]
    [InlineData(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, FileSignatures.Jpeg)]
    [InlineData(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, FileSignatures.Png)]
    [InlineData(new byte[] { 0x52, 0x49, 0x46, 0x46, 0, 0, 0, 0, 0x57, 0x45, 0x42, 0x50 }, FileSignatures.Webp)]
    [InlineData(new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D }, FileSignatures.Pdf)]
    public void DetectsFileTypesFromTheirContent(byte[] header, string expected) =>
        Assert.Equal(expected, FileSignatures.Detect(header));

    [Fact]
    public void UnknownContentIsNotDetected() =>
        Assert.Null(FileSignatures.Detect("MZ executable"u8));

    [Fact]
    public void PdfIsNotAcceptedAsAPhoto() =>
        Assert.Throws<BusinessRuleException>(() => ProfileMediaRules.EnsurePhoto(FileSignatures.Pdf, 1000, 0));

    [Fact]
    public void OversizedPhotosAreRejected() =>
        Assert.Throws<BusinessRuleException>(() => ProfileMediaRules.EnsurePhoto(FileSignatures.Jpeg, ProfileMediaRules.MaximumPhotoBytes + 1, 0));

    [Fact]
    public void PhotoLimitIsEnforced() =>
        Assert.Throws<BusinessRuleException>(() => ProfileMediaRules.EnsurePhoto(FileSignatures.Jpeg, 1000, ProfileMediaRules.MaximumPhotos));

    [Fact]
    public void PdfDocumentsAreAccepted() =>
        Assert.Equal(FileSignatures.Pdf, ProfileMediaRules.EnsureDocument(FileSignatures.Pdf, 1000, 0));
}
