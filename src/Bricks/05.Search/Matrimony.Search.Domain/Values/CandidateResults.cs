using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Search.Domain.Values;

public sealed record CandidateResults(IReadOnlyList<CandidateSearchDocument> Items, int TotalCount, IReadOnlyDictionary<Guid, MatchScore> Scores, bool IsCompatibilityAvailable, int DurationMs = 0)
{
    public CandidateExclusions Exclusions { get; init; } = CandidateExclusions.None;

    public IReadOnlyDictionary<Guid, ActivityBand> ActivityBands { get; init; } = new Dictionary<Guid, ActivityBand>();
}
