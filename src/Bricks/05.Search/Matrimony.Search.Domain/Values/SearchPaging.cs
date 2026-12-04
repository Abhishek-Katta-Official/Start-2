namespace Matrimony.Search.Domain.Values;

public sealed record SearchPaging(int Page, int PageSize)
{
    public int Skip => (Page - 1) * PageSize;
}
