using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Events;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistEntry : AuditableEntity
{
    private ShortlistEntry()
    {
    }

    public Guid ShortlistId { get; private set; }

    public Guid OwnerUserId { get; private set; }

    public Guid CandidateUserId { get; private set; }

    public string? Note { get; private set; }

    public ShortlistItemSource Source { get; private set; }

    public ShortlistPriority Priority { get; private set; }

    public ShortlistReviewStatus ReviewStatus { get; private set; }

    public int DisplayOrder { get; private set; }

    public Guid AddedByUserId { get; private set; }

    public bool IsAddedOnBehalf => AddedByUserId != OwnerUserId;

    public static ShortlistEntry Create(MemberShortlist shortlist, ShortlistEntryDraft draft, Guid addedByUserId, int displayOrder, DateTimeOffset now)
    {
        var entry = new ShortlistEntry
        {
            ShortlistId = shortlist.EnsureActive().Id,
            OwnerUserId = shortlist.OwnerUserId,
            CandidateUserId = ShortlistRules.EnsureNotSelf(shortlist.OwnerUserId, draft.CandidateUserId),
            Note = ShortlistRules.NormalizeNote(draft.Note),
            Source = draft.Source,
            Priority = draft.Priority,
            ReviewStatus = draft.ReviewStatus,
            DisplayOrder = displayOrder,
            AddedByUserId = addedByUserId,
        };
        entry.Raise(new ShortlistCreated(entry.Id, shortlist.OwnerUserId, draft.CandidateUserId, now));
        return entry;
    }

    public void ChangeNote(string? note) => Note = ShortlistRules.NormalizeNote(note);

    public IReadOnlyList<ShortlistActivityRecord> Organize(Guid actorUserId, ShortlistPriority? priority, ShortlistReviewStatus? reviewStatus, int? displayOrder)
    {
        var changes = ShortlistEntryChanges.Describe(this, actorUserId, priority, reviewStatus);
        Priority = priority ?? Priority;
        ReviewStatus = reviewStatus ?? ReviewStatus;
        DisplayOrder = displayOrder ?? DisplayOrder;
        return changes;
    }

    public void MoveTo(int displayOrder) => DisplayOrder = displayOrder;

    public ShortlistActivityRecord ToActivity(Guid actorUserId, ShortlistActivityAction action, string? detail = null) =>
        new(ShortlistId, Id, OwnerUserId, actorUserId, action, detail);
}
