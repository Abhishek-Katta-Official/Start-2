using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberRecordService(
    IMemberRecordRepository records,
    IMemberTagRepository tags,
    MemberAccessGuard guard,
    MemberRecordWriter writer,
    MemberRelationshipReader relationships,
    MemberChangeCommitter committer,
    MemberClock clock) : IMemberRecordService
{
    public async Task<IReadOnlyList<MemberRelationshipResponse>> ListRelationshipsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.View, cancellationToken);
        return await relationships.ListAsync(guarded.Member.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<MemberRelationshipResponse>> RelateAsync(Guid actorUserId, Guid memberId, RelateMemberRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ManageRelationships, cancellationToken);
        await writer.RelateAsync(guarded.Member, request, clock.For(actorUserId), cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await relationships.ListAsync(memberId, cancellationToken);
    }

    public async Task<IReadOnlyList<MemberRelationshipResponse>> DecideRelationshipAsync(Guid actorUserId, Guid memberId, Guid relationshipId, DecideRelationshipRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ManageRelationships, cancellationToken);
        var relationship = await records.FindRelationshipAsync(memberId, relationshipId, cancellationToken) ?? throw MemberErrors.NotFound();
        writer.Decide(relationship, request, guarded.Access);
        await committer.CommitAsync(cancellationToken);
        return await relationships.ListAsync(memberId, cancellationToken);
    }

    public async Task<IReadOnlyList<MemberConsentResponse>> ListConsentsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ViewConsents, cancellationToken);
        return (await records.ListConsentsAsync(guarded.Member.Id, cancellationToken)).MapToResponses();
    }

    public async Task<IReadOnlyList<MemberConsentResponse>> RecordConsentAsync(Guid actorUserId, Guid memberId, RecordConsentRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ManageConsents, cancellationToken);
        writer.RecordConsent(guarded.Member, request, guarded.Access, clock.For(actorUserId));
        await committer.CommitAsync(cancellationToken);
        return (await records.ListConsentsAsync(memberId, cancellationToken)).MapToResponses();
    }

    public async Task<IReadOnlyList<MemberTagAssignmentResponse>> ListTagsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.View, cancellationToken);
        return (await tags.ListAssignmentsAsync(guarded.Member.Id, cancellationToken)).MapToResponses(await tags.ListTagsAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<MemberTagAssignmentResponse>> AssignTagAsync(Guid actorUserId, Guid memberId, AssignTagRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ManageTags, cancellationToken);
        await writer.AssignTagAsync(guarded.Member, request.TagId, clock.For(actorUserId), cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return (await tags.ListAssignmentsAsync(memberId, cancellationToken)).MapToResponses(await tags.ListTagsAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<MemberTagAssignmentResponse>> RemoveTagAsync(Guid actorUserId, Guid memberId, Guid assignmentId, CancellationToken cancellationToken)
    {
        await guard.RequireAsync(actorUserId, memberId, MemberOperation.ManageTags, cancellationToken);
        var assignment = (await tags.ListAssignmentsAsync(memberId, cancellationToken)).FirstOrDefault(item => item.Id == assignmentId && item.IsActive) ?? throw MemberErrors.NotFound();
        assignment.Remove(clock.For(actorUserId));
        await committer.CommitAsync(cancellationToken);
        return (await tags.ListAssignmentsAsync(memberId, cancellationToken)).MapToResponses(await tags.ListTagsAsync(cancellationToken));
    }
}
