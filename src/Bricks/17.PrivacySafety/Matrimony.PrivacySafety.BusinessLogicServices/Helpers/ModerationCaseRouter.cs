using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class ModerationCaseRouter(IModerationCaseRepository cases, TimeProvider timeProvider)
{
    public async Task RouteAsync(SafetyReport report, CancellationToken cancellationToken)
    {
        var open = await cases.FindOpenAsync(report.ReportedUserId, report.ReportType, cancellationToken);
        var moderationCase = open ?? OpenCase(report);
        if (open is not null) open.AddReport(report);
        report.AttachTo(moderationCase.Id);
        report.Follow(moderationCase.Status, timeProvider.GetUtcNow());
    }

    private ModerationCase OpenCase(SafetyReport report)
    {
        var moderationCase = ModerationCase.Open(report, timeProvider.GetUtcNow());
        cases.Add(moderationCase);
        return moderationCase;
    }
}
