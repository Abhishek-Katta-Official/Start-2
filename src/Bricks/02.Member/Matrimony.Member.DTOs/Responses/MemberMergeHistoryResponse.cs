namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberMergeHistoryResponse(Guid Id, Guid SourceMemberId, Guid TargetMemberId, string MergeReason, DateTimeOffset MergedOn, Guid MergedByUserId, string? MergeReference, string MergePlan);
