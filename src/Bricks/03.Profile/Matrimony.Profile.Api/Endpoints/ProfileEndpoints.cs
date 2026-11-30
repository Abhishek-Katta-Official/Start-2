using System.Security.Claims;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Sections;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileEndpoints
{
    public static IEndpointRouteBuilder MapProfileEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/profiles").WithTags("Profile");
        var mine = group.MapGroup("/me").RequireAuthorization(AuthorizationPolicies.SignedIn);

        mine.MapGet("/", async (ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            await service.FindMineAsync(user.ReadUserId(), cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound());

        mine.MapPut("/basic", async (BasicSection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SaveBasicAsync(user.ReadUserId(), section, cancellationToken)));

        mine.MapPut("/personal", async (PersonalSection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SavePersonalAsync(user.ReadUserId(), section, cancellationToken)));

        mine.MapPut("/family", async (FamilySection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SaveFamilyAsync(user.ReadUserId(), section, cancellationToken)));

        mine.MapPut("/career", async (CareerSection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SaveCareerAsync(user.ReadUserId(), section, cancellationToken)));

        mine.MapPut("/lifestyle", async (LifestyleSection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SaveLifestyleAsync(user.ReadUserId(), section, cancellationToken)));

        mine.MapPut("/contact", async (ContactSection section, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SaveContactAsync(user.ReadUserId(), section, cancellationToken)));

        mine.MapPost("/submit", async (ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SubmitAsync(user.ReadUserId(), cancellationToken)));

        group.MapPost("/search", async (ProfileSearchRequest request, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SearchAsync(user.ReadUserId(), request, cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.SignedIn);

        group.MapPost("/staff-search", async (ProfileSearchRequest request, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SearchAsStaffAsync(request, cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/review-queue", async (IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListReviewQueueAsync(cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapPost("/{id:guid}/approve", async (Guid id, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ApproveAsync(id, user.ReadUserId(), cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapPost("/{id:guid}/reject", async (Guid id, RejectProfileRequest request, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.RejectAsync(id, user.ReadUserId(), request, cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            await service.FindCardAsync(id, user.IsStaff(), cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound())
            .RequireAuthorization(AuthorizationPolicies.SignedIn);

        group.MapGet("/", async (IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAsync(cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/statistics", async (IMemberProfileService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken)));

        return endpoints;
    }
}
