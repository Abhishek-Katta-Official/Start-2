using Matrimony.Preferences.Domain.Entities;

namespace Matrimony.Preferences.Domain.Repositories;

public interface IPreferenceOutboxRepository
{
    PreferenceOutboxMessage Add(PreferenceOutboxMessage message);

    Task<IReadOnlyList<PreferenceOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
