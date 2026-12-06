using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Members;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class SafetyReportIntake(ISafetyReportRepository reports, IUserDirectory users, IMemberPlacementReader placements, ModerationCaseRouter router, PrivacySafetyRecorder recorder, TimeProvider timeProvider)
{
    public async Task<SafetyReport> SubmitAsync(Guid reporterUserId, SubmitSafetyReportRequest request, CancellationToken cancellationToken)
    {
        var submission = await BuildSubmissionAsync(reporterUserId, request, cancellationToken);
        var report = SafetyReport.Submit(submission, timeProvider.GetUtcNow());
        reports.Add(report);
        await router.RouteAsync(report, cancellationToken);
        recorder.Audit(reporterUserId, report.ReportedUserId, "report.submit", nameof(SafetyReport), report.Id, report.ReportType.ToString());
        return report;
    }

    private async Task<SafetyReportSubmission> BuildSubmissionAsync(Guid reporterUserId, SubmitSafetyReportRequest request, CancellationToken cancellationToken)
    {
        var evidence = request.EvidenceReferences.CleanDistinct();
        SafetyReportRules.EnsureCanReport(reporterUserId, request.ReportedUserId, request.Description, evidence);
        if (!await users.ExistsAsync(request.ReportedUserId, cancellationToken)) throw PrivacySafetyErrors.NotFound();
        return request.MapToSubmission(reporterUserId, evidence, await placements.ReadAsync(request.ReportedUserId, cancellationToken));
    }
}
