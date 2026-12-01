using Matrimony.Integrations.Abstractions.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace Matrimony.Integrations.Caching;

public sealed class MemoryCacheStore(IMemoryCache cache) : ICacheStore
{
    public Task<TValue?> ReadAsync<TValue>(string key, CancellationToken cancellationToken) =>
        Task.FromResult(cache.TryGetValue(key, out TValue? value) ? value : default);

    public Task WriteAsync<TValue>(string key, TValue value, TimeSpan lifetime, CancellationToken cancellationToken)
    {
        cache.Set(key, value, lifetime);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken)
    {
        cache.Remove(key);
        return Task.CompletedTask;
    }
}
