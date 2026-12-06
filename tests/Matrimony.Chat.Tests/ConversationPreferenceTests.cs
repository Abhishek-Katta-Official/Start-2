using Matrimony.Chat.Domain.Entities;
using static Matrimony.Chat.Tests.ChatTestData;

namespace Matrimony.Chat.Tests;

public sealed class ConversationPreferenceTests
{
    [Fact]
    public void Incoming_messages_count_as_unread_and_unarchive_the_conversation()
    {
        var preference = ConversationPreference.Create(Guid.NewGuid(), Alice);

        preference.Apply(false, true, false);
        preference.CountIncoming();
        preference.CountIncoming();
        Assert.Equal((2, false), (preference.UnreadCount, preference.IsArchived));
    }

    [Fact]
    public void Reading_to_the_latest_message_clears_unread_and_never_moves_backwards()
    {
        var preference = ConversationPreference.Create(Guid.NewGuid(), Alice);

        preference.CountIncoming();
        Assert.True(preference.MarkRead(5, 5, Now));
        Assert.False(preference.MarkRead(3, 5, Now));
        Assert.Equal((5L, 0), (preference.LastReadSequence, preference.UnreadCount));
    }

    [Fact]
    public void Reading_past_the_latest_message_is_capped()
    {
        var preference = ConversationPreference.Create(Guid.NewGuid(), Alice);

        preference.MarkRead(99, 4, Now);
        Assert.Equal(4, preference.LastReadSequence);
    }
}
