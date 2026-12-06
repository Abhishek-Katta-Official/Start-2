using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IModerationCaseRepository
{
    void Add(ModerationCase moderationCase);

    Task<ModerationCase?> FindAsync(Guid caseId, CancellationToken cancellationToken);

    Task<ModerationCase?> FindOpenAsync(Guid subjectUserId, SafetyReportType caseType, CancellationToken cancellationToken);

    Task<IReadOnlyList<ModerationCase>> ListQueueAsync(ModerationCaseStatus? status, Guid? tenantId, int take, CancellationToken cancellationToken);

    Task<int> CountOpenAsync(Guid? tenantId, CancellationToken cancellationToken);
}
