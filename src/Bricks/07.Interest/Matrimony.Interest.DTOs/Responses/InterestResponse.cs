namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestResponse(
    Guid Id,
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
    DateTimeOffset SentOn,
    DateTimeOffset ExpiresOn,
    DateTimeOffset? RespondedOn,
    bool IsSentOnBehalf);
