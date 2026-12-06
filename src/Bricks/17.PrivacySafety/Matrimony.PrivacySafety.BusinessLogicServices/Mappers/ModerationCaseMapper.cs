using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class ModerationCaseMapper
{
    public static ModerationCaseResponse MapToResponse(this ModerationCase moderationCase) =>
        new(
            moderationCase.Id,
            moderationCase.SubjectUserId,
            moderationCase.CaseType.ToString(),
            moderationCase.Severity.ToString(),
            moderationCase.Status.ToString(),
            moderationCase.ReportCount,
            moderationCase.AssignedToUserId,
            moderationCase.ActionTaken?.ToString(),
            moderationCase.ResolutionCode,
            moderationCase.OpenedOn,
            moderationCase.ResolvedOn);

    public static ModerationCaseDetailResponse MapToDetail(this ModerationCase moderationCase, IReadOnlyList<SafetyReport> reports) =>
        new(moderationCase.MapToResponse(), moderationCase.RestrictedNotes, reports.Select(report => report.MapToModerationResponse()).ToList());
}
