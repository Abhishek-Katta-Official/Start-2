using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberAccountRepository
{
    Task AddAsync(MemberAccount entity, CancellationToken cancellationToken);

    Task<MemberAccount?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccount>> ListAsync(CancellationToken cancellationToken);
}
