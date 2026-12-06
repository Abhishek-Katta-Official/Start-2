using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class SafetyReportSubmitter(SafetyReportIntake intake, PrivacySafetyCommitter committer) : ISafetyReportSubmitter
{
    public async Task<Guid> SubmitAsync(SafetyReportCommand command, CancellationToken cancellationToken)
    {
        var report = await intake.SubmitAsync(command.ReporterUserId, new SubmitSafetyReportRequest(command.ReportedUserId, command.ReportType, command.Source, command.RelatedResourceId, command.Description, []), cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return report.Id;
    }
}
