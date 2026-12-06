using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class PrivacyAuditRepository(PrivacySafetyDbContext context) : IPrivacyAuditRepository
{
    public void Add(PrivacyAuditEntry entry) => context.PrivacyAuditEntries.Add(entry);

    public async Task<IReadOnlyList<PrivacyAuditEntry>> ListAsync(Guid? subjectUserId, int take, CancellationToken cancellationToken) =>
        await context.PrivacyAuditEntries.AsNoTracking()
            .Where(entry => subjectUserId == null || entry.SubjectUserId == subjectUserId)
            .OrderByDescending(entry => entry.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
