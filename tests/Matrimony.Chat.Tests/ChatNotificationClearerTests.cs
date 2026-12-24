using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.Chat.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;

namespace Matrimony.Chat.Tests;

public sealed class ChatNotificationClearerTests
{
    private readonly FakeNotificationReadMarker notifications = new();

    [Fact]
    public async Task Reading_everything_clears_the_notification_of_that_conversation()
    {
        var preference = ReceiveTwo();
        preference.MarkRead(2, 2, DateTimeOffset.UtcNow);
        await new ChatNotificationClearer(notifications, NullLogger<ChatNotificationClearer>.Instance).ClearWhenAllReadAsync(preference, CancellationToken.None);
        Assert.Equal([$"{preference.MemberUserId}|chat.message_received|chat:{preference.ConversationId}"], notifications.ClearedGroups);
    }

    [Fact]
    public async Task Reading_a_part_keeps_the_notification()
    {
        var preference = ReceiveTwo();
        preference.MarkRead(1, 2, DateTimeOffset.UtcNow);
        await new ChatNotificationClearer(notifications, NullLogger<ChatNotificationClearer>.Instance).ClearWhenAllReadAsync(preference, CancellationToken.None);
        Assert.Empty(notifications.ClearedGroups);
    }

    private static ConversationPreference ReceiveTwo()
    {
        var preference = ConversationPreference.Create(Guid.NewGuid(), Guid.NewGuid());
        preference.CountIncoming();
        preference.CountIncoming();
        return preference;
    }
}
