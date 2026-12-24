using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Tests;

public sealed class BranchMoveRulesTests
{
    private static readonly Guid Hyderabad = Guid.NewGuid();
    private static readonly Guid Karimnagar = Guid.NewGuid();

    [Fact]
    public void Staff_place_a_member_who_has_no_branch() => BranchMoveRules.EnsureFirstPlacement(null, Karimnagar);

    [Fact]
    public void Staff_keep_a_member_at_the_same_branch() => BranchMoveRules.EnsureFirstPlacement(Karimnagar, Karimnagar);

    [Fact]
    public void Another_branch_needs_a_request() =>
        Assert.Equal("member.move_needs_request", Assert.Throws<BusinessRuleException>(() => BranchMoveRules.EnsureFirstPlacement(Hyderabad, Karimnagar)).Code);

    [Fact]
    public void A_member_who_moved_in_the_meantime_is_not_moved_again() =>
        Assert.Equal("member.branch_changed", Assert.Throws<BusinessRuleException>(() => BranchMoveRules.EnsureStillAt(null, Hyderabad)).Code);
}
