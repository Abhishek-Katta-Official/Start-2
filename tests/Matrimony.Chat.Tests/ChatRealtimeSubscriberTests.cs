using System.Text.Json;
using Matrimony.Chat.BusinessLogicServices.Mappers;
using Matrimony.Chat.BusinessLogicServices.Services;
using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.SharedKernel.Chat;
using static Matrimony.Chat.Tests.ChatTestData;

namespace Matrimony.Chat.Tests;

public sealed class ChatRealtimeSubscriberTests
{
    [Fact]
    public async Task A_sent_message_pushes_the_conversation_and_sequence_to_both_participants()
    {
        var (publisher, message) = await Publish(ChatEventTypes.MessageSent, 7);

        Assert.Equal(RealtimeTopics.ChatMessageSent, message.Topic);
        Assert.Equal(7, JsonDocument.Parse(message.PayloadJson).RootElement.GetProperty("sequence").GetInt64());
        Assert.Equivalent(new[] { Alice, Bob }, publisher.Recipients);
    }

    [Theory]
    [InlineData(ChatEventTypes.ConversationOpened, "Active")]
    [InlineData(ChatEventTypes.ConversationSuspended, "Suspended")]
    [InlineData(ChatEventTypes.ConversationReactivated, "Active")]
    [InlineData(ChatEventTypes.ConversationClosed, "Closed")]
    public async Task A_status_change_pushes_the_new_status(string eventType, string status)
    {
        var (_, message) = await Publish(eventType, null);

        Assert.Equal(RealtimeTopics.ChatConversationChanged, message.Topic);
        Assert.Equal(status, JsonDocument.Parse(message.PayloadJson).RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Delivered_pushes_the_up_to_sequence()
    {
        var (_, message) = await Publish(ChatEventTypes.MessagesDelivered, 4);

        Assert.Equal(RealtimeTopics.ChatMessagesDelivered, message.Topic);
        Assert.Equal(4, JsonDocument.Parse(message.PayloadJson).RootElement.GetProperty("upToSequence").GetInt64());
    }

    [Fact]
    public async Task An_edited_or_deleted_message_pushes_a_conversation_change_with_its_sequence()
    {
        var (_, message) = await Publish(ChatRevisionEvents.MessageRevised, 3);

        Assert.Equal(RealtimeTopics.ChatConversationChanged, message.Topic);
        Assert.Equal(3, JsonDocument.Parse(message.PayloadJson).RootElement.GetProperty("revisedSequence").GetInt64());
    }

    [Fact]
    public async Task The_payload_carries_no_text_and_stays_small()
    {
        var (_, message) = await Publish(ChatEventTypes.MessageSent, 1);

        Assert.True(message.PayloadJson.Length < 4096);
        Assert.Equal(["conversationId", "sequence"], JsonDocument.Parse(message.PayloadJson).RootElement.EnumerateObject().Select(property => property.Name));
    }

    [Fact]
    public async Task An_unknown_event_pushes_nothing()
    {
        var publisher = new FakeRealtimePublisher();

        await new ChatRealtimeSubscriber(publisher).HandleAsync(Envelope("Other", null), CancellationToken.None);

        Assert.Empty(publisher.Messages);
    }

    [Fact]
    public void The_outbox_sequence_reaches_the_envelope()
    {
        var outbox = ChatOutboxMessage.Create(ChatEventTypes.MessageSent, Guid.NewGuid(), Bob, Alice, Now, 9);

        Assert.Equal(9, outbox.MapToEnvelope().Sequence);
    }

    private static async Task<(FakeRealtimePublisher Publisher, RealtimeMessage Message)> Publish(string eventType, long? sequence)
    {
        var publisher = new FakeRealtimePublisher();
        await new ChatRealtimeSubscriber(publisher).HandleAsync(Envelope(eventType, sequence), CancellationToken.None);
        return (publisher, Assert.Single(publisher.Messages));
    }

    private static ChatEventEnvelope Envelope(string eventType, long? sequence) =>
        new(Guid.NewGuid(), eventType, Guid.NewGuid(), Bob, Alice, Now, sequence);
}
