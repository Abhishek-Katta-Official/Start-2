using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileSubmissionRules
{
    public static void EnsureSubmittable(MemberProfile profile, IReadOnlyList<string> missingFields, DateOnly today)
    {
        EnsureSubmittableStatus(profile.Status);
        EnsureComplete(missingFields);
        EnsureOldEnough(profile, today);
    }

    private static void EnsureSubmittableStatus(MemberProfileStatus status)
    {
        if (status is not (MemberProfileStatus.Draft or MemberProfileStatus.Rejected or MemberProfileStatus.Unpublished))
        {
            throw new BusinessRuleException("profile.not_submittable", $"A {status} profile cannot be submitted.");
        }
    }

    private static void EnsureComplete(IReadOnlyList<string> missingFields)
    {
        if (missingFields.Count > 0)
        {
            throw new BusinessRuleException("profile.incomplete", "Complete the mandatory fields before submitting.", missingFields);
        }
    }

    private static void EnsureOldEnough(MemberProfile profile, DateOnly today)
    {
        var minimumAge = profile.Basic.Gender == Gender.Male ? 21 : 18;
        if (profile.CalculateAge(today) < minimumAge)
        {
            throw new BusinessRuleException("profile.under_age", $"The candidate must be at least {minimumAge} years old.");
        }
    }
}
