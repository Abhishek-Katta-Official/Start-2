using Matrimony.Member.Domain.Entities;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberTenantMapper
{
    public static MemberTenantResponse MapToResponse(this MemberTenant membership) =>
        new(membership.Id, membership.TenantId, membership.MembershipStatus.ToString(), membership.IsPrimary, membership.JoinedOn, membership.LeftOn, membership.ExternalMemberReference);

    public static IReadOnlyList<MemberTenantResponse> MapToResponses(this IEnumerable<MemberTenant> memberships) => memberships.Select(membership => membership.MapToResponse()).ToList();

    public static MemberBranchHistoryResponse MapToResponse(this MemberBranchHistory assignment) =>
        new(assignment.Id, assignment.MemberTenantId, assignment.BranchId, assignment.AssignedOn, assignment.UnassignedOn, assignment.AssignmentReason.ToString(), assignment.Remarks, assignment.AssignedByUserId);

    public static IReadOnlyList<MemberBranchHistoryResponse> MapToResponses(this IEnumerable<MemberBranchHistory> history) => history.Select(assignment => assignment.MapToResponse()).ToList();
}
