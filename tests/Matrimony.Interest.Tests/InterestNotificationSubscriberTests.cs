using System.Text.Json;
using Matrimony.Interest.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Interest.Tests;

public sealed class InterestNotificationSubscriberTests
{
    private static readonly Guid SenderUserId = Guid.NewGuid();

    private static readonly Guid ReceiverUserId = Guid.NewGuid();

    private readonly FakeNotificationRequestPublisher publisher = new();

    [Theory]
    [InlineData(InterestEventTypes.InterestCreated, "interest.received", false, "interest.received")]
    [InlineData(InterestEventTypes.InterestAccepted, "interest.accepted", true, null)]
    [InlineData(InterestEventTypes.InterestDeclined, "interest.declined", true, null)]
    [InlineData(InterestEventTypes.InterestWithdrawn, "interest.withdrawn", false, null)]
    [InlineData(InterestEventTypes.InterestInformationRequested, "interest.information_requested", true, null)]
    [InlineData(InterestEventTypes.InterestInformationResponded, "interest.information_responded", false, null)]
    [InlineData(InterestEventTypes.InterestReminderDue, "interest.reminder", false, "interest.reminder")]
    [InlineData(InterestEventTypes.InterestExpired, "interest.expired", true, null)]
    [InlineData(InterestEventTypes.InterestCancelled, "interest.cancelled", true, null)]
    public async Task HandleAsync_RoutedEvent_PublishesTypeRecipientLinkAndGroupKey(string eventType, string typeCode, bool toSender, string? groupKey)
    {
        var interestEvent = CreateEvent(eventType, "Pending", null);
        var request = await HandleAsync(interestEvent);
        Assert.Equal((typeCode, toSender ? SenderUserId : ReceiverUserId, "/interests", groupKey), (request.TypeCode, request.RecipientUserId, request.DeepLink, request.GroupKey));
        Assert.Equal((NotificationSourceModules.Interest, interestEvent.EventId, interestEvent.InterestId.ToString()), (request.SourceModule, request.SourceEventId, request.Variables["interestId"]));
    }

    [Theory]
    [InlineData(InterestEventTypes.InterestCreated)]
    [InlineData(InterestEventTypes.InterestAccepted)]
    [InlineData(InterestEventTypes.InterestDeclined)]
    [InlineData(InterestEventTypes.InterestReminderDue)]
    public async Task HandleAsync_RoutedEvent_SendsNoNamesReasonsOrMemberIds(string eventType)
    {
        var request = await HandleAsync(CreateEvent(eventType, "Pending", null));
        Assert.All(request.Variables, variable => Assert.Contains(variable.Key, new[] { "interestId", "displayName", "pendingCount" }));
        Assert.All(request.Variables.Where(variable => variable.Key != "interestId"), variable => Assert.Contains(variable.Value, new[] { "A member", "some" }));
    }

    [Fact]
    public async Task HandleAsync_StaffSend_CarriesStaffAsActorOnly()
    {
        var staffUserId = Guid.NewGuid();
        var request = await HandleAsync(CreateEvent(InterestEventTypes.InterestCreated, "Pending", staffUserId));
        Assert.Equal((staffUserId, ReceiverUserId), (request.ActorUserId!.Value, request.RecipientUserId));
        Assert.DoesNotContain(request.Variables.Values, value => value.Contains(staffUserId.ToString()));
    }

    [Theory]
    [InlineData(InterestEventTypes.InterestCreated, "Accepted")]
    [InlineData(InterestEventTypes.MutualInterestEstablished, "Active")]
    public async Task HandleAsync_UnroutedEvent_PublishesNothing(string eventType, string status)
    {
        await new InterestNotificationSubscriber(publisher).HandleAsync(CreateEvent(eventType, status, null), CancellationToken.None);
        Assert.Empty(publisher.Requests);
    }

    private async Task<NotificationRequest> HandleAsync(InterestEventEnvelope interestEvent)
    {
        await new InterestNotificationSubscriber(publisher).HandleAsync(interestEvent, CancellationToken.None);
        return Assert.Single(publisher.Requests);
    }

    private static InterestEventEnvelope CreateEvent(string eventType, string status, Guid? actorUserId) =>
        new(Guid.NewGuid(), eventType, Guid.NewGuid(), null, SenderUserId, ReceiverUserId, JsonSerializer.Serialize(new { Status = status, ActorUserId = actorUserId }), DateTimeOffset.UtcNow);
}
