using Matrimony.Matchmaker.Domain.Entities;

namespace Matrimony.Matchmaker.Domain.Repositories;

public interface IMatchmakerProposalRepository
{
    MatchmakerProposal Add(MatchmakerProposal proposal);

    Task<MatchmakerProposal?> FindAsync(Guid memberUserId, Guid proposalId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerProposal>> ListPresentedAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerProposal>> ListLatestAsync(Guid memberUserId, Guid? tenantId, int take, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, int>> CountOpenAsync(IReadOnlyCollection<Guid> memberUserIds, DateTimeOffset now, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerProposal>> ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);
}
