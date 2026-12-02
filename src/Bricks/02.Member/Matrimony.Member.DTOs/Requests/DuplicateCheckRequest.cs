namespace Matrimony.Member.DTOs.Requests;

public sealed record DuplicateCheckRequest(Guid? MemberUserId, string? ExternalMemberReference, string? MemberNumber);
