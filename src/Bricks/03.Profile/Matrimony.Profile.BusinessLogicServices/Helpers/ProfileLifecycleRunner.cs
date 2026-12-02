using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileLifecycleRunner(ProfileLoader loader, ProfileFieldConfigurationResolver configuration, ProfileEventWriter events, ProfileChangeCommitter committer, ProfileResponseBuilder responses, ProfileClock clock)
{
    public async Task<MyProfileResponse> RunAsync(Guid memberUserId, Action<MemberProfile, ProfileTransitionContext> transition, string eventType, CancellationToken cancellationToken)
    {
        var profile = await loader.RequireAsync(memberUserId, cancellationToken);
        await ApplyAsync(profile, transition, eventType, cancellationToken);
        return await responses.BuildMineAsync(profile, cancellationToken);
    }

    public async Task<MemberProfile> RunByIdAsync(Guid profileId, Action<MemberProfile, ProfileTransitionContext> transition, string eventType, CancellationToken cancellationToken)
    {
        var profile = await loader.RequireByIdAsync(profileId, cancellationToken);
        await ApplyAsync(profile, transition, eventType, cancellationToken);
        return profile;
    }

    private async Task ApplyAsync(MemberProfile profile, Action<MemberProfile, ProfileTransitionContext> transition, string eventType, CancellationToken cancellationToken)
    {
        var fields = await configuration.ResolveForMemberAsync(profile.OwnerUserId, cancellationToken);
        transition(profile, new ProfileTransitionContext(ProfileCompletion.Calculate(profile, fields).MissingLabels, clock.Now));
        events.WriteStatus(eventType, profile);
        await committer.CommitAsync(cancellationToken);
    }
}
