using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Member.Api.Endpoints;

public static class MemberRecordEndpoints
{
    public static void MapMemberRecordEndpoints(this RouteGroupBuilder group)
    {
        var member = group.MapGroup("/{memberId:guid}").RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapDetailsEndpoints(member);
        member.MapRelationshipEndpoints();
        member.MapConsentAndTagEndpoints();
        member.MapClosureAndMergeEndpoints();
    }

    private static void MapDetailsEndpoints(this RouteGroupBuilder group, RouteGroupBuilder member)
    {
        member.MapGet("/", (Guid memberId, ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.FindDetailsAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
        member.MapPatch("/", (Guid memberId, UpdateMemberRequest request, ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        group.MapGet("/by-number/{memberNumber}", (string memberNumber, ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.FindByNumberAsync(user.ReadUserId(), memberNumber, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
    }

    private static void MapRelationshipEndpoints(this RouteGroupBuilder member)
    {
        member.MapGet("/relationships", (Guid memberId, ClaimsPrincipal user, IMemberRecordService service, CancellationToken cancellationToken) =>
            service.ListRelationshipsAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
        member.MapPost("/relationships", (Guid memberId, RelateMemberRequest request, ClaimsPrincipal user, IMemberRecordService service, CancellationToken cancellationToken) =>
            service.RelateAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        member.MapPatch("/relationships/{relationshipId:guid}", (Guid memberId, Guid relationshipId, DecideRelationshipRequest request, ClaimsPrincipal user, IMemberRecordService service, CancellationToken cancellationToken) =>
            service.DecideRelationshipAsync(user.ReadUserId(), memberId, relationshipId, request, cancellationToken).ToOkAsync());
    }

    private static void MapConsentAndTagEndpoints(this RouteGroupBuilder member)
    {
        member.MapGet("/consents", (Guid memberId, ClaimsPrincipal user, IMemberRecordService service, CancellationToken cancellationToken) =>
            service.ListConsentsAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
        member.MapPost("/consents", (Guid memberId, RecordConsentRequest request, ClaimsPrincipal user, IMemberRecordService service, CancellationToken cancellationToken) =>
            service.RecordConsentAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        member.MapGet("/tags", (Guid memberId, ClaimsPrincipal user, IMemberRecordService service, CancellationToken cancellationToken) =>
            service.ListTagsAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
        member.MapPost("/tags", (Guid memberId, AssignTagRequest request, ClaimsPrincipal user, IMemberRecordService service, CancellationToken cancellationToken) =>
            service.AssignTagAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        member.MapDelete("/tags/{assignmentId:guid}", (Guid memberId, Guid assignmentId, ClaimsPrincipal user, IMemberRecordService service, CancellationToken cancellationToken) =>
            service.RemoveTagAsync(user.ReadUserId(), memberId, assignmentId, cancellationToken).ToOkAsync());
    }

    private static void MapClosureAndMergeEndpoints(this RouteGroupBuilder member)
    {
        member.MapPost("/deletion-requests", (Guid memberId, CreateDeletionRequest request, ClaimsPrincipal user, IMemberClosureService service, CancellationToken cancellationToken) =>
            service.RequestAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        member.MapGet("/deletion-requests", (Guid memberId, ClaimsPrincipal user, IMemberClosureService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
        member.MapPost("/deletion-requests/{requestId:guid}/review", (Guid memberId, Guid requestId, ReviewDeletionRequest request, ClaimsPrincipal user, IMemberClosureService service, CancellationToken cancellationToken) =>
            service.ReviewAsync(user.ReadUserId(), memberId, requestId, request, cancellationToken).ToOkAsync());
        member.MapGet("/merge/preview", (Guid memberId, Guid targetMemberId, ClaimsPrincipal user, IMemberMergeService service, CancellationToken cancellationToken) =>
            service.PreviewAsync(user.ReadUserId(), memberId, targetMemberId, cancellationToken).ToOkAsync());
        member.MapPost("/merge", (Guid memberId, MergeMemberRequest request, ClaimsPrincipal user, IMemberMergeService service, CancellationToken cancellationToken) =>
            service.MergeAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        member.MapGet("/merges", (Guid memberId, ClaimsPrincipal user, IMemberMergeService service, CancellationToken cancellationToken) =>
            service.ListMergesAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
    }
}
