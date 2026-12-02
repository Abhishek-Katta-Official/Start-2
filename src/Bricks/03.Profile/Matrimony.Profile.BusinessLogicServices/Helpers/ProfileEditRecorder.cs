using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileEditRecorder(ProfileMetricsRefresher metrics, ProfileVersionRecorder versions, ProfileEventWriter events)
{
    public void RecordSection(MemberProfile profile, IReadOnlyList<EffectiveProfileField> fields, ProfileSection section, ProfileActor actor)
    {
        metrics.Refresh(profile, fields);
        versions.Record(profile, actor.ChangeType, section.ToString(), $"{section} updated", actor.UserId);
        events.Write(ProfileEventTypes.ProfileSectionUpdated, profile, new { Section = section.ToString(), profile.VersionNumber, profile.Status });
    }

    public void RecordRestore(MemberProfile profile, IReadOnlyList<EffectiveProfileField> fields, int restoredVersion, ProfileActor actor)
    {
        metrics.Refresh(profile, fields);
        versions.Record(profile, ProfileChangeType.Restored, null, $"Restored version {restoredVersion}", actor.UserId);
        events.Write(ProfileEventTypes.ProfileVersionRestored, profile, new { RestoredVersion = restoredVersion, profile.VersionNumber });
    }
}
