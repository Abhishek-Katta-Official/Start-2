using System.Collections.Concurrent;
using Matrimony.SharedKernel.Outbox;

namespace Matrimony.DataLayer.Outbox;

public sealed class OutboxDrainer(IApplicationLock applicationLock) : IOutboxDrainer
{
    private readonly ConcurrentDictionary<string, OutboxLane> lanes = new();

    public Task DrainAsync(string outboxName, int batchSize, Func<CancellationToken, Task<int>> dispatchBatch, CancellationToken cancellationToken)
    {
        var lane = lanes.GetOrAdd(outboxName, _ => new OutboxLane());
        return lane.TryQueue()
            ? lane.RunAsync(() => DrainLockedAsync(outboxName, batchSize, dispatchBatch, cancellationToken), cancellationToken)
            : Task.CompletedTask;
    }

    private async Task DrainLockedAsync(string outboxName, int batchSize, Func<CancellationToken, Task<int>> dispatchBatch, CancellationToken cancellationToken)
    {
        await using var held = await applicationLock.AcquireAsync(outboxName, cancellationToken);
        while (await dispatchBatch(cancellationToken) >= batchSize)
        {
            cancellationToken.ThrowIfCancellationRequested();
        }
    }
}
