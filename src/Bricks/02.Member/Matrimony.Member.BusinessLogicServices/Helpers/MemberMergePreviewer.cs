using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberMergePreviewer(IMemberUserRepository links, IMemberAccessGrantRepository grants, IMemberTenantRepository tenants, IMemberTagRepository tags, IMemberRecordRepository records, MemberClock clock)
{
    public async Task<MergePreviewResponse> PreviewAsync(MemberAccount source, MemberAccount target, CancellationToken cancellationToken) =>
        new(
            source.MapToResponse(),
            target.MapToResponse(),
            (await links.ListByMemberAsync(source.Id, cancellationToken)).Count(link => link.IsActive),
            (await tenants.ListByMemberAsync(source.Id, cancellationToken)).Count(membership => membership.IsActive),
            (await tags.ListAssignmentsAsync(source.Id, cancellationToken)).Count(assignment => assignment.IsActive),
            (await grants.ListByMemberAsync(source.Id, cancellationToken)).Count(grant => grant.IsEffective(clock.Now)),
            (await records.ListConsentsAsync(source.Id, cancellationToken)).Count,
            (await records.ListRelationshipsAsync(source.Id, cancellationToken)).Count(relationship => relationship.IsOpen),
            source.Id != target.Id && MemberLifecycle.CanMerge(source.Status) && !target.IsTerminal,
            [
                "Profile, preferences, subscriptions and payments stay with their own bricks; they receive a MemberMerged event and apply their own merge strategy.",
                "The source member is kept as Merged and resolves to the target for reads.",
                "Links and tags that already exist on the target are revoked or removed on the source instead of moved.",
            ]);
}
