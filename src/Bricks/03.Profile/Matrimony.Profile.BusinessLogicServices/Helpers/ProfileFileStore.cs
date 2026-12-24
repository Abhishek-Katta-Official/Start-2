using Matrimony.Integrations.Abstractions.Storage;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.SharedKernel.Files;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileFileStore(IFileStorage storage)
{
    public const string PhotoContainer = "profile-photos";

    public const string DocumentContainer = "profile-documents";

    public async Task<ProfileUploadFile> StoreAsync(ProfileUpload upload, string container, Func<string?, long, string> validate, CancellationToken cancellationToken)
    {
        await using var buffer = new MemoryStream();
        await upload.Content.CopyToAsync(buffer, cancellationToken);
        var contentType = validate(FileSignatures.Detect(buffer.GetBuffer().AsSpan(0, (int)Math.Min(buffer.Length, FileSignatures.HeaderLength))), buffer.Length);
        buffer.Position = 0;
        var stored = await storage.UploadAsync(new StoredFileRequest(container, SafeFileName(upload.FileName), contentType, buffer), cancellationToken);
        return new ProfileUploadFile(stored.Key, SafeFileName(upload.FileName), contentType, stored.SizeInBytes);
    }

    public Task<Stream> OpenAsync(string storageKey, CancellationToken cancellationToken) => storage.OpenReadAsync(storageKey, cancellationToken);

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken) => storage.DeleteAsync(storageKey, cancellationToken);

    private static string SafeFileName(string fileName) =>
        Path.GetFileName(fileName) is { Length: > 0 } name ? name[..Math.Min(name.Length, 150)] : "upload";
}
