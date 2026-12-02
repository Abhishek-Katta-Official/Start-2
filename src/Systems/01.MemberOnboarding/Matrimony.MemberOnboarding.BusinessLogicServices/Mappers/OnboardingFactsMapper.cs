using Matrimony.Member.DTOs.Responses;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.MemberOnboarding.Domain.Values;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Mappers;

public static class OnboardingFactsMapper
{
    public static OnboardingFacts MapToFacts(MemberAccountResponse? member, MyProfileResponse? profile, RelatedOnboardingFacts related) =>
        new(
            member is not null,
            member?.Status,
            profile?.Id,
            profile?.Status,
            profile?.MissingFields ?? [],
            profile?.SectionCompletion.Any(section => section.Section is "Career" or "Education" && section.Percent == 100) ?? false,
            related.HasPreferences,
            profile?.Photos.Count(photo => photo.ApprovalStatus != "Rejected") ?? 0,
            profile?.Photos.Count(photo => photo.ApprovalStatus == "Approved") ?? 0,
            related.ActiveConsents,
            related.HasPaidPlan,
            profile?.PublishedOn is not null,
            profile?.RejectionReason,
            related.TenantId,
            related.BranchId);
}
