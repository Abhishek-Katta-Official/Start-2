using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Queries;
using Matrimony.Member.Infrastructure.Persistence;

namespace Matrimony.Member.Infrastructure.Repositories.Querying;

public static class MemberSearchQueryExtensions
{
    public static IQueryable<MemberAccount> MatchingCriteria(this IQueryable<MemberAccount> members, MemberDbContext context, MemberSearchCriteria criteria) =>
        members.MatchingAccountFields(criteria).MatchingRegistration(context, criteria).MatchingAssociations(context, criteria).MatchingText(context, criteria.Text);

    private static IQueryable<MemberAccount> MatchingAccountFields(this IQueryable<MemberAccount> members, MemberSearchCriteria criteria) =>
        members
            .Where(member => criteria.IncludeTestRecords || !member.IsTestRecord)
            .Where(member => criteria.MemberType == null || member.MemberType == criteria.MemberType)
            .Where(member => criteria.Status == null || member.Status == criteria.Status)
            .Where(member => criteria.RegisteredFrom == null || member.RegisteredOn >= criteria.RegisteredFrom)
            .Where(member => criteria.RegisteredTo == null || member.RegisteredOn <= criteria.RegisteredTo);

    private static IQueryable<MemberAccount> MatchingRegistration(this IQueryable<MemberAccount> members, MemberDbContext context, MemberSearchCriteria criteria) =>
        members
            .Where(member => criteria.Channel == null || context.MemberRegistrations.Any(registration => registration.MemberId == member.Id && registration.RegistrationChannel == criteria.Channel))
            .Where(member => criteria.SourceCode == null || context.MemberRegistrations.Any(registration => registration.MemberId == member.Id
                && context.MemberSources.Any(source => source.Id == registration.MemberSourceId && source.Code == criteria.SourceCode)));

    private static IQueryable<MemberAccount> MatchingAssociations(this IQueryable<MemberAccount> members, MemberDbContext context, MemberSearchCriteria criteria) =>
        members
            .Where(member => criteria.TenantId == null || context.MemberTenants.Any(membership => membership.MemberId == member.Id && membership.TenantId == criteria.TenantId && membership.MembershipStatus == TenantMembershipStatus.Active))
            .Where(member => criteria.BranchId == null || context.MemberBranchHistory.Any(assignment => assignment.MemberId == member.Id && assignment.BranchId == criteria.BranchId && assignment.UnassignedOn == null))
            .Where(member => criteria.PrimaryManagerUserId == null || context.MemberUsers.Any(link => link.MemberId == member.Id && link.IdentityUserId == criteria.PrimaryManagerUserId && link.IsPrimary && link.Status == MemberUserStatus.Active))
            .Where(member => criteria.TagCode == null || context.MemberTagAssignments.Any(assignment => assignment.MemberId == member.Id && assignment.RemovedOn == null
                && context.MemberTags.Any(tag => tag.Id == assignment.MemberTagId && tag.Code == criteria.TagCode)));

    private static IQueryable<MemberAccount> MatchingText(this IQueryable<MemberAccount> members, MemberDbContext context, string? text)
    {
        var term = text?.Trim().ToUpperInvariant();
        var publicId = Guid.TryParse(term, out var parsed) ? parsed : (Guid?)null;
        return string.IsNullOrEmpty(term)
            ? members
            : members.Where(member => member.MemberNumber.Contains(term) || member.PublicId == publicId || member.UserId == publicId
                || context.MemberTenants.Any(membership => membership.MemberId == member.Id && membership.ExternalMemberReference == term));
    }
}
