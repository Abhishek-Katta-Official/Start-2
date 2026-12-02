using Matrimony.Endpoints;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Sections;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class StaffProfileEndpoints
{
    public static void MapStaffProfileEndpoints(this RouteGroupBuilder group)
    {
        var member = group.MapGroup("/members/{memberUserId:guid}").RequireAuthorization(AuthorizationPolicies.PermissionOrMemberAccess("MEMBER.PROFILE.UPDATE", MemberAccessArea.Profile));
        member.MapGet("/", (Guid memberUserId, IStaffProfileService service, CancellationToken cancellationToken) => service.FindAsync(memberUserId, cancellationToken).ToOkOrNotFoundAsync());
        member.MapPut("/basic", (Guid memberUserId, BasicSection section, IStaffProfileService service, CancellationToken cancellationToken) => service.SaveBasicAsync(memberUserId, section, cancellationToken).ToOkAsync());
        member.MapPut("/personal", (Guid memberUserId, PersonalSection section, IStaffProfileService service, CancellationToken cancellationToken) => service.SavePersonalAsync(memberUserId, section, cancellationToken).ToOkAsync());
        member.MapSecondarySectionEndpoints();
    }

    private static void MapSecondarySectionEndpoints(this RouteGroupBuilder member)
    {
        member.MapPut("/family", (Guid memberUserId, FamilySection section, IStaffProfileService service, CancellationToken cancellationToken) => service.SaveFamilyAsync(memberUserId, section, cancellationToken).ToOkAsync());
        member.MapPut("/career", (Guid memberUserId, CareerSection section, IStaffProfileService service, CancellationToken cancellationToken) => service.SaveCareerAsync(memberUserId, section, cancellationToken).ToOkAsync());
        member.MapPut("/lifestyle", (Guid memberUserId, LifestyleSection section, IStaffProfileService service, CancellationToken cancellationToken) => service.SaveLifestyleAsync(memberUserId, section, cancellationToken).ToOkAsync());
        member.MapPut("/contact", (Guid memberUserId, ContactSection section, IStaffProfileService service, CancellationToken cancellationToken) => service.SaveContactAsync(memberUserId, section, cancellationToken).ToOkAsync());
    }
}
