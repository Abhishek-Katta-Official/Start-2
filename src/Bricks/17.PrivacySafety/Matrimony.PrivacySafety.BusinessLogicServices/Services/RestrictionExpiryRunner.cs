using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class RestrictionExpiryRunner(ISafetyRestrictionRepository restrictions, RestrictionEvents events, PrivacySafetyCommitter committer, TimeProvider timeProvider)
{
    public const string JobName = "privacy-safety.restriction-expiry";

    public const int BatchSize = 200;

    public static Task ExpireDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<RestrictionExpiryRunner>().RunAsync(cancellationToken);

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var due = await restrictions.ListDueToExpireAsync(now, BatchSize, cancellationToken);
        foreach (var restriction in due.Where(restriction => restriction.ExpireIfDue(now)).ToList()) events.RaiseRemoved(restriction);
        await committer.CommitAsync(cancellationToken);
        return due.Count;
    }
}
