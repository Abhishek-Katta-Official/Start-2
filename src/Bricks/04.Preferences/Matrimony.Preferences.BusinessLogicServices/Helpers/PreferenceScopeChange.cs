using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed record PreferenceScopeChange(PreferenceConfigurationScope Scope, Guid? ScopeId, IReadOnlyList<PreferenceFieldOverride> Overrides, string Summary, Guid ActorUserId);
