using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileLifecycle
{
    public static void EnsureCanUnpublish(MemberProfileStatus status)
    {
        if (status != MemberProfileStatus.Published) throw ProfileErrors.InvalidTransition("unpublished", status);
    }

    public static void EnsureCanRepublish(MemberProfile profile, IReadOnlyList<string> missingFields)
    {
        if (profile.Status != MemberProfileStatus.Unpublished) throw ProfileErrors.InvalidTransition("published again", profile.Status);
        if (profile.PublishedOn is null || profile.IsReviewRequired) throw ProfileErrors.ReviewRequired();
        if (missingFields.Count > 0) throw ProfileErrors.Incomplete(missingFields);
    }

    public static void EnsureCanArchive(MemberProfileStatus status)
    {
        if (status == MemberProfileStatus.Archived) throw ProfileErrors.InvalidTransition("archived", status);
    }

    public static void EnsureCanRestore(MemberProfileStatus status)
    {
        if (status != MemberProfileStatus.Archived) throw ProfileErrors.InvalidTransition("restored", status);
    }
}
