using Matrimony.Profile.Domain.Enums;
using Matrimony.SharedKernel;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class ProfileLifecycleTests
{
    [Fact]
    public void NewProfileStartsAsDraftAtVersionOne()
    {
        var profile = NewProfile();
        Assert.Equal((MemberProfileStatus.Draft, 1, "PRF-000001"), (profile.Status, profile.VersionNumber, profile.ProfileNumber));
    }

    [Fact]
    public void SavingOneSectionCreatesAVersionAndKeepsOtherSections()
    {
        var profile = CompleteProfile();
        profile.UpdateFamily(Domain.Sections.FamilyDetails.Empty with { FamilyType = "Joint" }, MemberChange);
        Assert.Equal((5, "Hyderabad", "Joint"), (profile.VersionNumber, profile.Personal.City, profile.Family.FamilyType));
    }

    [Fact]
    public void FutureDateOfBirthIsRejected()
    {
        var error = Assert.Throws<BusinessRuleException>(() => NewProfile().UpdateBasic(CompleteBasic with { DateOfBirth = new DateOnly(2030, 1, 1) }, MemberChange));
        Assert.Equal("profile.invalid_fields", error.Code);
    }

    [Fact]
    public void SubmittingAnIncompleteProfileIsRefused()
    {
        var error = Assert.Throws<BusinessRuleException>(() => NewProfile().Submit(["First name"], Now));
        Assert.Equal("profile.incomplete", error.Code);
    }

    [Fact]
    public void ApprovedProfileIsPublishedAndDiscoverable()
    {
        var profile = PublishedProfile();
        Assert.Equal((MemberProfileStatus.Published, true, 4), (profile.Status, profile.IsDiscoverable, profile.PublishedVersionNumber));
    }

    [Fact]
    public void UnpublishedProfileLeavesDiscoveryAndCanBePublishedAgain()
    {
        var profile = PublishedProfile();
        profile.Unpublish("Taking a break", Now);
        Assert.False(profile.IsDiscoverable);
        profile.Publish([], Now);
        Assert.True(profile.IsDiscoverable);
    }

    [Fact]
    public void ArchivedProfileIsLockedAndRestoresToUnpublished()
    {
        var profile = PublishedProfile();
        profile.Archive(Now);
        Assert.Throws<BusinessRuleException>(() => profile.UpdatePersonal(CompletePersonal, StaffChange));
        profile.Restore();
        Assert.Equal(MemberProfileStatus.Unpublished, profile.Status);
    }

    [Fact]
    public void ChangingDateOfBirthAfterPublicationSendsTheProfileBackToReview()
    {
        var profile = PublishedProfile();
        profile.UpdateBasic(CompleteBasic with { DateOfBirth = new DateOnly(1994, 5, 10) }, MemberChange);
        Assert.Equal((MemberProfileStatus.Submitted, true), (profile.Status, profile.IsReviewRequired));
    }

    [Fact]
    public void StaffCorrectionOfDateOfBirthKeepsTheProfilePublished()
    {
        var profile = PublishedProfile();
        profile.UpdateBasic(CompleteBasic with { DateOfBirth = new DateOnly(1994, 5, 10) }, StaffChange);
        Assert.Equal(MemberProfileStatus.Published, profile.Status);
    }

    [Fact]
    public void StaleVersionIsRefusedAsAConcurrentChange()
    {
        var error = Assert.Throws<BusinessRuleException>(() => CompleteProfile().EnsureVersion(1));
        Assert.Equal("profile.concurrent_change", error.Code);
    }

    [Fact]
    public void RestoringAVersionCreatesANewVersionWithTheOldValues()
    {
        var profile = CompleteProfile();
        var snapshot = profile.Capture();
        profile.UpdatePersonal(CompletePersonal with { City = "Pune" }, MemberChange);
        profile.RestoreFrom(snapshot, MemberChange);
        Assert.Equal((6, "Hyderabad"), (profile.VersionNumber, profile.Personal.City));
    }

    [Fact]
    public void AgeIsCalculatedFromTheSavedDateOfBirth()
    {
        var profile = CompleteProfile();
        profile.UpdateBasic(CompleteBasic with { DateOfBirth = new DateOnly(2000, 12, 3) }, MemberChange);
        Assert.Equal(25, profile.CalculateAge(new DateOnly(2026, 12, 2)));
    }
}
