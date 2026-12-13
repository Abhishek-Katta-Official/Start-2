using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileResponseBuilder(IProfileMediaRepository media, ProfileFieldConfigurationResolver configuration)
{
    public async Task<MyProfileResponse> BuildMineAsync(MemberProfile profile, IReadOnlyList<EffectiveProfileField> fields, CancellationToken cancellationToken)
    {
        var photos = await media.ListByProfileAsync(profile.Id, cancellationToken);
        return profile.MapToMine(ProfilePhotoRequirement.Apply(ProfileCompletion.Calculate(profile, fields), photos), photos);
    }

    public async Task<MyProfileResponse> BuildMineAsync(MemberProfile profile, CancellationToken cancellationToken) =>
        await BuildMineAsync(profile, await configuration.ResolveForMemberAsync(profile.OwnerUserId, cancellationToken), cancellationToken);
}
