namespace Matrimony.Integrations.Abstractions.Storage;

public interface IFileStorage
{
    Task<StoredFile> UploadAsync(StoredFileRequest request, CancellationToken cancellationToken);

    Task<Uri> CreateReadUrlAsync(string key, TimeSpan lifetime, CancellationToken cancellationToken);

    Task<Stream> OpenReadAsync(string key, CancellationToken cancellationToken);

    Task DeleteAsync(string key, CancellationToken cancellationToken);
}
