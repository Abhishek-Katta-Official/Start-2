using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Member.Api.Controllers;

[ApiController]
[Route("api/members")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Member")]
public sealed class MemberRecordController(IMemberAccountService memberAccountService, IMemberRecordService memberRecordService, IMemberClosureService memberClosureService, IMemberMergeService memberMergeService) : ControllerBase
{
    [HttpGet("{memberId:guid}")]
    public Task<IResult> FindDetailsAsync(Guid memberId, CancellationToken cancellationToken) =>
        memberAccountService.FindDetailsAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();

    [HttpPatch("{memberId:guid}")]
    public Task<IResult> UpdateAsync(Guid memberId, UpdateMemberRequest request, CancellationToken cancellationToken) =>
        memberAccountService.UpdateAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpGet("by-number/{memberNumber}")]
    public Task<IResult> FindByNumberAsync(string memberNumber, CancellationToken cancellationToken) =>
        memberAccountService.FindByNumberAsync(User.ReadUserId(), memberNumber, cancellationToken).ToOkAsync();

    [HttpGet("{memberId:guid}/relationships")]
    public Task<IResult> ListRelationshipsAsync(Guid memberId, CancellationToken cancellationToken) =>
        memberRecordService.ListRelationshipsAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/relationships")]
    public Task<IResult> RelateAsync(Guid memberId, RelateMemberRequest request, CancellationToken cancellationToken) =>
        memberRecordService.RelateAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpPatch("{memberId:guid}/relationships/{relationshipId:guid}")]
    public Task<IResult> DecideRelationshipAsync(Guid memberId, Guid relationshipId, DecideRelationshipRequest request, CancellationToken cancellationToken) =>
        memberRecordService.DecideRelationshipAsync(User.ReadUserId(), memberId, relationshipId, request, cancellationToken).ToOkAsync();

    [HttpGet("{memberId:guid}/consents")]
    public Task<IResult> ListConsentsAsync(Guid memberId, CancellationToken cancellationToken) =>
        memberRecordService.ListConsentsAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/consents")]
    public Task<IResult> RecordConsentAsync(Guid memberId, RecordConsentRequest request, CancellationToken cancellationToken) =>
        memberRecordService.RecordConsentAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpGet("{memberId:guid}/tags")]
    public Task<IResult> ListTagsAsync(Guid memberId, CancellationToken cancellationToken) =>
        memberRecordService.ListTagsAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/tags")]
    public Task<IResult> AssignTagAsync(Guid memberId, AssignTagRequest request, CancellationToken cancellationToken) =>
        memberRecordService.AssignTagAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpDelete("{memberId:guid}/tags/{assignmentId:guid}")]
    public Task<IResult> RemoveTagAsync(Guid memberId, Guid assignmentId, CancellationToken cancellationToken) =>
        memberRecordService.RemoveTagAsync(User.ReadUserId(), memberId, assignmentId, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/deletion-requests")]
    public Task<IResult> RequestAsync(Guid memberId, CreateDeletionRequest request, CancellationToken cancellationToken) =>
        memberClosureService.RequestAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpGet("{memberId:guid}/deletion-requests")]
    public Task<IResult> ListAsync(Guid memberId, CancellationToken cancellationToken) =>
        memberClosureService.ListAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/deletion-requests/{requestId:guid}/review")]
    public Task<IResult> ReviewAsync(Guid memberId, Guid requestId, ReviewDeletionRequest request, CancellationToken cancellationToken) =>
        memberClosureService.ReviewAsync(User.ReadUserId(), memberId, requestId, request, cancellationToken).ToOkAsync();

    [HttpGet("{memberId:guid}/merge/preview")]
    public Task<IResult> PreviewAsync(Guid memberId, Guid targetMemberId, CancellationToken cancellationToken) =>
        memberMergeService.PreviewAsync(User.ReadUserId(), memberId, targetMemberId, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/merge")]
    public Task<IResult> MergeAsync(Guid memberId, MergeMemberRequest request, CancellationToken cancellationToken) =>
        memberMergeService.MergeAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpGet("{memberId:guid}/merges")]
    public Task<IResult> ListMergesAsync(Guid memberId, CancellationToken cancellationToken) =>
        memberMergeService.ListMergesAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();
}
