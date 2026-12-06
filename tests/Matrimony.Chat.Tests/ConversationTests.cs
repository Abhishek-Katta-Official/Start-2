using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Rules;
using Matrimony.SharedKernel;
using static Matrimony.Chat.Tests.ChatTestData;

namespace Matrimony.Chat.Tests;

public sealed class ConversationTests
{
    [Fact]
    public void The_member_pair_is_stored_in_canonical_order()
    {
        var first = Conversation();
        var second = Domain.Entities.Conversation.Open("CHT-000002", Alice, Bob, Alice, Now);

        Assert.Equal((first.MemberAUserId, first.MemberBUserId), (second.MemberAUserId, second.MemberBUserId));
        Assert.Equal(Alice, first.OtherMember(Bob));
    }

    [Fact]
    public void A_member_cannot_chat_with_themselves()
    {
        Assert.Throws<BusinessRuleException>(() => Domain.Entities.Conversation.Open("CHT-1", Alice, Alice, Alice, Now));
    }

    [Fact]
    public void Each_message_gets_the_next_sequence_and_a_short_preview()
    {
        var conversation = Conversation();

        Assert.Equal(1, conversation.RecordMessage("Hi", Now));
        Assert.Equal(2, conversation.RecordMessage(new string('x', 200), Now));
        Assert.Equal(ChatMessageRules.PreviewLength + 1, conversation.LastMessagePreview!.Length);
    }

    [Fact]
    public void A_suspended_or_closed_conversation_rejects_new_messages()
    {
        var conversation = Conversation();

        conversation.MoveTo(ConversationStatus.Suspended, ChatReasons.MemberBlocked, Now);
        Assert.Equal("chat.conversation_not_active", Assert.Throws<BusinessRuleException>(conversation.EnsureCanSend).Code);
        conversation.MoveTo(ConversationStatus.Closed, ChatReasons.ConnectionClosed, Now);
        Assert.Equal(Now, conversation.ClosedOn);
    }

    [Fact]
    public void A_closed_conversation_cannot_be_reopened()
    {
        var conversation = Conversation();

        conversation.MoveTo(ConversationStatus.Closed, ChatReasons.ClosedByMember, Now);
        Assert.Equal("chat.invalid_transition", Assert.Throws<BusinessRuleException>(() => conversation.MoveTo(ConversationStatus.Active, "again", Now)).Code);
    }

    [Theory]
    [InlineData(1L, false)]
    [InlineData(2L, true)]
    public void Deleting_clears_the_preview_only_for_the_latest_message(long deletedSequence, bool isCleared)
    {
        var conversation = Conversation();

        conversation.RecordMessage("first", Now);
        conversation.RecordMessage("second", Now);
        conversation.RecordDeletion(deletedSequence);
        Assert.Equal(isCleared, conversation.LastMessagePreview is null);
    }
}
