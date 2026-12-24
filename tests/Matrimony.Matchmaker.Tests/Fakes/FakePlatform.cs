using Matrimony.SharedKernel;
using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Matchmaking;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Notifications;
using Matrimony.SharedKernel.Profiles;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Matchmaker.Tests.Fakes;

public sealed class FakePlatform : IProfileReferenceReader, IPermissionReader, IStaffScopeReader, IMemberPlacementReader, IMemberStatusReader, IMemberAccessReader, IMatchProfileSource, IPrivacyPolicyDecider, IUserDisplayNameReader, IProfileClaimReader, IBackgroundJobScheduler, INotificationRequestPublisher, IAssistedMemberSource, IAssistedMemberCorrector, IBranchDirectory
{
    public HashSet<(Guid UserId, string Code)> Permissions { get; } = [];

    public Dictionary<Guid, StaffScope> Scopes { get; } = [];

    public Dictionary<Guid, MemberPlacement> Placements { get; } = [];

    public Dictionary<Guid, string> Statuses { get; } = [];

    public HashSet<(Guid ActorUserId, Guid MemberUserId)> CommunicationAccess { get; } = [];

    public Dictionary<Guid, MatchProfileSnapshot> Published { get; } = [];

    public HashSet<Guid> Withheld { get; } = [];

    public bool IsPrivacyDown { get; set; }

    public List<NotificationRequest> Notifications { get; } = [];

    public List<AssistedMember> AssistedMembers { get; } = [];

    public Dictionary<Guid, Guid?> Corrections { get; } = [];

    public Dictionary<Guid, Guid> OpenBranches { get; } = [];

    public Guid? BusyMember { get; set; }

    public Task CorrectAsync(Guid memberUserId, Guid? matchmakerId, CancellationToken cancellationToken)
    {
        if (memberUserId == BusyMember) return Task.FromException(new BusinessRuleException("member.concurrent_change", "Reload."));
        Corrections[memberUserId] = matchmakerId;
        return Task.CompletedTask;
    }

    public Task<Guid?> FindTenantOfActiveBranchAsync(Guid branchId, CancellationToken cancellationToken) => Task.FromResult(OpenBranches.TryGetValue(branchId, out var tenantId) ? tenantId : (Guid?)null);

    public void Publish(Guid userId, string? gender, string name) =>
        Published[userId] = new MatchProfileSnapshot(userId, name, name[..1], gender, 28, 170, null, null, null, "Hyderabad", null, "MBA", "Teacher", null, null, null, null, null, null, false, null, null);

    public Task<bool> HasPermissionAsync(Guid userId, string permissionCode, CancellationToken cancellationToken) => Task.FromResult(Permissions.Contains((userId, permissionCode)));

    public Task<StaffScope> ReadAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult(Scopes.GetValueOrDefault(userId, StaffScope.None));

    Task<MemberPlacement> IMemberPlacementReader.ReadAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(Placements.GetValueOrDefault(memberUserId, MemberPlacement.None));

    public Task<string?> FindStatusAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(Statuses.GetValueOrDefault(memberUserId));

    public Task<IReadOnlyDictionary<Guid, string>> ListStatusesAsync(IReadOnlyCollection<Guid> memberUserIds, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyDictionary<Guid, string>>(Statuses);

    public Task<bool> CanActForAsync(Guid actorUserId, Guid memberUserId, MemberAccessArea area, CancellationToken cancellationToken) =>
        Task.FromResult(actorUserId == memberUserId || (area == MemberAccessArea.Communication && CommunicationAccess.Contains((actorUserId, memberUserId))));

    public Task<MatchProfileSnapshot?> FindPublishedAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult(Published.GetValueOrDefault(userId));

    public Task<IReadOnlyList<MatchProfileSnapshot>> ListPublishedAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<MatchProfileSnapshot>>(Published.Values.ToList());

    public Task<PrivacyDecision> DecideAsync(PrivacyDecisionRequest request, CancellationToken cancellationToken) =>
        IsPrivacyDown ? throw new InvalidOperationException() : Task.FromResult(new PrivacyDecision(Withheld.Contains(request.SubjectUserId) ? PrivacyDecisionOutcome.Deny : PrivacyDecisionOutcome.Allow, "test", "1", [], DateTimeOffset.UnixEpoch));

    public Task<PrivacyWithheldSubjects> ListWithheldSubjectsAsync(Guid actorUserId, string action, CancellationToken cancellationToken) =>
        IsPrivacyDown ? throw new InvalidOperationException() : Task.FromResult(new PrivacyWithheldSubjects(false, Withheld.ToList()));

    public Task<IReadOnlyDictionary<Guid, string>> ListDisplayNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, string>>(userIds.ToDictionary(id => id, id => id.ToString("N")));

    public Task<ProfileClaims?> FindAsync(Guid ownerUserId, CancellationToken cancellationToken) => Task.FromResult<ProfileClaims?>(null);

    public Task<IReadOnlyList<ProfileClaims>> ListAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ProfileClaims>>([]);

    public Task EnqueueAsync(string jobName, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task ScheduleRecurringAsync(string jobName, string cronExpression, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task<IReadOnlyList<AssistedMember>> ListAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<AssistedMember>>(AssistedMembers);

    public Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken)
    {
        Notifications.Add(request);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<MatchProfileSnapshot>> ListPublishedAmongAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<MatchProfileSnapshot>>(Published.Values.Where(profile => userIds.Contains(profile.UserId)).ToList());

    public Task<IReadOnlyDictionary<Guid, Guid>> ListProfileIdsAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, Guid>>(ownerUserIds.ToDictionary(id => id, id => id));

    public Task<Guid?> FindProfileIdAsync(Guid ownerUserId, CancellationToken cancellationToken) => Task.FromResult<Guid?>(ownerUserId);
}
