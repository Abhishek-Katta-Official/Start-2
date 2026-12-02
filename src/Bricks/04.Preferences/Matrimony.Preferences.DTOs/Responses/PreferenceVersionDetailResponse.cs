namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceVersionDetailResponse(PreferenceVersionResponse Version, IReadOnlyList<PreferenceCriterionResponse> Criteria, IReadOnlyList<PreferenceSummaryLineResponse> Summary);
