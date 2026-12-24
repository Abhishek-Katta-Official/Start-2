namespace Matrimony.SharedKernel.Outbox;

public interface IOutboxDrainer
{
    Task DrainAsync(string outboxName, int batchSize, Func<CancellationToken, Task<int>> dispatchBatch, CancellationToken cancellationToken);
}
