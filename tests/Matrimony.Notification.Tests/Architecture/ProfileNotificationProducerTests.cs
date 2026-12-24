using Matrimony.Profile.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Notifications;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Notification.Tests.Architecture;

public sealed class ProfileNotificationProducerTests
{
    private static readonly Guid ProfileId = Guid.NewGuid();

    private static readonly Guid OwnerUserId = Guid.NewGuid();

    private static readonly Guid RequesterUserId = Guid.NewGuid();

    private readonly RecordingRequestPublisher publisher = new();

    [Theory]
    [InlineData(ProfileEventTypes.ProfileApproved, "profile.published")]
    [InlineData(ProfileEventTypes.ProfilePublished, "profile.published")]
    [InlineData(ProfileEventTypes.ProfileRejected, "profile.rejected")]
    public async Task ReviewDecisions_CarryTheProfileIdOnly(string eventType, string typeCode)
    {
        var request = await PublishAsync(eventType, """{"profileNumber":"PRF-1","status":"Published","versionNumber":3,"isDiscoverable":true}""");

        Assert.Equal((typeCode, OwnerUserId, "/profile"), (request.TypeCode, request.RecipientUserId, request.DeepLink));
        Assert.Equal(["profileId"], request.Variables.Keys);
    }

    [Fact]
    public async Task StatusChange_CarriesTheNewStatus()
    {
        var request = await PublishAsync(ProfileEventTypes.ProfileUnpublished, """{"profileNumber":"PRF-1","status":"Unpublished","versionNumber":3}""");

        Assert.Equal("profile.status_changed", request.TypeCode);
        Assert.Equal(new Dictionary<string, string> { ["profileId"] = ProfileId.ToString(), ["status"] = "Unpublished" }, request.Variables);
    }

    [Theory]
    [InlineData(ProfileEventTypes.ProfilePhotoRejected, "mediaId")]
    [InlineData(ProfileEventTypes.ProfileDocumentReviewed, "documentId")]
    public async Task MediaReview_CarriesTheOutcomeAndNeverTheRejectionReason(string eventType, string idKey)
    {
        var request = await PublishAsync(eventType, $$"""{"{{idKey}}":"m-1","approvalStatus":"Rejected","rejectionReason":"Face not visible"}""");

        Assert.Equal("profile.media_reviewed", request.TypeCode);
        Assert.Equal(new Dictionary<string, string> { ["profileId"] = ProfileId.ToString(), ["mediaId"] = "m-1", ["outcome"] = "Rejected" }, request.Variables);
    }

    [Fact]
    public async Task ProfileEventsWithoutAMessage_AreIgnored()
    {
        await new ProfileNotificationSubscriber(publisher).HandleAsync(Event(ProfileEventTypes.ProfileSectionUpdated, "{}"), CancellationToken.None);

        Assert.Empty(publisher.Requests);
    }

    [Fact]
    public async Task PhotoRequest_IsGroupedForTheOwnerAndNamesNobody()
    {
        await new PhotoAccessNotificationSubscriber(publisher).HandleAsync(PhotoEvent(ProfileEventTypes.PhotoAccessRequested), CancellationToken.None);

        var request = Assert.Single(publisher.Requests);
        Assert.Equal((OwnerUserId, "profile.photo_request", "/photo-requests", "profile.photo_request"), (request.RecipientUserId, request.TypeCode, request.DeepLink, request.GroupKey));
        Assert.Equal(new Dictionary<string, string> { ["profileId"] = ProfileId.ToString(), ["requestId"] = "r-1", ["displayName"] = "A member" }, request.Variables);
    }

    [Fact]
    public async Task PhotoApproval_LinksTheRequesterToTheProfile()
    {
        await new PhotoAccessNotificationSubscriber(publisher).HandleAsync(PhotoEvent(ProfileEventTypes.PhotoAccessApproved), CancellationToken.None);

        var request = Assert.Single(publisher.Requests);
        Assert.Equal((RequesterUserId, "profile.photo_request_approved", $"/profile-view/{ProfileId}"), (request.RecipientUserId, request.TypeCode, request.DeepLink));
        Assert.Null(request.GroupKey);
    }

    private async Task<NotificationRequest> PublishAsync(string eventType, string payload)
    {
        var profileEvent = Event(eventType, payload);
        await new ProfileNotificationSubscriber(publisher).HandleAsync(profileEvent, CancellationToken.None);
        var request = Assert.Single(publisher.Requests);
        Assert.Equal((NotificationSourceModules.Profile, profileEvent.EventId), (request.SourceModule, request.SourceEventId));
        return request;
    }

    private static ProfileEventEnvelope PhotoEvent(string eventType) =>
        Event(eventType, $$"""{"requestId":"r-1","requesterUserId":"{{RequesterUserId}}","status":"Pending"}""");

    private static ProfileEventEnvelope Event(string eventType, string payload) =>
        new(Guid.NewGuid(), eventType, ProfileId, OwnerUserId, payload, DateTimeOffset.UtcNow);
}
