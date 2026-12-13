using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Authorization;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class ProfileViewBatchResolverTests
{
    private static readonly Guid Viewer = Guid.Parse("00000000-0000-0000-0000-0000000000d1");

    private static readonly Guid First = Guid.Parse("00000000-0000-0000-0000-0000000000e1");

    private static readonly Guid Second = Guid.Parse("00000000-0000-0000-0000-0000000000e2");

    private static readonly Guid Third = Guid.Parse("00000000-0000-0000-0000-0000000000e3");

    private static Task<IReadOnlyList<MemberProfile>> ListViewableAsync(ProfileViewTestServices services, params MemberProfile[] profiles) =>
        services.CreateResolver().ListViewableAsync(profiles, Viewer, CancellationToken.None);

    private static IReadOnlyList<Guid> OwnersOf(IReadOnlyList<MemberProfile> profiles) => profiles.Select(profile => profile.OwnerUserId).ToList();

    [Fact]
    public async Task PublishedCounterpartsCostOnePrivacyReadAndNoPerProfileChecks()
    {
        var services = new ProfileViewTestServices();
        var viewable = await ListViewableAsync(services, PublishedProfile(First), PublishedProfile(Second), PublishedProfile(Third));
        Assert.Equal([First, Second, Third], OwnersOf(viewable));
        Assert.Equal((1, 0, 0, 1), (services.Privacy.WithheldCalls, services.Privacy.DecideCalls, services.MemberAccess.Calls, services.Permissions.Calls));
    }

    [Fact]
    public async Task WithheldCounterpartIsHiddenUnlessTheViewerManagesThatMember()
    {
        var services = new ProfileViewTestServices { Privacy = new FakePrivacyPolicyDecider { Withheld = [First, Second] }, MemberAccess = new FakeMemberAccessReader(Second) };
        var viewable = await ListViewableAsync(services, PublishedProfile(First), PublishedProfile(Second), PublishedProfile(Third));
        Assert.Equal([Second, Third], OwnersOf(viewable));
        Assert.Equal(2, services.MemberAccess.Calls);
    }

    [Fact]
    public async Task StaffWithPlatformScopeSeesDraftProfiles()
    {
        var services = new ProfileViewTestServices { Permissions = new FakePermissionReader(ProfilePermissions.View), Scopes = new FakeStaffScopeReader(StaffScope.PlatformWide) };
        Assert.Equal([First], OwnersOf(await ListViewableAsync(services, CompleteProfile(First))));
    }

    [Fact]
    public async Task StaffOutsideTheMemberScopeDoesNotSeeDraftProfiles()
    {
        var services = new ProfileViewTestServices { Permissions = new FakePermissionReader(ProfilePermissions.View), Scopes = new FakeStaffScopeReader(new StaffScope(false, [Guid.NewGuid()], [], null, null)) };
        Assert.Empty(await ListViewableAsync(services, CompleteProfile(First)));
    }

    [Fact]
    public async Task MemberWithoutStaffPermissionSkipsTheScopeCheck()
    {
        var services = new ProfileViewTestServices();
        Assert.Empty(await ListViewableAsync(services, CompleteProfile(First), CompleteProfile(Second)));
        Assert.Equal((1, 0), (services.Permissions.Calls, services.Scopes.Calls));
    }

    [Fact]
    public async Task UnavailablePrivacyServiceFailsClosedButKeepsTheDelegatePath()
    {
        var services = new ProfileViewTestServices { Privacy = new FakePrivacyPolicyDecider { IsUnavailable = true }, MemberAccess = new FakeMemberAccessReader(Second) };
        Assert.Equal([Second], OwnersOf(await ListViewableAsync(services, PublishedProfile(First), PublishedProfile(Second))));
    }

    [Fact]
    public async Task EmptyListReadsNothing()
    {
        var services = new ProfileViewTestServices();
        Assert.Empty(await ListViewableAsync(services));
        Assert.Equal((0, 0), (services.Privacy.WithheldCalls, services.Permissions.Calls));
    }
}
