using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Members;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class SafetyReportMapper
{
    public static SafetyReportResponse MapToResponse(this SafetyReport report) =>
        new(report.Id, report.ReportedUserId, report.ReportType.ToString(), report.Source.ToString(), report.Status.ToString(), report.SubmittedOn, report.ResolvedOn);

    public static ModerationReportResponse MapToModerationResponse(this SafetyReport report) =>
        new(report.Id, report.ReporterUserId, report.ReportType.ToString(), report.Source.ToString(), report.RelatedResourceId, report.Description, report.ListEvidenceReferences(), report.SubmittedOn);

    public static SafetyReportSubmission MapToSubmission(this SubmitSafetyReportRequest request, Guid reporterUserId, IReadOnlyList<string> evidenceReferences, MemberPlacement placement) =>
        new(
            reporterUserId,
            request.ReportedUserId,
            EnumReader.Read<SafetyReportType>(request.ReportType, "ReportType"),
            EnumReader.Read<SafetyReportSource>(request.Source, "Source"),
            request.RelatedResourceId,
            request.Description.TrimToNull(),
            evidenceReferences,
            placement);
}
