using Matrimony.PrivacySafety.Domain.Entities;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface ISafetyReportRepository
{
    void Add(SafetyReport report);

    Task<SafetyReport?> FindAsync(Guid reportId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SafetyReport>> ListByReporterAsync(Guid reporterUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SafetyReport>> ListByCaseAsync(Guid moderationCaseId, CancellationToken cancellationToken);
}
