using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberOutboxRepository
{
    Task<IReadOnlyList<MemberOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
