using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.Domain.Values;
using Matrimony.Identity.Models.ValueObjects;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Tests;

public sealed class AccessControlTests
{
    [Fact]
    public void BranchRolesNeedATenantAndABranch()
    {
        var role = AccessRole.Create("MATCHMAKER_X", "Matchmaker", null, RoleScope.Branch);

        var error = Assert.Throws<BusinessRuleException>(() => UserRoleAssignment.Assign(Guid.NewGuid(), role, new AccessScope(RoleScope.Branch, Guid.NewGuid(), null), null, DateTimeOffset.UtcNow, null));
        Assert.Equal("identity.scope_invalid", error.Code);
    }

    [Fact]
    public void ExpiredAssignmentsStopGrantingAccess()
    {
        var role = AccessRole.Create("SUPPORT", "Support", null, RoleScope.Platform);
        var assignment = UserRoleAssignment.Assign(Guid.NewGuid(), role, AccessScope.Platform, null, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddMinutes(-1));

        Assert.False(assignment.IsEffective(DateTimeOffset.UtcNow));
    }

    [Fact]
    public void ADenyOverrideRemovesAPermissionGrantedByARole()
    {
        var grants = new List<EffectiveGrant> { new("IDENTITY.USER.VIEW", "Role: Support", "Platform", null, null), new("IDENTITY.USER.UNLOCK", "Role: Support", "Platform", null, null) };
        var deny = UserPermissionOverride.Grant(Guid.NewGuid(), PermissionCatalogue.All[0].Id, PermissionEffect.Deny, AccessScope.Platform, "Test", Guid.NewGuid(), DateTimeOffset.UtcNow, null);
        var permissions = new List<AccessPermission> { CreatePermission(PermissionCatalogue.All[0]) };

        var access = EffectiveAccessCalculator.Combine(grants, [deny], permissions);
        Assert.False(access.Allows("IDENTITY.USER.VIEW"));
        Assert.True(access.Allows("IDENTITY.USER.UNLOCK"));
    }

    [Theory]
    [InlineData("support desk", "SUPPORT_DESK")]
    [InlineData("Branch-Auditor", "BRANCH_AUDITOR")]
    public void NormalizesRoleCodes(string input, string expected) => Assert.Equal(expected, RoleRules.NormalizeCode(input));

    [Fact]
    public void ThePlatformSuperAdminRoleHasEveryPermission() =>
        Assert.Equal(PermissionCatalogue.All.Count, RoleCatalogue.All.Single(role => role.Code == RoleCatalogue.PlatformSuperAdmin).PermissionCodes.Count);

    private static AccessPermission CreatePermission(PermissionDefinition definition)
    {
        var permission = (AccessPermission)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(AccessPermission));
        typeof(Entity).GetProperty(nameof(Entity.Id))!.SetValue(permission, definition.Id);
        typeof(AccessPermission).GetProperty(nameof(AccessPermission.Code))!.SetValue(permission, definition.Code);
        return permission;
    }
}
