using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class LoginAttemptRepository(IdentityDbContext context) : ILoginAttemptRepository
{
    public void Add(LoginAttempt attempt) => context.LoginAttempts.Add(attempt);

    public async Task<IReadOnlyList<LoginAttempt>> ListByUserAsync(Guid userId, int take, CancellationToken cancellationToken) =>
        await context.LoginAttempts.AsNoTracking().Where(attempt => attempt.UserId == userId).OrderByDescending(attempt => attempt.AttemptedOn).Take(take).ToListAsync(cancellationToken);

    public Task<int> CountRecentFailuresAsync(string identifier, DateTimeOffset since, CancellationToken cancellationToken) =>
        context.LoginAttempts.CountAsync(attempt => attempt.Identifier == identifier && !attempt.IsSuccessful && attempt.AttemptedOn >= since, cancellationToken);
}
