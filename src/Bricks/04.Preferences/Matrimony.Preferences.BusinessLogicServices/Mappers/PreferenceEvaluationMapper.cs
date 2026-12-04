using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PreferenceEvaluationMapper
{
    public static PreferenceIssueResponse MapToResponse(this PreferenceIssue issue) => new(issue.FieldCode, issue.Code, issue.Message, issue.IsBlocking);

    public static IReadOnlyList<PreferenceIssueResponse> MapToIssues(this PreferenceEvaluation evaluation) => evaluation.Issues.Select(issue => issue.MapToResponse()).ToList();

    public static PreferenceValidationResponse MapToValidation(this PreferenceEvaluation evaluation, IReadOnlyList<string> increasedExclusions) =>
        new(evaluation.CompletionPercent, evaluation.CanActivate, evaluation.MapToIssues(), increasedExclusions);
}
