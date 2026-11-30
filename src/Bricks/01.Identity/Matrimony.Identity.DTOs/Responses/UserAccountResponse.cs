namespace Matrimony.Identity.DTOs.Responses;

public sealed record UserAccountResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
