using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class ModerationCaseRepository(PrivacySafetyDbContext context) : IModerationCaseRepository
{
    private static readonly ModerationCaseStatus[] OpenStatuses = [ModerationCaseStatus.Open, ModerationCaseStatus.Investigating, ModerationCaseStatus.UnderAppeal];

    public void Add(ModerationCase moderationCase) => context.ModerationCases.Add(moderationCase);

    public Task<ModerationCase?> FindAsync(Guid caseId, CancellationToken cancellationToken) =>
        context.ModerationCases.FirstOrDefaultAsync(moderationCase => moderationCase.Id == caseId, cancellationToken);

    public Task<ModerationCase?> FindOpenAsync(Guid subjectUserId, SafetyReportType caseType, CancellationToken cancellationToken) =>
        context.ModerationCases.FirstOrDefaultAsync(
            moderationCase => moderationCase.SubjectUserId == subjectUserId && moderationCase.CaseType == caseType
                && (moderationCase.Status == ModerationCaseStatus.Open || moderationCase.Status == ModerationCaseStatus.Investigating),
            cancellationToken);

    public async Task<IReadOnlyList<ModerationCase>> ListQueueAsync(ModerationCaseStatus? status, Guid? tenantId, int take, CancellationToken cancellationToken) =>
        await context.ModerationCases.AsNoTracking()
            .Where(moderationCase => status == null ? OpenStatuses.Contains(moderationCase.Status) : moderationCase.Status == status)
            .Where(moderationCase => tenantId == null || moderationCase.SubjectTenantId == tenantId)
            .OrderByDescending(moderationCase => moderationCase.Severity)
            .ThenBy(moderationCase => moderationCase.OpenedOn)
            .Take(take)
            .ToListAsync(cancellationToken);

    public Task<int> CountOpenAsync(Guid? tenantId, CancellationToken cancellationToken) =>
        context.ModerationCases.CountAsync(
            moderationCase => OpenStatuses.Contains(moderationCase.Status) && (tenantId == null || moderationCase.SubjectTenantId == tenantId),
            cancellationToken);
}
