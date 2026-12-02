using Matrimony.Preferences.Domain.Entities;

namespace Matrimony.Preferences.Domain.Repositories;

public interface IPreferenceTemplateRepository
{
    PreferenceTemplate Add(PreferenceTemplate template);

    Task<PreferenceTemplate?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<PreferenceTemplate>> ListAsync(CancellationToken cancellationToken);
}
