using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileViewService(IProfileMediaRepository media, ProfileLoader loader, ProfileAccessResolver access, ProfileFieldConfigurationResolver configuration, ProfileClock clock) : IProfileViewService
{
    public async Task<ProfileViewResponse?> ViewAsync(Guid profileId, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var profile = await loader.RequireByIdAsync(profileId, cancellationToken);
        var viewAccess = await access.ResolveViewAsync(profile, viewerUserId, cancellationToken);
        if (!viewAccess.CanView) return null;
        var fields = await configuration.ResolveForMemberAsync(profile.OwnerUserId, cancellationToken);
        return profile.MapToView(fields, ProfilePhotoFilter.ForViewer(await media.ListByProfileAsync(profile.Id, cancellationToken), profile, viewAccess.IncludesPrivateFields), clock.Today, viewAccess.IncludesPrivateFields);
    }

    public async Task<ProfileViewResponse> PreviewAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var profile = await loader.RequireAsync(memberUserId, cancellationToken);
        var fields = await configuration.ResolveForMemberAsync(memberUserId, cancellationToken);
        var photos = (await media.ListByProfileAsync(profile.Id, cancellationToken)).Where(photo => photo.IsApproved && photo.Visibility is Domain.Enums.MediaVisibility.Public or Domain.Enums.MediaVisibility.Registered);
        return profile.MapToView(fields, photos, clock.Today, includesPrivateFields: false);
    }
}
