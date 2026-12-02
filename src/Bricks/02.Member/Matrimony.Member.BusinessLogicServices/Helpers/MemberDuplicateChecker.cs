using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberDuplicateChecker(IMemberAccountRepository accounts, IMemberTenantRepository tenants, MemberAccessResolver resolver, MemberScopeResolver scopes)
{
    public async Task<DuplicateCheckResponse> CheckAsync(Guid actorUserId, DuplicateCheckRequest request, CancellationToken cancellationToken)
    {
        var byUser = request.MemberUserId is { } userId ? await accounts.FindByUserAsync(userId, cancellationToken) : null;
        var byNumber = string.IsNullOrWhiteSpace(request.MemberNumber) ? null : await accounts.FindByNumberAsync(request.MemberNumber, cancellationToken);
        var candidates = new List<DuplicateCandidateResponse?>
        {
            byUser is null ? null : await DescribeAsync(actorUserId, byUser, "This person already has a membership.", cancellationToken),
            byNumber is null ? null : await DescribeAsync(actorUserId, byNumber, "This member number is already issued.", cancellationToken),
            await CheckReferenceAsync(actorUserId, request.ExternalMemberReference, cancellationToken),
        }.OfType<DuplicateCandidateResponse>().ToList();
        return new DuplicateCheckResponse(candidates.Count > 0, candidates);
    }

    private async Task<DuplicateCandidateResponse> DescribeAsync(Guid actorUserId, MemberAccount member, string reason, CancellationToken cancellationToken) =>
        (await resolver.ResolveAsync(actorUserId, member, cancellationToken)).Allows(MemberOperation.View)
            ? new DuplicateCandidateResponse(reason, member.MemberNumber, member.Status.ToString(), true)
            : new DuplicateCandidateResponse(reason, null, null, false);

    private async Task<DuplicateCandidateResponse?> CheckReferenceAsync(Guid actorUserId, string? reference, CancellationToken cancellationToken)
    {
        var tenantId = (await scopes.ReadAsync(actorUserId, cancellationToken)).DefaultTenantId;
        var isTaken = tenantId is { } tenant && !string.IsNullOrWhiteSpace(reference) && await tenants.IsExternalReferenceTakenAsync(tenant, reference.Trim(), null, cancellationToken);
        return isTaken ? new DuplicateCandidateResponse("This bureau reference is already used by another member.", null, null, false) : null;
    }
}
