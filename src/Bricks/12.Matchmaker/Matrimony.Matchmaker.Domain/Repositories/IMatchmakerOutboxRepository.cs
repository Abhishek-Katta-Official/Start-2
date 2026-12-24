using Matrimony.Matchmaker.Domain.Entities;

namespace Matrimony.Matchmaker.Domain.Repositories;

public interface IMatchmakerOutboxRepository
{
    void Add(MatchmakerOutboxMessage message);

    Task<IReadOnlyDictionary<Guid, bool>> ListUndeliveredMembersAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
