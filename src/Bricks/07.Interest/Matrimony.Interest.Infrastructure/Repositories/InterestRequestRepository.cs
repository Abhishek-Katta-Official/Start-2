using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestRequestRepository(InterestDbContext context) : IInterestRequestRepository
{
    public async Task AddAsync(InterestRequest entity, CancellationToken cancellationToken)
    {
        context.InterestRequests.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<InterestRequest?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.InterestRequests.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<InterestRequest>> ListAsync(CancellationToken cancellationToken) =>
        await context.InterestRequests
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
