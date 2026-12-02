using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.MemberOnboarding.Domain.Enums;
using Matrimony.MemberOnboarding.Domain.Values;

namespace Matrimony.MemberOnboarding.Tests;

public static class OnboardingTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 2, 9, 0, 0, TimeSpan.Zero);

    public static readonly Guid Member = Guid.Parse("00000000-0000-0000-0000-00000000c001");

    public static readonly Guid Staff = Guid.Parse("00000000-0000-0000-0000-00000000c002");

    public static OnboardingFacts Empty => new(false, null, null, null, [], false, false, 0, 0, [], false, false, null, null, null);

    public static OnboardingFacts ReadyForReview => Empty with
    {
        HasMember = true, MemberStatus = "Active", ProfileId = Guid.NewGuid(), ProfileStatus = "Submitted", IsCareerComplete = true,
        HasPreferences = true, PhotoCount = 1, ApprovedPhotoCount = 1, ActiveConsents = ["Terms", "Privacy"],
    };

    public static OnboardingCase NewCase() => OnboardingCase.Start(Member, OnboardingChannel.Self, Member, Now);
}
