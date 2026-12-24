using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.Chat.BusinessLogicServices.Services;
using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Enums;
using Matrimony.SharedKernel.Chat;
using static Matrimony.Chat.Tests.ChatTestData;

namespace Matrimony.Chat.Tests;

public sealed class ChatNotificationSubscriberTests
{
    [Fact]
    public async Task An_unmuted_active_conversation_requests_a_generic_grouped_notification()
    {
        var (subscriber, publisher, envelope) = Arrange(muted: false);

        await subscriber.HandleAsync(envelope, CancellationToken.None);

        var request = Assert.Single(publisher.Requests);
        Assert.Equal(($"chat:{envelope.ConversationId}", $"/chat/{envelope.ConversationId}", Alice, envelope.EventId), (request.GroupKey, request.DeepLink, request.RecipientUserId, request.SourceEventId));
        Assert.Equal(envelope.ConversationId.ToString(), request.Variables["conversationId"]);
        Assert.Equal(envelope.Sequence?.ToString(), request.Variables.GetValueOrDefault("sequence"));
    }

    [Fact]
    public async Task A_muted_conversation_requests_nothing()
    {
        var (subscriber, publisher, envelope) = Arrange(muted: true);

        await subscriber.HandleAsync(envelope, CancellationToken.None);
        Assert.Empty(publisher.Requests);
    }

    [Fact]
    public async Task A_suspended_conversation_requests_nothing()
    {
        var (subscriber, publisher, envelope) = Arrange(muted: false, ConversationStatus.Suspended);

        await subscriber.HandleAsync(envelope, CancellationToken.None);
        Assert.Empty(publisher.Requests);
    }

    [Fact]
    public async Task Other_events_request_nothing()
    {
        var (subscriber, publisher, envelope) = Arrange(muted: false);

        await subscriber.HandleAsync(envelope with { EventType = ChatEventTypes.MessagesDelivered }, CancellationToken.None);
        Assert.Empty(publisher.Requests);
    }

    [Fact]
    public async Task A_notification_failure_is_raised_so_the_outbox_retries()
    {
        var (subscriber, _, envelope) = Arrange(muted: false, publisher: new FakeNotificationRequestPublisher(fails: true));

        await Assert.ThrowsAsync<InvalidOperationException>(() => subscriber.HandleAsync(envelope, CancellationToken.None));
    }

    private static (ChatNotificationSubscriber Subscriber, FakeNotificationRequestPublisher Publisher, ChatEventEnvelope Envelope) Arrange(bool muted, ConversationStatus status = ConversationStatus.Active, FakeNotificationRequestPublisher? publisher = null)
    {
        var conversation = ConversationIn(status);
        var preference = ConversationPreference.Create(conversation.Id, Alice);
        preference.Apply(muted, false, false);
        publisher ??= new FakeNotificationRequestPublisher();
        var subscriber = new ChatNotificationSubscriber(new ChatNotificationGate(new FakeConversationRepository(conversation, preference)), publisher);
        return (subscriber, publisher, new ChatEventEnvelope(Guid.NewGuid(), ChatEventTypes.MessageSent, conversation.Id, Bob, Alice, Now, 5));
    }

    private static Conversation ConversationIn(ConversationStatus status)
    {
        var conversation = Conversation();
        if (status != ConversationStatus.Active) conversation.MoveTo(status, "test", Now);
        return conversation;
    }
}
