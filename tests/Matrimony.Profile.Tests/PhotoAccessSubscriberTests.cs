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
        var dispatcher = new RecordingNotificationDispatcher();
        var owner = Guid.NewGuid();
        await new PhotoAccessNotificationSubscriber(dispatcher).HandleAsync(ProfileEvent(ProfileEventTypes.PhotoAccessRequested, owner), CancellationToken.None);
        Assert.Equal((owner.ToString(), PhotoAccessNotificationTemplates.Requested), (dispatcher.Sent.Single().Recipient, dispatcher.Sent.Single().TemplateCode));
    }

    [Fact]
    public async Task RequesterIsNotifiedOfAnApprovalAndNobodyOfADecline()
    {
        var dispatcher = new RecordingNotificationDispatcher();
        await new PhotoAccessNotificationSubscriber(dispatcher).HandleAsync(ProfileEvent(ProfileEventTypes.PhotoAccessApproved, Guid.NewGuid()), CancellationToken.None);
        await new PhotoAccessNotificationSubscriber(dispatcher).HandleAsync(ProfileEvent(ProfileEventTypes.PhotoAccessDeclined, Guid.NewGuid()), CancellationToken.None);
        Assert.Equal((Blocked.ToString(), PhotoAccessNotificationTemplates.Approved), (dispatcher.Sent.Single().Recipient, dispatcher.Sent.Single().TemplateCode));
    }

    private static PrivacySafetyEventEnvelope SafetyEvent(string eventType) =>
        new(Guid.NewGuid(), eventType, 1, Blocker, Blocked, null, DateTimeOffset.UtcNow);

    private static ProfileEventEnvelope ProfileEvent(string eventType, Guid owner) =>
        new(Guid.NewGuid(), eventType, Guid.NewGuid(), owner, $$"""{"requestId":"{{Guid.NewGuid()}}","requesterUserId":"{{Blocked}}","status":"Approved"}""", DateTimeOffset.UtcNow);
}
