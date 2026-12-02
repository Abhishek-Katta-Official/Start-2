using Matrimony.MemberOnboarding.Domain.Enums;
using Matrimony.MemberOnboarding.Domain.Values;

namespace Matrimony.MemberOnboarding.Domain.Rules;

public static class OnboardingStatusRule
{
    public static OnboardingStatus Resolve(OnboardingFacts facts, Func<string, bool> isDone) =>
        facts switch
        {
            { MemberStatus: "Suspended" or "Closed" } or { ProfileStatus: "Suspended" or "Archived" } => OnboardingStatus.Suspended,
            { ProfileStatus: "Rejected" } => OnboardingStatus.ResubmissionRequired,
            { ProfileStatus: "Published" } => OnboardingStatus.Published,
            { WasPublished: true } => OnboardingStatus.Approved,
            { ProfileStatus: "Submitted" } => isDone(OnboardingWorkflow.Verification) ? OnboardingStatus.UnderReview : OnboardingStatus.UnderVerification,
            { HasProfile: true } => OnboardingStatus.ProfileInProgress,
            { HasMember: true } => OnboardingStatus.MemberCreated,
            _ => OnboardingStatus.AccountCreated,
        };
}
