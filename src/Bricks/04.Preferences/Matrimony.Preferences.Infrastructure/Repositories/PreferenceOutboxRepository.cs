using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Repositories;

public sealed class PreferenceOutboxRepository(PreferencesDbContext context) : IPreferenceOutboxRepository
{
    public PreferenceOutboxMessage Add(PreferenceOutboxMessage message) => context.PreferenceOutboxMessages.Add(message).Entity;

    public async Task<IReadOnlyList<PreferenceOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.PreferenceOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < PreferenceOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
