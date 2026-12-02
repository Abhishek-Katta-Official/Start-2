using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberDetailsMapper
{
    public static MemberDetailsResponse MapToDetails(
        this GuardedMember guarded,
        IReadOnlyList<MemberUser> links,
        IReadOnlyList<MemberTenant> tenants,
        Guid? currentBranchId,
        MemberRegistrationResponse? registration,
        IReadOnlyList<string> tags) =>
        new(
            guarded.Member.MapToResponse(),
            links.FirstOrDefault(link => link.IsActive && link.IsPrimary)?.MapToResponse(),
            tenants.FirstOrDefault(membership => membership.IsActive && membership.IsPrimary)?.MapToResponse(),
            currentBranchId,
            registration,
            tags,
            MemberLifecycle.AvailableActions(guarded.Member.Status).Where(action => guarded.Access.Allows(MemberOperationPolicy.ForLifecycle(action, guarded.Member.Status))).Select(action => action.ToString()).ToList(),
            guarded.Access.AllowedOperations().Select(operation => operation.ToString()).ToList(),
            guarded.Access.Role);
}
