using Matrimony.Integrations.Abstractions.Storage;

namespace Matrimony.Verification.Tests.Fakes;

public sealed class InMemoryFileStorage : IFileStorage
{
    public Dictionary<string, byte[]> Files { get; } = [];

    public async Task<StoredFile> UploadAsync(StoredFileRequest request, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await request.Content.CopyToAsync(buffer, cancellationToken);
        var key = $"{request.Container}/{Guid.NewGuid()}";
        Files[key] = buffer.ToArray();
        return new StoredFile(key, request.ContentType, buffer.Length);
    }

    public Task<Uri> CreateReadUrlAsync(string key, TimeSpan lifetime, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<Stream> OpenReadAsync(string key, CancellationToken cancellationToken) => Task.FromResult<Stream>(new MemoryStream(Files[key]));

    public Task DeleteAsync(string key, CancellationToken cancellationToken) => Task.FromResult(Files.Remove(key));
}
