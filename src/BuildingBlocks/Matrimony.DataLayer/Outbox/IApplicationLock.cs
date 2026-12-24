namespace Matrimony.DataLayer.Outbox;

public interface IApplicationLock
{
    Task<IAsyncDisposable> AcquireAsync(string resource, CancellationToken cancellationToken);
}
