namespace Matrimony.Preferences.DTOs.Requests;

public sealed record CreatePreferenceSetRequest(string? Name, string? Description, IReadOnlyList<PreferenceCriterionRequest>? Criteria);
