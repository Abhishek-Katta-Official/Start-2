using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberUserService
{
    Task<IReadOnlyList<MemberUserResponse>> ListAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);

    Task<InvitationResponse> LinkAsync(Guid actorUserId, Guid memberId, LinkUserRequest request, CancellationToken cancellationToken);

    Task<MemberUserResponse> UpdateAsync(Guid actorUserId, Guid memberId, Guid linkId, UpdateLinkRequest request, CancellationToken cancellationToken);

    Task<MemberUserResponse> RevokeAsync(Guid actorUserId, Guid memberId, Guid linkId, string? reason, CancellationToken cancellationToken);

    Task<InvitationResponse> ResendInvitationAsync(Guid actorUserId, Guid memberId, Guid linkId, CancellationToken cancellationToken);

    Task<MemberUserResponse> AcceptInvitationAsync(Guid actorUserId, AcceptInvitationRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccessGrantResponse>> ListGrantsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);

    Task<MemberAccessGrantResponse> GrantAsync(Guid actorUserId, Guid memberId, GrantAccessRequest request, CancellationToken cancellationToken);

    Task<MemberAccessGrantResponse> RevokeGrantAsync(Guid actorUserId, Guid memberId, Guid grantId, CancellationToken cancellationToken);
}
