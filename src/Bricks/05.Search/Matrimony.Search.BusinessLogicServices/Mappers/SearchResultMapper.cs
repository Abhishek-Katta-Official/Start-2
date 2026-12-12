using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Mappers;

public static class SearchResultMapper
{
    public static SearchResultResponse MapToResult(this CandidateResults found, SearchExecution execution, SearchPlan plan, DateOnly today) =>
        new(
            execution.Id,
            execution.Mode.ToString(),
            execution.Status.ToString(),
            found.TotalCount,
            execution.Page,
            execution.PageSize,
            SearchPagingRules.CountPages(found.TotalCount, execution.PageSize),
            execution.Sort.ToString(),
            found.Items.Select(document => document.MapToCandidate(today, found.Scores.GetValueOrDefault(document.CandidateUserId), execution.MemberUserId is null, ContactedExclusionRules.IsMarkedContacted(document.CandidateUserId, found.Exclusions), found.ActivityBands.TryGetValue(document.CandidateUserId, out var band) ? band : null)).ToList(),
            plan.Filters.MapToResponses(),
            plan.IgnoredCriteria,
            plan.PreferenceVersionNumber,
            found.IsCompatibilityAvailable,
            execution.ConfigurationVersion,
            execution.ExecutedOn,
            execution.DurationMs,
            found.Exclusions.IsContactedExcluded);

    public static SearchValidationResponse MapToValidation(this IReadOnlyList<SearchIssue> issues, IReadOnlyList<SearchFilter> filters) =>
        new(issues.Count == 0, issues.Select(issue => new SearchIssueResponse(issue.FieldCode, issue.Code, issue.Message)).ToList(), filters.MapToResponses());
}
