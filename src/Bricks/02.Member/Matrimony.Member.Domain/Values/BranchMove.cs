using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Values;

public sealed record BranchMove(Guid BranchId, BranchAssignmentReason Reason, string? Remarks);
