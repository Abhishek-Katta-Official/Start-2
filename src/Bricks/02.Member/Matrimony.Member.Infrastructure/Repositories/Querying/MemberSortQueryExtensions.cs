using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Queries;
using Matrimony.Member.Infrastructure.Persistence;

namespace Matrimony.Member.Infrastructure.Repositories.Querying;

public static class MemberSortQueryExtensions
{
    public static IQueryable<MemberAccount> SortBy(this IQueryable<MemberAccount> members, MemberSearchCriteria criteria) => (criteria.SortBy.ToLowerInvariant(), criteria.Descending) switch
    {
        ("membernumber", false) => members.OrderBy(member => member.MemberNumber),
        ("membernumber", true) => members.OrderByDescending(member => member.MemberNumber),
        ("status", false) => members.OrderBy(member => member.Status).ThenByDescending(member => member.RegisteredOn),
        ("status", true) => members.OrderByDescending(member => member.Status).ThenByDescending(member => member.RegisteredOn),
        ("membertype", false) => members.OrderBy(member => member.MemberType).ThenByDescending(member => member.RegisteredOn),
        ("membertype", true) => members.OrderByDescending(member => member.MemberType).ThenByDescending(member => member.RegisteredOn),
        (_, false) => members.OrderBy(member => member.RegisteredOn),
        _ => members.OrderByDescending(member => member.RegisteredOn)
    };

    public static IQueryable<MemberSearchRow> ProjectToRows(this IQueryable<MemberAccount> members, MemberDbContext context) =>
        members.Select(member => new MemberSearchRow(
            member,
            context.MemberRegistrations.Where(registration => registration.MemberId == member.Id).Select(registration => (RegistrationChannel?)registration.RegistrationChannel).FirstOrDefault(),
            context.MemberRegistrations.Where(registration => registration.MemberId == member.Id).Join(context.MemberSources, registration => registration.MemberSourceId, source => source.Id, (registration, source) => source.Code).FirstOrDefault(),
            context.MemberTenants.Where(membership => membership.MemberId == member.Id && membership.IsPrimary && membership.MembershipStatus == TenantMembershipStatus.Active).Select(membership => (Guid?)membership.TenantId).FirstOrDefault(),
            context.MemberBranchHistory.Where(assignment => assignment.MemberId == member.Id && assignment.UnassignedOn == null).OrderByDescending(assignment => assignment.AssignedOn).Select(assignment => (Guid?)assignment.BranchId).FirstOrDefault(),
            context.MemberUsers.Where(link => link.MemberId == member.Id && link.IsPrimary && link.Status == MemberUserStatus.Active).Select(link => link.IdentityUserId).FirstOrDefault()));
}
