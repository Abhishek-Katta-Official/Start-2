using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistSettingsRepository
{
    ShortlistSettings Add(ShortlistSettings entity);

    Task<ShortlistSettings?> FindCurrentAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
