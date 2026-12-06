using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel;
using static Matrimony.PrivacySafety.Tests.PrivacySafetyTestData;

namespace Matrimony.PrivacySafety.Tests;

public sealed class MemberBlockTests
{
    [Fact]
    public void A_member_cannot_block_themselves()
    {
        Assert.Equal("privacy_safety.invalid_block", Assert.Throws<BusinessRuleException>(() => MemberBlockRules.EnsureCanBlock(Alice, Alice, null)).Code);
    }

    [Fact]
    public void A_reason_longer_than_the_limit_is_rejected()
    {
        Assert.Throws<BusinessRuleException>(() => MemberBlockRules.EnsureCanBlock(Alice, Bob, new string('x', MemberBlockRules.MaximumReasonLength + 1)));
    }

    [Fact]
    public void Revoking_keeps_the_row_and_records_who_revoked()
    {
        var block = MemberBlock.Create(Alice, Bob, BlockReasonCode.Harassment, null, Now);

        Assert.True(block.Revoke(Alice, Now.AddHours(1)));
        Assert.Equal(BlockStatus.Revoked, block.Status);
        Assert.Equal(Alice, block.RevokedByUserId);
        Assert.False(block.Revoke(Alice, Now.AddHours(2)));
    }

    [Fact]
    public void Blocking_again_reinstates_a_revoked_block_and_ignores_an_active_one()
    {
        var block = MemberBlock.Create(Alice, Bob, null, null, Now);

        Assert.False(block.Reinstate(BlockReasonCode.Spam, null, Now));
        block.Revoke(Alice, Now);
        Assert.True(block.Reinstate(BlockReasonCode.Spam, null, Now.AddDays(1)));
        Assert.Equal((BlockStatus.Active, BlockReasonCode.Spam, (DateTimeOffset?)null), (block.Status, block.ReasonCode, block.RevokedOn));
    }
}
