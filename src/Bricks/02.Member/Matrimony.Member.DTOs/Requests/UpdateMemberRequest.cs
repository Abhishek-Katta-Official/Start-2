namespace Matrimony.Member.DTOs.Requests;

public sealed record UpdateMemberRequest(string? MemberType, bool? IsTestRecord);
