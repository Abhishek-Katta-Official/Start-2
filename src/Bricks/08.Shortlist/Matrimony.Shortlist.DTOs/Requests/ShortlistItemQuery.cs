namespace Matrimony.Shortlist.DTOs.Requests;

public sealed record ShortlistItemQuery(Guid? TagId, string? Priority, string? ReviewStatus, string? Sort, int? Page, int? PageSize);
