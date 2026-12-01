using System.Security.Claims;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Sections;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class MyProfileEndpoints
{
    public static void MapMyProfileEndpoints(this RouteGroupBuilder mine)
    {
        mine.MapGet("/", (ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            service.FindMineAsync(user.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync());
        mine.MapPost("/submit", (ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            service.SubmitAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        mine.MapSectionEndpoints();
    }

    private static void MapSectionEndpoints(this RouteGroupBuilder mine)
    {
        mine.MapPut("/basic", (BasicSection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) => service.SaveBasicAsync(user.ReadUserId(), section, cancellationToken).ToOkAsync());
        mine.MapPut("/personal", (PersonalSection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) => service.SavePersonalAsync(user.ReadUserId(), section, cancellationToken).ToOkAsync());
        mine.MapPut("/family", (FamilySection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) => service.SaveFamilyAsync(user.ReadUserId(), section, cancellationToken).ToOkAsync());
        mine.MapPut("/career", (CareerSection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) => service.SaveCareerAsync(user.ReadUserId(), section, cancellationToken).ToOkAsync());
        mine.MapPut("/lifestyle", (LifestyleSection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) => service.SaveLifestyleAsync(user.ReadUserId(), section, cancellationToken).ToOkAsync());
        mine.MapPut("/contact", (ContactSection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) => service.SaveContactAsync(user.ReadUserId(), section, cancellationToken).ToOkAsync());
    }
}
