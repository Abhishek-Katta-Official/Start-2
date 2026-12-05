namespace Matrimony.Shortlist.Domain.Values;

public sealed record ShortlistSettingsChange(
    int FreeLimit,
    int PaidLimit,
    int? MaxShortlists,
    bool? AllowNotes,
    int? MaxNotesPerCandidate,
    int? NoteMaxLength,
    bool? AllowCustomTags,
    int? MaxTagsPerMember,
    int? MaxTagsPerCandidate,
    bool? AllowComparison,
    int? MaxCandidatesForComparison,
    bool? AllowReminders,
    int? MaxRemindersPerCandidate);
