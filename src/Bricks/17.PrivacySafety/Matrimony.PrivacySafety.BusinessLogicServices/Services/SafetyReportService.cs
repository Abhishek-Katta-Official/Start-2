using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class SafetyReportService(ISafetyReportRepository reports, SafetyReportIntake intake, PrivacySafetyCommitter committer) : ISafetyReportService
{
    public async Task<SafetyReportResponse> SubmitAsync(Guid reporterUserId, SubmitSafetyReportRequest request, CancellationToken cancellationToken)
    {
        var report = await intake.SubmitAsync(reporterUserId, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return report.MapToResponse();
    }

    public async Task<IReadOnlyList<SafetyReportResponse>> ListMineAsync(Guid reporterUserId, CancellationToken cancellationToken) =>
        (await reports.ListByReporterAsync(reporterUserId, cancellationToken)).Select(report => report.MapToResponse()).ToList();

    public async Task<SafetyReportResponse> FindMineAsync(Guid reporterUserId, Guid reportId, CancellationToken cancellationToken)
    {
        var report = await reports.FindAsync(reportId, cancellationToken);
        return report is not null && report.ReporterUserId == reporterUserId ? report.MapToResponse() : throw PrivacySafetyErrors.NotFound();
    }
}
