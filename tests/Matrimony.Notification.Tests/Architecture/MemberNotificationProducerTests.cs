using Matrimony.Member.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.Tests.Architecture;

public sealed class MemberNotificationProducerTests
{
    private static readonly Guid MemberId = Guid.NewGuid();

    private static readonly Guid MemberUserId = Guid.NewGuid();

    private static readonly Guid TargetUserId = Guid.NewGuid();

    private readonly RecordingRequestPublisher publisher = new();

    [Theory]
    [InlineData(MemberEventTypes.MemberCreated, """{"memberNumber":"MBR-000001","consent.Terms":"Granted"}""", "member.created", "memberNumber", "MBR-000001")]
    [InlineData(MemberEventTypes.MemberSuspended, """{"previousStatus":"Active","newStatus":"Suspended","reasonCode":"FRAUD"}""", "member.status_changed", "status", "Suspended")]
    [InlineData(MemberEventTypes.MemberReactivated, """{"previousStatus":"Suspended","newStatus":"Active","reasonCode":null}""", "member.status_changed", "status", "Active")]
    [InlineData(MemberEventTypes.MemberClosed, """{"previousStatus":"Active","newStatus":"Closed","reasonCode":"MARRIED"}""", "member.status_changed", "status", "Closed")]
    public async Task MemberEvents_ReachTheMemberWithAllowedVariablesOnly(string eventType, string payload, string typeCode, string variable, string value)
    {
        var request = await PublishAsync(eventType, null, payload);

        Assert.Equal((typeCode, MemberUserId, $"/memberships/{MemberId}"), (request.TypeCode, request.RecipientUserId, request.DeepLink));
        Assert.Equal(new Dictionary<string, string> { ["memberId"] = MemberId.ToString(), [variable] = value }, request.Variables);
    }

    [Theory]
    [InlineData(MemberEventTypes.MemberUserLinked, """{"relationship":"Parent","isPrimary":"True"}""", "member.user_linked", "relationship", "Parent")]
    [InlineData(MemberEventTypes.MemberAccessGranted, """{"scope":"Profile","expiresOn":null}""", "member.access_granted", "area", "Profile")]
    public async Task GainedAccess_ReachesTheManagerWithALinkToTheMembership(string eventType, string payload, string typeCode, string variable, string value)
    {
        var request = await PublishAsync(eventType, TargetUserId, payload);

        Assert.Equal((typeCode, TargetUserId, $"/memberships/{MemberId}"), (request.TypeCode, request.RecipientUserId, request.DeepLink));
        Assert.Equal(new Dictionary<string, string> { ["memberId"] = MemberId.ToString(), [variable] = value }, request.Variables);
    }

    [Fact]
    public async Task RemovedManager_GetsTheMembershipListAndNeverTheReason()
    {
        var request = await PublishAsync(MemberEventTypes.MemberUserUnlinked, TargetUserId, """{"reason":"Family dispute"}""");

        Assert.Equal(("member.user_unlinked", TargetUserId, "/memberships"), (request.TypeCode, request.RecipientUserId, request.DeepLink));
        Assert.Equal(["memberId"], request.Variables.Keys);
    }

    [Fact]
    public async Task RevokedAccess_LinksToTheMembershipList()
    {
        var request = await PublishAsync(MemberEventTypes.MemberAccessRevoked, TargetUserId, """{"scope":"Profile"}""");

        Assert.Equal(("member.access_revoked", "/memberships", "Profile"), (request.TypeCode, request.DeepLink, request.Variables["area"]));
    }

    [Fact]
    public async Task OwnRegistrationLink_IsNotAnnouncedAsANewManager()
    {
        await new MemberNotificationSubscriber(publisher).HandleAsync(Event(MemberEventTypes.MemberUserLinked, MemberUserId, """{"relationship":"Self"}"""), CancellationToken.None);

        Assert.Empty(publisher.Requests);
    }

    [Fact]
    public async Task EventsWithoutAMessage_AreIgnored()
    {
        await new MemberNotificationSubscriber(publisher).HandleAsync(Event(MemberEventTypes.MemberTenantTransferred, null, "{}"), CancellationToken.None);

        Assert.Empty(publisher.Requests);
    }

    private async Task<NotificationRequest> PublishAsync(string eventType, Guid? targetUserId, string payload)
    {
        var memberEvent = Event(eventType, targetUserId, payload);
        await new MemberNotificationSubscriber(publisher).HandleAsync(memberEvent, CancellationToken.None);
        var request = Assert.Single(publisher.Requests);
        Assert.Equal((NotificationSourceModules.Member, memberEvent.EventId), (request.SourceModule, request.SourceEventId));
        return request;
    }

    private static MemberEventEnvelope Event(string eventType, Guid? targetUserId, string payload) =>
        new(Guid.NewGuid(), eventType, MemberId, MemberUserId, targetUserId, payload, DateTimeOffset.UtcNow);
}
