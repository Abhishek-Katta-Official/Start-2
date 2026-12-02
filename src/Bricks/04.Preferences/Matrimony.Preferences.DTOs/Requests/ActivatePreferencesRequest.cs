namespace Matrimony.Preferences.DTOs.Requests;

public sealed record ActivatePreferencesRequest(bool ConfirmExclusions = false, string? ChangeSummary = null, string? Reason = null);
