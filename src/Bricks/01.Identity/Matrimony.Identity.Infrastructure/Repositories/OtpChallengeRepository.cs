using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class OtpChallengeRepository(IdentityDbContext context) : IOtpChallengeRepository
{
    public void Add(OtpChallenge challenge) => context.OtpChallenges.Add(challenge);

    public Task<OtpChallenge?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.OtpChallenges.FirstOrDefaultAsync(challenge => challenge.Id == id, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
