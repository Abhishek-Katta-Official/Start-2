using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public static class MatchOverrideRepositoryExtensions
{
    public static async Task<MatchOverride> ReplaceAsync(this IMatchOverrideRepository repository, MatchOverride replacement, CancellationToken cancellationToken)
    {
        var existing = await repository.ListForMemberAsync(replacement.MemberUserId, cancellationToken);
        foreach (var previous in existing.Where(matchOverride => matchOverride.CandidateUserId == replacement.CandidateUserId))
        {
            repository.Remove(previous);
        }
        repository.Add(replacement);
        await repository.SaveChangesAsync(cancellationToken);
        return replacement;
    }

    public static async Task<MatchOverride> RequireAsync(this IMatchOverrideRepository repository, Guid id, CancellationToken cancellationToken) =>
        await repository.FindAsync(id, cancellationToken)
        ?? throw new BusinessRuleException("matching.override_not_found", "This match override no longer exists.");
}
