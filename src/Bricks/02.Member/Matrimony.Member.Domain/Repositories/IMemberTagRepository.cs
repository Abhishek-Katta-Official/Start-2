using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberTagRepository
{
    MemberTag Add(MemberTag entity);

    MemberTagAssignment Add(MemberTagAssignment entity);

    Task<IReadOnlyList<MemberTag>> ListTagsAsync(CancellationToken cancellationToken);

    Task<MemberTag?> FindTagAsync(Guid id, CancellationToken cancellationToken);

    Task<MemberTag?> FindTagByCodeAsync(string code, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberTagAssignment>> ListAssignmentsAsync(Guid memberId, CancellationToken cancellationToken);
}
