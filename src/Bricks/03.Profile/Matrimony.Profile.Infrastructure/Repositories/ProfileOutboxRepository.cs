using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class ProfileOutboxRepository(ProfileDbContext context) : IProfileOutboxRepository
{
    public ProfileOutboxMessage Add(ProfileOutboxMessage message) => context.ProfileOutboxMessages.Add(message).Entity;

    public async Task<IReadOnlyList<ProfileOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.ProfileOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < ProfileOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
