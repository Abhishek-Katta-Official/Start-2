namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceSummaryLineResponse(string Section, string FieldCode, string Label, string Mode, string Value, bool IsNegotiable);
