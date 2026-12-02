using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileEventWriter(IProfileOutboxRepository outbox, ProfileClock clock)
{
    public void Write(string eventType, MemberProfile profile, object payload) =>
        outbox.Add(ProfileOutboxMessage.Create(eventType, profile, ProfileSnapshotSerializer.SerializePayload(payload), clock.Now));

    public void WriteStatus(string eventType, MemberProfile profile) =>
        Write(eventType, profile, new { profile.ProfileNumber, Status = profile.Status.ToString(), profile.VersionNumber, profile.IsDiscoverable });
}
