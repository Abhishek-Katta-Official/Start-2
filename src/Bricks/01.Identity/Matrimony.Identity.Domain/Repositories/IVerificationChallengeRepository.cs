using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;

namespace Matrimony.Identity.Domain.Repositories;

public interface IVerificationChallengeRepository
{
    VerificationChallenge Add(VerificationChallenge challenge);

    Task<VerificationChallenge?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<VerificationChallenge>> ListOpenAsync(Guid userId, ChallengePurpose purpose, CancellationToken cancellationToken);

    Task<int> CountIssuedSinceAsync(Guid userId, DateTimeOffset since, CancellationToken cancellationToken);
}
