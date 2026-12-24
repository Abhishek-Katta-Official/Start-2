using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Verification.Tests.Fakes;

public sealed class FakePlatform : IProfileClaimReader, IMemberPlacementReader, IStaffScopeReader, IUserDisplayNameReader, IBackgroundJobScheduler
{
    public ProfileClaims Claims { get; set; } = new(Guid.Empty, "Asha R.", new DateOnly(1998, 6, 1), "Masters", "Physics", "Teacher", "Salaried");

    public MemberPlacement Placement { get; set; } = MemberPlacement.None;

    public Dictionary<Guid, StaffScope> Scopes { get; } = [];

    public Task<ProfileClaims?> FindAsync(Guid ownerUserId, CancellationToken cancellationToken) => Task.FromResult<ProfileClaims?>(Claims);

    public Task<IReadOnlyList<ProfileClaims>> ListAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ProfileClaims>>(ownerUserIds.Contains(VerificationDesk.Member) ? [Claims with { OwnerUserId = VerificationDesk.Member }] : []);

    public Task<MemberPlacement> ReadAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(Placement);

    Task<StaffScope> IStaffScopeReader.ReadAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult(Scopes.GetValueOrDefault(userId, StaffScope.PlatformWide));

    public Task<IReadOnlyDictionary<Guid, string>> ListDisplayNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, string>>(userIds.ToDictionary(id => id, id => id.ToString("N")[..4]));

    public Task EnqueueAsync(string jobName, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task ScheduleRecurringAsync(string jobName, string cronExpression, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;
}
