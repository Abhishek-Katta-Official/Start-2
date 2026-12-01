using Matrimony.Admin.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Admin.Domain.Rules;

public static class BackOfficeCaseRules
{
    public const int SummaryMaxLength = 300;

    public static string RequireSummary(string? summary) =>
        summary.TrimToNull() is { Length: <= SummaryMaxLength } text
            ? text
            : throw new BusinessRuleException("back_office.summary_required", $"Describe the case in up to {SummaryMaxLength} characters.");

    public static string RequireReason(string? reason) =>
        reason.TrimToNull() ?? throw new BusinessRuleException("back_office.reason_required", "Give a reason for this decision.");

    public static void EnsureOpen(BackOfficeCaseStatus status)
    {
        if (status is BackOfficeCaseStatus.Approved or BackOfficeCaseStatus.Rejected)
        {
            throw new BusinessRuleException("back_office.closed", $"This case is already {status}.");
        }
    }
}
