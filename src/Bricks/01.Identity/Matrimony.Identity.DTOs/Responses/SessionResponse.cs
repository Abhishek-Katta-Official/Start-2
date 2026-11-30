namespace Matrimony.Identity.DTOs.Responses;

public sealed record SessionResponse(string AccessToken, DateTimeOffset ExpiresOn, CurrentUserResponse User, bool IsNewUser);
