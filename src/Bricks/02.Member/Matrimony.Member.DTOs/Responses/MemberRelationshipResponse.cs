namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberRelationshipResponse(Guid Id, Guid MemberId, Guid RelatedMemberId, string? RelatedMemberNumber, string RelationshipType, string Status, bool IsVerified, DateTimeOffset CreatedOn);
