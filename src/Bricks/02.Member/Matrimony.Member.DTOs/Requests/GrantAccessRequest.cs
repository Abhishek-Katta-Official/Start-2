namespace Matrimony.Member.DTOs.Requests;

public sealed record GrantAccessRequest(Guid IdentityUserId, string AccessScope, DateTimeOffset? ExpiresOn, string? Reason);
