using Matrimony.Chat.BusinessLogicServices;
using Matrimony.Chat.BusinessLogicServices.Services;
using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.SharedKernel.Chat;
using Matrimony.SharedKernel.Notifications;
using Microsoft.Extensions.DependencyInjection;
using static Matrimony.Chat.Tests.ChatTestData;

namespace Matrimony.Chat.Tests;

public sealed class ChatOutboxDispatcherTests
{
    [Fact]
    public async Task A_notification_failure_does_not_hold_back_the_live_push()
    {
        var (outbox, realtime) = (new FakeChatOutbox(), new FakeRealtimePublisher());
        outbox.Add(ChatOutboxMessage.Create(ChatEventTypes.MessageSent, Guid.NewGuid(), Bob, Alice, Now, 1));

        await BuildServices(outbox, realtime).GetRequiredService<ChatOutboxDispatcher>().DispatchAsync(CancellationToken.None);

        Assert.Equal(RealtimeTopics.ChatMessageSent, Assert.Single(realtime.Messages).Topic);
        Assert.Null(Assert.Single(outbox.Messages).PublishedOn);
    }

    private static ServiceProvider BuildServices(FakeChatOutbox outbox, FakeRealtimePublisher realtime)
    {
        var conversation = Conversation();
        var services = new ServiceCollection().AddChatBusinessLogic();
        services.AddSingleton<IChatOutboxRepository>(outbox).AddSingleton<IChatUnitOfWork>(outbox).AddSingleton<IRealtimePublisher>(realtime);
        services.AddSingleton<INotificationRequestPublisher>(new FakeNotificationRequestPublisher(fails: true));
        services.AddSingleton<IConversationRepository>(new FakeConversationRepository(conversation, ConversationPreference.Create(conversation.Id, Alice)));
        return services.BuildServiceProvider();
    }
}
