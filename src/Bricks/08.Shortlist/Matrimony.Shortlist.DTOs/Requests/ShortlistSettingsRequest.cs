namespace Matrimony.Shortlist.DTOs.Requests;

public sealed record ShortlistSettingsRequest(
    int FreeLimit,
    int PaidLimit,
    int? MaxShortlists = null,
    bool? AllowNotes = null,
    int? MaxNotesPerCandidate = null,
    int? NoteMaxLength = null,
    bool? AllowCustomTags = null,
    int? MaxTagsPerMember = null,
    int? MaxTagsPerCandidate = null,
    bool? AllowComparison = null,
    int? MaxCandidatesForComparison = null,
    bool? AllowReminders = null,
    int? MaxRemindersPerCandidate = null);
