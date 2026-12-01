using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class EngagementSettingsRepository(InterestDbContext context) : IEngagementSettingsRepository
{
    public EngagementSettings Add(EngagementSettings entity) => context.EngagementSettings.Add(entity).Entity;

    public Task<EngagementSettings?> FindCurrentAsync(CancellationToken cancellationToken) =>
        context.EngagementSettings.OrderByDescending(settings => settings.CreatedOn).FirstOrDefaultAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
