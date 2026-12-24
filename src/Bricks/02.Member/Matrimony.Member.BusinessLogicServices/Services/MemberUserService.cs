using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberUserService(
    IMemberUserRepository links,
    IMemberAccessGrantRepository grants,
    MemberLookup lookup,
    MemberAccessGuard guard,
    MemberLinkManager linkManager,
    MemberGrantWriter grantWriter,
    MemberChangeCommitter committer,
    MemberClock clock) : IMemberUserService
{
    public async Task<IReadOnlyList<MemberUserResponse>> ListAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ViewUsers, cancellationToken);
        return (await links.ListByMemberAsync(guarded.Member.Id, cancellationToken)).MapToResponses();
    }

    public async Task<InvitationResponse> LinkAsync(Guid actorUserId, Guid memberId, LinkUserRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.LinkUser, cancellationToken);
        guarded.Member.EnsureOpen();
        var (link, code) = await linkManager.LinkAsync(guarded, request, clock.For(actorUserId), cancellationToken);
        return await committer.CommitAsync(link.MapToInvitation(code ?? string.Empty), cancellationToken);
    }

    public async Task<MemberUserResponse> UpdateAsync(Guid actorUserId, Guid memberId, Guid linkId, UpdateLinkRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.LinkUser, cancellationToken);
        var link = await links.FindAsync(memberId, linkId, cancellationToken) ?? throw MemberErrors.NotFound();
        return await committer.CommitAsync((await linkManager.UpdateAsync(guarded.Access, actorUserId, link, request, cancellationToken)).MapToResponse(), cancellationToken);
    }

    public async Task<MemberUserResponse> RevokeAsync(Guid actorUserId, Guid memberId, Guid linkId, string? reason, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.RevokeUser, cancellationToken);
        var link = await links.FindAsync(memberId, linkId, cancellationToken) ?? throw MemberErrors.NotFound();
        var revoked = await linkManager.RevokeAsync(guarded, link, reason, clock.For(actorUserId), cancellationToken);
        return await committer.CommitAsync(revoked.MapToResponse(), cancellationToken);
    }

    public async Task<InvitationResponse> ResendInvitationAsync(Guid actorUserId, Guid memberId, Guid linkId, CancellationToken cancellationToken)
    {
        await guard.RequireAsync(actorUserId, memberId, MemberOperation.LinkUser, cancellationToken);
        var link = await links.FindAsync(memberId, linkId, cancellationToken) ?? throw MemberErrors.NotFound();
        var (reissued, code) = linkManager.Reissue(link, clock.Now);
        return await committer.CommitAsync(reissued.MapToInvitation(code), cancellationToken);
    }

    public async Task<MemberUserResponse> AcceptInvitationAsync(Guid actorUserId, AcceptInvitationRequest request, CancellationToken cancellationToken)
    {
        var context = clock.For(actorUserId);
        var link = await linkManager.AcceptAsync(actorUserId, request.Code, context, cancellationToken);
        var member = await lookup.RequireAsync(link.MemberId, cancellationToken);
        member.EnsureOpen();
        member.RecordEvent(MemberEventTypes.MemberUserLinked, context, actorUserId, ("relationship", link.RelationshipType.ToString()), ("isPrimary", link.IsPrimary.ToString()));
        return await committer.CommitAsync(link.MapToResponse(), cancellationToken);
    }

    public async Task<IReadOnlyList<MemberAccessGrantResponse>> ListGrantsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ViewUsers, cancellationToken);
        return (await grants.ListByMemberAsync(guarded.Member.Id, cancellationToken)).MapToResponses(clock.Now);
    }

    public async Task<MemberAccessGrantResponse> GrantAsync(Guid actorUserId, Guid memberId, GrantAccessRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.GrantAccess, cancellationToken);
        guarded.Member.EnsureOpen();
        var grant = await grantWriter.GrantAsync(guarded, request, clock.For(actorUserId), cancellationToken);
        return await committer.CommitAsync(grant.MapToResponse(clock.Now), cancellationToken);
    }

    public async Task<MemberAccessGrantResponse> RevokeGrantAsync(Guid actorUserId, Guid memberId, Guid grantId, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.RevokeAccess, cancellationToken);
        var grant = await grants.FindAsync(memberId, grantId, cancellationToken) ?? throw MemberErrors.NotFound();
        var revoked = grantWriter.Revoke(guarded.Member, grant, clock.For(actorUserId));
        return await committer.CommitAsync(revoked.MapToResponse(clock.Now), cancellationToken);
    }
}
