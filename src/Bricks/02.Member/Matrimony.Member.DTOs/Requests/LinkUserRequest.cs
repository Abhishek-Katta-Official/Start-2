namespace Matrimony.Member.DTOs.Requests;

public sealed record LinkUserRequest(Guid? IdentityUserId, string RelationshipType, bool IsPrimary, bool CanManageMembership, bool CanEditProfile, bool CanReceiveNotifications, string? Reason);
