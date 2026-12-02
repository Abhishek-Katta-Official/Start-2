namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberAccessGrantResponse(Guid Id, Guid MemberId, Guid IdentityUserId, string AccessScope, DateTimeOffset GrantedOn, DateTimeOffset? ExpiresOn, DateTimeOffset? RevokedOn, Guid GrantedByUserId, Guid? RevokedByUserId, string? Reason, bool IsEffective);
