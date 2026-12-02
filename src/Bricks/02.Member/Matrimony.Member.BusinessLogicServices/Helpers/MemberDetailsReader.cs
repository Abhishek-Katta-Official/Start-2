using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberDetailsReader(IMemberUserRepository links, IMemberTenantRepository tenants, IMemberRegistrationRepository registrations, IMemberTagRepository tags)
{
    public async Task<MemberDetailsResponse> ReadAsync(GuardedMember guarded, CancellationToken cancellationToken)
    {
        var memberId = guarded.Member.Id;
        var memberLinks = await links.ListByMemberAsync(memberId, cancellationToken);
        var memberships = await tenants.ListByMemberAsync(memberId, cancellationToken);
        var currentBranchId = (await tenants.ListBranchHistoryAsync(memberId, cancellationToken)).FirstOrDefault(assignment => assignment.IsCurrent)?.BranchId;
        var registration = await ReadRegistrationAsync(memberId, cancellationToken);
        return guarded.MapToDetails(memberLinks, memberships, currentBranchId, registration, await ReadTagCodesAsync(memberId, cancellationToken));
    }

    public async Task<MemberRegistrationResponse?> ReadRegistrationAsync(Guid memberId, CancellationToken cancellationToken) =>
        await registrations.FindByMemberAsync(memberId, cancellationToken) is { } registration
            ? registration.MapToResponse(await registrations.FindSourceAsync(registration.MemberSourceId, cancellationToken))
            : null;

    private async Task<IReadOnlyList<string>> ReadTagCodesAsync(Guid memberId, CancellationToken cancellationToken)
    {
        var active = (await tags.ListAssignmentsAsync(memberId, cancellationToken)).Where(assignment => assignment.IsActive).Select(assignment => assignment.MemberTagId).ToHashSet();
        return (await tags.ListTagsAsync(cancellationToken)).Where(tag => active.Contains(tag.Id)).Select(tag => tag.Code).ToList();
    }
}
