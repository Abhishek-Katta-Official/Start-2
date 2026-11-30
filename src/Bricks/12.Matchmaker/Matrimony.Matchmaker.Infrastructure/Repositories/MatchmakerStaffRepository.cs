using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Repositories;

public sealed class MatchmakerStaffRepository(MatchmakerDbContext context) : IMatchmakerStaffRepository
{
    public async Task AddAsync(MatchmakerStaff entity, CancellationToken cancellationToken)
    {
        context.MatchmakerStaff.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<MatchmakerStaff?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MatchmakerStaff.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MatchmakerStaff>> ListAsync(CancellationToken cancellationToken) =>
        await context.MatchmakerStaff
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
