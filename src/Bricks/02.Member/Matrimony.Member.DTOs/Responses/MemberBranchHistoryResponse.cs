namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberBranchHistoryResponse(Guid Id, Guid MemberTenantId, Guid BranchId, DateTimeOffset AssignedOn, DateTimeOffset? UnassignedOn, string AssignmentReason, string? Remarks, Guid AssignedByUserId);
