using Matrimony.Subscription.BusinessLogicServices.Helpers;
using Matrimony.Subscription.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class SubscriptionExpiryRunner(IPlanSubscriptionRepository subscriptions, SubscriptionRecorder recorder, SubscriptionCommitter committer, TimeProvider timeProvider)
{
    public const string JobName = "subscription.expiry";

    public const int BatchSize = 500;

    public static Task ExpireDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<SubscriptionExpiryRunner>().RunAsync(cancellationToken);

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var due = await subscriptions.ListDueToExpireAsync(now, BatchSize, cancellationToken);
        foreach (var subscription in due) recorder.Record(subscription, subscription.ExpireIfDue(now)!, null);
        await committer.CommitAsync(cancellationToken);
        return due.Count;
    }
}
