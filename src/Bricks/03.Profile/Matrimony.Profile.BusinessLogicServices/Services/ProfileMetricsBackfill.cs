using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileMetricsBackfill(IMemberProfileRepository profiles, ProfileFieldConfigurationResolver configuration, ProfileMetricsRefresher metrics, ProfileChangeCommitter committer)
{
    public const string JobName = "profile.metrics-backfill";

    public const int BatchSize = 500;

    public static Task RefreshPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<ProfileMetricsBackfill>().RefreshAsync(cancellationToken);

    public async Task<int> RefreshAsync(CancellationToken cancellationToken)
    {
        var pending = await profiles.ListWithoutMetricsAsync(BatchSize, cancellationToken);
        foreach (var profile in pending)
        {
            metrics.Refresh(profile, await configuration.ResolveForMemberAsync(profile.OwnerUserId, cancellationToken));
        }
        await committer.CommitAsync(cancellationToken);
        return pending.Count;
    }
}
