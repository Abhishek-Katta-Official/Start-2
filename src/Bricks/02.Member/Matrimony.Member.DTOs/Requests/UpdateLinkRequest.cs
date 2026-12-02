namespace Matrimony.Member.DTOs.Requests;

public sealed record UpdateLinkRequest(string RelationshipType, bool IsPrimary, bool CanManageMembership, bool CanEditProfile, bool CanReceiveNotifications);
