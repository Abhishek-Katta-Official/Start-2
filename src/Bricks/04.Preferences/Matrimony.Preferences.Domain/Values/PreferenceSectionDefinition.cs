using Matrimony.Preferences.Domain.Enums;

namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceSectionDefinition(PreferenceSectionCode Code, string Label, int Weight, bool IsRequiredForCompletion, int DisplayOrder);
