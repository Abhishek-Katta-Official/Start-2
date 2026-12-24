using Matrimony.SharedKernel.Files;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileMediaRules
{
    public const int MaximumPhotos = 10;
    public const long MaximumPhotoBytes = 5 * 1024 * 1024;
    public const long MaximumDocumentBytes = 10 * 1024 * 1024;
    public const int MaximumDocuments = 20;

    public static readonly IReadOnlySet<string> PhotoTypes = new HashSet<string> { FileSignatures.Jpeg, FileSignatures.Png, FileSignatures.Webp };

    public static readonly IReadOnlySet<string> DocumentTypes = new HashSet<string> { FileSignatures.Pdf, FileSignatures.Jpeg, FileSignatures.Png };

    public static string EnsurePhoto(string? detectedType, long sizeInBytes, int existingPhotos)
    {
        if (existingPhotos >= MaximumPhotos) throw ProfileErrors.InvalidUpload($"A profile can have at most {MaximumPhotos} photos. Remove one first.");
        return EnsureFile(detectedType, sizeInBytes, PhotoTypes, MaximumPhotoBytes, "JPG, PNG or WebP image");
    }

    public static string EnsureDocument(string? detectedType, long sizeInBytes, int existingDocuments)
    {
        if (existingDocuments >= MaximumDocuments) throw ProfileErrors.InvalidUpload($"A profile can have at most {MaximumDocuments} documents.");
        return EnsureFile(detectedType, sizeInBytes, DocumentTypes, MaximumDocumentBytes, "PDF, JPG or PNG file");
    }

    private static string EnsureFile(string? detectedType, long sizeInBytes, IReadOnlySet<string> allowed, long maximumBytes, string description)
    {
        if (sizeInBytes <= 0 || sizeInBytes > maximumBytes) throw ProfileErrors.InvalidUpload($"The file must be smaller than {maximumBytes / (1024 * 1024)} MB.");
        if (detectedType is null || !allowed.Contains(detectedType)) throw ProfileErrors.InvalidUpload($"Upload a {description}. The file content does not match an allowed type.");
        return detectedType;
    }
}
