using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberNumberSequenceRepository
{
    MemberNumberSequence Add(MemberNumberSequence entity);

    Task<MemberNumberSequence?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberNumberSequence>> ListAsync(CancellationToken cancellationToken);

    Task<long> IncrementAsync(Guid sequenceId, DateTimeOffset now, CancellationToken cancellationToken);
}
