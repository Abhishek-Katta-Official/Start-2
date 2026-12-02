using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Repositories;

public sealed class PreferenceChangeAuditRepository(PreferencesDbContext context) : IPreferenceChangeAuditRepository
{
    public void AddRange(IEnumerable<PreferenceChangeAudit> audits) => context.PreferenceChangeAudits.AddRange(audits);

    public async Task<IReadOnlyList<PreferenceChangeAudit>> ListAsync(Guid preferenceSetId, int take, CancellationToken cancellationToken) =>
        await context.PreferenceChangeAudits.AsNoTracking()
            .Where(audit => audit.PreferenceSetId == preferenceSetId)
            .OrderByDescending(audit => audit.ChangedOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
