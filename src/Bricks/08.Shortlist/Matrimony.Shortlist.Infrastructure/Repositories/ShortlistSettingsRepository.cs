using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistSettingsRepository(ShortlistDbContext context) : IShortlistSettingsRepository
{
    public ShortlistSettings Add(ShortlistSettings entity) => context.ShortlistSettings.Add(entity).Entity;

    public Task<ShortlistSettings?> FindCurrentAsync(CancellationToken cancellationToken) =>
        context.ShortlistSettings.OrderByDescending(settings => settings.CreatedOn).FirstOrDefaultAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
