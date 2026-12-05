namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistItemResponse(
    Guid Id,
    Guid ShortlistId,
    Guid CandidateUserId,
    string Source,
    string Priority,
    string ReviewStatus,
    int DisplayOrder,
    string? Note,
    DateTimeOffset AddedOn,
    bool IsAddedOnBehalf,
    bool IsAlreadySaved,
    bool IsAvailable,
    ShortlistCandidateResponse? Candidate,
    IReadOnlyList<ShortlistTagResponse> Tags,
    int NoteCount,
    int OpenReminderCount);
