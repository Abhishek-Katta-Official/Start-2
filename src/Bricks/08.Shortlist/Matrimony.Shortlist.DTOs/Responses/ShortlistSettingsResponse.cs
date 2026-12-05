namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistSettingsResponse(
    int FreeLimit,
    int PaidLimit,
    DateTimeOffset? UpdatedOn,
    int MaxShortlists,
    bool AllowNotes,
    int MaxNotesPerCandidate,
    int NoteMaxLength,
    bool AllowCustomTags,
    int MaxTagsPerMember,
    int MaxTagsPerCandidate,
    bool AllowComparison,
    int MaxCandidatesForComparison,
    bool AllowReminders,
    int MaxRemindersPerCandidate);
