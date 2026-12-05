using Matrimony.SharedKernel;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistComparisonRules
{
    public const int MinimumCandidates = 2;

    public const int DefaultMaxCandidates = 4;

    public const string NotProvided = "Not provided";

    public const string NotAvailable = "Not available";

    public static IReadOnlyList<Guid> EnsureValidSelection(IReadOnlyList<Guid>? itemIds, int maximum) =>
        (itemIds ?? []).Distinct().ToList() is { Count: var count } distinct && count >= MinimumCandidates && count <= maximum
            ? distinct
            : throw new BusinessRuleException("shortlist.invalid_comparison_count", $"Pick between {MinimumCandidates} and {maximum} saved profiles to compare.");
}
