using Matrimony.Preferences.Domain.Enums;

namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceActor(Guid UserId, PreferenceChangeSource Source)
{
    public bool IsStaff => Source == PreferenceChangeSource.Staff;

    public bool SpeaksForMember => Source is PreferenceChangeSource.Member or PreferenceChangeSource.Delegate;

    public PreferenceChangeType ChangeType => Source switch
    {
        PreferenceChangeSource.Member => PreferenceChangeType.MemberEdit,
        PreferenceChangeSource.Delegate => PreferenceChangeType.DelegateEdit,
        PreferenceChangeSource.Staff => PreferenceChangeType.MatchmakerEdit,
        _ => PreferenceChangeType.AdminEdit,
    };
}
