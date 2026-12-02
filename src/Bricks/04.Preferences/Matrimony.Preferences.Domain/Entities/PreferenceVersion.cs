using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PreferenceVersion : AuditableEntity
{
    private PreferenceVersion()
    {
    }

    public Guid PreferenceSetId { get; private set; }

    public int VersionNumber { get; private set; }

    public List<PreferenceCriterion> Criteria { get; private set; } = [];

    public PreferenceChangeType ChangeType { get; private set; }

    public string? ChangeSummary { get; private set; }

    public PreferenceVersionStatus Status { get; private set; }

    public DateTimeOffset PublishedOn { get; private set; }

    public Guid PublishedByUserId { get; private set; }

    public static PreferenceVersion Publish(PartnerPreference preference, PreferenceChangeType changeType, string? changeSummary, Guid publishedByUserId, DateTimeOffset now) => new()
    {
        PreferenceSetId = preference.Id,
        VersionNumber = preference.CurrentVersionNumber ?? 1,
        Criteria = [.. preference.PublishedCriteria],
        ChangeType = changeType,
        ChangeSummary = changeSummary,
        Status = PreferenceVersionStatus.Published,
        PublishedOn = now,
        PublishedByUserId = publishedByUserId,
    };

    public void Supersede() => Status = PreferenceVersionStatus.Superseded;
}
