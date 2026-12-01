namespace Matrimony.Identity.DTOs.Responses;

public sealed record ContactResponse(Guid Id, string ContactType, string Value, bool IsPrimary, bool IsVerified, DateTimeOffset? VerifiedOn, bool IsLoginEnabled);
