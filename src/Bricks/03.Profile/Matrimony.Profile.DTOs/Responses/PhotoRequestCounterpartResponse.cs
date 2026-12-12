namespace Matrimony.Profile.DTOs.Responses;

public sealed record PhotoRequestCounterpartResponse(Guid ProfileId, string ProfileNumber, string DisplayName, string Initials, int? Age, string? Headline);
