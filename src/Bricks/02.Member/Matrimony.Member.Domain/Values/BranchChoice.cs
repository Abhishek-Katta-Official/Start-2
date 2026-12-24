using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Values;

public sealed record BranchChoice(Guid? FromBranchId, Guid ToBranchId)
{
    public BranchAssignmentReason Reason => FromBranchId is null ? BranchAssignmentReason.Initial : BranchAssignmentReason.Reassignment;
}
