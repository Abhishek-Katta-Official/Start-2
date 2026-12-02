using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileLifecycleEndpoints
{
    public static void MapLifecycleEndpoints(this RouteGroupBuilder group, ProfileTarget target)
    {
        group.MapPost("/submit", (HttpContext http, IProfileLifecycleService service, CancellationToken cancellationToken) => service.SubmitAsync(target.Read(http), cancellationToken).ToOkAsync());
        group.MapPost("/publish", (HttpContext http, IProfileLifecycleService service, CancellationToken cancellationToken) => service.PublishAsync(target.Read(http), cancellationToken).ToOkAsync());
        group.MapPost("/unpublish", (HttpContext http, UnpublishProfileRequest request, IProfileLifecycleService service, CancellationToken cancellationToken) => service.UnpublishAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        group.MapPost("/archive", (HttpContext http, IProfileLifecycleService service, CancellationToken cancellationToken) => service.ArchiveAsync(target.Read(http), cancellationToken).ToOkAsync());
        group.MapVersionEndpoints(target);
    }

    public static void MapStaffLifecycleEndpoints(this RouteGroupBuilder member) =>
        member.MapPost("/restore", (HttpContext http, IProfileLifecycleService service, CancellationToken cancellationToken) => service.RestoreAsync(ProfileTargets.Member.Read(http), cancellationToken).ToOkAsync())
            .RequireAuthorization(AuthorizationPolicies.Permission(ProfilePermissions.Restore));

    private static void MapVersionEndpoints(this RouteGroupBuilder group, ProfileTarget target)
    {
        group.MapGet("/versions", (HttpContext http, IProfileVersionService service, CancellationToken cancellationToken) => service.ListAsync(target.MemberUserId(http), cancellationToken).ToOkAsync());
        group.MapPost("/versions/{versionNumber:int}/restore", (HttpContext http, int versionNumber, IProfileVersionService service, CancellationToken cancellationToken) => service.RestoreAsync(target.Read(http), versionNumber, cancellationToken).ToOkAsync());
        group.MapGet("/preview", (HttpContext http, IProfileViewService service, CancellationToken cancellationToken) => service.PreviewAsync(target.MemberUserId(http), cancellationToken).ToOkAsync());
        group.MapGet("/configuration", (HttpContext http, IProfileConfigurationService service, CancellationToken cancellationToken) => service.ListForMemberAsync(target.MemberUserId(http), cancellationToken).ToOkAsync());
    }
}
