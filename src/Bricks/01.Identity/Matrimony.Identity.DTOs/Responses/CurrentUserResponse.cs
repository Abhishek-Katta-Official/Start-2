namespace Matrimony.Identity.DTOs.Responses;

public sealed record CurrentUserResponse(Guid UserId, string PhoneNumber, string Role, bool IsStaff);
