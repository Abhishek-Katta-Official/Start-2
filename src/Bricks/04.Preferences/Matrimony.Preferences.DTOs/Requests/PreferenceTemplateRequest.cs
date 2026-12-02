namespace Matrimony.Preferences.DTOs.Requests;

public sealed record PreferenceTemplateRequest(string? Scope, Guid? ScopeId, string Name, string? Description, IReadOnlyList<PreferenceCriterionRequest>? Criteria, bool IsActive = true);
