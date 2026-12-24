using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;
using static Matrimony.Member.Tests.MemberTestData;

namespace Matrimony.Member.Tests;

public sealed class StaffAccessRulesTests
{
    private static readonly MemberAccess BranchStaff = new(true, new HashSet<string>(), [], false, false);

    private static readonly MemberAccess TheMember = new(false, new HashSet<string>(), [MemberAccessScope.FullManagement], true, true);

    [Theory]
    [InlineData(MemberAccessScope.Communication)]
    [InlineData(MemberAccessScope.FullManagement)]
    public void Staff_cannot_let_anyone_write_in_the_members_name(MemberAccessScope scope) =>
        Assert.Equal("member.only_member_can_give", CodeOf(() => StaffAccessRules.EnsureCanGrant(BranchStaff, scope)));

    [Fact]
    public void Staff_may_still_give_a_relative_access_to_the_profile() =>
        StaffAccessRules.EnsureCanGrant(BranchStaff, MemberAccessScope.Profile);

    [Fact]
    public void Staff_cannot_name_someone_as_the_member() =>
        Assert.Equal("member.only_member_can_give", CodeOf(() => StaffAccessRules.EnsureCanName(BranchStaff, ManagerRelationship.Self)));

    [Fact]
    public void Staff_cannot_give_access_to_themselves_or_to_a_colleague()
    {
        Assert.Equal("member.staff_recipient", CodeOf(() => StaffAccessRules.EnsureRecipient(BranchStaff, Staff, Staff, false)));
        Assert.Equal("member.staff_recipient", CodeOf(() => StaffAccessRules.EnsureRecipient(BranchStaff, Staff, Parent, true)));
    }

    [Fact]
    public void The_member_may_give_any_access()
    {
        StaffAccessRules.EnsureCanGrant(TheMember, MemberAccessScope.FullManagement);
        StaffAccessRules.EnsureRecipient(TheMember, MemberKeyUser, Parent, false);
    }

    private static string CodeOf(Action change) => Assert.Throws<BusinessRuleException>(change).Code;
}
