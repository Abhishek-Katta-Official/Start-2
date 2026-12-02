using Matrimony.Profile.Domain.Entities;

namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileConfigurationLayers(IReadOnlyList<IReadOnlyList<ProfileFieldOverride>> Parents, IReadOnlyList<ProfileFieldSetting> Own);
