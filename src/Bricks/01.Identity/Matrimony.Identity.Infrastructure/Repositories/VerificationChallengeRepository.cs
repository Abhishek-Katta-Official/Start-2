using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class VerificationChallengeRepository(IdentityDbContext context) : IVerificationChallengeRepository
{
    public VerificationChallenge Add(VerificationChallenge challenge) => context.VerificationChallenges.Add(challenge).Entity;

    public Task<VerificationChallenge?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.VerificationChallenges.FirstOrDefaultAsync(challenge => challenge.Id == id, cancellationToken);

    public async Task<IReadOnlyList<VerificationChallenge>> ListOpenAsync(Guid userId, ChallengePurpose purpose, CancellationToken cancellationToken) =>
        await context.VerificationChallenges.Where(challenge => challenge.UserId == userId && challenge.Purpose == purpose && challenge.UsedOn == null).ToListAsync(cancellationToken);

    public Task<int> CountIssuedSinceAsync(Guid userId, DateTimeOffset since, CancellationToken cancellationToken) =>
        context.VerificationChallenges.CountAsync(challenge => challenge.UserId == userId && challenge.CreatedOn >= since, cancellationToken);
}
