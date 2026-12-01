using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Events;
using Matrimony.Shortlist.Domain.Rules;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistEntry : AuditableEntity
{
    private ShortlistEntry()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public Guid CandidateUserId { get; private set; }

    public string? Note { get; private set; }

    public Guid AddedByUserId { get; private set; }

    public bool IsAddedOnBehalf => AddedByUserId != OwnerUserId;

    public static ShortlistEntry Create(Guid ownerUserId, Guid candidateUserId, string? note, Guid addedByUserId, DateTimeOffset now)
    {
        var entry = new ShortlistEntry
        {
            OwnerUserId = ownerUserId,
            CandidateUserId = ShortlistRules.EnsureNotSelf(ownerUserId, candidateUserId),
            Note = ShortlistRules.NormalizeNote(note),
            AddedByUserId = addedByUserId,
        };
        entry.Raise(new ShortlistCreated(entry.Id, ownerUserId, candidateUserId, now));
        return entry;
    }

    public void ChangeNote(string? note) => Note = ShortlistRules.NormalizeNote(note);
}
