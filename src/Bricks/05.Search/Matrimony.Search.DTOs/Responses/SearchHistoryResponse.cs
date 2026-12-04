namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchHistoryResponse(Guid Id, string Mode, string Source, string ActorKind, IReadOnlyList<SearchFilterResponse> Filters, string Sort, int ResultCount, int DurationMs, int? PreferenceVersionNumber, string ConfigurationVersion, Guid? SavedSearchId, DateTimeOffset ExecutedOn);
