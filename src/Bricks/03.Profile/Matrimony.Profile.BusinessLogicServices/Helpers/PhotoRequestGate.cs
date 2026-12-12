using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class PhotoRequestGate(IMemberProfileRepository profiles, IProfileMediaRepository media, IPhotoAccessRequestRepository requests, IPrivacyPolicyDecider privacy, ProfileClock clock)
{
    public async Task<MemberProfile> RequireRequestableAsync(Guid profileId, Guid requesterUserId, CancellationToken cancellationToken)
    {
        var profile = await profiles.FindAsync(profileId, cancellationToken);
        if (profile is null || !await IsRequestableAsync(profile, requesterUserId, cancellationToken)) throw ProfileErrors.PhotoRequestUnavailable();
        return profile;
    }

    public async Task EnsureAllowedAsync(Guid requesterUserId, PhotoAccessRequest? latest, CancellationToken cancellationToken)
    {
        if (latest is not null) PhotoAccessRequestPolicy.EnsureCooledDown(latest.Status, latest.DecidedOn, clock.Now);
        PhotoAccessRequestPolicy.EnsureWithinDailyLimit(await requests.CountRequestedSinceAsync(requesterUserId, PhotoAccessRequestPolicy.StartOfDay(clock.Now), cancellationToken));
    }

    private async Task<bool> IsRequestableAsync(MemberProfile profile, Guid requesterUserId, CancellationToken cancellationToken) =>
        profile.OwnerUserId != requesterUserId
        && profile.IsDiscoverable
        && ProfilePhotoVisibilityRules.Uses(await media.ListByProfileAsync(profile.Id, cancellationToken), MediaVisibility.OnRequest)
        && await privacy.IsAllowedAsync(requesterUserId, profile.OwnerUserId, PrivacyActions.ViewProfile, cancellationToken);
}
