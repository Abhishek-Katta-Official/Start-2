using Matrimony.Branch.Domain.Entities;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Branch.Domain.Rules;

public static class TransferRules
{
    public const int AnswerDays = 30;

    public static void EnsureDestination(BureauBranch from, BureauBranch? to)
    {
        if (to is null || to.TenantId != from.TenantId) throw BranchErrors.Invalid("transfer_other_bureau", "Choose a branch of the same bureau.");
        if (to.Id == from.Id) throw BranchErrors.Invalid("transfer_same_branch", "The member is already at this branch.");
        if (!to.IsActive) throw BranchErrors.Unavailable();
    }

    public static void EnsureServed(string? memberStatus)
    {
        if (MemberStatusRules.IsStopped(memberStatus)) throw BranchErrors.Invalid("member_stopped", "This membership isn't active right now.");
    }
}
