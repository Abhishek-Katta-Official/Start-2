using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Admin.Infrastructure.Repositories;

public sealed class BackOfficeCaseRepository(AdminDbContext context) : IBackOfficeCaseRepository
{
    public BackOfficeCase Add(BackOfficeCase backOfficeCase) => context.BackOfficeCases.Add(backOfficeCase).Entity;

    public Task<BackOfficeCase?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.BackOfficeCases.FirstOrDefaultAsync(backOfficeCase => backOfficeCase.Id == id, cancellationToken);

    public async Task<IReadOnlyList<BackOfficeCase>> ListAsync(CancellationToken cancellationToken) =>
        await context.BackOfficeCases.AsNoTracking().OrderByDescending(backOfficeCase => backOfficeCase.CreatedOn).ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
