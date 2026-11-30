using Matrimony.Identity.Domain.Entities;

namespace Matrimony.Identity.Domain.Repositories;

public interface IOtpChallengeRepository
{
    void Add(OtpChallenge challenge);

    Task<OtpChallenge?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
