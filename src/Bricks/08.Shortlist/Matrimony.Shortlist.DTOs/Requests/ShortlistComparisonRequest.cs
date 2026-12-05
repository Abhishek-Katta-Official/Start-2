namespace Matrimony.Shortlist.DTOs.Requests;

public sealed record ShortlistComparisonRequest(IReadOnlyList<Guid> ShortlistItemIds);
