using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PartnerPreference : AuditableEntity
{
    public const string DefaultName = "My Partner Preferences";

    private PartnerPreference()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public Guid? ProfileId { get; private set; }

    public string? PreferenceNumber { get; private set; }

    public string Name { get; private set; } = DefaultName;

    public string? Description { get; private set; }

    public PreferenceSetStatus Status { get; private set; }

    public bool IsPrimary { get; private set; } = true;

    public PreferenceVisibility Visibility { get; private set; }

    public int? CurrentVersionNumber { get; private set; }

    public int Revision { get; private set; } = 1;

    public bool HasUnpublishedChanges { get; private set; }

    public DateTimeOffset? EffectiveFrom { get; private set; }

    public DateTimeOffset? EffectiveTo { get; private set; }

    public DateTimeOffset? LastConfirmedOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public DateTimeOffset? StatusChangedOn { get; private set; }

    public int CompletionPercent { get; private set; }

    public List<PreferenceCriterion> Criteria { get; private set; } = [];

    public List<PreferenceCriterion> PublishedCriteria { get; private set; } = [];

    public string? LegacyCriteria { get; private set; }

    public bool NeedsNewVersion => HasUnpublishedChanges || CurrentVersionNumber is null;

    public static PartnerPreference Create(Guid ownerUserId, Guid? profileId, string preferenceNumber, string? name, string? description) =>
        new() { OwnerUserId = ownerUserId, ProfileId = profileId, PreferenceNumber = preferenceNumber, Name = name ?? DefaultName, Description = description, Status = PreferenceSetStatus.Draft };

    public void EnsureRevision(int? expectedRevision)
    {
        if (expectedRevision is { } expected && expected != Revision) throw PreferenceErrors.ConcurrentChange();
    }

    public void ReplaceCriteria(IReadOnlyList<PreferenceCriterion> criteria, int completionPercent)
    {
        PreferenceLifecycle.Ensure(PreferenceLifecycleAction.Edit, Status);
        (Criteria, CompletionPercent, HasUnpublishedChanges) = ([.. criteria], completionPercent, true);
        Revision++;
    }

    public void ChangeSettings(PreferenceSettings settings)
    {
        PreferenceLifecycle.Ensure(PreferenceLifecycleAction.Edit, Status);
        (Name, Description, Visibility, EffectiveFrom, EffectiveTo) = (settings.Name, settings.Description, settings.Visibility, settings.EffectiveFrom, settings.EffectiveTo);
        Revision++;
    }

    public int Publish(IReadOnlyList<PreferenceCriterion> published, DateTimeOffset now)
    {
        EnsureCanActivate(now);
        (PublishedCriteria, PublishedOn, HasUnpublishedChanges, LastConfirmedOn) = ([.. published], now, false, now);
        CurrentVersionNumber = (CurrentVersionNumber ?? 0) + 1;
        ChangeStatus(PreferenceSetStatus.Active, now);
        return CurrentVersionNumber.Value;
    }

    public void Resume(DateTimeOffset now)
    {
        EnsureCanActivate(now);
        ChangeStatus(PreferenceSetStatus.Active, now);
    }

    public void Pause(DateTimeOffset now) => Move(PreferenceLifecycleAction.Pause, PreferenceSetStatus.Paused, now);

    public void Archive(DateTimeOffset now) => Move(PreferenceLifecycleAction.Archive, PreferenceSetStatus.Archived, now);

    public void Expire(DateTimeOffset now) => Move(PreferenceLifecycleAction.Expire, PreferenceSetStatus.Expired, now);

    public void Restore(DateTimeOffset now) =>
        Move(PreferenceLifecycleAction.Restore, CurrentVersionNumber is null ? PreferenceSetStatus.Draft : PreferenceSetStatus.Paused, now);

    public void Confirm(DateTimeOffset now)
    {
        PreferenceLifecycle.Ensure(PreferenceLifecycleAction.Confirm, Status);
        LastConfirmedOn = now;
    }

    public void AttachProfile(Guid? profileId) => ProfileId ??= profileId;

    public void CompleteImport(string preferenceNumber) => (PreferenceNumber, LegacyCriteria) = (PreferenceNumber ?? preferenceNumber, null);

    public bool IsDueToExpire(DateTimeOffset now) => Status is PreferenceSetStatus.Active or PreferenceSetStatus.Paused && EffectiveTo <= now;

    public bool IsInEffect(DateTimeOffset now) =>
        Status == PreferenceSetStatus.Active && (EffectiveFrom is null || EffectiveFrom <= now) && (EffectiveTo is null || EffectiveTo > now);

    private void EnsureCanActivate(DateTimeOffset now)
    {
        PreferenceLifecycle.Ensure(PreferenceLifecycleAction.Activate, Status);
        if (EffectiveTo <= now) throw PreferenceErrors.EndDatePassed();
    }

    private void Move(PreferenceLifecycleAction action, PreferenceSetStatus target, DateTimeOffset now)
    {
        PreferenceLifecycle.Ensure(action, Status);
        ChangeStatus(target, now);
    }

    private void ChangeStatus(PreferenceSetStatus target, DateTimeOffset now) => (Status, StatusChangedOn) = (target, now);
}
