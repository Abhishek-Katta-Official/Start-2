using System.Text.Json;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistJournal(IShortlistActivityRepository activities, IShortlistOutboxRepository outbox, TimeProvider timeProvider)
{
    public static readonly Guid SystemActorUserId = Guid.Empty;

    public void Record(ShortlistActivityRecord record, Guid? candidateUserId = null)
    {
        var activity = activities.Add(ShortlistActivity.Record(record, timeProvider.GetUtcNow()));
        var payload = JsonSerializer.Serialize(new { Action = activity.Action.ToString(), activity.OwnerUserId, activity.ShortlistId, activity.ShortlistEntryId, CandidateUserId = candidateUserId, activity.ActorUserId });
        outbox.Add(ShortlistOutboxMessage.Create(ShortlistActivityEvents.EventTypeFor(record.Action), activity, candidateUserId, payload));
    }

    public void RecordEntry(ShortlistEntry entry, Guid actorUserId, ShortlistActivityAction action, string? detail = null) =>
        Record(entry.ToActivity(actorUserId, action, detail), entry.CandidateUserId);

    public void RecordEntryChanges(ShortlistEntry entry, IEnumerable<ShortlistActivityRecord> records)
    {
        foreach (var record in records)
        {
            Record(record, entry.CandidateUserId);
        }
    }

    public void RecordShortlist(MemberShortlist shortlist, Guid actorUserId, ShortlistActivityAction action) =>
        Record(shortlist.ToActivity(actorUserId, action));
}
