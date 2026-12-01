using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public static class MatchProfileSourceExtensions
{
    public static async Task<MatchProfileSnapshot> RequirePublishedAsync(this IMatchProfileSource source, Guid userId, CancellationToken cancellationToken) =>
        await source.FindPublishedAsync(userId, cancellationToken)
        ?? throw new BusinessRuleException("matching.profile_not_published", "Recommendations work only with verified, published profiles.");

    public static async Task<IReadOnlyDictionary<Guid, MatchProfileSnapshot>> MapPublishedByUserAsync(this IMatchProfileSource source, CancellationToken cancellationToken) =>
        (await source.ListPublishedAsync(cancellationToken)).ToDictionary(profile => profile.UserId);
}
