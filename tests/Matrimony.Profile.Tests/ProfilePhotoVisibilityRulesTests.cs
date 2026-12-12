using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using static Matrimony.Profile.Tests.PhotoTestData;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class ProfilePhotoVisibilityRulesTests
{
    public static TheoryData<MediaVisibility, string, bool> Table => new()
    {
        { MediaVisibility.Public, "stranger", true },
        { MediaVisibility.Public, "connected", true },
        { MediaVisibility.Public, "approved-request", true },
        { MediaVisibility.Registered, "stranger", true },
        { MediaVisibility.Registered, "connected", true },
        { MediaVisibility.Registered, "approved-request", true },
        { MediaVisibility.Matches, "stranger", false },
        { MediaVisibility.Matches, "connected", true },
        { MediaVisibility.Matches, "approved-request", false },
        { MediaVisibility.OnRequest, "stranger", false },
        { MediaVisibility.OnRequest, "connected", false },
        { MediaVisibility.OnRequest, "approved-request", true },
        { MediaVisibility.Private, "stranger", false },
        { MediaVisibility.Private, "connected", false },
        { MediaVisibility.Private, "approved-request", false },
    };

    [Theory]
    [MemberData(nameof(Table))]
    public void VisibilityFollowsTheRelationship(MediaVisibility visibility, string relation, bool expected) =>
        Assert.Equal(expected, ProfilePhotoVisibilityRules.IsVisible(visibility, isApproved: true, isDiscoverable: true, Relation(relation)));

    [Theory]
    [InlineData(MediaVisibility.Matches)]
    [InlineData(MediaVisibility.Public)]
    public void PendingOrRejectedPhotosStayHiddenForAConnectedViewer(MediaVisibility visibility)
    {
        var profile = PublishedProfile();
        var rejected = Photo(profile, visibility, isApproved: false);
        rejected.Reject(Staff, "Blurred", Now);
        Assert.Equal((false, false), (ProfilePhotoVisibilityRules.IsVisible(Photo(profile, visibility, isApproved: false), profile, Connected), ProfilePhotoVisibilityRules.IsVisible(rejected, profile, Connected)));
    }

    [Fact]
    public void PhotosOfAProfileThatIsNotDiscoverableAreNeverRevealed() =>
        Assert.False(ProfilePhotoVisibilityRules.IsVisible(MediaVisibility.Matches, isApproved: true, isDiscoverable: false, Connected));

    [Fact]
    public void ConnectedViewerSeesMatchesPhotos()
    {
        var profile = PublishedProfile();
        var exposure = ProfilePhotoExposureRules.Build([Photo(profile, MediaVisibility.Public), Photo(profile, MediaVisibility.Matches)], profile.IsDiscoverable, Connected);
        Assert.Equal((2, 0, PhotoAccessState.Visible), (exposure.Photos.Count, exposure.HiddenPhotoCount, exposure.Access));
    }

    [Fact]
    public void StrangerIsToldMatchesPhotosAreVisibleAfterConnecting()
    {
        var profile = PublishedProfile();
        var exposure = ProfilePhotoExposureRules.Build([Photo(profile, MediaVisibility.Public), Photo(profile, MediaVisibility.Matches)], profile.IsDiscoverable, PhotoViewerRelation.Stranger);
        Assert.Equal((1, 1, PhotoAccessState.AfterConnection), (exposure.Photos.Count, exposure.HiddenPhotoCount, exposure.Access));
    }

    [Fact]
    public void PrivatePhotosAreNeitherShownNorCounted()
    {
        var profile = PublishedProfile();
        var exposure = ProfilePhotoExposureRules.Build([Photo(profile, MediaVisibility.Private)], profile.IsDiscoverable, Connected);
        Assert.Equal((0, 0, PhotoAccessState.None), (exposure.Photos.Count, exposure.HiddenPhotoCount, exposure.Access));
    }

    [Fact]
    public void ApprovedRequestRevealsOnRequestPhotosButNotPrivateOrMatches()
    {
        var profile = PublishedProfile();
        var exposure = ProfilePhotoExposureRules.Build([Photo(profile, MediaVisibility.OnRequest), Photo(profile, MediaVisibility.Private), Photo(profile, MediaVisibility.Matches)], profile.IsDiscoverable, ApprovedRequest);
        Assert.Equal((MediaVisibility.OnRequest, 1, PhotoAccessState.AfterConnection), (exposure.Photos.Single().Visibility, exposure.HiddenPhotoCount, exposure.Access));
    }

    [Theory]
    [InlineData(PhotoRequestStanding.None, PhotoAccessState.RequestAvailable)]
    [InlineData(PhotoRequestStanding.Pending, PhotoAccessState.RequestPending)]
    [InlineData(PhotoRequestStanding.CoolingDown, PhotoAccessState.RequestDeclined)]
    public void HiddenOnRequestPhotosReportTheRequestState(PhotoRequestStanding standing, PhotoAccessState expected) =>
        Assert.Equal(expected, ProfilePhotoVisibilityRules.ResolveState([MediaVisibility.OnRequest], 0, standing));

    [Fact]
    public void FullAccessShowsEveryPhoto()
    {
        var profile = PublishedProfile();
        Assert.Equal(PhotoAccessState.Visible, ProfilePhotoExposure.Full([Photo(profile, MediaVisibility.Private)]).Access);
    }

    private static PhotoViewerRelation Relation(string name) => name switch
    {
        "connected" => Connected,
        "approved-request" => ApprovedRequest,
        _ => PhotoViewerRelation.Stranger,
    };
}
