using Matrimony.DataLayer.Outbox;

namespace Matrimony.DataLayer.Tests.Fakes;

public sealed class RecordingApplicationLock : IApplicationLock, IAsyncDisposable
{
    public List<string> Events { get; } = [];

    public Task<IAsyncDisposable> AcquireAsync(string resource, CancellationToken cancellationToken)
    {
        Events.Add($"acquired {resource}");
        return Task.FromResult<IAsyncDisposable>(this);
    }

    public ValueTask DisposeAsync()
    {
        Events.Add("released");
        return ValueTask.CompletedTask;
    }
}
