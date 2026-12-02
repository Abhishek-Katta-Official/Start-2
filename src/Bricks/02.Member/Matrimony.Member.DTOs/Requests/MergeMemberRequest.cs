namespace Matrimony.Member.DTOs.Requests;

public sealed record MergeMemberRequest(Guid TargetMemberId, string Reason, bool Confirm);
