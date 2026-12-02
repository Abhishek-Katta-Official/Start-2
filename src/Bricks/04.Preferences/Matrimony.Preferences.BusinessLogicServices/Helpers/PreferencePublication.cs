using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed record PreferencePublication(PreferenceActor Actor, string? ChangeSummary, string? Reason, PreferenceChangeType? ChangeType = null);
