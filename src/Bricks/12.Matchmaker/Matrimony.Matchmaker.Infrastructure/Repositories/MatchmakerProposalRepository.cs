using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Repositories;

public sealed class MatchmakerProposalRepository(MatchmakerDbContext context) : IMatchmakerProposalRepository
{
    private IQueryable<MatchmakerProposal> Presented => context.MatchmakerProposals.Where(proposal => proposal.Status == MatchmakerProposalStatus.Presented);

    public MatchmakerProposal Add(MatchmakerProposal proposal) => context.MatchmakerProposals.Add(proposal).Entity;

    public Task<MatchmakerProposal?> FindAsync(Guid memberUserId, Guid proposalId, CancellationToken cancellationToken) =>
        context.MatchmakerProposals.FirstOrDefaultAsync(proposal => proposal.Id == proposalId && proposal.MemberUserId == memberUserId, cancellationToken);

    public async Task<IReadOnlyList<MatchmakerProposal>> ListPresentedAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await Presented.Where(proposal => proposal.MemberUserId == memberUserId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MatchmakerProposal>> ListLatestAsync(Guid memberUserId, Guid? tenantId, int take, CancellationToken cancellationToken) =>
        await context.MatchmakerProposals.AsNoTracking()
            .Where(proposal => proposal.MemberUserId == memberUserId && (tenantId == null || proposal.TenantId == tenantId))
            .OrderByDescending(proposal => proposal.PresentedOn)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, int>> CountOpenAsync(IReadOnlyCollection<Guid> memberUserIds, DateTimeOffset now, CancellationToken cancellationToken) =>
        await Presented
            .Where(proposal => memberUserIds.Contains(proposal.MemberUserId) && proposal.ExpiresOn > now)
            .GroupBy(proposal => proposal.MemberUserId)
            .Select(group => new { group.Key, Count = group.Count() })
            .ToDictionaryAsync(group => group.Key, group => group.Count, cancellationToken);

    public async Task<IReadOnlyList<MatchmakerProposal>> ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await Presented.Where(proposal => proposal.ExpiresOn <= now).OrderBy(proposal => proposal.ExpiresOn).Take(take).ToListAsync(cancellationToken);
}
