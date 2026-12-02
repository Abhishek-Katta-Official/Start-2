using Matrimony.Integrations.Abstractions.Storage;
using Matrimony.Integrations.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Matrimony.Integrations.Storage;

public sealed class LocalDiskFileStorage(IOptions<IntegrationOptions> options, IHostEnvironment environment) : IFileStorage
{
    private string Root => Path.Combine(environment.ContentRootPath, options.Value.LocalFileRoot);

    public async Task<StoredFile> UploadAsync(StoredFileRequest request, CancellationToken cancellationToken)
    {
        var key = LocalFileKeys.Create(request.Container, request.FileName);
        var path = LocalFileKeys.ResolvePath(Root, key);
        await using var file = File.Create(path);
        await request.Content.CopyToAsync(file, cancellationToken);
        return new StoredFile(key, request.ContentType, file.Length);
    }

    public Task<Uri> CreateReadUrlAsync(string key, TimeSpan lifetime, CancellationToken cancellationToken) =>
        Task.FromResult(new Uri(LocalFileKeys.ResolvePath(Root, key)));

    public Task<Stream> OpenReadAsync(string key, CancellationToken cancellationToken) =>
        Task.FromResult<Stream>(File.OpenRead(LocalFileKeys.ResolvePath(Root, key)));

    public Task DeleteAsync(string key, CancellationToken cancellationToken)
    {
        File.Delete(LocalFileKeys.ResolvePath(Root, key));
        return Task.CompletedTask;
    }
}
