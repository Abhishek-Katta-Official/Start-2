using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.DTOs.Responses;
using Matrimony.Search.Models.ValueObjects;

namespace Matrimony.Search.BusinessLogicServices.Mappers;

public static class SavedSearchMapper
{
    public static SavedSearchDefinition MapToDefinition(this SavedSearchRequest request, IReadOnlyList<SearchFilter> filters, bool excludesContacted) =>
        new(request.Name ?? string.Empty, request.Description, SearchEnumParser.ParseMode(request.Mode), filters, SearchEnumParser.ParseSort(request.Sort), SearchEnumParser.ParseFrequency(request.AlertFrequency), excludesContacted);

    public static SavedSearchResponse MapToResponse(this SavedSearch savedSearch, bool canSeeSensitive) =>
        new(
            savedSearch.Id,
            savedSearch.Name,
            savedSearch.Description,
            savedSearch.Mode.ToString(),
            Domain.Rules.SearchFilterRedaction.Redact(savedSearch.Filters, canSeeSensitive).MapToResponses(),
            savedSearch.Sort.ToString(),
            savedSearch.AlertFrequency.ToString(),
            savedSearch.Status.ToString(),
            savedSearch.LastExecutedOn,
            savedSearch.LastResultCount,
            savedSearch.LastPreferenceVersion,
            savedSearch.LastAlertedOn,
            savedSearch.CreatedOn,
            savedSearch.ExcludeContacted);

    public static SavedSearchStatistics MapToStatistics(this IReadOnlyList<SavedSearch> savedSearches) =>
        new(
            savedSearches.Count,
            savedSearches.Count(savedSearch => savedSearch.Status == SavedSearchStatus.Active),
            savedSearches.Count(savedSearch => savedSearch.Status == SavedSearchStatus.Paused),
            savedSearches.Count(savedSearch => savedSearch.Status == SavedSearchStatus.Archived),
            savedSearches.Count(savedSearch => savedSearch.AlertFrequency != AlertFrequency.None && savedSearch.IsOpen));

    public static SavedSearchStatisticsResponse MapToResponse(this SavedSearchStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.PausedCount, statistics.ArchivedCount, statistics.WithAlertsCount);
}
