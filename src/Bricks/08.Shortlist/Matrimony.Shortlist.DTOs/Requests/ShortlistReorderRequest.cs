namespace Matrimony.Shortlist.DTOs.Requests;

public sealed record ShortlistReorderRequest(IReadOnlyList<Guid> Ids);
