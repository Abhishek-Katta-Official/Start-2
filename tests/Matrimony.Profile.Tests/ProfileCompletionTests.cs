using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class ProfileCompletionTests
{
    [Fact]
    public void EmptyProfileHasNoCompletion() =>
        Assert.Equal(0, ProfileCompletion.Calculate(NewProfile(), DefaultFields).Percent);

    [Fact]
    public void OptionalFieldsDoNotLowerASectionsCompletion()
    {
        var profile = NewProfile();
        profile.UpdateBasic(CompleteBasic, MemberChange);
        Assert.Equal(100, ProfileCompletion.Calculate(profile, DefaultFields).Sections.Single(section => section.Section == ProfileSection.Basic).Percent);
    }

    [Fact]
    public void CompletionIsWeightedBySection()
    {
        var profile = NewProfile();
        profile.UpdateBasic(CompleteBasic, MemberChange);
        Assert.Equal(15, ProfileCompletion.Calculate(profile, DefaultFields).Percent);
    }

    [Fact]
    public void ConfiguredRequiredFieldsAppearAsMissing()
    {
        var fields = ProfileFieldConfigurationRules.Resolve([[Override("career.occupation") with { Required = true }]]);
        Assert.Contains("career.occupation", ProfileCompletion.Calculate(CompleteProfile(), fields).MissingRequired.Select(field => field.Code));
    }

    [Fact]
    public void ApprovedPhotosAndConsistentDataRaiseQuality()
    {
        var profile = CompleteProfile();
        var withoutPhoto = ProfileQuality.Calculate(profile, ProfileCompletion.Calculate(profile, DefaultFields));
        profile.RecordApprovedPhotos(1);
        Assert.Equal(20m, ProfileQuality.Calculate(profile, ProfileCompletion.Calculate(profile, DefaultFields)) - withoutPhoto);
    }

    [Fact]
    public void RejectedPhotosAreNeverPrimary()
    {
        var profile = NewProfile();
        var first = ProfileMedia.Upload(profile, ProfileMediaType.GalleryPhoto, new ProfileUploadFile("a", "a.jpg", "image/jpeg", 10), 0, Owner, Now);
        var second = ProfileMedia.Upload(profile, ProfileMediaType.GalleryPhoto, new ProfileUploadFile("b", "b.jpg", "image/jpeg", 10), 1, Owner, Now);
        first.Reject(Staff, "Blurry", Now);
        PhotoPrimaryRule.Apply([first, second], first);
        Assert.Equal((false, true), (first.IsPrimary, second.IsPrimary));
    }
}
