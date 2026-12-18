using Matrimony.Chat.BusinessLogicServices.Mappers;
using Matrimony.Chat.Domain.Entities;
using static Matrimony.Chat.Tests.ChatTestData;

namespace Matrimony.Chat.Tests;

public sealed class ConversationDeliveryTests
{
    [Fact]
    public void Delivery_only_moves_forward()
    {
        var preference = ConversationPreference.Create(Guid.NewGuid(), Alice);

        Assert.True(preference.MarkDelivered(12, 12, Now));
        Assert.False(preference.MarkDelivered(7, 12, Now));
        Assert.Equal((12L, Now), (preference.LastDeliveredSequence, preference.LastDeliveredOn));
    }

    [Fact]
    public void Delivery_beyond_the_latest_message_is_capped()
    {
        var preference = ConversationPreference.Create(Guid.NewGuid(), Alice);

        preference.MarkDelivered(99, 4, Now);
        Assert.Equal(4, preference.LastDeliveredSequence);
    }

    [Fact]
    public void Reading_implies_delivered()
    {
        var preference = ConversationPreference.Create(Guid.NewGuid(), Alice);

        preference.MarkRead(6, 8, Now);
        Assert.Equal((6L, 6L), (preference.LastReadSequence, preference.LastDeliveredSequence));
    }

    [Fact]
    public void Reading_never_lowers_an_earlier_delivery()
    {
        var preference = ConversationPreference.Create(Guid.NewGuid(), Alice);

        preference.MarkDelivered(8, 8, Now);
        preference.MarkRead(3, 8, Now);
        Assert.Equal(8, preference.LastDeliveredSequence);
    }

    [Fact]
    public void The_conversation_shows_the_counterpart_delivery_but_not_their_reading()
    {
        var conversation = Conversation();
        var mine = ConversationPreference.Create(conversation.Id, Alice);
        var theirs = ConversationPreference.Create(conversation.Id, Bob);
        theirs.MarkDelivered(3, 3, Now);

        var response = conversation.MapToResponse(Alice, [mine, theirs]);
        Assert.Equal((3L, 0L), (response.CounterpartDeliveredSequence, response.LastReadSequence));
    }
}
