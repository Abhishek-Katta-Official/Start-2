using Matrimony.Search.Domain.Enums;

namespace Matrimony.Search.Domain.Values;

public sealed record SearchExecutionEntry(
    SearchContext Context,
    SearchMode Mode,
    SearchSource Source,
    Guid? SavedSearchId,
    SearchPlan Plan,
    SearchSort Sort,
    SearchPaging Paging,
    string ConfigurationVersion,
    int ResultCount,
    int DurationMs,
    DateTimeOffset ExecutedOn);
