namespace Matrimony.DataLayer.Outbox;

internal sealed class OutboxLane
{
    private readonly SemaphoreSlim turn = new(1, 1);

    private int waiting;

    public bool TryQueue() => Interlocked.CompareExchange(ref waiting, 1, 0) == 0;

    public async Task RunAsync(Func<Task> drain, CancellationToken cancellationToken)
    {
        await TakeTurnAsync(cancellationToken);
        try
        {
            await drain();
        }
        finally
        {
            turn.Release();
        }
    }

    private async Task TakeTurnAsync(CancellationToken cancellationToken)
    {
        try
        {
            await turn.WaitAsync(cancellationToken);
        }
        finally
        {
            Interlocked.Exchange(ref waiting, 0);
        }
    }
}
