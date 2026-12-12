using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Tests;

public sealed class WalkInRegistrationRulesTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("MEMBER")]
    [InlineData("member")]
    [InlineData(" Member ")]
    public void AcceptsAMissingOrMemberRole(string? roleCode)
    {
        WalkInRegistrationRules.EnsureMemberOnly(roleCode, null, null);

        Assert.True(WalkInRegistrationRules.IsMemberRole(roleCode));
    }

    [Theory]
    [InlineData("MATCHMAKER")]
    [InlineData("BRANCH_ADMIN")]
    [InlineData("PLATFORM_ADMIN")]
    [InlineData("TENANT_ADMIN")]
    [InlineData("SOMETHING_UNKNOWN")]
    public void RefusesEveryOtherRole(string roleCode)
    {
        var error = Assert.Throws<BusinessRuleException>(() => WalkInRegistrationRules.EnsureMemberOnly(roleCode, null, null));

        Assert.Equal("identity.walk_in_role_not_allowed", error.Code);
    }

    [Fact]
    public void RefusesATenant()
    {
        var error = Assert.Throws<BusinessRuleException>(() => WalkInRegistrationRules.EnsureMemberOnly(null, Guid.NewGuid(), null));

        Assert.Equal("identity.walk_in_placement_not_allowed", error.Code);
    }

    [Fact]
    public void RefusesABranch()
    {
        var error = Assert.Throws<BusinessRuleException>(() => WalkInRegistrationRules.EnsureMemberOnly("MEMBER", null, Guid.NewGuid()));

        Assert.Equal("identity.walk_in_placement_not_allowed", error.Code);
    }

    [Fact]
    public void RefusesAnEmptyGuidPlacementBecauseItWasStillSent()
    {
        Assert.True(WalkInRegistrationRules.HasPlacement(Guid.Empty, null));
    }

    [Fact]
    public void ChecksTheRoleBeforeThePlacement()
    {
        var error = Assert.Throws<BusinessRuleException>(() => WalkInRegistrationRules.EnsureMemberOnly("MATCHMAKER", Guid.NewGuid(), Guid.NewGuid()));

        Assert.Equal("identity.walk_in_role_not_allowed", error.Code);
    }

    [Theory]
    [InlineData(UserRole.Matchmaker)]
    [InlineData(UserRole.BranchAdmin)]
    [InlineData(UserRole.PlatformAdmin)]
    public void RefusesAnExistingStaffAccountWithANeutralCode(UserRole existingRole)
    {
        var error = Assert.Throws<BusinessRuleException>(() => WalkInRegistrationRules.EnsureExistingIsMember(existingRole, isNewUser: false));

        Assert.Equal("identity.walk_in_unavailable", error.Code);
    }

    [Fact]
    public void AcceptsAnExistingMemberAccount() => WalkInRegistrationRules.EnsureExistingIsMember(UserRole.Member, isNewUser: false);

    [Fact]
    public void AcceptsANewAccountWhateverItsDefaultRole() => WalkInRegistrationRules.EnsureExistingIsMember(UserRole.Matchmaker, isNewUser: true);

    [Fact]
    public void TheWalkInResponseNeverCarriesTheLastSignIn()
    {
        var user = UserAccount.Register("+919876543210");
        user.RecordSignIn(DateTimeOffset.UtcNow);

        Assert.Null((user, true).MapToRegistered().User.LastSignInOn);
    }
}
