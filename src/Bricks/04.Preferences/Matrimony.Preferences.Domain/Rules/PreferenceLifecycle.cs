using Matrimony.Preferences.Domain.Enums;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceLifecycle
{
    private static readonly Dictionary<PreferenceLifecycleAction, PreferenceSetStatus[]> Allowed = new()
    {
        [PreferenceLifecycleAction.Activate] = [PreferenceSetStatus.Draft, PreferenceSetStatus.Active, PreferenceSetStatus.Paused, PreferenceSetStatus.Expired],
        [PreferenceLifecycleAction.Pause] = [PreferenceSetStatus.Active],
        [PreferenceLifecycleAction.Archive] = [PreferenceSetStatus.Draft, PreferenceSetStatus.Active, PreferenceSetStatus.Paused, PreferenceSetStatus.Expired],
        [PreferenceLifecycleAction.Restore] = [PreferenceSetStatus.Archived],
        [PreferenceLifecycleAction.Expire] = [PreferenceSetStatus.Active, PreferenceSetStatus.Paused],
        [PreferenceLifecycleAction.Confirm] = [PreferenceSetStatus.Active, PreferenceSetStatus.Paused],
        [PreferenceLifecycleAction.Edit] = [PreferenceSetStatus.Draft, PreferenceSetStatus.Active, PreferenceSetStatus.Paused, PreferenceSetStatus.Expired],
    };

    public static bool Can(PreferenceLifecycleAction action, PreferenceSetStatus status) => Allowed[action].Contains(status);

    public static void Ensure(PreferenceLifecycleAction action, PreferenceSetStatus status)
    {
        if (!Can(action, status)) throw PreferenceErrors.InvalidTransition(action, status);
    }
}
