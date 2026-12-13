using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using static Matrimony.Profile.Tests.PhotoTestData;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class ProfilePhotoRequirementTests
{
    [Fact]
    public void ProfileWithoutPhotosMissesTheProfilePhoto()
    {
        var completion = ProfilePhotoRequirement.Apply(ProfileCompletion.Calculate(CompleteProfile(), DefaultFields), []);
        Assert.Contains(ProfilePhotoRequirement.FieldLabel, completion.MissingLabels);
    }

    [Fact]
    public void PendingPhotoMeetsTheRequirement()
    {
        var profile = CompleteProfile();
        var completion = ProfilePhotoRequirement.Apply(ProfileCompletion.Calculate(profile, DefaultFields), [Photo(profile, MediaVisibility.Registered, isApproved: false)]);
        Assert.DoesNotContain(ProfilePhotoRequirement.FieldLabel, completion.MissingLabels);
    }

    [Fact]
    public void OnlyRejectedPhotosDoNotMeetTheRequirement()
    {
        var profile = CompleteProfile();
        var photo = Photo(profile, MediaVisibility.Registered, isApproved: false);
        photo.Reject(Staff, "Blurry", Now);
        Assert.False(ProfilePhotoRequirement.IsMet([photo]));
    }

    [Fact]
    public void SubmittingWithoutAPhotoIsRefused()
    {
        var profile = CompleteProfile();
        var missing = ProfilePhotoRequirement.Apply(ProfileCompletion.Calculate(profile, DefaultFields), []).MissingLabels;
        var error = Assert.Throws<Matrimony.SharedKernel.BusinessRuleException>(() => profile.Submit(missing, Now));
        Assert.Equal("profile.incomplete", error.Code);
    }
}
