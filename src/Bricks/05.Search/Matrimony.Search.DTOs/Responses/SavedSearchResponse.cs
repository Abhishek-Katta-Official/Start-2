namespace Matrimony.Search.DTOs.Responses;

public sealed record SavedSearchResponse(Guid Id, string Name, string? Description, string Mode, IReadOnlyList<SearchFilterResponse> Filters, string Sort, string AlertFrequency, string Status, DateTimeOffset? LastExecutedOn, int? LastResultCount, int? LastPreferenceVersion, DateTimeOffset? LastAlertedOn, DateTimeOffset CreatedOn, bool ExcludeContacted = true);
