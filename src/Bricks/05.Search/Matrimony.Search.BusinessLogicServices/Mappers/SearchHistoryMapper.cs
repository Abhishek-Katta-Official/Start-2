using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Mappers;

public static class SearchHistoryMapper
{
    public static SearchHistoryResponse MapToHistory(this SearchExecution execution, bool canSeeSensitive) =>
        new(
            execution.Id,
            execution.Mode.ToString(),
            execution.Source.ToString(),
            execution.ActorKind.ToString(),
            SearchFilterRedaction.Redact(execution.Filters, canSeeSensitive).MapToResponses(),
            execution.Sort.ToString(),
            execution.ResultCount,
            execution.DurationMs,
            execution.PreferenceVersionNumber,
            execution.ConfigurationVersion,
            execution.SavedSearchId,
            execution.ExecutedOn);
}
