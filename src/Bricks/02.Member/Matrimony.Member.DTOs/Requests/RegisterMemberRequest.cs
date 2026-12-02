namespace Matrimony.Member.DTOs.Requests;

public sealed record RegisterMemberRequest(string RegistrationKind, string? RegistrationChannel, string? MemberSourceCode, Guid? MemberUserId, string? ProfileFor, string? ManagerRelationship, bool? CanManageMembership, bool? CanEditProfile, bool? CanReceiveNotifications, Guid? BranchId, string? ExternalMemberReference, string? RegistrationReference, Guid? ReferralMemberId, IReadOnlyList<ConsentDecisionRequest>? Consents, Dictionary<string, string>? Metadata, string? IdempotencyKey, bool IsTestRecord = false);
