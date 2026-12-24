namespace Matrimony.Member.Domain.Rules;

public static class BranchMoveRules
{
    public static void EnsureFirstPlacement(Guid? currentBranchId, Guid branchId)
    {
        if (currentBranchId is { } current && current != branchId) throw MemberErrors.MoveNeedsRequest();
    }

    public static void EnsureStillAt(Guid? currentBranchId, Guid expectedBranchId)
    {
        if (currentBranchId != expectedBranchId) throw MemberErrors.BranchChanged();
    }
}
