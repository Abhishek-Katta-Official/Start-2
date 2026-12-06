using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class CaseReportFollower(ISafetyReportRepository reports, TimeProvider timeProvider)
{
    public async Task FollowAsync(ModerationCase moderationCase, CancellationToken cancellationToken)
    {
        var caseReports = await reports.ListByCaseAsync(moderationCase.Id, cancellationToken);
        var now = timeProvider.GetUtcNow();
        foreach (var report in caseReports) report.Follow(moderationCase.Status, now);
    }
}
