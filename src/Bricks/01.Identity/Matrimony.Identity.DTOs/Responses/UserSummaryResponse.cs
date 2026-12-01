namespace Matrimony.Identity.DTOs.Responses;

public sealed record UserSummaryResponse(Guid Id, Guid PublicId, string? DisplayName, string? Email, string? PhoneNumber, string Role, string Status, bool IsEmailVerified, bool IsPhoneVerified, bool IsMfaEnabled, DateTimeOffset? LastSignInOn, DateTimeOffset CreatedOn);
