namespace Matrimony.Identity.DTOs.Responses;

public sealed record UserAccountResponse(Guid Id, string? PhoneNumber, string Role, string Status, DateTimeOffset CreatedOn, DateTimeOffset? LastSignInOn);
