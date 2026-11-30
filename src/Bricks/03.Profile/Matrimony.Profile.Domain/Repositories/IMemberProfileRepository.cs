using Matrimony.Profile.Domain.Entities;

namespace Matrimony.Profile.Domain.Repositories;

public interface IMemberProfileRepository
{
    Task AddAsync(MemberProfile entity, CancellationToken cancellationToken);

    Task<MemberProfile?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberProfile>> ListAsync(CancellationToken cancellationToken);
}
