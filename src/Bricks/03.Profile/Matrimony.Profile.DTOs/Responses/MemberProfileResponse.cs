namespace Matrimony.Profile.DTOs.Responses;

public sealed record MemberProfileResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
