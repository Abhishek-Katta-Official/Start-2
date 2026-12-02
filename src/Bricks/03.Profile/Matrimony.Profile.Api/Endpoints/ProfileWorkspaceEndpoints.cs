using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Sections;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileWorkspaceEndpoints
{
    public static void MapProfileWorkspace(this RouteGroupBuilder group, ProfileTarget target)
    {
        group.MapGet("/", (HttpContext http, IProfileEditingService service, CancellationToken cancellationToken) => service.FindAsync(target.MemberUserId(http), cancellationToken).ToOkOrNotFoundAsync());
        group.MapPost("/", (HttpContext http, CreateProfileRequest request, IProfileEditingService service, CancellationToken cancellationToken) => service.CreateAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        group.MapSectionEndpoints(target);
        group.MapEducationEndpoints(target);
        group.MapLifecycleEndpoints(target);
        group.MapWorkspaceMediaEndpoints(target);
    }

    private static void MapSectionEndpoints(this RouteGroupBuilder group, ProfileTarget target)
    {
        group.MapPut("/basic", (HttpContext http, BasicSection section, IProfileEditingService service, CancellationToken cancellationToken) => service.SaveBasicAsync(target.Read(http), section, cancellationToken).ToOkAsync());
        group.MapPut("/personal", (HttpContext http, PersonalSection section, IProfileEditingService service, CancellationToken cancellationToken) => service.SavePersonalAsync(target.Read(http), section, cancellationToken).ToOkAsync());
        group.MapPut("/family", (HttpContext http, FamilySection section, IProfileEditingService service, CancellationToken cancellationToken) => service.SaveFamilyAsync(target.Read(http), section, cancellationToken).ToOkAsync());
        group.MapPut("/career", (HttpContext http, CareerSection section, IProfileEditingService service, CancellationToken cancellationToken) => service.SaveCareerAsync(target.Read(http), section, cancellationToken).ToOkAsync());
        group.MapOptionalSectionEndpoints(target);
    }

    private static void MapOptionalSectionEndpoints(this RouteGroupBuilder group, ProfileTarget target)
    {
        group.MapPut("/lifestyle", (HttpContext http, LifestyleSection section, IProfileEditingService service, CancellationToken cancellationToken) => service.SaveLifestyleAsync(target.Read(http), section, cancellationToken).ToOkAsync());
        group.MapPut("/horoscope", (HttpContext http, HoroscopeSection section, IProfileEditingService service, CancellationToken cancellationToken) => service.SaveHoroscopeAsync(target.Read(http), section, cancellationToken).ToOkAsync());
        group.MapPut("/contact", (HttpContext http, ContactSection section, IProfileEditingService service, CancellationToken cancellationToken) => service.SaveContactAsync(target.Read(http), section, cancellationToken).ToOkAsync());
    }

    private static void MapEducationEndpoints(this RouteGroupBuilder group, ProfileTarget target)
    {
        group.MapPost("/education", (HttpContext http, EducationSection section, IProfileEditingService service, CancellationToken cancellationToken) => service.AddEducationAsync(target.Read(http), section, cancellationToken).ToOkAsync());
        group.MapPut("/education/{educationId:guid}", (HttpContext http, Guid educationId, EducationSection section, IProfileEditingService service, CancellationToken cancellationToken) => service.UpdateEducationAsync(target.Read(http), educationId, section, cancellationToken).ToOkAsync());
        group.MapDelete("/education/{educationId:guid}", (HttpContext http, Guid educationId, IProfileEditingService service, CancellationToken cancellationToken) => service.RemoveEducationAsync(target.Read(http), educationId, cancellationToken).ToOkAsync());
    }
}
