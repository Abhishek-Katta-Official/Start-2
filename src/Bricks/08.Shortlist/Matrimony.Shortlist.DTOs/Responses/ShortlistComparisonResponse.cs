namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistComparisonResponse(IReadOnlyList<ShortlistComparisonCandidateResponse> Candidates, IReadOnlyList<ShortlistComparisonRowResponse> Rows, int MaxCandidates);
