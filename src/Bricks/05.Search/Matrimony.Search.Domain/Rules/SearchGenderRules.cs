using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class SearchGenderRules
{
    public static string? OppositeOf(string? gender) => gender?.Trim().ToLowerInvariant() switch
    {
        "male" => "Female",
        "female" => "Male",
        _ => null,
    };

    public static SearchFilter? RequireSystemFilter(SearchContext context) =>
        !context.IsMemberContext ? null : FindSystemFilter(context) ?? throw SearchErrors.GenderMissing();

    public static SearchFilter? FindSystemFilter(SearchContext context) =>
        context.IsMemberContext && OppositeOf(context.MemberGender) is { } wanted
            ? new SearchFilter(SearchFieldCodes.Gender, SearchOperator.Equals, [wanted], IsSystem: true)
            : null;

    public static bool IsGenderFilter(SearchFilter filter) =>
        string.Equals(filter.FieldCode?.Trim(), SearchFieldCodes.Gender, StringComparison.OrdinalIgnoreCase);

    public static bool MatchesSystemFilter(SearchFilter manual, SearchFilter system) =>
        manual.IsPositive && manual.Values.Count == 1 && string.Equals(manual.Values[0], system.Values[0], StringComparison.OrdinalIgnoreCase);

    public static IReadOnlyList<SearchIssue> ListIssues(IReadOnlyList<SearchFilter> manual, SearchFilter? system) =>
        system is null ? []
        : manual.Where(filter => IsGenderFilter(filter) && !MatchesSystemFilter(filter, system))
            .Select(_ => new SearchIssue(SearchFieldCodes.Gender, SearchErrors.GenderLocked, $"is fixed to {system.Values[0]} from your profile."))
            .ToList();

    public static bool DropsContradicting(SearchSource source) => source is SearchSource.SavedSearch or SearchSource.Alert;

    public static IReadOnlyList<SearchFilter> Lock(IReadOnlyList<SearchFilter> manual, SearchFilter? system, bool dropsContradicting) =>
        system is null ? manual
        : ListIssues(manual, system).Count > 0 && !dropsContradicting ? throw SearchErrors.GenderLockedFor(system.Values[0])
        : manual.Where(filter => !IsGenderFilter(filter)).ToList();

    public static IReadOnlyList<SearchFilter> Prepend(SearchFilter? system, IReadOnlyList<SearchFilter> filters) =>
        system is null ? filters : [system, .. filters];
}
