using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Repositories;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public static class MatchRecommendationRepositoryExtensions
{
    public static async Task ReplaceForDayAsync(this IMatchRecommendationRepository repository, Guid memberUserId, DateOnly day, IReadOnlyList<MatchRecommendation> replacements, CancellationToken cancellationToken)
    {
        repository.RemoveRange(await repository.ListActiveForMemberOnAsync(memberUserId, day, cancellationToken));
        repository.AddRange(replacements);
        await repository.SaveChangesAsync(cancellationToken);
    }
}
