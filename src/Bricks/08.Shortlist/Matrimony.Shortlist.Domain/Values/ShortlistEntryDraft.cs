using Matrimony.Shortlist.Domain.Enums;

namespace Matrimony.Shortlist.Domain.Values;

public sealed record ShortlistEntryDraft(
    Guid CandidateUserId,
    string? Note,
    ShortlistItemSource Source = ShortlistItemSource.Manual,
    ShortlistPriority Priority = ShortlistPriority.Normal,
    ShortlistReviewStatus ReviewStatus = ShortlistReviewStatus.Saved);
