namespace Matrimony.Search.DTOs.Requests;

public sealed record SearchPageRequest(int? Page = null, int? PageSize = null);
