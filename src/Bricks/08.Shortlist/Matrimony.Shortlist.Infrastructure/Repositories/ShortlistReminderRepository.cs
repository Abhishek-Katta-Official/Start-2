using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistReminderRepository(ShortlistDbContext context) : IShortlistReminderRepository
{
    private IQueryable<ShortlistReminder> Open =>
        context.ShortlistReminders.Where(reminder => reminder.Status == ShortlistReminderStatus.Scheduled || reminder.Status == ShortlistReminderStatus.Sent);

    public ShortlistReminder Add(ShortlistReminder reminder) => context.ShortlistReminders.Add(reminder).Entity;

    public Task<ShortlistReminder?> FindAsync(Guid reminderId, CancellationToken cancellationToken) =>
        context.ShortlistReminders.FirstOrDefaultAsync(reminder => reminder.Id == reminderId, cancellationToken);

    public async Task<IReadOnlyList<ShortlistReminder>> ListForOwnerAsync(Guid ownerUserId, bool includeClosed, CancellationToken cancellationToken) =>
        await (includeClosed ? context.ShortlistReminders : Open).AsNoTracking()
            .Where(reminder => reminder.OwnerUserId == ownerUserId)
            .OrderBy(reminder => reminder.RemindAtUtc)
            .Take(200)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShortlistReminder>> ListOpenTrackedForEntriesAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken) =>
        await Open.Where(reminder => entryIds.Contains(reminder.ShortlistEntryId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShortlistReminder>> ListOpenTrackedForShortlistAsync(Guid shortlistId, CancellationToken cancellationToken) =>
        await Open.Where(reminder => reminder.ShortlistId == shortlistId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShortlistReminder>> ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await context.ShortlistReminders
            .Where(reminder => reminder.Status == ShortlistReminderStatus.Scheduled && reminder.RemindAtUtc <= now)
            .OrderBy(reminder => reminder.RemindAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, int>> CountOpenByEntryAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken) =>
        await Open
            .Where(reminder => entryIds.Contains(reminder.ShortlistEntryId))
            .GroupBy(reminder => reminder.ShortlistEntryId)
            .ToDictionaryAsync(group => group.Key, group => group.Count(), cancellationToken);
}
