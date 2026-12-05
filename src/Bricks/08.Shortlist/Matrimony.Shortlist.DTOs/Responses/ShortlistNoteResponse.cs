namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistNoteResponse(Guid Id, Guid ShortlistItemId, string Text, bool IsByOwner, DateTimeOffset WrittenOn, DateTimeOffset? EditedOn);
