using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Queries;
using Matrimony.Profile.Domain.Repositories;

namespace Matrimony.Profile.Tests;

public sealed class FakeMemberProfileRepository(params MemberProfile[] profiles) : IMemberProfileRepository
{
    public int ListByOwnersCalls { get; private set; }

    public int FindByOwnerCalls { get; private set; }

    public MemberProfile Add(MemberProfile entity) => throw new NotSupportedException();

    public Task<MemberProfile?> FindAsync(Guid id, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<MemberProfile?> FindByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken)
    {
        FindByOwnerCalls++;
        return Task.FromResult(profiles.FirstOrDefault(profile => profile.OwnerUserId == ownerUserId));
    }

    public Task<IReadOnlyList<MemberProfile>> ListAsync(CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<MemberProfile>> ListByOwnersAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken)
    {
        ListByOwnersCalls++;
        return Task.FromResult<IReadOnlyList<MemberProfile>>(profiles.Where(profile => ownerUserIds.Contains(profile.OwnerUserId)).ToList());
    }

    public Task<IReadOnlyList<MemberProfile>> ListByStatusAsync(MemberProfileStatus status, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<Guid>> ListOwnerUserIdsAsync(CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<Guid>> ListOwnersWithStatusAsync(IReadOnlyCollection<Guid> ownerUserIds, MemberProfileStatus status, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<MemberProfile>> ListWithoutMetricsAsync(int take, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<MemberProfile>> SearchAsync(ProfileSearchCriteria criteria, CancellationToken cancellationToken) => throw new NotSupportedException();
}
