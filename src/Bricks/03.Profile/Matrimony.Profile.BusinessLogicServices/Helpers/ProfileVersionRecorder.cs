using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileVersionRecorder(IProfileVersionRepository versions, ProfileClock clock)
{
    public void Record(MemberProfile profile, ProfileChangeType changeType, string? section, string summary, Guid actorUserId) =>
        versions.Add(ProfileVersion.Record(profile, changeType, section, summary, ProfileSnapshotSerializer.Serialize(profile.Capture()), actorUserId, clock.Now));
}
