namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceTemplateResponse(Guid Id, string Scope, Guid? ScopeId, string Name, string? Description, bool IsPublished, bool IsActive, DateTimeOffset? PublishedOn, IReadOnlyList<PreferenceCriterionResponse> Criteria);
