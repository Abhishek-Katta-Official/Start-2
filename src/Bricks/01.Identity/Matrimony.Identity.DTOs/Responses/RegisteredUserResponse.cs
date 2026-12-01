namespace Matrimony.Identity.DTOs.Responses;

public sealed record RegisteredUserResponse(UserAccountResponse User, bool IsExisting);
