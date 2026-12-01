using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberAccountRepository
{
    MemberAccount Add(MemberAccount entity);

    Task<MemberAccount?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<MemberAccount?> FindByUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccount>> ListAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccount>> ListByMatchmakerAsync(Guid matchmakerId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
