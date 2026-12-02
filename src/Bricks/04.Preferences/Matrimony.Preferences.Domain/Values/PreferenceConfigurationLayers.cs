namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceConfigurationLayers(IReadOnlyList<IReadOnlyList<PreferenceFieldOverride>> Parents, IReadOnlyList<PreferenceFieldOverride> Own);
