using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel;
using static Matrimony.Chat.Tests.ChatTestData;

namespace Matrimony.Chat.Tests;

public sealed class ChatEligibilityTests
{
    private readonly FakeMemberStatusReader statuses = new();

    private readonly FakePrivacyPolicyDecider privacy = new();

    private ChatEligibility Eligibility() => new(new FakeInterestConnectionReader(), new ChatMemberStatusGuard(statuses), privacy, new FakeFeatureGate());

    [Fact]
    public async Task A_suspended_recipient_is_refused_with_the_neutral_code_before_the_privacy_decision()
    {
        statuses.Statuses[Bob] = "Suspended";

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => Eligibility().EnsureCanChatAsync(Alice, Bob, CancellationToken.None));
        Assert.Equal(("chat.not_available", 0), (error.Code, privacy.DecisionCount));
    }

    [Fact]
    public async Task A_suspended_sender_is_told_their_own_account_is_restricted()
    {
        statuses.Statuses[Alice] = "Suspended";

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => Eligibility().EnsureCanChatAsync(Alice, Bob, CancellationToken.None));
        Assert.Equal("chat.restricted", error.Code);
    }

    [Theory]
    [InlineData("Closed")]
    [InlineData("Merged")]
    [InlineData("DeletionRequested")]
    public async Task Closed_or_merged_recipients_cannot_be_reached(string status)
    {
        statuses.Statuses[Bob] = status;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => Eligibility().EnsureCanChatAsync(Alice, Bob, CancellationToken.None));
        Assert.Equal("chat.not_available", error.Code);
    }

    [Fact]
    public async Task An_unavailable_status_reader_fails_closed()
    {
        statuses.IsUnavailable = true;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => Eligibility().EnsureCanChatAsync(Alice, Bob, CancellationToken.None));
        Assert.Equal("chat.not_available", error.Code);
        Assert.False(await Eligibility().IsAvailableAsync(Alice, Bob, CancellationToken.None));
    }

    [Fact]
    public async Task A_reactivated_member_can_be_messaged_again()
    {
        statuses.Statuses[Bob] = "Suspended";
        statuses.Statuses[Bob] = "Active";

        await Eligibility().EnsureCanChatAsync(Alice, Bob, CancellationToken.None);
        Assert.True(await Eligibility().IsAvailableAsync(Alice, Bob, CancellationToken.None));
    }
}
