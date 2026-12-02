using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberRecordRepository
{
    MemberRelationship Add(MemberRelationship entity);

    MemberConsent Add(MemberConsent entity);

    MemberMergeHistory Add(MemberMergeHistory entity);

    Task<MemberRelationship?> FindRelationshipAsync(Guid memberId, Guid relationshipId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberRelationship>> ListRelationshipsAsync(Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberConsent>> ListConsentsAsync(Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberMergeHistory>> ListMergesAsync(Guid memberId, CancellationToken cancellationToken);
}
