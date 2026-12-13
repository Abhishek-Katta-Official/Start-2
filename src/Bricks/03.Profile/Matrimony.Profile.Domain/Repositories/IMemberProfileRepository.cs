using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Queries;

namespace Matrimony.Profile.Domain.Repositories;

public interface IMemberProfileRepository
{
    MemberProfile Add(MemberProfile entity);

    Task<MemberProfile?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<MemberProfile?> FindByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberProfile>> ListAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberProfile>> ListByOwnersAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberProfile>> ListByStatusAsync(MemberProfileStatus status, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListOwnerUserIdsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListOwnersWithStatusAsync(IReadOnlyCollection<Guid> ownerUserIds, MemberProfileStatus status, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberProfile>> ListWithoutMetricsAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberProfile>> SearchAsync(ProfileSearchCriteria criteria, CancellationToken cancellationToken);
}
