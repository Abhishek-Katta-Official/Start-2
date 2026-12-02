using Matrimony.Preferences.Domain.Enums;

namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceSettings(string Name, string? Description, PreferenceVisibility Visibility, DateTimeOffset? EffectiveFrom, DateTimeOffset? EffectiveTo);
