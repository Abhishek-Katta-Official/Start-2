using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;

namespace Matrimony.PrivacySafety.Tests.Fakes;

public sealed class FakeConsentRecordRepository : IConsentRecordRepository
{
    public List<ConsentRecord> Records { get; } = [];

    public void Add(ConsentRecord record) => Records.Add(record);

    public Task<ConsentRecord?> FindAsync(Guid recordId, CancellationToken cancellationToken) =>
        Task.FromResult(Records.FirstOrDefault(record => record.Id == recordId));

    public Task<IReadOnlyList<ConsentRecord>> ListBySubjectAsync(Guid subjectUserId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ConsentRecord>>(Records.Where(record => record.SubjectUserId == subjectUserId).ToList());

    public Task<IReadOnlyList<Guid>> ListSubjectsWithEvidenceAsync(IReadOnlyCollection<string> evidenceReferences, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(Records.Where(record => record.EvidenceReference is { } evidence && evidenceReferences.Contains(evidence)).Select(record => record.SubjectUserId).Distinct().ToList());
}
