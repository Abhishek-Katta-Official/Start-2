namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestConnectionResponse(
    Guid Id,
    Guid OtherUserId,
    string OtherDisplayName,
    string OtherInitials,
    int? OtherAge,
    string? OtherCity,
    string? OtherOccupation,
    string Status,
    Guid EstablishedByInterestId,
    DateTimeOffset EstablishedOn,
    DateTimeOffset? ClosedOn,
    string? ClosureReason,
    bool CanClose,
    InterestNextActionsResponse NextActions);
