namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceSetSummaryResponse(Guid Id, Guid OwnerUserId, string? PreferenceNumber, string Name, string Status, int? CurrentVersionNumber, bool HasUnpublishedChanges, int CompletionPercent, int CriteriaCount, DateTimeOffset? PublishedOn, DateTimeOffset? UpdatedOn);
