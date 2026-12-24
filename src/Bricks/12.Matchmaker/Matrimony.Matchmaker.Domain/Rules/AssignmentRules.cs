using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class AssignmentRules
{
    public static void EnsureBranch(MatchmakerStaff matchmaker, Guid branchId)
    {
        if (matchmaker.BranchId != branchId) throw MatchmakerErrors.Invalid("wrong_branch", "This matchmaker works at another branch. Choose one from the member's branch.");
    }

    public static void EnsureActive(MatchmakerStaff matchmaker)
    {
        if (!matchmaker.IsActive) throw MatchmakerErrors.Invalid("not_active", "This matchmaker isn't working with members right now.");
    }

    public static void EnsureOtherPerson(MatchmakerStaff matchmaker, Guid memberUserId)
    {
        if (matchmaker.UserId == memberUserId) throw MatchmakerErrors.Conflict("A matchmaker can't look after their own membership.");
    }

    public static void EnsureServed(string? memberStatus)
    {
        if (MemberStatusRules.IsStopped(memberStatus)) throw MatchmakerErrors.Conflict("This membership isn't active right now.");
    }
}
