using Matrimony.SharedKernel.Shortlists;
using Matrimony.Shortlist.Domain.Enums;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistActivityEvents
{
    private static readonly IReadOnlyDictionary<ShortlistActivityAction, string> EventTypes = new Dictionary<ShortlistActivityAction, string>
    {
        [ShortlistActivityAction.ShortlistCreated] = ShortlistEventTypes.ShortlistCreated,
        [ShortlistActivityAction.ShortlistUpdated] = ShortlistEventTypes.ShortlistUpdated,
        [ShortlistActivityAction.ShortlistArchived] = ShortlistEventTypes.ShortlistArchived,
        [ShortlistActivityAction.ShortlistRestored] = ShortlistEventTypes.ShortlistRestored,
        [ShortlistActivityAction.ShortlistDeleted] = ShortlistEventTypes.ShortlistDeleted,
        [ShortlistActivityAction.CandidateAdded] = ShortlistEventTypes.CandidateAddedToShortlist,
        [ShortlistActivityAction.CandidateRemoved] = ShortlistEventTypes.CandidateRemovedFromShortlist,
        [ShortlistActivityAction.PriorityChanged] = ShortlistEventTypes.ShortlistPriorityChanged,
        [ShortlistActivityAction.ReviewStatusChanged] = ShortlistEventTypes.ShortlistReviewStatusChanged,
        [ShortlistActivityAction.NoteCreated] = ShortlistEventTypes.ShortlistNoteCreated,
        [ShortlistActivityAction.NoteUpdated] = ShortlistEventTypes.ShortlistNoteUpdated,
        [ShortlistActivityAction.NoteDeleted] = ShortlistEventTypes.ShortlistNoteDeleted,
        [ShortlistActivityAction.TagAssigned] = ShortlistEventTypes.ShortlistTagAssigned,
        [ShortlistActivityAction.TagRemoved] = ShortlistEventTypes.ShortlistTagRemoved,
        [ShortlistActivityAction.ReminderCreated] = ShortlistEventTypes.ShortlistReminderScheduled,
        [ShortlistActivityAction.ReminderUpdated] = ShortlistEventTypes.ShortlistReminderUpdated,
        [ShortlistActivityAction.ReminderSent] = ShortlistEventTypes.ShortlistReminderDue,
        [ShortlistActivityAction.ReminderCompleted] = ShortlistEventTypes.ShortlistReminderCompleted,
        [ShortlistActivityAction.ReminderDismissed] = ShortlistEventTypes.ShortlistReminderDismissed,
        [ShortlistActivityAction.ReminderCancelled] = ShortlistEventTypes.ShortlistReminderCancelled,
    };

    public static string EventTypeFor(ShortlistActivityAction action) => EventTypes[action];
}
