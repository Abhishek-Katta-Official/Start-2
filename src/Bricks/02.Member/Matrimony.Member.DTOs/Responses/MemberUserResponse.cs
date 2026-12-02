namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberUserResponse(Guid Id, Guid MemberId, Guid? IdentityUserId, string RelationshipType, bool IsPrimary, bool CanManageMembership, bool CanEditProfile, bool CanReceiveNotifications, string Status, DateTimeOffset? LinkedOn, DateTimeOffset? RevokedOn, string? RevocationReason, DateTimeOffset? InvitationSentOn, string? LinkReason);
