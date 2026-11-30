using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Repositories;

public sealed class VerificationRequestRepository(VerificationDbContext context) : IVerificationRequestRepository
{
    public async Task AddAsync(VerificationRequest entity, CancellationToken cancellationToken)
    {
        context.VerificationRequests.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<VerificationRequest?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.VerificationRequests.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<VerificationRequest>> ListAsync(CancellationToken cancellationToken) =>
        await context.VerificationRequests
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
