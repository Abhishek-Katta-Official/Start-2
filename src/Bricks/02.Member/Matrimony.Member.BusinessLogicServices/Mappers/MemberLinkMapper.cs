using Matrimony.Member.Domain.Entities;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberLinkMapper
{
    public static MemberUserResponse MapToResponse(this MemberUser link) =>
        new(link.Id, link.MemberId, link.IdentityUserId, link.RelationshipType.ToString(), link.IsPrimary, link.CanManageMembership, link.CanEditProfile,
            link.CanReceiveNotifications, link.Status.ToString(), link.LinkedOn, link.RevokedOn, link.RevocationReason, link.InvitationSentOn, link.LinkReason);

    public static IReadOnlyList<MemberUserResponse> MapToResponses(this IEnumerable<MemberUser> links) => links.Select(link => link.MapToResponse()).ToList();

    public static InvitationResponse MapToInvitation(this MemberUser link, string invitationCode) => new(link.MapToResponse(), invitationCode);

    public static MemberAccessGrantResponse MapToResponse(this MemberAccessGrant grant, DateTimeOffset now) =>
        new(grant.Id, grant.MemberId, grant.IdentityUserId, grant.AccessScope.ToString(), grant.GrantedOn, grant.ExpiresOn, grant.RevokedOn,
            grant.GrantedByUserId, grant.RevokedByUserId, grant.Reason, grant.IsEffective(now));

    public static IReadOnlyList<MemberAccessGrantResponse> MapToResponses(this IEnumerable<MemberAccessGrant> grants, DateTimeOffset now) =>
        grants.Select(grant => grant.MapToResponse(now)).ToList();
}
