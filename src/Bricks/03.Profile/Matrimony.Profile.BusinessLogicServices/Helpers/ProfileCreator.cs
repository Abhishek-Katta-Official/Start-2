using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileCreator(IMemberProfileRepository profiles, IProfileNumberSequence numbers, ProfileVersionRecorder versions, ProfileEventWriter events)
{
    public async Task<MemberProfile> CreateAsync(ProfileCommand command, ProfileFor profileFor, ProfileManagedBy managedBy, CancellationToken cancellationToken)
    {
        var profile = profiles.Add(MemberProfile.Create(command.MemberUserId, await numbers.NextAsync(cancellationToken), profileFor, managedBy));
        versions.Record(profile, ProfileChangeType.Created, null, "Profile created", command.Actor.UserId);
        events.Write(ProfileEventTypes.ProfileCreated, profile, new { profile.ProfileNumber, ProfileFor = profileFor.ToString(), ManagedBy = managedBy.ToString() });
        return profile;
    }
}
