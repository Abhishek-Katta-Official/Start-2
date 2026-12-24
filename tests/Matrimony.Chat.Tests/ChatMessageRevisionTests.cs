using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.Chat.BusinessLogicServices.Services;
using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Chat.DTOs.Requests;
using Matrimony.SharedKernel;
using static Matrimony.Chat.Tests.ChatTestData;

namespace Matrimony.Chat.Tests;

public sealed class ChatMessageRevisionTests
{
    private readonly FakeChatOutbox outbox = new();

    [Fact]
    public async Task Deleting_a_message_queues_a_revision_for_both_participants()
    {
        var message = Message(Bob);

        await Service(message).DeleteAsync(Bob, null, message.Id, CancellationToken.None);

        var queued = Assert.Single(outbox.Messages);
        Assert.Equal((ChatRevisionEvents.MessageRevised, Bob, Alice, 1L), (queued.EventType, queued.SenderMemberUserId, queued.RecipientMemberUserId, queued.Sequence));
    }

    [Fact]
    public async Task Editing_a_message_queues_a_revision()
    {
        var message = Message(Bob);

        await Service(message).EditAsync(Bob, null, message.Id, new EditMessageRequest("Hello again"), CancellationToken.None);

        Assert.Equal(ChatRevisionEvents.MessageRevised, Assert.Single(outbox.Messages).EventType);
    }

    [Fact]
    public async Task A_refused_delete_queues_nothing()
    {
        var message = Message(Bob);

        await Assert.ThrowsAsync<BusinessRuleException>(() => Service(message).DeleteAsync(Alice, null, message.Id, CancellationToken.None));

        Assert.Empty(outbox.Messages);
    }

    private ChatMessageService Service(ChatMessage message)
    {
        var conversations = new FakeConversationRepository(Conversation(), null);
        var recorder = new ChatRecorder(conversations, outbox, TimeProvider.System);
        var time = new FixedTimeProvider(Now.AddMinutes(1));
        return new ChatMessageService(new FakeChatMessageRepository(message), new ConversationAccess(conversations, new ChatActorResolver(null!)), null!, recorder, new ChatCommitter(outbox, new FakeBackgroundJobScheduler()), time);
    }
}
