using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class ConsentRecordRepository(PrivacySafetyDbContext context) : IConsentRecordRepository
{
    public void Add(ConsentRecord record) => context.ConsentRecords.Add(record);

    public Task<ConsentRecord?> FindAsync(Guid recordId, CancellationToken cancellationToken) =>
        context.ConsentRecords.FirstOrDefaultAsync(record => record.Id == recordId, cancellationToken);

    public async Task<IReadOnlyList<ConsentRecord>> ListBySubjectAsync(Guid subjectUserId, CancellationToken cancellationToken) =>
        await context.ConsentRecords.AsNoTracking()
            .Where(record => record.SubjectUserId == subjectUserId)
            .OrderByDescending(record => record.CapturedOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListSubjectsWithEvidenceAsync(IReadOnlyCollection<string> evidenceReferences, CancellationToken cancellationToken) =>
        await context.ConsentRecords.AsNoTracking()
            .Where(record => record.EvidenceReference != null && evidenceReferences.Contains(record.EvidenceReference))
            .Select(record => record.SubjectUserId)
            .Distinct()
            .ToListAsync(cancellationToken);
}
