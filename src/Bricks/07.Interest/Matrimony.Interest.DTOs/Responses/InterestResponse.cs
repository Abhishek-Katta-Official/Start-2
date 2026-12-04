namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestResponse(
    Guid Id,
    string InterestNumber,
    string Direction,
    Guid OtherUserId,
    string OtherDisplayName,
    string OtherInitials,
    int? OtherAge,
    string? OtherCity,
    string? OtherReligion,
    string? OtherOccupation,
    string? Message,
    string Status,
    string Source,
    DateTimeOffset SentOn,
    DateTimeOffset ExpiresOn,
    DateTimeOffset? RespondedOn,
    DateTimeOffset? ClosedOn,
    bool IsSentOnBehalf,
    Guid? ConnectionId,
    IReadOnlyList<string> AvailableActions);
