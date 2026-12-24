using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class ContactedExclusionRules
{
    public static bool DefaultFor(SearchActorKind kind) => kind is SearchActorKind.Member or SearchActorKind.Delegate;

    public static bool Resolve(SearchContext context, bool? requested) =>
        context.IsMemberContext && (requested ?? DefaultFor(context.ActorKind));

    public static IReadOnlyList<Guid> ListExcluded(Guid memberUserId, IReadOnlyList<Guid> withheldUserIds, IReadOnlyList<Guid> contactedUserIds, bool excludesContacted) =>
        new[] { memberUserId }.Concat(withheldUserIds).Concat(excludesContacted ? contactedUserIds : []).Distinct().ToList();

    public static string? FindStanding(Guid candidateUserId, CandidateExclusions exclusions) =>
        exclusions.IsContactedExcluded ? null : exclusions.InterestStandings.GetValueOrDefault(candidateUserId);
}
