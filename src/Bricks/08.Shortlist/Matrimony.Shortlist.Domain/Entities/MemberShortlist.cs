using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class MemberShortlist : AuditableEntity
{
    private MemberShortlist()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public string Name { get; private set; } = ShortlistListRules.DefaultName;

    public string? Description { get; private set; }

    public bool IsDefault { get; private set; }

    public ShortlistStatus Status { get; private set; }

    public int DisplayOrder { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public DateTimeOffset LastActivityOn { get; private set; }

    public bool IsActive => Status == ShortlistStatus.Active;

    public static MemberShortlist CreateDefault(Guid ownerUserId, Guid actorUserId, DateTimeOffset now) =>
        new() { OwnerUserId = ownerUserId, IsDefault = true, Status = ShortlistStatus.Active, CreatedByUserId = actorUserId, LastActivityOn = now };

    public static MemberShortlist Create(Guid ownerUserId, string name, string? description, int displayOrder, Guid actorUserId, DateTimeOffset now) =>
        new()
        {
            OwnerUserId = ownerUserId,
            Name = ShortlistListRules.NormalizeName(name),
            Description = ShortlistListRules.NormalizeDescription(description),
            Status = ShortlistStatus.Active,
            DisplayOrder = displayOrder,
            CreatedByUserId = actorUserId,
            LastActivityOn = now,
        };

    public void Rename(string name, string? description, DateTimeOffset now)
    {
        EnsureActive();
        Name = ShortlistListRules.NormalizeName(name);
        Description = ShortlistListRules.NormalizeDescription(description);
        LastActivityOn = now;
    }

    public MemberShortlist EnsureActive() =>
        IsActive ? this : throw new BusinessRuleException("shortlist.archived", "This shortlist is archived. Restore it to make changes.");

    public void Archive(DateTimeOffset now)
    {
        EnsureNotDefault();
        EnsureActive();
        Status = ShortlistStatus.Archived;
        LastActivityOn = now;
    }

    public void Restore(DateTimeOffset now)
    {
        Status = Status == ShortlistStatus.Archived ? ShortlistStatus.Active : throw new BusinessRuleException("shortlist.not_archived", "Only an archived shortlist can be restored.");
        LastActivityOn = now;
    }

    public void MarkDeleted(DateTimeOffset now)
    {
        EnsureNotDefault();
        Status = ShortlistStatus.Deleted;
        LastActivityOn = now;
    }

    public void Touch(DateTimeOffset now) => LastActivityOn = now;

    public void MoveTo(int displayOrder) => DisplayOrder = displayOrder;

    public ShortlistActivityRecord ToActivity(Guid actorUserId, ShortlistActivityAction action, string? detail = null) =>
        new(Id, null, OwnerUserId, actorUserId, action, detail);

    private void EnsureNotDefault()
    {
        if (IsDefault)
        {
            throw new BusinessRuleException("shortlist.default_locked", "Your default shortlist can't be archived or deleted.");
        }
    }
}
