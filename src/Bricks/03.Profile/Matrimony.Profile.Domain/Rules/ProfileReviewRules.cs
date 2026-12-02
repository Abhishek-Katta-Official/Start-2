using Matrimony.Profile.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileReviewRules
{
    public static void EnsureInReview(MemberProfileStatus status)
    {
        if (status != MemberProfileStatus.Submitted)
        {
            throw new BusinessRuleException("profile.not_in_review", $"Only submitted profiles can be reviewed; this one is {status}.");
        }
    }

    public static string RequireReason(string? reason) =>
        reason.TrimToNull() ?? throw new BusinessRuleException("profile.reason_required", "Give the member a reason for the rejection.");

    public static void EnsureEditable(MemberProfileStatus status, ProfileEditor editor)
    {
        if (status == MemberProfileStatus.Archived || (editor != ProfileEditor.Staff && status is MemberProfileStatus.Submitted or MemberProfileStatus.Suspended))
        {
            throw new BusinessRuleException("profile.locked", $"The profile is {status} and cannot be edited right now.");
        }
    }
}
