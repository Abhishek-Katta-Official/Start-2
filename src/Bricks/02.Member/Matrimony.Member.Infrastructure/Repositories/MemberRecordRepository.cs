using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberRecordRepository(MemberDbContext context) : IMemberRecordRepository
{
    public MemberRelationship Add(MemberRelationship entity) => context.MemberRelationships.Add(entity).Entity;

    public MemberConsent Add(MemberConsent entity) => context.MemberConsents.Add(entity).Entity;

    public MemberMergeHistory Add(MemberMergeHistory entity) => context.MemberMergeHistory.Add(entity).Entity;

    public Task<MemberRelationship?> FindRelationshipAsync(Guid memberId, Guid relationshipId, CancellationToken cancellationToken) =>
        context.MemberRelationships.FirstOrDefaultAsync(relationship => relationship.Id == relationshipId && (relationship.MemberId == memberId || relationship.RelatedMemberId == memberId), cancellationToken);

    public async Task<IReadOnlyList<MemberRelationship>> ListRelationshipsAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberRelationships.Where(relationship => relationship.MemberId == memberId || relationship.RelatedMemberId == memberId).OrderByDescending(relationship => relationship.CreatedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberConsent>> ListConsentsAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberConsents.Where(consent => consent.MemberId == memberId).OrderByDescending(consent => consent.CapturedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberMergeHistory>> ListMergesAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberMergeHistory.AsNoTracking().Where(merge => merge.SourceMemberId == memberId || merge.TargetMemberId == memberId).OrderByDescending(merge => merge.MergedOn).ToListAsync(cancellationToken);
}
