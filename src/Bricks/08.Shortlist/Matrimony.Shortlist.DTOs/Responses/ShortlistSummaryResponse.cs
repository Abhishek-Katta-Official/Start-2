namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistSummaryResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsDefault,
    string Status,
    int DisplayOrder,
    int CandidateCount,
    DateTimeOffset LastActivityOn);
