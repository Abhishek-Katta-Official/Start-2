using Matrimony.Matchmaker.Domain.Entities;

namespace Matrimony.Matchmaker.Domain.Repositories;

public interface IMatchmakerOutboxRepository
{
    void Add(MatchmakerOutboxMessage message);

    Task<IReadOnlyList<MatchmakerOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
