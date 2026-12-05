using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistReminderRepository
{
    ShortlistReminder Add(ShortlistReminder reminder);

    Task<ShortlistReminder?> FindAsync(Guid reminderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistReminder>> ListForOwnerAsync(Guid ownerUserId, bool includeClosed, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistReminder>> ListOpenTrackedForEntriesAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistReminder>> ListOpenTrackedForShortlistAsync(Guid shortlistId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistReminder>> ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, int>> CountOpenByEntryAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken);
}
