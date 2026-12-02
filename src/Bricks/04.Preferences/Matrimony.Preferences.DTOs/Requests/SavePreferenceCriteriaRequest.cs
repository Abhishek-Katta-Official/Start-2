namespace Matrimony.Preferences.DTOs.Requests;

public sealed record SavePreferenceCriteriaRequest(IReadOnlyList<PreferenceCriterionRequest>? Criteria, IReadOnlyList<Guid>? RemovedIds, string? Reason);
