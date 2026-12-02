namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceSectionResponse(string Code, string Label, int Weight, bool IsRequiredForCompletion, int DisplayOrder);
