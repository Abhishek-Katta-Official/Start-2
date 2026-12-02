using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.MemberOnboarding.BusinessLogicServices.Interfaces;
using Matrimony.MemberOnboarding.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.MemberOnboarding.Api.Endpoints;

public static class OnboardingEndpoints
{
    public static IEndpointRouteBuilder MapMemberOnboardingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/onboarding").WithTags("Member Onboarding System");
        group.MapGroup("/me").RequireAuthorization(AuthorizationPolicies.SignedIn).MapMineEndpoints();
        group.MapGet("/cases", (string? status, ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), status, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(OnboardingPermissions.View));
        group.MapGroup("/members/{memberUserId:guid}").RequireAuthorization(AuthorizationPolicies.PermissionOrMemberAccess(OnboardingPermissions.Manage, SharedKernel.Members.MemberAccessArea.Profile)).MapMemberEndpoints();
        return endpoints;
    }

    private static void MapMineEndpoints(this RouteGroupBuilder mine)
    {
        mine.MapGet("/", (ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) => service.FindAsync(user.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync());
        mine.MapPost("/start", (StartOnboardingRequest request, ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) => service.StartAsync(user.ReadUserId(), user.ReadUserId(), request, cancellationToken).ToOkAsync());
        mine.MapPost("/submit", (ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) => service.SubmitAsync(user.ReadUserId(), user.ReadUserId(), false, cancellationToken).ToOkAsync());
    }

    private static void MapMemberEndpoints(this RouteGroupBuilder member)
    {
        member.MapGet("/", (Guid memberUserId, IOnboardingService service, CancellationToken cancellationToken) => service.FindAsync(memberUserId, cancellationToken).ToOkOrNotFoundAsync());
        member.MapPost("/start", (Guid memberUserId, StartOnboardingRequest request, ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) => service.StartAsync(memberUserId, user.ReadUserId(), request, cancellationToken).ToOkAsync());
        member.MapPost("/submit", (Guid memberUserId, ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) => service.SubmitAsync(memberUserId, user.ReadUserId(), user.IsStaff(), cancellationToken).ToOkAsync());
        member.MapStaffEndpoints();
    }

    private static void MapStaffEndpoints(this RouteGroupBuilder member)
    {
        member.MapPost("/assign", (Guid memberUserId, AssignOnboardingRequest request, ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) => service.AssignAsync(memberUserId, user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(OnboardingPermissions.Manage));
        member.MapPost("/override", (Guid memberUserId, OverrideStepRequest request, ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) => service.OverrideStepAsync(memberUserId, user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(OnboardingPermissions.Override));
        member.MapPost("/cancel", (Guid memberUserId, OnboardingReasonRequest request, ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) => service.CancelAsync(memberUserId, user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(OnboardingPermissions.Manage));
        member.MapPost("/approve", (Guid memberUserId, ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) => service.ApproveAsync(memberUserId, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(OnboardingPermissions.Approve));
        member.MapPost("/reject", (Guid memberUserId, OnboardingReasonRequest request, ClaimsPrincipal user, IOnboardingService service, CancellationToken cancellationToken) => service.RejectAsync(memberUserId, user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(OnboardingPermissions.Approve));
    }
}
