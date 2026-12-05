using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistSettings : AuditableEntity
{
    private ShortlistSettings()
    {
    }

    public int FreeLimit { get; private set; }

    public int PaidLimit { get; private set; }

    public int MaxShortlists { get; private set; } = ShortlistListRules.DefaultMaxShortlists;

    public bool AllowNotes { get; private set; } = true;

    public int MaxNotesPerCandidate { get; private set; } = ShortlistNoteRules.DefaultMaxNotesPerCandidate;

    public int NoteMaxLength { get; private set; } = ShortlistNoteRules.DefaultMaxLength;

    public bool AllowCustomTags { get; private set; } = true;

    public int MaxTagsPerMember { get; private set; } = ShortlistTagRules.DefaultMaxTagsPerMember;

    public int MaxTagsPerCandidate { get; private set; } = ShortlistTagRules.DefaultMaxTagsPerCandidate;

    public bool AllowComparison { get; private set; } = true;

    public int MaxCandidatesForComparison { get; private set; } = ShortlistComparisonRules.DefaultMaxCandidates;

    public bool AllowReminders { get; private set; } = true;

    public int MaxRemindersPerCandidate { get; private set; } = ShortlistReminderRules.DefaultMaxRemindersPerCandidate;

    public static ShortlistSettings CreateDefault() => new() { FreeLimit = 20, PaidLimit = 200, MaxShortlists = ShortlistListRules.DefaultMaxShortlists };

    public int LimitFor(bool hasPaidPlan) => hasPaidPlan ? PaidLimit : FreeLimit;

    public ShortlistFeatureLimits ReadFeatureLimits() =>
        new(AllowNotes, MaxNotesPerCandidate, NoteMaxLength, AllowCustomTags, MaxTagsPerMember, MaxTagsPerCandidate, AllowComparison, MaxCandidatesForComparison, AllowReminders, MaxRemindersPerCandidate);

    public void Update(ShortlistSettingsChange change)
    {
        FreeLimit = ShortlistRules.EnsureValidLimit(change.FreeLimit, "Free shortlist limit");
        PaidLimit = ShortlistRules.EnsureValidLimit(change.PaidLimit, "Paid shortlist limit");
        MaxShortlists = ShortlistListRules.EnsureValidMaximum(change.MaxShortlists ?? MaxShortlists);
        UpdateNotesAndTags(change);
        UpdateComparisonAndReminders(change);
    }

    private void UpdateNotesAndTags(ShortlistSettingsChange change)
    {
        AllowNotes = change.AllowNotes ?? AllowNotes;
        MaxNotesPerCandidate = ShortlistSettingsRules.EnsureBetween(change.MaxNotesPerCandidate ?? MaxNotesPerCandidate, 1, 100, "Notes per saved profile");
        NoteMaxLength = ShortlistSettingsRules.EnsureBetween(change.NoteMaxLength ?? NoteMaxLength, 50, ShortlistNoteRules.StorageMaxLength, "Note length");
        AllowCustomTags = change.AllowCustomTags ?? AllowCustomTags;
        MaxTagsPerMember = ShortlistSettingsRules.EnsureBetween(change.MaxTagsPerMember ?? MaxTagsPerMember, 1, 200, "Tags per member");
        MaxTagsPerCandidate = ShortlistSettingsRules.EnsureBetween(change.MaxTagsPerCandidate ?? MaxTagsPerCandidate, 1, 50, "Tags per saved profile");
    }

    private void UpdateComparisonAndReminders(ShortlistSettingsChange change)
    {
        AllowComparison = change.AllowComparison ?? AllowComparison;
        MaxCandidatesForComparison = ShortlistSettingsRules.EnsureBetween(change.MaxCandidatesForComparison ?? MaxCandidatesForComparison, ShortlistComparisonRules.MinimumCandidates, 10, "Profiles per comparison");
        AllowReminders = change.AllowReminders ?? AllowReminders;
        MaxRemindersPerCandidate = ShortlistSettingsRules.EnsureBetween(change.MaxRemindersPerCandidate ?? MaxRemindersPerCandidate, 1, 20, "Open reminders per saved profile");
    }
}
