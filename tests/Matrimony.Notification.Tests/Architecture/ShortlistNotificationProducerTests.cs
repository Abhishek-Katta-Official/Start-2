using Matrimony.SharedKernel.Notifications;
using Matrimony.SharedKernel.Shortlists;
using Matrimony.Shortlist.BusinessLogicServices.Services;

namespace Matrimony.Notification.Tests.Architecture;

public sealed class ShortlistNotificationProducerTests
{
    private readonly RecordingRequestPublisher publisher = new();

    [Fact]
    public async Task DueReminder_LinksTheOwnerToTheListWithIdsOnly()
    {
        var reminder = Event(ShortlistEventTypes.ShortlistReminderDue);
        await new ShortlistNotificationSubscriber(publisher).HandleAsync(reminder, CancellationToken.None);

        var request = Assert.Single(publisher.Requests);
        Assert.Equal((NotificationSourceModules.Shortlist, reminder.EventId, reminder.OwnerUserId, "shortlist.reminder", $"/shortlists/{reminder.ShortlistId}"), (request.SourceModule, request.SourceEventId, request.RecipientUserId, request.TypeCode, request.DeepLink));
        Assert.Equal(new Dictionary<string, string> { ["shortlistId"] = reminder.ShortlistId.ToString(), ["shortlistItemId"] = reminder.ShortlistItemId.ToString()! }, request.Variables);
    }

    [Fact]
    public async Task OtherShortlistEvents_AreIgnored()
    {
        await new ShortlistNotificationSubscriber(publisher).HandleAsync(Event(ShortlistEventTypes.CandidateAddedToShortlist), CancellationToken.None);

        Assert.Empty(publisher.Requests);
    }

    private static ShortlistEventEnvelope Event(string eventType) =>
        new(Guid.NewGuid(), eventType, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.Empty, """{"action":"ReminderSent"}""", DateTimeOffset.UtcNow);
}
