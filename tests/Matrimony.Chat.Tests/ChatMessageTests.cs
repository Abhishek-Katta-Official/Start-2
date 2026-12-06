using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Chat.Domain.Values;
using Matrimony.SharedKernel;
using static Matrimony.Chat.Tests.ChatTestData;

namespace Matrimony.Chat.Tests;

public sealed class ChatMessageTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_messages_are_rejected(string text)
    {
        Assert.Equal("chat.invalid_message", Assert.Throws<BusinessRuleException>(() => Message(Alice, text)).Code);
    }

    [Fact]
    public void Messages_over_the_limit_and_missing_client_ids_are_rejected()
    {
        Assert.Throws<BusinessRuleException>(() => Message(Alice, new string('x', ChatMessageRules.MaximumTextLength + 1)));
        Assert.Equal("chat.invalid_client_message_id", Assert.Throws<BusinessRuleException>(() => ChatMessage.Send(Guid.NewGuid(), 1, new ChatMessageDraft(Alice, Alice, " ", "Hi"), Now)).Code);
    }

    [Fact]
    public void A_delegated_message_records_both_the_actor_and_the_member()
    {
        var message = Message(Alice, actor: Parent);

        Assert.True(message.IsDelegated);
        Assert.Equal((Alice, Parent), (message.SenderMemberUserId, message.SenderUserId));
    }

    [Fact]
    public void Only_the_sender_can_edit_and_only_within_the_window()
    {
        var message = Message(Alice);

        Assert.Equal("chat.not_sender", Assert.Throws<BusinessRuleException>(() => message.Edit(Bob, "changed", Now)).Code);
        Assert.Equal("chat.edit_window_passed", Assert.Throws<BusinessRuleException>(() => message.Edit(Alice, "changed", Now.AddMinutes(16))).Code);
        message.Edit(Alice, "changed", Now.AddMinutes(5));
        Assert.Equal("changed", message.Text);
    }

    [Fact]
    public void Deleting_removes_the_text_and_blocks_further_changes()
    {
        var message = Message(Alice);

        message.Delete(Alice, Now);
        Assert.Equal((ChatMessageStatus.Deleted, (string?)null), (message.Status, message.Text));
        Assert.Equal("chat.message_deleted", Assert.Throws<BusinessRuleException>(() => message.Delete(Alice, Now)).Code);
    }
}
