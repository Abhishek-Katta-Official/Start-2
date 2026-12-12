namespace Matrimony.Profile.DTOs.Responses;

public sealed record PhotoAccessRequestResponse(
    Guid Id,
    Guid ProfileId,
    Guid OwnerUserId,
    Guid RequesterUserId,
    string Direction,
    string Status,
    DateTimeOffset RequestedOn,
    DateTimeOffset? DecidedOn,
    DateTimeOffset? NextRequestAllowedOn,
    PhotoRequestCounterpartResponse? Counterpart);
