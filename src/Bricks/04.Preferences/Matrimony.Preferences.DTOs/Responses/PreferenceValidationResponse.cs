namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceValidationResponse(int CompletionPercent, bool CanActivate, IReadOnlyList<PreferenceIssueResponse> Issues, IReadOnlyList<string> IncreasedExclusions);
