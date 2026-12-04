using Matrimony.Search.Domain.Entities;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Search.Domain.Values;

public sealed record CandidateResults(IReadOnlyList<CandidateSearchDocument> Items, int TotalCount, IReadOnlyDictionary<Guid, MatchScore> Scores, bool IsCompatibilityAvailable, int DurationMs = 0);
