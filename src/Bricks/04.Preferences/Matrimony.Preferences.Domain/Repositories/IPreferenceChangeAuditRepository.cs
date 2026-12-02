using Matrimony.Preferences.Domain.Entities;

namespace Matrimony.Preferences.Domain.Repositories;

public interface IPreferenceChangeAuditRepository
{
    void AddRange(IEnumerable<PreferenceChangeAudit> audits);

    Task<IReadOnlyList<PreferenceChangeAudit>> ListAsync(Guid preferenceSetId, int take, CancellationToken cancellationToken);
}
