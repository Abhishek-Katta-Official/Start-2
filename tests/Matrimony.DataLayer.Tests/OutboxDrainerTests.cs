using Matrimony.DataLayer.Outbox;
using Matrimony.DataLayer.Tests.Fakes;

namespace Matrimony.DataLayer.Tests;

public sealed class OutboxDrainerTests
{
    private const string Outbox = "profile.outbox-dispatch";

    private readonly RecordingApplicationLock applicationLock = new();

    [Fact]
    public async Task HoldsTheLockWhileItDispatches()
    {
        await new OutboxDrainer(applicationLock).DrainAsync(Outbox, 10, _ => Record("dispatched", 0), CancellationToken.None);

        Assert.Equal([$"acquired {Outbox}", "dispatched", "released"], applicationLock.Events);
    }

    [Fact]
    public async Task KeepsDispatchingWhileBatchesAreFull()
    {
        var remaining = new Queue<int>([10, 10, 3]);

        await new OutboxDrainer(applicationLock).DrainAsync(Outbox, 10, _ => Task.FromResult(remaining.Dequeue()), CancellationToken.None);

        Assert.Empty(remaining);
    }

    [Fact]
    public async Task MergesRequestsThatArriveDuringADispatchIntoOneMoreRun()
    {
        var (drainer, release) = (new OutboxDrainer(applicationLock), new TaskCompletionSource<int>());

        var requests = Enumerable.Range(0, 20).Select(_ => drainer.DrainAsync(Outbox, 10, _ => release.Task, CancellationToken.None)).ToList();
        release.SetResult(0);
        await Task.WhenAll(requests);

        Assert.Equal(2, applicationLock.Events.Count(entry => entry == "released"));
    }

    [Fact]
    public async Task ReleasesTheLockAndAcceptsNewWorkAfterAFailure()
    {
        var drainer = new OutboxDrainer(applicationLock);

        await Assert.ThrowsAsync<InvalidOperationException>(() => drainer.DrainAsync(Outbox, 10, _ => throw new InvalidOperationException(), CancellationToken.None));
        await drainer.DrainAsync(Outbox, 10, _ => Record("dispatched", 0), CancellationToken.None);

        Assert.Equal(["released", $"acquired {Outbox}", "dispatched", "released"], applicationLock.Events.Skip(1));
    }

    private Task<int> Record(string entry, int count)
    {
        applicationLock.Events.Add(entry);
        return Task.FromResult(count);
    }
}
