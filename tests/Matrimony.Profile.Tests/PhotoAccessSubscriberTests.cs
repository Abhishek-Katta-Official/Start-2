using Matrimony.Profile.BusinessLogicServices.Services;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Profiles;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Profile.Tests;

public sealed class PhotoAccessSubscriberTests
{
    private static readonly Guid Blocker = Guid.NewGuid();

    private static readonly Guid Blocked = Guid.NewGuid();

    [Fact]
    public async Task MemberBlockedClosesTheRequestsBetweenBothMembers()
    {
        var service = new FakePhotoAccessRequestService();
        await new ProfilePrivacySafetySubscriber(service).HandleAsync(SafetyEvent(PrivacySafetyEventTypes.MemberBlocked), CancellationToken.None);
        Assert.Equal([(Blocker, Blocked)], service.Closed);
    }

    [Fact]
    public async Task OtherSafetyEventsAreIgnored()
    {
        var service = new FakePhotoAccessRequestService();
        await new ProfilePrivacySafetySubscriber(service).HandleAsync(SafetyEvent(PrivacySafetyEventTypes.MemberUnblocked), CancellationToken.None);
        Assert.Empty(service.Closed);
    }

    [Fact]
    public async Task OwnerIsNotifiedOfANewRequest()
    {
        var publisher = new RecordingNotificationRequestPublisher();
        var owner = Guid.NewGuid();
        await new PhotoAccessNotificationSubscriber(publisher).HandleAsync(ProfileEvent(ProfileEventTypes.PhotoAccessRequested, owner), CancellationToken.None);
        Assert.Equal((owner, PhotoAccessNotificationTemplates.Requested), (publisher.Requests.Single().RecipientUserId, publisher.Requests.Single().TypeCode));
    }

    [Fact]
    public async Task RequesterIsNotifiedOfAnApprovalAndNobodyOfADecline()
    {
        var publisher = new RecordingNotificationRequestPublisher();
        await new PhotoAccessNotificationSubscriber(publisher).HandleAsync(ProfileEvent(ProfileEventTypes.PhotoAccessApproved, Guid.NewGuid()), CancellationToken.None);
        await new PhotoAccessNotificationSubscriber(publisher).HandleAsync(ProfileEvent(ProfileEventTypes.PhotoAccessDeclined, Guid.NewGuid()), CancellationToken.None);
        Assert.Equal((Blocked, PhotoAccessNotificationTemplates.Approved), (publisher.Requests.Single().RecipientUserId, publisher.Requests.Single().TypeCode));
    }

    private static PrivacySafetyEventEnvelope SafetyEvent(string eventType) =>
        new(Guid.NewGuid(), eventType, 1, Blocker, Blocked, null, DateTimeOffset.UtcNow);

    private static ProfileEventEnvelope ProfileEvent(string eventType, Guid owner) =>
        new(Guid.NewGuid(), eventType, Guid.NewGuid(), owner, $$"""{"requestId":"{{Guid.NewGuid()}}","requesterUserId":"{{Blocked}}","status":"Approved"}""", DateTimeOffset.UtcNow);
}
