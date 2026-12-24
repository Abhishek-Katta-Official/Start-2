using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Notifications;
using Matrimony.SharedKernel.Profiles;
using Matrimony.SharedKernel.Tenancy;

namespace Matrimony.Branch.Tests.Fakes;

public sealed class FakeBranchPlatform : IPermissionReader, IStaffScopeReader, IMemberPlacementReader, IMemberStatusReader, IUserDisplayNameReader, IProfileClaimReader, IBackgroundJobScheduler, INotificationRequestPublisher, ITenantDirectory, ITenantStatusReader, IBranchStaffReader, IMemberBranchMover, IBranchWorkCounter, IMemberAccessReader
{
    public HashSet<(Guid UserId, string Code)> Permissions { get; } = [];

    public Dictionary<Guid, StaffScope> Scopes { get; } = [];

    public Dictionary<Guid, MemberPlacement> Placements { get; } = [];

    public Dictionary<Guid, string> Statuses { get; } = [];

    public HashSet<Guid> StoppedTenants { get; } = [];

    public List<BranchWorkCount> Work { get; } = [];

    public List<MemberBranchMove> Moves { get; } = [];

    public List<NotificationRequest> Notifications { get; } = [];

    public HashSet<(Guid ActorUserId, Guid MemberUserId)> CommunicationAccess { get; } = [];

    public Task<bool> CanActForAsync(Guid actorUserId, Guid memberUserId, MemberAccessArea area, CancellationToken cancellationToken) =>
        Task.FromResult(actorUserId == memberUserId || (area == MemberAccessArea.Communication && CommunicationAccess.Contains((actorUserId, memberUserId))));

    public Exception? MoveFailure { get; set; }

    public Task<bool> HasPermissionAsync(Guid userId, string permissionCode, CancellationToken cancellationToken) => Task.FromResult(Permissions.Contains((userId, permissionCode)));

    public Task<StaffScope> ReadAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult(Scopes.GetValueOrDefault(userId, StaffScope.None));

    Task<MemberPlacement> IMemberPlacementReader.ReadAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(Placements.GetValueOrDefault(memberUserId, MemberPlacement.None));

    public Task<string?> FindStatusAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(Statuses.GetValueOrDefault(memberUserId));

    public Task<IReadOnlyDictionary<Guid, string>> ListStatusesAsync(IReadOnlyCollection<Guid> memberUserIds, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyDictionary<Guid, string>>(Statuses);

    public Task<IReadOnlyDictionary<Guid, string>> ListDisplayNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, string>>(userIds.Distinct().ToDictionary(id => id, id => id.ToString("N")));

    public Task<ProfileClaims?> FindAsync(Guid ownerUserId, CancellationToken cancellationToken) => Task.FromResult<ProfileClaims?>(null);

    public Task<IReadOnlyList<ProfileClaims>> ListAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ProfileClaims>>([]);

    Task<IReadOnlyList<BranchStaffMember>> IBranchStaffReader.ListAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<BranchStaffMember>>([]);

    public Task EnqueueAsync(string jobName, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task ScheduleRecurringAsync(string jobName, string cronExpression, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task<bool> IsActiveTenantAsync(Guid tenantId, CancellationToken cancellationToken) => Task.FromResult(!StoppedTenants.Contains(tenantId));

    public Task<IReadOnlyList<Guid>> ListOperationalTenantIdsAsync(IReadOnlyCollection<Guid> tenantIds, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Guid>>(tenantIds.Except(StoppedTenants).ToList());

    public Task<IReadOnlyList<BranchWorkCount>> CountAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<BranchWorkCount>>(Work.Where(count => branchIds.Contains(count.BranchId)).ToList());

    public Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken)
    {
        Notifications.Add(request);
        return Task.CompletedTask;
    }

    public Task MoveAsync(MemberBranchMove move, CancellationToken cancellationToken)
    {
        if (MoveFailure is { } failure) return Task.FromException(failure);
        Moves.Add(move);
        return Task.CompletedTask;
    }
}
