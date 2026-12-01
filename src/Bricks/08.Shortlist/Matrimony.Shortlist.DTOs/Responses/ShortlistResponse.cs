namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistResponse(IReadOnlyList<ShortlistEntryResponse> Items, int Limit, bool HasPaidPlan);
