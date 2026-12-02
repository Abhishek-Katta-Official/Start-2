using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Preferences;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceTransitions(PreferenceChangeRecorder recorder, PreferenceEventWriter events, PreferenceEligibilityGuard eligibility, PreferenceClock clock)
{
    private static readonly Dictionary<PreferenceLifecycleAction, Action<PartnerPreference, DateTimeOffset>> Actions = new()
    {
        [PreferenceLifecycleAction.Activate] = (preference, now) => preference.Resume(now),
        [PreferenceLifecycleAction.Pause] = (preference, now) => preference.Pause(now),
        [PreferenceLifecycleAction.Archive] = (preference, now) => preference.Archive(now),
        [PreferenceLifecycleAction.Restore] = (preference, now) => preference.Restore(now),
        [PreferenceLifecycleAction.Expire] = (preference, now) => preference.Expire(now),
        [PreferenceLifecycleAction.Confirm] = (preference, now) => preference.Confirm(now),
    };

    private static readonly Dictionary<PreferenceLifecycleAction, string> Events = new()
    {
        [PreferenceLifecycleAction.Activate] = PreferenceEventTypes.PreferenceSetActivated,
        [PreferenceLifecycleAction.Pause] = PreferenceEventTypes.PreferenceSetPaused,
        [PreferenceLifecycleAction.Archive] = PreferenceEventTypes.PreferenceSetArchived,
        [PreferenceLifecycleAction.Restore] = PreferenceEventTypes.PreferenceSetRestored,
        [PreferenceLifecycleAction.Expire] = PreferenceEventTypes.PreferenceSetExpired,
    };

    public void Move(PartnerPreference preference, PreferenceLifecycleAction action, PreferenceActor actor, string? reason)
    {
        var before = preference.Status;
        var correlationId = Guid.CreateVersion7();
        Actions[action](preference, clock.Now);
        recorder.RecordAction(preference, action.ToString(), before.ToString(), preference.Status.ToString(), actor, reason, correlationId);
        if (Events.TryGetValue(action, out var eventType)) events.Write(eventType, preference, [], correlationId);
    }

    public async Task ResumeAsync(PartnerPreference preference, PreferenceActor actor, string? reason, CancellationToken cancellationToken)
    {
        await eligibility.EnsureEligibleAsync(preference.OwnerUserId, cancellationToken);
        Move(preference, PreferenceLifecycleAction.Activate, actor, reason);
    }
}
