namespace Matrimony.Identity.DTOs.Responses;

public sealed record CurrentUserResponse(Guid UserId, string? PhoneNumber, string Role, bool IsStaff, string? DisplayName = null, string? Email = null, string AccountStatus = "Active", bool IsEmailVerified = false, bool IsPhoneVerified = false, bool HasPassword = false);
