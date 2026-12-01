using Matrimony.Interest.Domain.Entities;

namespace Matrimony.Interest.Domain.Repositories;

public interface IEngagementSettingsRepository
{
    EngagementSettings Add(EngagementSettings entity);

    Task<EngagementSettings?> FindCurrentAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
