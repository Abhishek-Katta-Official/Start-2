using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistEntryChanges
{
    public static IReadOnlyList<ShortlistActivityRecord> Describe(ShortlistEntry entry, Guid actorUserId, ShortlistPriority? priority, ShortlistReviewStatus? reviewStatus) =>
        new[]
        {
            priority is { } newPriority && newPriority != entry.Priority ? entry.ToActivity(actorUserId, ShortlistActivityAction.PriorityChanged, $"{entry.Priority} -> {newPriority}") : null,
            reviewStatus is { } newStatus && newStatus != entry.ReviewStatus ? entry.ToActivity(actorUserId, ShortlistActivityAction.ReviewStatusChanged, $"{entry.ReviewStatus} -> {newStatus}") : null,
        }.OfType<ShortlistActivityRecord>().ToList();
}
