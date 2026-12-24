using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.SharedKernel.Verification;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileViewService(ProfileLoader loader, ProfileAccessResolver access, ProfilePhotoExposer exposer, ProfileFieldConfigurationResolver configuration, IVerificationStatusReader verification, ProfileClock clock) : IProfileViewService
{
    public async Task<ProfileViewResponse?> ViewAsync(Guid profileId, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var profile = await loader.RequireByIdAsync(profileId, cancellationToken);
        var viewAccess = await access.ResolveViewAsync(profile, viewerUserId, cancellationToken);
        if (!viewAccess.CanView) return null;
        return profile.MapToView(await configuration.ResolveForMemberAsync(profile.OwnerUserId, cancellationToken), await exposer.ExposeAsync(profile, viewAccess, viewerUserId, cancellationToken), await verification.ListCurrentForAsync(profile.OwnerUserId, cancellationToken), clock.Today, viewAccess.IncludesPrivateFields);
    }

    public async Task<ProfileViewResponse> PreviewAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var profile = await loader.RequireAsync(memberUserId, cancellationToken);
        var fields = await configuration.ResolveForMemberAsync(memberUserId, cancellationToken);
        return profile.MapToView(fields, await exposer.PreviewAsync(profile, cancellationToken), await verification.ListCurrentForAsync(memberUserId, cancellationToken), clock.Today, includesPrivateFields: false);
    }
}
