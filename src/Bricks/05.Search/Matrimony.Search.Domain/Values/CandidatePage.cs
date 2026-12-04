using Matrimony.Search.Domain.Entities;

namespace Matrimony.Search.Domain.Values;

public sealed record CandidatePage(IReadOnlyList<CandidateSearchDocument> Items, int TotalCount);
