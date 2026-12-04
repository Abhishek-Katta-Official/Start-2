using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestAuditRepository(InterestDbContext context) : IInterestAuditRepository
{
    public InterestAudit Add(InterestAudit entity) => context.InterestAudits.Add(entity).Entity;

    public async Task<IReadOnlyList<InterestAudit>> ListAsync(Guid? interestRequestId, int take, CancellationToken cancellationToken) =>
        await context.InterestAudits.AsNoTracking()
            .Where(audit => interestRequestId == null || audit.InterestRequestId == interestRequestId)
            .OrderByDescending(audit => audit.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
