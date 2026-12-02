using Matrimony.Profile.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Entities;

public sealed class ProfileVersion : AuditableEntity
{
    private ProfileVersion()
    {
    }

    public Guid ProfileId { get; private set; }

    public int VersionNumber { get; private set; }

    public ProfileChangeType ChangeType { get; private set; }

    public string? ChangedSection { get; private set; }

    public string? ChangeSummary { get; private set; }

    public string Snapshot { get; private set; } = string.Empty;

    public Guid ChangedByUserId { get; private set; }

    public DateTimeOffset ChangedOn { get; private set; }

    public static ProfileVersion Record(MemberProfile profile, ProfileChangeType changeType, string? changedSection, string? changeSummary, string snapshot, Guid changedByUserId, DateTimeOffset changedOn) => new()
    {
        ProfileId = profile.Id,
        VersionNumber = profile.VersionNumber,
        ChangeType = changeType,
        ChangedSection = changedSection,
        ChangeSummary = changeSummary,
        Snapshot = snapshot,
        ChangedByUserId = changedByUserId,
        ChangedOn = changedOn
    };
}
