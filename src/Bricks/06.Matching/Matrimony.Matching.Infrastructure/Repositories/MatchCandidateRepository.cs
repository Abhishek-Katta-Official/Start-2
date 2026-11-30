using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matching.Infrastructure.Repositories;

public sealed class MatchCandidateRepository(MatchingDbContext context) : IMatchCandidateRepository
{
    public async Task AddAsync(MatchCandidate entity, CancellationToken cancellationToken)
    {
        context.MatchCandidates.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<MatchCandidate?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MatchCandidates.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MatchCandidate>> ListAsync(CancellationToken cancellationToken) =>
        await context.MatchCandidates
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
