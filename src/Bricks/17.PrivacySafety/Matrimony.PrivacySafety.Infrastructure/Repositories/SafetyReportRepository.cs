using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class SafetyReportRepository(PrivacySafetyDbContext context) : ISafetyReportRepository
{
    public void Add(SafetyReport report) => context.SafetyReports.Add(report);

    public Task<SafetyReport?> FindAsync(Guid reportId, CancellationToken cancellationToken) =>
        context.SafetyReports.FirstOrDefaultAsync(report => report.Id == reportId, cancellationToken);

    public async Task<IReadOnlyList<SafetyReport>> ListByReporterAsync(Guid reporterUserId, CancellationToken cancellationToken) =>
        await context.SafetyReports.AsNoTracking()
            .Where(report => report.ReporterUserId == reporterUserId)
            .OrderByDescending(report => report.SubmittedOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SafetyReport>> ListByCaseAsync(Guid moderationCaseId, CancellationToken cancellationToken) =>
        await context.SafetyReports
            .Where(report => report.ModerationCaseId == moderationCaseId)
            .OrderBy(report => report.SubmittedOn)
            .ToListAsync(cancellationToken);
}
