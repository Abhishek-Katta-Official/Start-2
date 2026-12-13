using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Profile.Tests;

public sealed class ProfileViewTestServices
{
    public FakePrivacyPolicyDecider Privacy { get; init; } = new();

    public FakeMemberAccessReader MemberAccess { get; init; } = new();

    public FakePermissionReader Permissions { get; init; } = new();

    public FakeStaffScopeReader Scopes { get; init; } = new(StaffScope.None);

    public MemberPlacement Placement { get; init; } = new(Guid.NewGuid(), null);

    public ProfileViewBatchResolver CreateResolver() =>
        new(new ProfileViewerContextReader(Privacy, CreateStaffGuard()), MemberAccess, CreateStaffGuard());

    private StaffScopeGuard CreateStaffGuard() => new(Permissions, Scopes, new FakeMemberPlacementReader(Placement));
}
