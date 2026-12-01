using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public static class InterestProfileSourceExtensions
{
    public static async Task RequirePublishedAsync(this IMatchProfileSource source, Guid userId, string code, string message, CancellationToken cancellationToken)
    {
        if (await source.FindPublishedAsync(userId, cancellationToken) is null)
        {
            throw new BusinessRuleException(code, message);
        }
    }

    public static async Task<IReadOnlyDictionary<Guid, MatchProfileSnapshot>> MapPublishedByUserAsync(this IMatchProfileSource source, CancellationToken cancellationToken) =>
        (await source.ListPublishedAsync(cancellationToken)).ToDictionary(profile => profile.UserId);
}
