namespace Matrimony.Integrations.Abstractions.Caching;

public interface ICacheStore
{
    Task<TValue?> ReadAsync<TValue>(string key, CancellationToken cancellationToken);

    Task WriteAsync<TValue>(string key, TValue value, TimeSpan lifetime, CancellationToken cancellationToken);

    Task RemoveAsync(string key, CancellationToken cancellationToken);
}
