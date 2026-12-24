namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class CandidateRefreshGate
{
    private const int StripeCount = 64;

    private readonly SemaphoreSlim[] stripes = Enumerable.Range(0, StripeCount).Select(_ => new SemaphoreSlim(1, 1)).ToArray();

    public async Task RunAsync(Guid candidateUserId, Func<Task> refresh, CancellationToken cancellationToken)
    {
        var stripe = stripes[(uint)candidateUserId.GetHashCode() % StripeCount];
        await stripe.WaitAsync(cancellationToken);
        try
        {
            await refresh();
        }
        finally
        {
            stripe.Release();
        }
    }
}
