using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class SearchPagingRules
{
    public const int DefaultPageSize = 20;

    public const int MaximumPageSize = 50;

    public const int MaximumResultWindow = 1000;

    public const int CompatibilityWindow = 500;

    public static SearchPaging Normalize(int? page, int? pageSize)
    {
        var paging = new SearchPaging(Math.Max(1, page ?? 1), pageSize is null or < 1 ? DefaultPageSize : Math.Min(pageSize.Value, MaximumPageSize));
        return paging.Skip >= MaximumResultWindow ? throw SearchErrors.ResultWindowExceeded(MaximumResultWindow) : paging;
    }

    public static int CountPages(int totalCount, int pageSize) => totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
}
