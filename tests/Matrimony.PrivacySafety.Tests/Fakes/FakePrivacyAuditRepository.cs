using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;

namespace Matrimony.PrivacySafety.Tests.Fakes;

public sealed class FakePrivacyAuditRepository : IPrivacyAuditRepository
{
    public List<PrivacyAuditEntry> Entries { get; } = [];

    public void Add(PrivacyAuditEntry entry) => Entries.Add(entry);

    public Task<IReadOnlyList<PrivacyAuditEntry>> ListAsync(Guid? subjectUserId, int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PrivacyAuditEntry>>(Entries.Take(take).ToList());
}
