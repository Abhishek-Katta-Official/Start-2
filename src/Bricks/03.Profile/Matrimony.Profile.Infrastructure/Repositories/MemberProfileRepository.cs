using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class MemberProfileRepository(ProfileDbContext context) : IMemberProfileRepository
{
    public async Task AddAsync(MemberProfile entity, CancellationToken cancellationToken)
    {
        context.MemberProfiles.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<MemberProfile?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MemberProfiles.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MemberProfile>> ListAsync(CancellationToken cancellationToken) =>
        await context.MemberProfiles
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
